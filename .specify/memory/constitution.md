<!--
Sync Impact Report
- Versão: 1.12.0 → 1.13.0 (MINOR: monitoramento do Qwen Code e do Copilot CLI)
- Princípios alterados: Visão do Produto; I. Somente observação; II. Privacidade por padrão;
  IV. Fontes de dados isoladas e tolerantes a mudanças
- Seções adicionadas: nenhuma
- Seções removidas: nenhuma
- Templates: ✅ .specify/templates/plan-template.md; ✅ CLAUDE.md; ✅ README.md;
  spec-template.md e tasks-template.md não precisam de mudança
- TODOs: nenhum
-->

# PixelOffice Constitution

> Padrões obrigatórios de conceito, stack, arquitetura, convenções, estrutura de pastas e
> responsabilidades dos agentes, a serem seguidos por todos os contribuidores (pessoas e agentes).

## Visão do Produto

O PixelOffice é uma **proteção de tela para Windows** que mostra, em um escritório em pixel art, o que
os agentes do Claude Code, do Qwen Code e do Copilot CLI estão fazendo na máquina. Cada agente (sessão
ou subagente) ocupa um
personagem, e a pose do personagem reflete a ação do agente.

A aparência dos 9 primeiros personagens, do gato e do escritório vem de `docs/pixeloffice-conceito.png`;
as do Papai Noel, do Metaleiro, do Combatente e do Jogador Veterano, do décimo ao décimo terceiro, estão
em `docs/design/`. O estilo é o pixel art minimalista aprovado em `docs/design/`.

## Princípios Fundamentais

### I. Somente observação

- O PixelOffice **NUNCA** controla agentes, responde a permissões, envia prompts ou encerra sessões.
- O PixelOffice **NÃO DEVE** escrever em `~/.claude/`, `~/.qwen/` ou `~/.copilot/`, nem alterar as
  configurações dessas ferramentas.
- Hooks dessas ferramentas só podem ser adotados mediante emenda a esta constitution e com ativação
  explícita do usuário.
- Falha, lentidão ou ausência do PixelOffice **NÃO DEVE** afetar os agentes.

### II. Privacidade por padrão

- A tela fica visível com o usuário ausente. Por padrão, ela mostra **apenas** o nome do projeto, o
  nome da sessão e a categoria da ação.
- O nome da sessão pode resumir o assunto da conversa; o usuário aceitou exibi-lo em todos os modos.
- Prompts, respostas, comandos, trechos de código e conteúdo de arquivos **NUNCA** são exibidos,
  gravados em disco ou registrados em log.
- O leitor de transcripts extrai somente os campos necessários ao estado do agente e descarta o resto.
- O usuário pode desativar o monitoramento de cada ferramenta. Os dados de uma ferramenta desativada
  **NÃO DEVEM** ser lidos.
- O programa grava **apenas** em `%APPDATA%\PixelOffice`: as preferências e o histórico de agentes, com
  tipo do subagente ou nome do projeto, categoria, personagem e datas. Nada mais sobre as sessões.
- O usuário pode excluir qualquer agente do histórico.
- Nenhum dado sai da máquina: sem telemetria e sem chamadas de rede.

### III. Um único processo local

- Um só executável lê os dados e desenha a cena. **NÃO** criar serviço do Windows, servidor HTTP,
  API, banco de dados ou componente em nuvem.
- O programa só consome recursos enquanto está aberto.

### IV. Fontes de dados isoladas e tolerantes a mudanças

- Fontes de cada ferramenta:

| Ferramenta | Sessões abertas | Ação de cada agente | Espera pelo usuário |
|---|---|---|---|
| Claude Code | `claude agents --json`, a forma documentada | `~/.claude/projects/**/*.jsonl` | `status: waiting` e `waitingFor`, na mesma saída |
| Qwen Code | `~/.qwen/sessions/<pid>.json` | `~/.qwen/projects/*/chats` e `subagents` | pergunta sem resposta; permissão não é registrada |
| Copilot CLI | `~/.copilot/session-state/*/inuse.<pid>.lock` | `events.jsonl` da sessão | `permission.requested` e pergunta sem resposta |

- **NUNCA** deduzir a espera pelo usuário pelo tempo parado.
- Uma sessão do Qwen ou do Copilot só vale se o processo `<pid>` ainda for o que a abriu.
- A documentação **não garante** a estabilidade dos formatos em disco.
- A falha de uma ferramenta **NÃO DEVE** esconder os agentes das outras.
- Todo conhecimento sobre esses formatos fica em `PixelOffice.Core/Monitoring`. O restante do código
  conhece apenas os modelos próprios do PixelOffice.
