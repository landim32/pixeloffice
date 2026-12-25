# CLAUDE.md

PixelOffice é uma proteção de tela para Windows que mostra, em um escritório em pixel art, o que os
agentes do Claude Code, do Qwen Code e do Copilot CLI estão fazendo na máquina.

## Constitution

A constitution do projeto está em [`.specify/memory/constitution.md`](.specify/memory/constitution.md)
e é **inegociável**: leia-a antes de planejar ou implementar qualquer mudança e siga suas regras de
stack, convenções, estrutura de pastas e responsabilidades dos agentes.

- Componentes: app desktop Windows em .NET 10 + MonoGame (raiz do repositório)
- Agentes: `dotnet-developer` → `src/`; `qa-developer` → `tests/`; `ux-designer` → `docs/design/`;
  `analyst` → `docs/` e `README.md`; `devops-engineer` → `.github/workflows/`
- Alterações na constitution só via `/speckit.constitution` (ou `/generate-constitution`).
- Commits com prefixo `fix:` por padrão (GitVersion); outro prefixo (`feat:`, `major:`...) só quando o
  usuário pedir.
