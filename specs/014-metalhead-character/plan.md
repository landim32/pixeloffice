# Implementation Plan: Personagem Metaleiro

**Branch**: `014-metalhead-character` | **Date**: 2026-12-24 | **Spec**: [spec.md](./spec.md)

## Summary

Uma classe nova, `Metalhead`, na lista de personagens. A classe base passa a oferecer a cabeça em movimento,
o efeito de cada ação e o tremor do monitor como pontos que um personagem pode mudar. A coreografia passa a
informar há quanto tempo cada pessoa está na pose, para o fone ser colocado uma só vez.

## Technical Context

**Language/Version**: C# / .NET 10
**Primary Dependencies**: MonoGame WindowsDX 3.8, WinForms (sem dependência nova)
**Storage**: `agents.json`, sem mudança de formato; o personagem 10 passa a ser válido
**Testing**: xUnit; comparação pixel a pixel dos outros dez com a v0.2.2
**Target Platform**: Windows x64
**Project Type**: app desktop
**Performance Goals**: mesma fluidez e CPU da v0.2.2
**Constraints**: arte por código; dez personagens idênticos aos atuais
**Scale/Scope**: uma classe nova; base, pintura, coreografia, textos, escolha e Modo Teste alterados

## Constitution Check

- [x] **Somente observação / Privacidade / Um processo local / Fontes isoladas**: nada muda
- [x] **Proteção de tela**: mesmos modos; nenhum som
- [x] **Simplicidade**: métodos com padrão na classe base, sem interface nem configuração
- [x] **Stack e estrutura**: classe em `Art/Characters/`, sem imagens
- [x] **Testes**: cabeça, guitarra, monitor, fone e igualdade dos demais cobertos
- [x] **Arte**: a constitution não prevê animação própria de erro; emenda MINOR 1.8.0, decorrente do pedido do usuário

Reavaliado após o desenho: sem violações, com a emenda 1.8.0.

## Project Structure

```text
src/
├── PixelOffice.Core/Office/
│   ├── Agent.cs                      # onze personagens
│   └── AgentSimulation.cs            # Metaleiro no Modo Teste
└── PixelOffice/
    ├── Art/Characters/Character.cs   # pontos que um personagem pode mudar
    ├── Art/Characters/Metalhead.cs   # aparência, bater cabeça, guitarra e fone
    ├── Art/Characters/Santa.cs       # acompanha a mudança de nome do efeito
    ├── Art/OfficePainter.cs          # delega ao personagem
    ├── Choreography.cs               # tempo em cada pose
    ├── Scene.cs                      # leva esse tempo à pintura
    ├── Settings/CharacterForm.cs     # onze opções
    └── Localization/                 # nome em inglês e pt-BR
tests/PixelOffice.Tests/MetalheadTests.cs, ChoreographyTests.cs, SantaTests.cs
docs/design/metaleiro-proposta.png
```

## Complexity Tracking

Sem violações.
