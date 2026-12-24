# Implementation Plan: Gato Animado

**Branch**: `017-animated-cat` | **Date**: 2026-12-24 | **Spec**: [spec.md](./spec.md)

## Summary

Uma classe nova, `OfficeCat`, decide aonde o gato vai e o que faz, como a `Choreography` já faz com as
pessoas. A pintura recebe o gato pronto (posição, pose e quem faz carinho). A pose de carinho fica na classe
base dos personagens e vale para todos.

## Technical Context

**Language/Version**: C# / .NET 10
**Primary Dependencies**: MonoGame WindowsDX 3.8, WinForms (sem dependência nova)
**Storage**: nada é gravado
**Testing**: xUnit, com sorteio de semente fixa e tempo simulado
**Target Platform**: Windows x64
**Project Type**: app desktop
**Performance Goals**: até 1 ponto percentual de CPU acima da v0.2.5
**Constraints**: arte por código; personagens idênticos fora do carinho
**Scale/Scope**: uma classe de comportamento, um desenho de gato e uma pose nova; pintura e cena alteradas

## Constitution Check

- [x] **Somente observação / Privacidade / Um processo local / Fontes isoladas**: nada muda
- [x] **Proteção de tela**: mesmos modos; nenhum som
- [x] **Simplicidade**: uma classe, sem interface nem configuração
- [x] **Stack e estrutura**: comportamento ao lado da coreografia; desenho em `Art/`
- [x] **Testes**: passeio, sono, carinho e fuga cobertos com tempo simulado
- [x] **Arte**: a regra do gato muda; emenda MINOR 1.10.0, decorrente do pedido do usuário

Reavaliado após o desenho: sem violações, com a emenda 1.10.0.

## Project Structure

```text
src/
├── PixelOffice.Core/Office/Agent.cs      # quem está parado
└── PixelOffice/
    ├── OfficeCat.cs                      # para onde vai e o que faz
    ├── Scene.cs                          # atualiza o gato e só repinta quando ele muda
    ├── Art/Cat.cs                        # o gato em um instante, e o seu desenho
    ├── Art/Furniture.cs                  # gabinete separado do gato
    ├── Art/OfficePainter.cs              # desenha o gato e a pose de carinho
    └── Art/Characters/                   # pose de carinho; fone do Metaleiro
tests/PixelOffice.Tests/OfficeCatTests.cs, CatPaintingTests.cs, OfficePainterTests.cs
docs/design/gato-proposta.png
```

## Complexity Tracking

Sem violações.
