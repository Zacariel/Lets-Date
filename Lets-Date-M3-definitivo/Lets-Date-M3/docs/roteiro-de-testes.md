# Roteiro de testes manuais

Use estes casos para conferir o jogo antes da entrega e para gravar a demonstração. Os testes automáticos (`dotnet test`) cobrem as mesmas regras.

Para repetir uma partida igual, rode com uma semente fixa:

```powershell
$env:LETSDATE_SEMENTE = "7"
dotnet run --project src/JogoTextual
```

Para começar do zero, apague o arquivo `save_letsdate.json` da pasta de saída (`src/JogoTextual/bin/Debug/net9.0/`) ou escolha "Criar um perfil novo" no Login. Não é obrigatório, mas evita confusão com dados de partidas anteriores.

Dicas para testar mais rápido:

- Em **Configurações → Velocidade do texto**, escolha "Desligado" para as falas aparecerem na hora.
- A dificuldade **Difícil** começa direto no Dia dos Namorados (1 dia só), bom para testar os finais.

## Cenários da devolutiva da M2

| # | Situação | Ação | Resultado esperado |
|---|---|---|---|
| 1 | Login, campo Idade | Digitar `abc` | "Digite sua idade usando apenas números inteiros." e a idade é pedida de novo (o nome não é pedido outra vez). |
| 2 | Login, campo Idade | Digitar `101` | Mensagem de opção inválida e a idade é pedida de novo. |
| 3 | Login, campo Idade | Digitar `17` | "Oh, parece que você ainda é muito novo para usar nosso aplicativo! Volte em breve." e o aplicativo fecha. |
| 4 | Fase de encontro, roupa | Digitar `9`, depois `x` | "Oops! Falha no nosso sistema, esta não é uma opção correspondente! :(" e o menu de roupas volta. A satisfação só é calculada depois das três escolhas válidas. |
| 5 | Loja, dia com 3 conversas | Comprar a conversa extra (vai a 4), usar uma conversa e tentar comprar de novo | "Você já usou sua conversa extra de hoje!" A conversa extra é uma por dia. |
| 6 | Conversa com interesse 40 | Chamar para encontro | Recusa imediata (abaixo de 60 não há sorteio). |
| 7 | Conversa com interesse 60 | Chamar para encontro | Sorteio de 1 a 100: aceita se o número for até 60 (60% de chance). |
| 8 | Conversa com interesse 100 | Chamar para encontro | Sempre aceita. |

## Conversas, flerte e loja

| # | Situação | Ação | Resultado esperado |
|---|---|---|---|
| 9 | Dia dos Namorados, nenhuma conversa iniciada | Sair → Sair do aplicativo | Final 1 – Melhor nem tentar; o aplicativo fecha. |
| 10 | Dia comum, 2 conversas restantes | Sair → Sair do aplicativo; abrir de novo e "Continuar" | "Você guardou 2 conversa(s) da última vez." e o dia começa com 4 (3 + 2, limitado a 4). |
| 11 | Conversa | Escolher respostas péssimas até o interesse chegar a −60 | "Você foi bloqueado(a) por ..." e a conversa termina. |
| 12 | Conversa com coragem 0 | Flertar | "Oh, parece que você não tem coragem o suficiente para flertar agora..." |
| 13 | Última conversa termina sem ter comprado a extra | — | Aparece "Você pode ter mais uma conversa! Deseja comprá-la na loja?". Com NÃO, vai para os encontros. |
| 14 | Conseguir encontro com Davi ou Roberta | Abrir a Loja | Desconto permanente no item da loja do NPC (Davi: chocolates; Roberta: livro). |
| 15 | Biografia com "Amo cachorros" | Conversar com a Maria | "Maria Antônia leu sua bio!", com a fala dela e +10 de interesse. |
| 16 | Busca "Homem" | Buscar encontros | Só aparecem Davi, Thiago, Rafael, Bruno, Igor e Gabriel. |
| 17 | Arquivo `npcs.json` com presente inexistente ou vírgula faltando | Abrir o jogo | Lista de problemas nos dados (com o arquivo e a linha) e o jogo não abre. |

## Campanha e dias

| # | Situação | Ação | Resultado esperado |
|---|---|---|---|
| 18 | Perfil novo | Escolher Médio | "Faltam 3 dias para o Dia dos Namorados." A campanha tem 4 dias (3 + o próprio dia). |
| 19 | Perfil novo | Escolher Fácil | "Faltam 7 dias para o Dia dos Namorados." A campanha tem 8 dias. |
| 20 | Dia comum, 2 conversas restantes | Sair → Sair para encontro; no fim do dia, "Começar o próximo dia" | O dia seguinte começa com 4 conversas (as que sobraram foram guardadas). |
| 21 | Dia comum, conversas restantes | Sair para encontro; no fim do dia, "Fechar o aplicativo"; abrir de novo | "Você guardou ... conversa(s) da última vez." e o dia começa com 4. |
| 22 | Fácil, conversa com interesse 75 | Olhar a opção 4 da conversa | "Chamar para encontro (chance de aceitar: 75%)". No Médio aparece "pode aceitar"; no Difícil, nada. |

## Encontros, presentes e relacionamento

| # | Situação | Ação | Resultado esperado |
|---|---|---|---|
| 23 | Encontro com o Rafael | Elegante, vinho (favorito) e restaurante, 1 encontro só | Presente entre +10 e +15, "abriu um sorriso enorme..." e 100 pontos. |
| 24 | Encontro com o Bruno (aventureiro) | Levar chocolates | Presente entre −15 e −10, em vermelho: "forçou um sorriso, mas claramente não gostou." |
| 25 | Encontro com o Rafael (sofisticado, odeia pelúcia) | Levar pelúcia | Quebra de personalidade: +10 a +15 e a fala "Eu... sempre quis um desses. Não conta pra ninguém, tá?" |
| 26 | Segundo encontro com a mesma pessoa | Levar o mesmo presente do primeiro | "(De novo esse presente?)" e 5 pontos a menos que o normal. |
| 27 | Segundo encontro com a mesma pessoa | Ir ao mesmo lugar do primeiro | "Repetiu o lugar de outro encontro: −5". |
| 28 | Fase de encontro com 3 encontros | Acertar roupa, presente favorito e local em todos | Cada encontro fica entre 80 e 85 (70 + 10 + 10 + presente de 10 a 15 − 20 de correria). |
| 29 | Primeiro encontro com 61+ pontos | — | "Relacionamento com ...: Sem match → Match!". O NPC aparece em "Meus matches". |
| 30 | Match | Menu → Meus matches → conversar | A conversa começa com 35 de interesse. No mesmo dia, o NPC aparece como "(vocês já conversaram hoje)". |
| 31 | Maria em Match (nível 1) | Conversar pelos matches | Aparecem os diálogos do capítulo 1 (a cachorrinha Pipoca doente), não as perguntas do primeiro contato. |
| 32 | Dia dos Namorados, nível 3 com alguém | Um único encontro com 61+ pontos | "... segura sua mão e pergunta: 'Quer namorar comigo?' ♥" e Final 7 – Felizes para sempre. |

## Configurações

| # | Situação | Ação | Resultado esperado |
|---|---|---|---|
| 33 | Configurações | Velocidade do texto → Lento | A frase de exemplo aparece letra por letra, devagar. |
| 34 | Velocidade Lento | Conversar com alguém | As falas do NPC aparecem devagar; menus, barras e narração aparecem na hora. |
| 35 | Velocidade escolhida | Fechar e abrir o jogo | Configurações mostra a mesma velocidade. Saves antigos começam em "Normal". |
