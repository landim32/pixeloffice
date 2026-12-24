using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace PixelOffice.Core.Storage;

/// <summary>
/// Arquivo JSON do PixelOffice, que janela, proteção de tela e configurações podem usar ao mesmo tempo.
/// </summary>
internal sealed class JsonFile<T>(string path)
    where T : class
{
    private const int Attempts = 5;

    private static readonly TimeSpan LockTimeout = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan ClockAmbiguity = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan RetryDelay = TimeSpan.FromMilliseconds(50);
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    private readonly string _lockName = @"Local\PixelOffice."
        + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Path.GetFullPath(path).ToUpperInvariant())));

    private (DateTime Written, long Length)? _lastRead;

    /// <summary>Lê o arquivo se ele mudou desde a última leitura.</summary>
    /// <returns><c>true</c> se leu; o conteúdo é nulo se o arquivo não existe ou é inválido.</returns>
    public bool TryReadChange(out T? content)
    {
        content = null;
        try
        {
            var file = new FileInfo(path);
            var version = file.Exists ? (file.LastWriteTimeUtc, file.Length) : (DateTime.MinValue, 0L);
            if (version == _lastRead)
            {
                return false;
            }

            // Outra gravação pode cair na mesma marcação do relógio, com o mesmo tamanho; por isso, um arquivo
            // recém-gravado é relido até a data deixar de ser ambígua.
            var isSettled = (DateTime.UtcNow - version.Item1).Duration() > ClockAmbiguity;
            content = Read(out _);
            _lastRead = isSettled ? version : null;
            return true;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    /// <summary>
    /// Relê o arquivo, aplica a mudança e grava, sem que outro processo grave no meio. Um arquivo
    /// ilegível é guardado como cópia antes de ser substituído.
    /// </summary>
    /// <returns><c>false</c> se não foi possível gravar.</returns>
    public bool TryUpdate(Func<T?, T> change)
    {
        using var mutex = new Mutex(false, _lockName);
        if (!Lock(mutex))
        {
            return false;
        }

        try
        {
            for (var attempt = 1; ; attempt++)
            {
                try
                {
                    Update(change);
                    return true;
                }
                catch (Exception exception) when (
                    attempt < Attempts && (exception is IOException or UnauthorizedAccessException))
                {
                    // Antivírus ou outro leitor pode segurar o arquivo por um instante.
                    Thread.Sleep(RetryDelay);
                }
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return false;
        }
        finally
        {
            mutex.ReleaseMutex();
        }
    }

    private static bool Lock(Mutex mutex)
    {
        try
        {
            return mutex.WaitOne(LockTimeout);
        }
        catch (AbandonedMutexException)
        {
            // O outro processo encerrou no meio; como a troca do arquivo é atômica, ele está íntegro.
            return true;
        }
    }

    private void Update(Func<T?, T> change)
    {
        var current = Read(out var corrupt);
        if (corrupt)
        {
            File.Copy(path, Path.ChangeExtension(path, ".corrupt.json"), overwrite: true);
        }

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var temporary = path + ".tmp";
        File.WriteAllText(temporary, JsonSerializer.Serialize(change(current), Options));
        File.Move(temporary, path, overwrite: true);
    }

    private T? Read(out bool corrupt)
    {
        corrupt = false;
        try
        {
            using var stream = new FileStream(
                path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            return JsonSerializer.Deserialize<T>(stream, Options);
        }
        catch (Exception exception) when (exception is FileNotFoundException or DirectoryNotFoundException)
        {
            return null;
        }
        catch (JsonException)
        {
            corrupt = true;
            return null;
        }
    }
}
