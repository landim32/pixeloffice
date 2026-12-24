# Implementation Plan: Configurações, idioma e histórico de agentes

**Branch**: `006-settings-agent-history` | **Date**: 2026-12-23 | **Spec**: [spec.md](./spec.md)

## Summary

Um histórico em JSON no perfil do usuário liga cada agente a um personagem. O `AgentMonitor` consulta e
alimenta esse histórico; o `SeatMap` deixa de escolher personagens e passa a distribuir as variações de
cor entre as instâncias visíveis. Uma tela WinForms, comum aos dois modos, troca o idioma e exclui
agentes. Os textos passam para arquivos `.resx`.

## Technical Context

**Language/Version**: C# / .NET 10
**Primary Dependencies**: MonoGame.Framework.WindowsDX 3.8.6.1 e WinForms (sem dependência nova)
**Storage**: `%APPDATA%\PixelOffice\agents.json` e `settings.json`
**Testing**: xUnit
**Target Platform**: Windows 11 x64
**Project Type**: aplicação desktop / proteção de tela
**Performance Goals**: configurações em menos de 2 s com 200 agentes; mudanças visíveis em até 2 s
**Constraints**: nenhum acesso a arquivo na thread de renderização; CPU média abaixo de 5%
**Scale/Scope**: 9 personagens × 3 visuais, 2 idiomas, 1 tela

## Constitution Check

*GATE: avaliado antes da pesquisa e depois do design.*

- [x] **Somente observação**: nada é escrito em `~/.claude/`; excluir um registro não afeta o agente
- [x] **Privacidade**: grava só nome do agente ou projeto, categoria, personagem e datas
- [x] **Um processo local**: arquivos JSON; sem banco de dados nem serviço
- [x] **Fontes isoladas**: `agentType` é lido em `PixelOffice.Core/Monitoring`
- [x] **Proteção de tela**: `/s` sem menu; falha ao gravar não interrompe a cena
- [x] **Simplicidade**: sem pacote NuGet, interface ou opção além das pedidas
- [x] **Stack e estrutura**: regras em `Core`; tela, textos e cores em `PixelOffice`
- [x] **Testes**: histórico, variações, idiomas e leitura do tipo do subagente

A constitution 1.3.0 fixa a interface em pt-BR, proíbe personagens repetidos entre os visíveis e não
prevê dados próprios. A emenda 1.4.0 faz parte desta feature.

## Project Structure

```text
src/
├── PixelOffice.Core/
│   ├── Storage/
│   │   ├── JsonFile.cs           # leitura e troca atômica, com trava entre processos
│   │   ├── AgentHistory.cs       # registro, sorteio e exclusão
│   │   └── Preferences.cs        # idioma escolhido
│   ├── Office/                   # Agent (identidade, personagem, variação) e SeatMap (variações)
│   └── Monitoring/AgentMonitor.cs
└── PixelOffice/
    ├── Localization/             # Texts.cs, Strings.resx (en) e Strings.pt-BR.resx
    ├── Settings/                 # SettingsForm.cs e SettingsWindow.cs (uma só tela aberta)
    ├── OfficeGame.cs             # menu principal
    └── Art/Characters/           # Look.cs e três visuais por personagem
tests/PixelOffice.Tests/          # AgentHistoryTests, SeatMapTests, TextsTests, MonitorTests
```