- Linha inválida, incompleta, campo ausente ou tipo desconhecido é ignorado, **sem** derrubar o programa.
- Transcripts são lidos de forma incremental, a partir da última posição, e abertos com
  `FileShare.ReadWrite | FileShare.Delete`, para não bloquear a ferramenta.

### V. Proteção de tela bem-comportada

- Respeitar os argumentos padrão do Windows, sem diferenciar maiúsculas e minúsculas e aceitando o
  formato `/c:<hwnd>`:

| Argumento | Comportamento |
|---|---|
| `/s` | Exibe em tela cheia |
| `/c` ou nenhum | Abre as configurações |
| `/p <hwnd>` | Miniatura na janela indicada, ou encerra imediatamente se não houver suporte |
| `/w` | Modo janela, próprio do PixelOffice, para desenvolvimento e uso em segundo monitor |

- Em `/s`, tecla, clique ou movimento do mouse acima de uma pequena tolerância encerra o programa.
  O modo `/w` **não** encerra com esses eventos.
- Só o modo `/w` tem menu, que não cobre a cena.
- Em `/s`, a cena aparece no monitor principal e os demais ficam pretos.
- Erro não tratado **NUNCA** deixa a tela presa: o programa encerra.
- Leitura de arquivos e execução da CLI **NÃO** acontecem na thread de renderização.
- O programa não impede a suspensão do computador.

### VI. Simplicidade

- Construir o menor sistema completo que atenda ao requisito.
- **NÃO** criar interfaces com uma única implementação, extensões especulativas ou configurações para
  valores fixos.
- Nova dependência NuGet exige justificativa no plano. Preferir o que já vem no .NET.

## Conceito Visual e Comportamento

### Agente → personagem

| Estado do agente | Pose |
|---|---|
| Editando ou escrevendo | Digita, com o monitor aceso |
| Lendo ou pesquisando | Mão no queixo, olhando a tela |
| Planejando ou criando subagentes | Aponta para o quadro |
| Executando comandos | Digita, e as luzes do rack piscam |
| Erro em ferramenta | Mãos na cabeça, gritando; o Metaleiro bate com a guitarra no monitor e o Combatente o metralha |
| Aguardando o usuário | Olha para a tela com um balão "!" |
| Ocioso | Pose própria do personagem |
| Parado há muito tempo | Dorme, com "Zzz"; o Papai Noel ri, com "HO HO HO", também quando ocioso; o Metaleiro ouve música com fone; o Combatente às vezes acorda assustado, com a faca na mão |
| Sem agente | Cadeira vazia e monitor apagado |

- O Jogador Veterano **DEVE** manter a mesma posição, recostado na almofada com as mãos no mouse e no teclado,
  em todos os estados, inclusive erro e sono; só mudam as mãos, o rosto e os avisos em volta dele. Ele
  chega e sai sempre por baixo da mesa, também como agente principal.
- O Chapéu de alumínio **DEVE** chegar com medo, olhando para os dois lados, pular no próprio lugar enquanto
  houver erro e sair sempre abduzido por um disco voador, também como subagente.

- O personagem pertence ao agente: subagentes são identificados pelo tipo, em qualquer projeto, e
  sessões principais, pelo projeto. O personagem é sorteado na primeira execução e guardado no
  histórico até o usuário escolher outro ou excluir o agente.
- Instâncias visíveis com o mesmo personagem usam visuais diferentes, enquanto houver algum livre, e
  mantêm o visual enquanto estiverem visíveis.
- Ferramenta desconhecida, inclusive de MCP, usa a pose genérica de trabalho.
- Todos os agentes aparecem a partir da primeira mensagem; uma sessão ociosa que ainda não tem conversa
  **NÃO** aparece.
- O escritório tem o mesmo número de fileiras e colunas, no mínimo 3, cresce
  quando falta lugar e só encolhe depois de 30 segundos com lugares sobrando.
- Quando o tamanho muda, cada agente mantém fileira, coluna e visual, exceto se o lugar deixar de existir.
- O gato passeia devagar sobre as mesas, pula entre mesas e fileiras vizinhas e dorme em lugares
  diferentes, mas nunca enquanto algum agente aguarda o usuário. Só quem está ocioso ou dormindo faz
  carinho nele. Quando um agente passa a ter erro, ele se assusta e foge correndo, uma vez por erro.
