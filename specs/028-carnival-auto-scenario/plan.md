# Implementation Plan: Cenário de Carnaval e troca automática de cenário

**Branch**: `028-carnival-auto-scenario` | **Date**: 2026-12-28 | **Spec**: [spec.md](./spec.md)

## Summary

`CarnivalOffice` é mais uma classe de cenário, com `Confetti` no lugar dos fogos. `Holidays` diz qual cenário
vale em uma data. A escolha gravada pode ser um cenário ou `automatic`, e a cena, que já consulta o relógio a
cada quadro, pergunta qual cenário vale hoje.

## Technical Context

**Language/Version**: C# / .NET 10
**Primary Dependencies**: MonoGame WindowsDX 3.8, WinForms (sem dependência nova)
**Storage**: campo `Scenario` já existente, com os valores novos `carnival` e `automatic`
**Testing**: xUnit; modo `/w` para a renderização
**Target Platform**: Windows x64
**Project Type**: app desktop
**Performance Goals**: mesma fluidez dos outros cenários
**Constraints**: arte por código, enfeites atrás das fileiras; cenários atuais idênticos
**Scale/Scope**: três tipos novos; cenário base, coreografia, cena, configurações e textos alterados

## Constitution Check

- [x] **Somente observação / Um processo local / Fontes isoladas**: nada muda
- [x] **Privacidade**: grava só o identificador da escolha; sem rede para obter datas
- [x] **Proteção de tela**: mesmos modos; confete sem clarão
- [x] **Simplicidade**: datas fixas em código, sem tela para editá-las; sem dependência nova
- [x] **Stack e estrutura**: arte em `src/PixelOffice/Art/`, sem imagens
- [x] **Testes**: datas de 2026 a 2050, camadas e confete; `TimeProvider` já chega à cena

Reavaliado após o desenho: sem violações e sem emenda.

## Project Structure

```text
src/PixelOffice/
├── Art/Confetti.cs                   # confete de uma saída
├── Art/Scenarios/CarnivalOffice.cs   # o cenário
├── Art/Scenarios/Holidays.cs         # cenário de cada data
├── Art/Scenarios/Scenario.cs         # Choice, Automatic e On(data)
├── Choreography.cs                   # guarda a saída pelo efeito mais longo
├── Scene.cs                          # usa o cenário do dia
├── Settings/SettingsForm.cs          # item "Automático"
└── Localization/                     # textos novos
tests/PixelOffice.Tests/              # HolidaysTests, ScenarioTests, CatPaintingTests, PreferencesTests
README.md, docs/LEIA-ME.txt, docs/design/carnaval-proposta.png
```

## Complexity Tracking

Sem violações.
