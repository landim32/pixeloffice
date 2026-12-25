# Implementation Plan: Escolha das ferramentas monitoradas

**Branch**: `022-agent-sources` | **Date**: 2026-12-25 | **Spec**: [spec.md](./spec.md)

## Summary

O `AgentMonitor` passa a juntar os agentes de três fontes, uma por ferramenta, e consulta só as ativadas. A leitura
do Claude sai dele sem mudar de comportamento; Qwen e Copilot ganham leitores próprios. As configurações ganham três
caixas de seleção.

## Technical Context

**Language/Version**: C# / .NET 10
**Primary Dependencies**: MonoGame WindowsDX 3.8, Windows Forms (sem dependência nova)
**Storage**: `settings.json`, com o campo novo `DisabledTools`
**Testing**: xUnit com registros fictícios; sessões reais isoladas do Qwen e do Copilot
**Target Platform**: Windows x64
**Project Type**: app desktop
**Performance Goals**: procurar sessões a cada 2 s e ler novidades a cada 0,5 s, como no Claude
**Constraints**: nada escrito nas pastas das ferramentas; nenhum processo novo para Qwen e Copilot
**Scale/Scope**: `Core/Monitoring`, preferências, configurações e um aviso na cena

## Constitution Check

- [x] **Somente observação**: só leitura de arquivos; nenhum hook
- [x] **Privacidade**: só tipo, nome da ferramenta usada, identificadores e datas são extraídos
- [x] **Um processo local**: nada novo
- [x] **Fontes isoladas**: tudo em `PixelOffice.Core/Monitoring`, conforme a emenda 1.13.0
- [x] **Proteção de tela**: mesmos modos; leitura fora da thread de renderização
- [x] **Simplicidade**: classe base com três implementações reais; sem sistema de plugins
- [x] **Stack e estrutura**: `Core` continua sem MonoGame
- [x] **Testes**: leitura, classificação, processo encerrado, preferências e união das fontes

Reavaliado após o desenho: sem violações, com a emenda 1.13.0.

## Project Structure

```text
src/PixelOffice.Core/
├── Office/AgentTools.cs              # ferramentas, como opções combináveis
├── Monitoring/AgentMonitor.cs        # ciclo de leitura e união das fontes ativadas
├── Monitoring/AgentSource.cs         # base: transcripts, subagentes e descanso
├── Monitoring/ClaudeSource.cs        # o que estava no monitor
├── Monitoring/LocalSource.cs         # base de quem marca a sessão com o processo
├── Monitoring/QwenSource.cs
├── Monitoring/CopilotSource.cs
├── Monitoring/AgentActivity.cs       # ações pendentes, erro e fim de turno
├── Monitoring/TranscriptTail.cs      # leitura incremental, sem formato
├── Monitoring/{Claude,Qwen,Copilot}Transcript.cs
├── Monitoring/ToolClassifier.cs      # nomes das três ferramentas
└── Storage/Preferences.cs            # DisabledTools
src/PixelOffice/
├── Settings/SettingsForm.cs          # três caixas de seleção
├── Program.cs, Scene.cs, Choreography.cs, Localization/
tests/PixelOffice.Tests/{QwenTests,CopilotTests,MonitorTests,...}.cs
```
