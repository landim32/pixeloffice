# Research

Verificado em 2026-12-23 com o Claude Code 2.1.357 nesta máquina.

## Sessões abertas e espera por permissão

- **Decision**: executar `claude agents --json` a cada 2 s.
- **Rationale**: é a interface documentada. A consulta leva cerca de 210 ms. Em teste com sessões reais,
  um pedido de `Write` gerou `waiting` / `permission prompt`, e uma pergunta gerou `waiting` / `input needed`.
- **Alternatives considered**: `~/.claude/sessions/*.json` (interno); hooks (alteram as configurações).

## Ação de cada agente

- **Decision**: ler o final do transcript na abertura (até 2 MB) e depois só o que for acrescentado, a cada 500 ms.
- **Rationale**: há transcripts de até 99 MB e linhas de até 1,3 MB. Só registros cujo `type` raiz é
  `assistant` ou `user` interessam; `api-request-blob` repete mensagens e deve ser ignorado.
- **Alternatives considered**: `FileSystemWatcher` (pode perder eventos e ainda exigiria releitura).

## Subagentes

- **Decision**: ler `<projeto>/<sessionId>/subagents/**/agent-*.jsonl`. Terminou se o `.meta.json` traz
  `finished: true` ou se a última resposta tem `stop_reason: end_turn`.
- **Rationale**: dos 744 subagentes locais, 721 atendem a um dos dois critérios. Os demais foram
  abandonados; saem após 30 min sem escrita ou se forem anteriores ao início da sessão.

## Texto e arte sem Content Pipeline

- **Decision**: gerar texturas de texto com `System.Drawing`, no tamanho real da tela, em cache; desenhar a
  arte provisória por código em uma cena de 480×270.
- **Rationale**: evita o MGCB e novas dependências, com texto legível em qualquer tamanho.
- **Alternatives considered**: SpriteFont (exige MGCB); FontStashSharp (dependência extra).

## Tela cheia

- **Decision**: janela sem borda no monitor principal, janelas pretas nos demais e filtro de mensagens do
  WinForms para detectar entrada em qualquer uma delas.
- **Alternatives considered**: tela cheia exclusiva (troca o modo de vídeo e atrasa a saída).
