# Implementation Plan: Novas animações do Chapéu de alumínio

**Branch**: `021-tinfoil-abduction` | **Date**: 2026-12-24 | **Spec**: [spec.md](./spec.md)

## Summary

A abdução é um novo modo de saída: a coreografia mantém a pessoa parada e conta o progresso, e a pintura desenha
disco, feixe e pessoa subindo. A chegada com medo e os pulos no erro ficam na classe do personagem.

## Technical Context

**Language/Version**: C# / .NET 10
**Primary Dependencies**: MonoGame WindowsDX 3.8 (sem dependência nova)
**Storage**: N/A
**Testing**: xUnit; comparação pixel a pixel dos outros doze com a v0.3.0
**Target Platform**: Windows x64
**Project Type**: app desktop
**Performance Goals**: mesma fluidez da v0.3.0
**Constraints**: arte por código; doze personagens idênticos aos atuais; saída de 3 s
**Scale/Scope**: uma classe nova (disco); personagem, base, pintura e coreografia alterados

## Constitution Check

- [x] **Somente observação / Privacidade / Um processo local / Fontes isoladas**: nada muda
- [x] **Proteção de tela**: mesmos modos; nenhum som
- [x] **Simplicidade**: membros virtuais na base, sem interface nem configuração
- [x] **Stack e estrutura**: disco em `Art/`, personagem em `Art/Characters/`, sem imagens
- [x] **Testes**: abdução, chegada, erro e limites cobertos
- [x] **Arte**: emenda MINOR 1.12.0 permite animação própria de saída

Reavaliado após o desenho: sem violações, com a emenda 1.12.0.

## Project Structure

```text
src/PixelOffice/
├── Art/FlyingSaucer.cs            # disco, feixe e etapas da abdução
├── Art/Canvas.cs                  # luz misturada ao que já foi pintado
├── Art/Mover.cs                   # progresso da abdução
├── Art/OfficePainter.cs           # desenha quem está sendo levado
├── Art/Characters/Character.cs    # IsAbducted, SecondsToRise, DepthAt e DrawFloating
├── Art/Characters/TinFoilHat.cs   # medo, espiada e pulos
└── Choreography.cs                # saída por abdução
tests/PixelOffice.Tests/TinFoilHatTests.cs
docs/design/abducao-proposta.png
```

## Complexity Tracking

Nenhuma violação.
