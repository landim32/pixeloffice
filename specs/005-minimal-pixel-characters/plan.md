# Implementation Plan: Personagens e escritório em pixel art minimalista

**Branch**: `005-minimal-pixel-characters` | **Date**: 2026-12-23 | **Spec**: [spec.md](./spec.md)

## Summary

Trocar a arte por uma cena de 160×90 pixels, desenhada por código, em que personagens, móveis e fundo
usam a mesma grade. Cada personagem é uma classe com aparência e passatempo; as poses ficam na classe
base. O `SeatMap`, que já distribui os lugares, passa a escolher também o personagem de cada agente.

## Technical Context

**Language/Version**: C# / .NET 10
**Primary Dependencies**: MonoGame.Framework.WindowsDX 3.8.6.1 (sem dependência nova)
**Storage**: N/A
**Testing**: xUnit; comparação pixel a pixel com o rascunho aprovado
**Target Platform**: Windows 11 x64
**Project Type**: aplicação desktop / proteção de tela
**Performance Goals**: 6 quadros de animação por segundo
**Constraints**: CPU média abaixo de 5%; nenhuma imagem em execução
**Scale/Scope**: 9 personagens, 7 poses, 9 lugares

## Constitution Check

*GATE: aprovado antes da pesquisa e reavaliado após o design.*

- [x] **Somente observação**: não muda
- [x] **Privacidade**: não muda; o personagem é escolhido pela chave da sessão, sem gravar nada
- [x] **Um processo local**: não muda
- [x] **Fontes isoladas**: não muda
- [x] **Proteção de tela**: não muda; a pintura é toda em memória
- [x] **Simplicidade**: classe base com nove personagens reais; sem opções de configuração
- [x] **Stack e estrutura**: a regra de escolha fica no `Core`; a arte, em `src/PixelOffice/Art/`
- [x] **Testes**: ocupação dos personagens coberta no `SeatMapTests`

As Regras de arte da constitution (640×360, contorno e luz) descrevem a arte substituída e são emendadas
nesta feature (1.3.0), conforme a aprovação do usuário.

## Project Structure

```text
src/
├── PixelOffice.Core/Office/
│   ├── Agent.cs              # + Character
│   └── SeatMap.cs            # + escolha do personagem
└── PixelOffice/
    ├── Scene.cs              # amplia a cena e escreve os textos na resolução da tela
    └── Art/
        ├── Canvas.cs         # pixels, retângulos e mapas de caracteres
        ├── Background.cs     # fundo fixo, luminária de lava e luzes dos servidores
        ├── Furniture.cs      # cadeira, mesa, monitor, balão, "Zzz" e gato
        ├── OfficePainter.cs  # monta a cena
        ├── AgentLook.cs      # nome, cor e ícone do estado
        └── Characters/       # Character (base e poses) e uma classe por personagem
tests/PixelOffice.Tests/      # SeatMapTests, OfficePainterTests
```
