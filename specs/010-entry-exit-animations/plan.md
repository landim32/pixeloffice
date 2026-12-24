# Implementation Plan: Animações de entrada e saída

**Branch**: `010-entry-exit-animations` | **Date**: 2026-12-24 | **Spec**: [spec.md](./spec.md)

## Summary

Uma classe nova na camada visual compara cada retrato do escritório com o anterior e decide quem entra, quem
sai e em que ponto do movimento cada um está. A pintura desenha quem caminha atrás da fileira e quem sobe ou
desce na cadeira. O `Core` não muda: a detecção e os lugares continuam imediatos.

## Technical Context

**Language/Version**: C# / .NET 10
**Primary Dependencies**: MonoGame WindowsDX 3.8, WinForms (sem dependência nova)
**Storage**: nenhum
**Testing**: xUnit, com tempo passado por parâmetro
**Target Platform**: Windows x64
**Project Type**: app desktop
**Performance Goals**: 12 quadros/s com 100 agentes e movimentos simultâneos
**Constraints**: arte por código; poses de trabalho e cena parada iguais às atuais
**Scale/Scope**: duas classes novas; personagem, pintura e cena alterados

## Constitution Check

- [x] **Somente observação / Privacidade / Um processo local**: só muda o desenho
- [x] **Fontes isoladas**: o `Core` não é alterado
- [x] **Proteção de tela**: mesmos modos; repintura mais frequente só enquanto há movimento
- [x] **Simplicidade**: sem interface nem configuração; animações próprias ficam para a spec delas
- [x] **Stack e estrutura**: arte em `src/PixelOffice/Art/`, no estilo aprovado, sem imagens
- [x] **Testes**: regras de movimento e ordem de desenho cobertas

Reavaliado após o desenho: sem violações e sem emenda.

## Project Structure

```text
src/PixelOffice/
├── Choreography.cs              # quem entra, quem sai e em que ponto está
├── Scene.cs                     # avança os movimentos; etiquetas só de quem está sentado
├── OfficeGame.cs                # avisa a cena ao trocar de origem (Modo Teste)
└── Art/
    ├── Mover.cs                 # pessoa em movimento, entregue à pintura
    ├── OfficePainter.cs         # desenha quem caminha e quem senta ou sobe
    ├── Canvas.cs                # cópia com espelhamento e corte
    └── Characters/Character.cs  # poses em pé e parada, comuns a todos
tests/PixelOffice.Tests/         # ChoreographyTests, OfficePainterTests
docs/design/animacoes-proposta.png
```

## Complexity Tracking

Sem violações.
