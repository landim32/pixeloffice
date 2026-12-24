# Implementation Plan: Personagem Combatente

**Branch**: `015-commando-character` | **Date**: 2026-12-24 | **Spec**: [spec.md](./spec.md)

## Summary

Uma classe nova, `Commando`, na lista de personagens. Quase tudo usa os pontos que a classe base já oferece
(caminhada, aparição, erro, efeito e tremor do monitor). A base ganha só a opção de caminhar com as mãos
ocupadas, e o efeito passa a receber há quanto tempo a pessoa está na pose, para o "ZZZ" parar durante o susto.

## Technical Context

**Language/Version**: C# / .NET 10
**Primary Dependencies**: MonoGame WindowsDX 3.8, WinForms (sem dependência nova)
**Storage**: `agents.json`, sem mudança de formato; o personagem 11 passa a ser válido
**Testing**: xUnit; comparação pixel a pixel dos outros onze com a v0.2.3
**Target Platform**: Windows x64
**Project Type**: app desktop
**Performance Goals**: mesma fluidez e CPU da v0.2.3
**Constraints**: arte por código; onze personagens idênticos aos atuais; clarão de até 3 piscadas por segundo
**Scale/Scope**: uma classe nova; base, pintura, textos, escolha e Modo Teste alterados

## Constitution Check

- [x] **Somente observação / Privacidade / Um processo local / Fontes isoladas**: nada muda
- [x] **Proteção de tela**: mesmos modos; nenhum som
- [x] **Simplicidade**: reaproveita os pontos existentes, sem interface nem configuração
- [x] **Stack e estrutura**: classe em `Art/Characters/`, sem imagens
- [x] **Testes**: arma, lama, rajada, susto e igualdade dos demais cobertos
- [x] **Arte**: emenda MINOR 1.9.0 registra o personagem, decorrente do pedido do usuário

Reavaliado após o desenho: sem violações, com a emenda 1.9.0.

## Project Structure

```text
src/
├── PixelOffice.Core/Office/
│   ├── Agent.cs                      # doze personagens
│   └── AgentSimulation.cs            # Combatente no Modo Teste
└── PixelOffice/
    ├── Art/Characters/Character.cs   # caminhar com as mãos ocupadas; tempo na pose no efeito
    ├── Art/Characters/Commando.cs    # aparência, metralhadora, lama, susto e faca
    ├── Art/OfficePainter.cs          # repassa o tempo na pose
    ├── Settings/CharacterForm.cs     # doze opções
    └── Localization/                 # nome em inglês e pt-BR
tests/PixelOffice.Tests/CommandoTests.cs
docs/design/combatente-proposta.png
```

## Complexity Tracking

Sem violações.
