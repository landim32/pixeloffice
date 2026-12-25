# Implementation Plan: Entrada e saída rápida opcional

**Branch**: `025-quick-entry-option` | **Date**: 2026-12-25 | **Spec**: [spec.md](spec.md)
**Input**: Feature specification from `/specs/025-quick-entry-option/spec.md`

## Summary

Uma caixa de seleção nas configurações decide se os subagentes sobem e descem por baixo da mesa ou caminham como os
agentes principais. A coreografia escolhe o modo no começo de cada entrada ou saída e o informa a quem desenha.

## Technical Context

**Language/Version**: C# / .NET 10
**Primary Dependencies**: MonoGame WindowsDX 3.8, WinForms (nenhuma nova)
**Storage**: `%APPDATA%\PixelOffice\settings.json`
**Testing**: xUnit
**Target Platform**: Windows 10/11
**Project Type**: desktop-app
**Performance Goals**: sem custo novo por quadro
**Constraints**: nenhuma leitura de arquivo na thread de renderização
**Scale/Scope**: uma preferência, uma linha nas configurações

## Constitution Check

- [x] **Somente observação**: nada muda no monitoramento
- [x] **Privacidade**: grava só a escolha do usuário
- [x] **Um processo local**: sem mudança
- [x] **Fontes isoladas**: sem mudança
- [x] **Proteção de tela**: a escolha é lida pelo temporizador que já existe, fora da renderização
- [x] **Simplicidade**: usa as duas animações existentes, sem dependência nova
- [x] **Stack e estrutura**: preferência no `Core`; movimento e tela no executável
- [x] **Testes**: preferência, coreografia e desenho cobertos

Reavaliado depois do desenho: sem violações. A constitution não precisa de emenda: ela só fixa a mesa para o Jogador
Veterano e a abdução para o Chapéu de alumínio, e as duas regras continuam valendo.

## Project Structure

### Documentation (this feature)

```text
specs/025-quick-entry-option/
├── spec.md
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
└── tasks.md
```

Sem `contracts/`: a mudança não expõe interface externa.

### Source Code (repository root)

```text
src/PixelOffice.Core/Storage/Preferences.cs      # QuickEntry
src/PixelOffice/
├── Choreography.cs                              # modo de cada entrada e saída
├── Scene.cs, OfficeGame.cs, Program.cs          # levam a escolha até a coreografia
├── Art/Mover.cs, Art/OfficePainter.cs           # desenham o modo informado
├── Art/Characters/Character.cs                  # deixa de decidir o modo
├── Settings/SettingsForm.cs, Localization/      # opção e textos
tests/PixelOffice.Tests/
```
