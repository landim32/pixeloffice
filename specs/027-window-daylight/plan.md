# Implementation Plan: Horário do dia nas janelas

**Branch**: `027-window-daylight` | **Date**: 2026-12-28 | **Spec**: [spec.md](./spec.md)

## Summary

`Sky` traduz uma hora em cores, sol, lua, estrelas e luzes. `Background.DrawWindow` passa a receber a hora em
vez de cores, e todos os cenários a usam. O fundo, hoje pintado uma vez, é refeito quando o minuto muda.

## Technical Context

**Language/Version**: C# / .NET 10
**Primary Dependencies**: MonoGame WindowsDX 3.8 (sem dependência nova)
**Storage**: N/A
**Testing**: xUnit; modo `/w` para a renderização
**Target Platform**: Windows x64
**Project Type**: app desktop
**Performance Goals**: um redesenho do fundo por minuto
**Constraints**: arte por código; nada muda fora das janelas
**Scale/Scope**: um tipo novo; fundo, cenários, pintura e cena alterados

## Constitution Check

- [x] **Somente observação / Privacidade / Um processo local / Fontes isoladas**: nada muda; sem rede
- [x] **Proteção de tela**: mesmos modos; mudança gradual, sem flashes
- [x] **Simplicidade**: sem opção nova; horários fixos são constantes
- [x] **Stack e estrutura**: arte em `src/PixelOffice/Art/`
- [x] **Testes**: hora injetada com `TimeProvider`

Reavaliado após o desenho: sem violações e sem emenda.

## Project Structure

```text
src/PixelOffice/
├── Art/Sky.cs                    # o céu de uma hora
├── Art/Background.cs             # DrawWindow recebe a hora
├── Art/OfficePainter.cs          # Time; refaz o fundo quando muda
├── Art/Scenarios/*.cs            # DrawFixed recebe a hora
├── Scene.cs, OfficeGame.cs, Program.cs  # TimeProvider até a cena
tests/PixelOffice.Tests/SkyTests.cs, ScenarioTests.cs
README.md, docs/LEIA-ME.txt, docs/design/janelas-proposta.png
```

## Complexity Tracking

Sem violações.
