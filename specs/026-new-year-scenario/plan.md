# Implementation Plan: Cenário de Ano Novo

**Branch**: `026-new-year-scenario` | **Date**: 2026-12-28 | **Spec**: [spec.md](./spec.md)

## Summary

`NewYearOffice` é mais uma classe de cenário. `Choreography`, que já decide quem sai, passa a informar as
saídas recentes; a pintura as entrega ao cenário, e só o de Ano Novo as desenha, com `Fireworks`.

## Technical Context

**Language/Version**: C# / .NET 10
**Primary Dependencies**: MonoGame WindowsDX 3.8, WinForms (sem dependência nova)
**Storage**: campo `Scenario` já existente, com o valor novo `new-year`
**Testing**: xUnit; modo `/w` para a renderização
**Target Platform**: Windows x64
**Project Type**: app desktop
**Performance Goals**: mesma fluidez dos outros cenários
**Constraints**: arte por código, enfeites atrás das fileiras; cenários atuais idênticos
**Scale/Scope**: três tipos novos; pintura, coreografia, cena e textos alterados

## Constitution Check

- [x] **Somente observação / Um processo local / Fontes isoladas**: nada muda
- [x] **Privacidade**: grava só o identificador do cenário
- [x] **Proteção de tela**: mesmos modos; sem clarão em tela cheia
- [x] **Simplicidade**: usa a classe base existente; sem dependência nova
- [x] **Stack e estrutura**: arte em `src/PixelOffice/Art/`, sem imagens
- [x] **Testes**: saídas, ano, camadas e luzes cobertos; `TimeProvider` injetado para o ano

Reavaliado após o desenho: sem violações e sem emenda.

## Project Structure

```text
src/PixelOffice/
├── Art/Departure.cs                  # lugar e tempo de uma saída
├── Art/Fireworks.cs                  # foguetes e estouros
├── Art/Background.cs                 # janelas e vãos entre mesas, antes só do Natal
├── Art/OfficePainter.cs              # entrega as saídas ao cenário
├── Art/Scenarios/Scenario.cs         # DrawDeparture, vazio por padrão
├── Art/Scenarios/NewYearOffice.cs    # o cenário
├── Art/Scenarios/ChristmasOffice.cs  # usa as peças movidas para Background
├── Choreography.cs, Scene.cs         # informam as saídas
└── Localization/                     # nome do cenário
tests/PixelOffice.Tests/              # ScenarioTests, ChoreographyTests, CatPaintingTests
README.md, docs/LEIA-ME.txt, docs/design/ano-novo-proposta.png
```

## Complexity Tracking

Sem violações.