- Uma plaquinha por mesa mostra o nome do projeto e o da sessão.

### Etapas da arte

1. **Versão 1:** cena e personagens desenhados por código, com poses por estado e ícone da ação.
2. **Versão 2:** poses próprias para cada ação da tabela acima, um personagem por vez.

### Regras de arte

- A arte é **desenhada por código** em `src/PixelOffice/Art/`, no estilo de `docs/design/`, em uma
  cena de 160×90 com 9 lugares, que cresce na mesma proporção. **NÃO** usar PNGs nem outras imagens em execução.
- Personagens, móveis e fundo usam pixels do mesmo tamanho, cores chapadas e **nenhum** contorno. Só
  textos e etiquetas usam a resolução da tela.
- Cada personagem é uma classe em `Art/Characters/`, com aparência e passatempo; as poses ficam na
  classe base. Um personagem **PODE** ter animação própria de caminhada, de aparição como subagente, de
  saída, de erro e de repouso, ou uma posição única para todos os estados; quem não tem usa o padrão da classe base. Personagens **NÃO** dependem do lugar
  que ocupam e aparecem sem pernas.
- Cada personagem tem três visuais, que mudam só as cores de pele, cabelo e roupa.
- Agentes **NÃO** compram nem geram imagens sem pedido explícito.
- Renderizar com `SamplerState.PointClamp`, preservando a proporção da cena, com faixas pretas se
  necessário. **NUNCA** esticar nem suavizar os sprites.
- Estados não dependem só de cor: usar também pose, ícone ou balão.
- Evitar flashes intensos ou rápidos em tela cheia.

## Stack Tecnológica

| Tecnologia | Versão | Finalidade |
|---|---|---|
| .NET / C# | 10 (LTS), `net10.0-windows` no app | Plataforma |
| MonoGame (`MonoGame.Framework.WindowsDX`) | 3.8.x estável | Janela, laço do jogo, sprites |
| `System.Text.Json` | incluído no .NET | Leitura de JSON e JSONL |
| WinForms e `.resx` | incluídos no .NET | Menu, configurações e idiomas |
| xUnit | versão estável atual | Testes |
| GitHub Actions + GitVersion | — | Build, versão e release |

- **NÃO** usar Electron, Tauri, navegador embutido, WPF para a cena, Unity, Godot ou Tiled.
- **NÃO** usar EF Core, PostgreSQL, ASP.NET Core, autenticação, Docker ou Kubernetes.
- A cena é pintada em memória, enviada para uma única `Texture2D` e desenhada com
  `BlendState.NonPremultiplied`. **NÃO** usar o MGCB (Content Pipeline) sem justificativa no plano.

## Estrutura do Repositório

O projeto tem um único componente, um app desktop Windows, que fica na **raiz** do repositório.
**NÃO** criar pastas `backend/`, `frontend/` ou `mobile/` sem emendar esta constitution.

```text
/
├── PixelOffice.sln
├── src/
│   ├── PixelOffice.Core/     # sem dependência de MonoGame ou de interface
│   │   ├── Monitoring/       # CLI e transcripts → eventos
│   │   ├── Office/           # estado dos agentes e ocupação dos lugares
│   │   └── Storage/          # histórico de agentes e preferências
│   └── PixelOffice/          # executável: argumentos, janela, cena e animação
│       ├── Art/              # arte desenhada por código
│       ├── Localization/     # textos da interface
│       └── Settings/         # tela de configurações
├── tests/
│   └── PixelOffice.Tests/    # testes, com transcripts fictícios em Fixtures/
├── docs/                     # documentação e arte conceitual
└── .github/workflows/        # pipelines
```

- `PixelOffice` depende de `PixelOffice.Core`; o inverso é proibido.
- Regras de estado e ocupação ficam no `Core`. A cena apenas desenha o estado recebido.

## Convenções de Código (.NET)

| Elemento | Convenção | Exemplo |
|---|---|---|
| Namespaces | PascalCase, file-scoped | `namespace PixelOffice.Core.Monitoring;` |
| Classes, métodos e propriedades | PascalCase | `TranscriptReader`, `ReadNew()` |
| Campos privados | _camelCase | `_lastPosition` |
| Constantes | PascalCase | `MaxVisibleAgents` |

