# Implementation Plan: Cenários do escritório

**Branch**: `011-office-scenarios` | **Date**: 2026-12-24 | **Spec**: [spec.md](./spec.md)

## Summary

Cada cenário é uma classe que decora a cena; a pintura continua dona de lugares, móveis e pessoas. O
desenho atual vira `CommonOffice`, e `ChristmasOffice` traz o Natal. A escolha é gravada com o idioma e
chega à cena pela mesma verificação de um segundo já usada para ele.

## Technical Context

**Language/Version**: C# / .NET 10
**Primary Dependencies**: MonoGame WindowsDX 3.8, WinForms (sem dependência nova)
**Storage**: `%APPDATA%\PixelOffice\settings.json`, com o campo novo `Scenario`
**Testing**: xUnit; comparação pixel a pixel do escritório comum com a v0.1.9
**Target Platform**: Windows x64
**Project Type**: app desktop
**Performance Goals**: mesma fluidez e CPU do escritório comum
**Constraints**: arte por código; escritório comum idêntico ao atual
**Scale/Scope**: três classes novas; fundo, pintura, cena, preferências e configurações alterados

## Constitution Check

- [x] **Somente observação / Um processo local**: nada muda
- [x] **Privacidade**: grava só o identificador do cenário, em `%APPDATA%\PixelOffice`
- [x] **Fontes isoladas**: monitoramento não é alterado
- [x] **Proteção de tela**: mesmos modos
- [x] **Simplicidade**: classe base com duas implementações reais, pedidas pelo usuário; sem carregamento dinâmico
- [x] **Stack e estrutura**: arte em `src/PixelOffice/Art/`, no estilo aprovado, sem imagens
- [x] **Testes**: preferências, configurações e desenho cobertos

Reavaliado após o desenho: sem violações e sem emenda.

## Project Structure

```text
src/
├── PixelOffice.Core/Storage/Preferences.cs     # idioma e cenário
└── PixelOffice/
    ├── Art/Background.cs                       # peças que os cenários compartilham
    ├── Art/OfficePainter.cs                    # recebe o cenário
    ├── Art/Scenarios/Scenario.cs               # base, lista e cenário em vigor
    ├── Art/Scenarios/CommonOffice.cs           # o escritório atual
    ├── Art/Scenarios/ChristmasOffice.cs        # o Natal
    ├── Scene.cs, Program.cs                    # troca com o escritório aberto
    ├── Settings/SettingsForm.cs                # opção "Cenário"
    └── Localization/                           # textos em inglês e pt-BR
tests/PixelOffice.Tests/ScenarioTests.cs, PreferencesTests.cs
docs/design/natal-proposta.png, docs/LEIA-ME.txt
```

## Complexity Tracking

Sem violações.
