# Quickstart

Requer o SDK do .NET 10 e o Claude Code instalado.

```powershell
dotnet test
dotnet run --project src/PixelOffice -- /w   # pequena janela
dotnet run --project src/PixelOffice -- /s   # tela cheia
```

## Instalar como proteção de tela

```powershell
dotnet publish src/PixelOffice -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish
Copy-Item publish/PixelOffice.exe publish/PixelOffice.scr -Force
```

Clique com o botão direito em `publish/PixelOffice.scr`, escolha **Instalar** e mantenha o arquivo no lugar.

## Usar em janela

Execute `publish/PixelOffice.exe /w`, ou crie um atalho para o `.exe` com o argumento `/w`. **Não** use o
`.scr` para isso: o Windows sempre o abre com `/S`, em tela cheia, e ignora o `/w`.

Para manter a janela sempre à frente das outras, use `/w /top`.

## Conferência

1. Abra duas sessões do Claude Code: as duas aparecem, com projeto e nome.
2. Provoque um pedido de permissão: o balão "!" aparece em até 5 s e some após a resposta.
3. Em `/s`, mova o mouse: a tela volta em até 1 s.