- `Nullable` habilitado e avisos tratados como erros.
- Identificadores em inglês. Documentação em pt-BR.
- Textos da interface em inglês e pt-BR, em `Localization/*.resx`. **NÃO** escrever textos fixos no
  código.
- Tempo é injetado com `TimeProvider` nas regras que dependem dele.

## Testes

- DEVEM ter testes: leitura dos transcripts, classificação de ferramentas, transições de estado,
  ocupação dos personagens e interpretação dos argumentos do `.scr`.
- A leitura DEVE cobrir linha parcial, linha inválida, tipo desconhecido e transcript de subagente.
- Fixtures são **fictícias**. Transcripts reais **NUNCA** entram no Git.
- A renderização é validada executando o modo `/w`.

## Distribuição

- Distribuição por **GitHub Releases**: um `.zip` para Windows x64 com o `.scr` (o executável
  renomeado), publicado como self-contained.
- A compilação e o anexo do `.zip` DEVEM fazer parte do fluxo que cria a release, em runner Windows,
  com os testes aprovados antes da publicação.
- Não há servidor nem deploy em Kubernetes ou via SSH.

## Skills Obrigatórias

| Skill | Quando usar | Invocação |
|---|---|---|
| **gitversion** | Configurar o versionamento e criar commits | `/gitversion` |
| **dotnet-test** | Criar ou atualizar testes xUnit, respeitando a estrutura desta constitution | `/dotnet-test` |
| **doc-manager** | Criar ou atualizar documentos em `docs/` | `/doc-manager` |

As skills `dotnet-architecture`, `dotnet-auth`, `dotnet-env`, `k8s-deploy` e `deploy-prod`
**NÃO** se aplicam: pressupõem API, banco de dados ou servidor.

## Regras Gerais

- **Secrets** (tokens, chaves) **NUNCA** entram no Git, em logs ou no executável.
- **Versionamento** com GitVersion (`GitVersion.yml` + workflows `version-tag.yml` e
  `create-release.yml`, gerados pela skill `gitversion`).
- **Commits** usam o prefixo **`fix:`** (patch) por padrão. Outro prefixo — `feat:` (minor),
  `major:`/`breaking:`/`!` (major) — **somente** quando o usuário pedir explicitamente. Escopo
  opcional: `fix(core): ...`. Só commitar ou fazer push quando solicitado.
- **Documentação** em `docs/` (pt-BR por padrão, sufixo `.pt-BR.md`), mantida pelo agente `analyst`.
- Cada agente só altera as pastas sob sua responsabilidade.

## Responsabilidades dos Agentes

Toda tarefa DEVE ser executada pelo agente responsável. Um agente que receber uma tarefa fora do seu
escopo DEVE declarar que ela está fora do escopo, indicar o agente responsável e parar.

| Agente | Responsabilidade | Pastas |
|---|---|---|
| `analyst` | Documentação, README, diagramas, especificações e requisitos | `docs/`, `README.md` |
| `ux-designer` | Direção visual e especificação de camadas, poses e quadros — **nunca** código C# | `docs/design/` |
| `dotnet-developer` | Aplicação C#: monitoramento, estados, MonoGame, modos do `.scr` e arte por código | `src/`, `PixelOffice.sln` |
| `qa-developer` | Testes xUnit — **nunca** código de produção | `tests/` |
| `devops-engineer` | Pipelines de build e release | `.github/workflows/`, `GitVersion.yml` |

### Regras de colaboração

- **Fluxo de uma funcionalidade:** `analyst` (especificação) → `ux-designer` (se houver mudança
  visual) → `dotnet-developer` → `qa-developer` → `devops-engineer` (se afetar a release).
- O `dotnet-developer` desenha a arte em `src/PixelOffice/Art/`; a direção visual é do usuário.
- Os agentes `react-developer` e `dotnet-mobile-developer` não participam deste projeto.

## Pendências

Nenhuma.

## Governança

- Esta constitution prevalece sobre qualquer outra prática ou preferência individual.
- Emendas só via `/speckit.constitution` (ou `/generate-constitution`), com incremento de versão
  semântico: MAJOR (remoção ou redefinição de princípio), MINOR (princípio ou seção nova), PATCH
  (clarificação ou redação).
- Todo plano (`/speckit.plan`) e toda revisão de código DEVEM verificar a conformidade com estes
  princípios; desvios precisam de justificativa explícita no plano.

**Version**: 1.13.0 | **Ratified**: 2026-12-23 | **Last Amended**: 2026-12-25
