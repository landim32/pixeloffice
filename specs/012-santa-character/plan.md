# Implementation Plan: Personagem Papai Noel

**Branch**: `012-santa-character` | **Date**: 2026-12-24 | **Spec**: [spec.md](./spec.md)

## Summary

Uma classe nova, `Santa`, na lista de personagens. A classe base passa a oferecer três pontos que um
personagem pode mudar: como carrega algo ao caminhar, como aparece sendo subagente e o que "fala" parado.
Os demais usam o padrão e não mudam.

## Technical Context

**Language/Version**: C# / .NET 10
**Primary Dependencies**: MonoGame WindowsDX 3.8, WinForms (sem dependência nova)
**Storage**: `agents.json`, sem mudança de formato; o personagem 9 passa a ser válido
**Testing**: xUnit; comparação pixel a pixel dos outros nove com a v0.2.0
**Target Platform**: Windows x64
**Project Type**: app desktop
**Performance Goals**: mesma fluidez e CPU da v0.2.0
**Constraints**: arte por código; nove personagens idênticos aos atuais
**Scale/Scope**: uma classe nova; base, pintura, textos, escolha de personagem e Modo Teste alterados

## Constitution Check

- [x] **Somente observação / Privacidade / Um processo local / Fontes isoladas**: nada muda
- [x] **Proteção de tela**: mesmos modos
- [x] **Simplicidade**: métodos com padrão na classe base, sem interface nem configuração
- [x] **Stack e estrutura**: classe em `Art/Characters/`, sem imagens
- [x] **Testes**: movimentos, brilhos, risada e igualdade dos demais cobertos
- [x] **Arte**: a constitution fala em 9 personagens e em poses só na classe base; emenda MINOR 1.6.0, decorrente do pedido do usuário

Reavaliado após o desenho: sem violações, com a emenda 1.6.0.

## Project Structure

```text
src/
├── PixelOffice.Core/Office/
│   ├── Agent.cs                      # dez personagens
│   └── AgentSimulation.cs            # Papai Noel no Modo Teste
└── PixelOffice/
    ├── Art/Characters/Character.cs   # pontos que um personagem pode mudar
    ├── Art/Characters/Santa.cs       # aparência, saco, magia e risada
    ├── Art/OfficePainter.cs          # delega ao personagem
    ├── Settings/CharacterForm.cs     # dez opções
    └── Localization/                 # nome em inglês e pt-BR
tests/PixelOffice.Tests/SantaTests.cs, OfficePainterTests.cs
docs/design/papai-noel-proposta.png
```

## Complexity Tracking

Sem violações.
