# Implementation Plan: Nome do Subagente

**Branch**: `018-subagent-name` | **Date**: 2026-12-24 | **Spec**: [spec.md](./spec.md)

## Summary

O tipo do subagente já chega à cena em `Agent.Type`. A mesa passa a escrever o projeto e, logo depois,
" - tipo" como um segundo texto, medido antes para que só o projeto seja encurtado.

## Technical Context

**Language/Version**: C# / .NET 10
**Primary Dependencies**: MonoGame WindowsDX 3.8, WinForms (sem dependência nova)
**Storage**: nada novo é lido nem gravado
**Testing**: xUnit para os textos; janela real para o encaixe, que depende da placa de vídeo
**Target Platform**: Windows x64
**Project Type**: app desktop
**Performance Goals**: sem mudança perceptível; os textos continuam em cache
**Constraints**: nada sai da área da mesa
**Scale/Scope**: `Scene.cs` e um texto traduzido

## Constitution Check

- [x] **Somente observação / Processo local / Fontes isoladas**: nada muda
- [x] **Privacidade**: exibe só o tipo do subagente, já permitido; nunca a tarefa ou o pedido
- [x] **Proteção de tela**: mesmo desenho em todos os modos
- [x] **Simplicidade**: sem classe nova nem configuração
- [x] **Idiomas**: a palavra genérica fica nos dois `.resx`

Reavaliado após o desenho: sem violações e sem emenda.

## Project Structure

```text
src/PixelOffice/
├── Scene.cs                    # escreve projeto e subagente
└── Localization/               # palavra genérica nos dois idiomas
tests/PixelOffice.Tests/TextsTests.cs
```

## Complexity Tracking

Sem violações.
