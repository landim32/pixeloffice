# Implementation Plan: Personagem Jogador Veterano

**Branch**: `019-gamer-character` | **Date**: 2026-12-24 | **Spec**: [spec.md](./spec.md)

## Summary

Uma classe nova, `VeteranPlayer`, na lista de personagens, com um desenho único para todos os estados. A base
ganha a informação de quem caminha (`Walks`) e uma só regra para "vem por baixo da mesa", usada pela
coreografia e pela pintura.

## Technical Context

**Language/Version**: C# / .NET 10
**Primary Dependencies**: MonoGame WindowsDX 3.8, WinForms (sem dependência nova)
**Storage**: `agents.json`, sem mudança de formato; o personagem 12 passa a ser válido
**Testing**: xUnit; comparação pixel a pixel dos outros doze com a v0.2.7
**Target Platform**: Windows x64
**Project Type**: app desktop
**Performance Goals**: mesma fluidez da v0.2.7
**Constraints**: arte por código; doze personagens idênticos aos atuais; desenho dentro do próprio lugar
**Scale/Scope**: uma classe nova; base, pintura, coreografia, textos, escolha e Modo Teste alterados

## Constitution Check

- [x] **Somente observação / Privacidade / Um processo local / Fontes isoladas**: nada muda
- [x] **Proteção de tela**: mesmos modos; nenhum som
- [x] **Simplicidade**: uma propriedade virtual, sem interface nem configuração
- [x] **Stack e estrutura**: classe em `Art/Characters/`, sem imagens
- [x] **Testes**: posição, mãos, erro, chegada, saída e igualdade dos demais cobertos
- [x] **Arte**: emenda MINOR 1.11.0 registra o personagem de posição única, decorrente do pedido do usuário

Reavaliado após o desenho: sem violações, com a emenda 1.11.0.

## Project Structure

```text
src/
├── PixelOffice.Core/Office/
│   ├── Agent.cs                      # treze personagens
│   └── AgentSimulation.cs            # Jogador Veterano no Modo Teste
└── PixelOffice/
    ├── Art/Characters/VeteranPlayer.cs  # aparência, posição, lata e rosto
    ├── Art/Characters/Character.cs   # Walks e ComesFromBelow
    ├── Art/OfficePainter.cs          # desenha a chegada por baixo
    ├── Choreography.cs               # sem caminhada para quem vem por baixo
    ├── Localization/                 # nome do personagem
    └── Settings/CharacterForm.cs     # opção na escolha
tests/PixelOffice.Tests/VeteranPlayerTests.cs
docs/design/jogador-veterano-proposta.png
```

## Complexity Tracking

Nenhuma violação.
