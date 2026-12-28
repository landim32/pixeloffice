# Implementation Plan: Objetos em cima das mesas

**Branch**: `029-desk-objects` | **Date**: 2026-12-28 | **Spec**: [spec.md](./spec.md)

## Summary

`DeskObjects` sorteia, uma vez por abertura, qual objeto cabe a cada fileira e coluna, e também os desenha. A
cena guarda o sorteio e o entrega à pintura, que desenha cada objeto antes do monitor e de quem está sentado.

## Technical Context

**Language/Version**: C# / .NET 10
**Primary Dependencies**: MonoGame WindowsDX 3.8 (sem dependência nova)
**Storage**: N/A; o sorteio não é gravado
**Testing**: xUnit, com `Random` de semente fixa; modo `/w` para a renderização
**Target Platform**: Windows x64
**Project Type**: app desktop
**Performance Goals**: mesma fluidez de hoje
**Constraints**: arte por código; 8 pixels livres entre o monitor e o fim do tampo; nada mais muda na cena
**Scale/Scope**: um tipo novo; pintura e cena alteradas

## Constitution Check

- [x] **Somente observação / Privacidade / Um processo local / Fontes isoladas**: nada muda
- [x] **Proteção de tela**: mesmos modos; objetos parados
- [x] **Simplicidade**: sem opção, sem gravação e sem dependência nova
- [x] **Stack e estrutura**: arte em `src/PixelOffice/Art/`, sem imagens
- [x] **Testes**: sorteio, vizinhança, camadas e limites cobertos

Reavaliado após o desenho: sem violações e sem emenda.

## Project Structure

```text
src/PixelOffice/
├── Art/DeskObjects.cs      # sorteio e desenho dos objetos
├── Art/OfficePainter.cs    # desenha o objeto de cada mesa
└── Scene.cs                # guarda o sorteio enquanto o programa está aberto
tests/PixelOffice.Tests/DeskObjectsTests.cs
README.md, docs/LEIA-ME.txt, docs/design/objetos-proposta.png
```

## Complexity Tracking

Sem violações.
