# Implementation Plan: Escritório que expande

**Branch**: `008-expandable-office` | **Date**: 2026-12-23 | **Spec**: [spec.md](./spec.md)

## Summary

O `SeatMap` passa a decidir o tamanho do escritório (n fileiras × n colunas, a partir de 3) e a manter cada
agente na mesma fileira e coluna quando ele muda. O `OfficePainter` desenha uma cena maior, de
`(48n+16) × (27n+9)` pixels, sempre em 16:9, e a `Scene` a reduz para caber na mesma área.

## Technical Context

**Language/Version**: C# / .NET 10
**Primary Dependencies**: MonoGame.Framework.WindowsDX (sem dependências novas)
**Storage**: N/A (nada novo é gravado)
**Testing**: xUnit
**Target Platform**: Windows 10/11
**Project Type**: app desktop
**Performance Goals**: menos de 5% de processador com 25 agentes
**Constraints**: cena de 9 lugares idêntica à atual
**Scale/Scope**: 1 a 100 agentes verificados; sem limite definido

## Constitution Check

*GATE: avaliado antes da pesquisa e depois do design.*

- [x] **Somente leitura**: nada novo é lido, gravado ou enviado
- [x] **Privacidade**: nenhum dado novo é exibido
- [x] **Stack e estrutura**: regra de tamanho e lugares em `Core`; desenho em `PixelOffice/Art`
- [x] **Arte**: por código, sem PNG; todos os pixels da cena têm o mesmo tamanho
- [x] **Testes**: ocupação dos lugares coberta por `SeatMapTests`
- [x] **Emenda necessária**: a 1.4.1 fixa a cena em 160×90 e prevê contador acima de 9 agentes; a 1.5.0
  troca as duas regras, a pedido do usuário

## Project Structure

```text
src/
├── PixelOffice.Core/
│   ├── Office/SeatMap.cs          # tamanho, espera para encolher e lugares
│   ├── Office/OfficeSnapshot.cs   # sem contador; informa o tamanho
│   └── Monitoring/AgentMonitor.cs # entrega o relógio ao SeatMap
└── PixelOffice/
    ├── Art/OfficePainter.cs       # cena e lugares para cada tamanho
    ├── Art/Background.cs          # parede que se estende
    ├── Scene.cs                   # troca a cena quando o tamanho muda
    └── TextCache.cs               # comporta os textos de muitos agentes
tests/PixelOffice.Tests/           # SeatMapTests, OfficePainterTests
```

## Complexity Tracking

Sem violações.
