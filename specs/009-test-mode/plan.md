# Implementation Plan: Modo Teste

**Branch**: `009-test-mode` | **Date**: 2026-12-24 | **Spec**: [spec.md](./spec.md)

## Summary

Uma simulação de agentes no `Core`, com relógio e sorteio recebidos de fora, produz o mesmo
`OfficeSnapshot` que o monitor. A janela mostra um ou outro: ao iniciar o teste, o monitor é encerrado; ao
parar, um novo é criado. O menu ganha o submenu "Modo Teste".

## Technical Context

**Language/Version**: C# / .NET 10
**Primary Dependencies**: MonoGame WindowsDX 3.8, WinForms (sem dependência nova)
**Storage**: nenhum; a simulação só existe em memória
**Testing**: xUnit, com relógio e sorteio controlados
**Target Platform**: Windows x64
**Project Type**: app desktop
**Performance Goals**: até 100 agentes simulados com o jogo a 12 quadros/s
**Constraints**: nenhuma consulta ao Claude Code nem gravação durante o teste
**Scale/Scope**: uma classe nova no `Core`; menu, janela e textos alterados

## Constitution Check

- [x] **Somente observação**: o teste não toca em agentes reais nem em `~/.claude/`
- [x] **Privacidade**: nomes fictícios; nada gravado; sem rede
- [x] **Um processo local**: a simulação roda no próprio laço do jogo
- [x] **Fontes isoladas**: nenhum formato do Claude Code envolvido
- [x] **Proteção de tela**: modos inalterados; a simulação só faz contas em memória
- [x] **Simplicidade**: uma classe, sem interface nem configuração
- [x] **Stack e estrutura**: a regra fica em `PixelOffice.Core/Office`, sem MonoGame
- [x] **Testes**: regras cobertas por testes de 30 minutos simulados

Reavaliado após o desenho: sem violações e sem emenda.

## Project Structure

```text
src/
├── PixelOffice.Core/Office/AgentSimulation.cs  # crescimento, ações, adicionar e remover
└── PixelOffice/
    ├── MainMenu.cs                             # submenu "Modo Teste"
    ├── OfficeSource.cs                         # alterna entre monitor e simulação
    ├── OfficeGame.cs                           # avança a simulação; título
    ├── Program.cs                              # entrega como criar o monitor
    └── Localization/                           # textos em inglês e pt-BR
tests/PixelOffice.Tests/AgentSimulationTests.cs
docs/LEIA-ME.txt
```

## Complexity Tracking

Sem violações.
