# Implementation Plan: Monitor de agentes em proteção de tela e janela

**Branch**: `001-agent-monitor-screensaver` | **Date**: 2026-12-23 | **Spec**: [spec.md](./spec.md)

## Summary

Um executável Windows consulta `claude agents --json` e acompanha os transcripts em segundo plano,
publica um retrato imutável do escritório e o desenha em uma pequena janela (`/w`) ou em tela cheia
(`/s`). A arte é provisória até a entrega das camadas.

## Technical Context

**Language/Version**: C# / .NET 10 (`net10.0` no Core, `net10.0-windows` no app)
**Primary Dependencies**: MonoGame.Framework.WindowsDX 3.8.6.1; WinForms (já usado pelo MonoGame)
**Storage**: N/A (somente leitura de arquivos do Claude Code)
**Testing**: xUnit
**Target Platform**: Windows 11 x64
**Project Type**: aplicação desktop / proteção de tela
**Performance Goals**: ação na cena em até 2 s; sessão e permissão em até 5 s; saída em até 1 s
**Constraints**: CPU média abaixo de 5%; sem rede; sem gravação em disco; sem leitura na thread de renderização
**Scale/Scope**: 9 lugares visíveis; transcripts observados de até 99 MB

## Constitution Check

*GATE: aprovado antes da pesquisa e reavaliado após o design.*

- [x] **Somente observação**: não controla agentes nem escreve em `~/.claude/`
- [x] **Privacidade**: não exibe, grava nem registra prompts, comandos ou código; sem rede
- [x] **Um processo local**: sem serviço, servidor, API ou banco de dados
- [x] **Fontes isoladas**: formatos do Claude Code só em `PixelOffice.Core/Monitoring`, tolerando dados inválidos
- [x] **Proteção de tela**: respeita `/s`, `/c`, `/p` e `/w`; nenhuma leitura na thread de renderização
- [x] **Simplicidade**: sem abstração especulativa; dependência nova justificada
- [x] **Stack e estrutura**: .NET 10 + MonoGame; `PixelOffice.Core` não depende de MonoGame
- [x] **Testes**: regras do `Core` e argumentos do `.scr` cobertos, só com fixtures fictícias

## Project Structure

### Documentation (this feature)

```text
specs/001-agent-monitor-screensaver/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   ├── command-line.md
│   └── claude-code-input.md
└── tasks.md
```

### Source Code (repository root)

```text
/
├── PixelOffice.sln
├── src/
│   ├── PixelOffice.Core/
│   │   ├── Monitoring/       # SessionSource, TranscriptTail, ToolClassifier, AgentMonitor
│   │   └── Office/           # Agent, AgentState, SeatMap, OfficeSnapshot
│   └── PixelOffice/          # Program, LaunchMode, OfficeGame, Scene, TextCache, ScreenSaverExit
└── tests/
    └── PixelOffice.Tests/    # testes com dados fictícios
```

**Structure Decision**: a estrutura da constitution. O Core não conhece MonoGame nem WinForms, e só
`Monitoring` conhece os formatos do Claude Code.

## Complexity Tracking

Nenhuma violação a justificar.
