# Contrato: linha de comando

Sem diferenciar maiúsculas de minúsculas. `-` também é aceito no lugar de `/`.

| Argumento | Resultado |
|---|---|
| `/s` | Tela cheia; encerra com tecla, clique ou mouse acima de 10 px |
| `/w` | Janela de 480×270, redimensionável |
| `/w /top` | A mesma janela, sempre à frente das outras; `/top` é ignorado nos demais modos |
| `/c`, `/c:<hwnd>`, nenhum ou desconhecido | Informa que não há opções e oferece abrir em janela |
| `/p <hwnd>`, `/p:<hwnd>` | Encerra imediatamente, sem miniatura |
