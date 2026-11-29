# Como adicionar NPCs, itens e outros conteúdos

Todo o conteúdo do jogo fica em `src/JogoTextual/Dados`. Para adicionar ou mudar algo, edite o JSON e rode o jogo de novo. **Não é preciso mexer no código.**

| Arquivo | O que tem |
|---|---|
| `npcs.json` | Personagens: diálogos, gostos, personalidade, capítulos e lojas |
| `itens.json` | Presentes e itens consumíveis da loja |
| `encontro.json` | Roupas e locais da fase de encontro |
| `flertes.json` | Cantadas sorteadas na opção "Flertar" |
| `eventos.json` | Notificações do celular |
| `finais.json` | Textos dos 7 finais |

## Antes de começar

- Linhas começando com `//` são comentários e são ignoradas.
- O `id` é o nome interno: **sem espaços, sem acentos e sem maiúsculas** (ex.: `"jogo-tabuleiro"`, `"casa-show"`). O `nome` é o que aparece na tela.
- Em qualquer texto, `{apelido}` é trocado pelo apelido do jogador.
- **Aspas dentro de um texto:** use aspas simples (`'só'`). Aspas duplas no meio do texto quebram o arquivo.
- **Vírgulas:** entre dois itens de uma lista vai vírgula. Depois do último item, tanto faz (o jogo aceita vírgula sobrando). O erro mais comum do projeto é esquecer a vírgula entre dois `}` e `{`.

### Como testar o que você mudou

1. **Abra o jogo** depois de salvar. Ele confere todos os arquivos ao abrir. Se algo estiver errado, mostra a lista de problemas com o arquivo e a linha aproximada, e não abre.
2. **Rode `dotnet test`** na pasta `Lets-Date-M3`. Um dos testes carrega os arquivos reais e falha se algo estiver errado.
3. Só depois disso, suba para o GitHub.

O que o jogo confere ao abrir:

- JSON válido (vírgulas, chaves, aspas) e ids repetidos (NPC, item, roupa, local);
- NPC com `id`, `nome`, idade 18+ e pelo menos 1 tópico; cada tópico com 2+ opções, todas com `texto` e `resposta`;
- preferências apontando para roupa, local e presente que existem;
- personalidade do NPC existindo em algum presente, e `presenteSurpresa` sendo um presente;
- loja com desconto entre 1 e 99 e itens que existem;
- consumível com efeito, preço não negativo e os 7 finais com texto.

> ⚠️ **O jogo NÃO confere o que está dentro dos capítulos.** Um id escrito errado nas preferências de um capítulo (`"vinhoo"`) não gera aviso; o NPC só nunca fica satisfeito com aquela escolha. Confira esses ids na mão.

## Novo NPC (`npcs.json`)

Copie este modelo para dentro da lista, separado dos outros NPCs por vírgula:

```json
{
  "id": "julia",
  "nome": "Júlia Prado",
  "idade": 26,
  "genero": "Mulher",
  "personalidade": "fofo",
  "biografia": "Fotógrafa, viciada em café e em pôr do sol.",
  "preferencias": { "roupa": "casual", "presente": "flores", "local": "parque" },
  "topicos": [
    {
      "fala": "Oi, {apelido}! Qual foi a última foto bonita que você tirou?",
      "opcoes": [
        { "qualidade": "Bom",     "texto": "Um pôr do sol no parque!", "resposta": "Ai, o parque é meu lugar favorito!", "dica": "Júlia ama o parque." },
        { "qualidade": "Regular", "texto": "Uma selfie, conta?",          "resposta": "Conta sim, haha." },
        { "qualidade": "Ruim",    "texto": "Não tiro fotos.",             "resposta": "Hm, que pena." },
        { "qualidade": "Pessimo", "texto": "Fotografia é hobby de rico.", "resposta": "Nossa. Ok, {apelido}." }
      ]
    }
  ],
  "conviteAceito": "Topo! Vou levar a câmera, {apelido}.",
  "conviteRecusado": "Acho que não, {apelido}...",
  "palavrasChave": [ "fotografia", "cafe", "praia" ],
  "reacaoBiografia": "Vi {palavra} na sua bio, {apelido}! Já gostei."
}
```

### Campos obrigatórios

| Campo | O que é |
|---|---|
| `id` | Nome interno, único. |
| `nome` | Nome que aparece na tela. |
| `idade` | 18 ou mais (o jogo recusa NPCs menores de idade). |
| `genero` | `"Homem"` ou `"Mulher"`. Define em qual busca o NPC aparece ("Ambos" mostra todos). |
| `biografia` | Texto do perfil. Aparece no começo da conversa e do encontro. |
| `preferencias` | Roupa e local (ids de `encontro.json`) e o **presente favorito** (id de `itens.json`). |
| `topicos` | A conversa. Cada "Conversar" usa o próximo tópico, na ordem do arquivo. Pode ter quantos quiser. |
| `conviteAceito` / `conviteRecusado` | O que o NPC responde quando é chamado para sair. |

### Campos opcionais

| Campo | O que é |
|---|---|
| `personalidade` | Define de quais presentes o NPC gosta ou não (veja [Personalidades e presentes](#personalidades-e-presentes)). Sem ele, todo presente que não for o favorito vale como neutro. |
| `presenteSurpresa` / `reacaoSurpresa` | "Quebra de personalidade": um presente que não combina com o NPC, mas que ele ama mesmo assim, e a fala dele quando ganha. |
| `palavrasChave` | Se uma dessas palavras aparecer na biografia do jogador, o NPC comenta e a conversa começa com +10 de interesse. A comparação ignora maiúsculas e acentos, e acha a palavra dentro de outra ("cachorro" encontra "cachorros"). |
| `reacaoBiografia` | O que o NPC fala nesse caso. Aceita `{apelido}` e `{palavra}`. |
| `loja` | Se o NPC aceitar um encontro, os itens listados ganham desconto (%) permanente na loja. Ex.: `"loja": { "nome": "Sebo da Roberta", "itens": [ "livro" ], "desconto": 50 }`. |
| `capitulos` | Diálogos novos para quando o relacionamento sobe de nível (veja [Capítulos](#capítulos)). |

### Os diálogos (`topicos`)

| Campo | O que é |
|---|---|
| `fala` | O que o NPC manda. |
| `opcoes` | As respostas que o jogador pode escolher. Aparecem **embaralhadas** na tela. O ideal são 4, uma de cada qualidade. |
| `qualidade` | Quanto a resposta vale em interesse: `"Bom"` (+40), `"Regular"` (+20), `"Ruim"` (−10) ou `"Pessimo"` (−30). Escrito exatamente assim, sem acento. |
| `texto` | A resposta do jogador. |
| `resposta` | A reação do NPC. |
| `dica` | Opcional. Vai para as anotações do jogador, que aparecem na conversa e na hora de se arrumar para o encontro. Normalmente fica na opção `Bom` e conta uma preferência do NPC (roupa, presente ou local). |

Quando os tópicos acabam, o jogo avisa que "vocês já falaram de tudo" e o jogador pode flertar ou chamar para sair. O interesse vai de −100 a 100; em −60 o NPC bloqueia o jogador.

### Para o jogo funcionar bem

- Cada busca ("Homem" e "Mulher") precisa de **pelo menos 4 NPCs** para um dia inteiro. Hoje são 6 de cada.
- Coloque dicas para as três preferências (roupa, presente e local); senão o jogador só consegue acertar no chute.

## Capítulos

Capítulo **não é história nova**: é só uma lista de diálogos novos que aparece quando o relacionamento com o NPC sobe de nível. Sem capítulos, o NPC faz sempre as mesmas perguntas, do primeiro contato até o namoro.

| Nível | Nome no jogo | Quando acontece |
|---|---|---|
| 0 | Sem match | Primeira conversa. Usa os `topicos` normais (não é capítulo). |
| 1 | Match | Depois de um encontro bom (61+ pontos) |
| 2 | Ficando | Depois de mais um encontro bom |
| 3 | Namorando | Depois de mais um encontro bom |

Um encontro ruim (40 pontos ou menos) faz o nível **descer** um. Se não existir capítulo para o nível, o jogo usa os `topicos` normais.

O campo `"capitulos"` fica dentro do NPC, no mesmo nível de `"topicos"`. Cada capítulo tem:

- `"nivel"`: 1, 2 ou 3;
- `"topicos"`: os diálogos novos, no mesmo formato dos normais;
- `"preferencias"` (opcional): roupa, presente e local que o NPC passa a preferir naquele nível. Se não tiver, valem as preferências normais.

```json
"capitulos": [
  {
    "nivel": 1,
    "topicos": [
      {
        "fala": "<o que o NPC fala>",
        "opcoes": [
          { "qualidade": "Bom",     "texto": "<...>", "resposta": "<...>" },
          { "qualidade": "Regular", "texto": "<...>", "resposta": "<...>" },
          { "qualidade": "Ruim",    "texto": "<...>", "resposta": "<...>" },
          { "qualidade": "Pessimo", "texto": "<...>", "resposta": "<...>" }
        ]
      }
    ]
  },
  {
    "nivel": 2,
    "topicos": [ ]
  }
]
```

O melhor exemplo pronto é a **Maria** (primeiro NPC do `npcs.json`), com capítulos de nível 1 e 2.

Cuidados:

- **2 ou 3 diálogos por capítulo já bastam.**
- **Não deixe `"topicos": []` vazio** num capítulo pronto: o NPC fica sem nada para falar naquele nível (o jogo só volta para os diálogos normais quando o capítulo não existe).
- **Não repita o mesmo `nivel`** em dois capítulos do mesmo NPC: só o primeiro vale.
- **Se o capítulo mudar as preferências, coloque uma `dica` contando isso.** Sem ela, o jogador não tem como descobrir que o gosto mudou.
- A personalidade fica no NPC, e não nas preferências, então ela vale em todos os capítulos sem precisar repetir.

## Personalidades e presentes

Cada NPC tem uma `personalidade`, e cada presente de `itens.json` diz quais personalidades **gostam** dele e quais **odeiam**. No encontro, os pontos do presente são sorteados dentro de uma faixa:

| Situação | Reação | Pontos |
|---|---|---|
| É o presente favorito (`preferencias.presente`) | Amou | +10 a +15 |
| É o `presenteSurpresa` do NPC | Surpresa | +10 a +15 |
| A personalidade gosta | Gostou | +5 a +10 |
| Nem gosta nem odeia | "Ah... gostei" | −5 a +5 |
| A personalidade odeia | Odiou | −15 a −10 |
| Sem presente | — | −10 |

A prioridade segue a ordem da tabela: o favorito ganha de tudo, e a surpresa ganha do "odeia". **Repetir o presente** com a mesma pessoa tira 5 pontos a cada vez (sem passar de −15).

Personalidades usadas hoje (sem acento, para evitar erro de digitação):

| Personalidade | NPCs | Gosta de | Odeia |
|---|---|---|---|
| `sofisticado` | Rafael, Isabella | flores, vinho, livro | pelúcia, jogo de tabuleiro |
| `aventureiro` | Bruno, Bianca | ingressos de show, jogo de tabuleiro | chocolates |
| `fofo` | Maria, Davi, Igor | chocolates, flores, pelúcia | vinho |
| `intelectual` | Gabriel, Marina, Roberta | vinho, livro | ingressos de show |
| `nerd` | Thiago | livro, jogo de tabuleiro | flores |
| `festeiro` | Alana | vinho, ingressos de show | livro, pelúcia |

Para criar uma **personalidade nova**, basta usar o nome dela no `"gostam"` ou no `"odeiam"` de pelo menos um presente e no `"personalidade"` do NPC. Se o nome do NPC não aparecer em nenhum presente, o jogo avisa ao abrir.

**Quebra de personalidade** (opcional): o Rafael é `sofisticado` e odeia pelúcia, mas tem `"presenteSurpresa": "pelucia"`, então ama ganhar uma. A `reacaoSurpresa` é a fala dele nessa hora:

```json
"personalidade": "sofisticado",
"presenteSurpresa": "pelucia",
"reacaoSurpresa": "Eu... sempre quis um desses. Não conta pra ninguém, tá?",
```

## Novo item (`itens.json`)

Presente (aparece na loja e pode ser entregue no encontro):

```json
{ "id": "caneca", "nome": "Caneca personalizada", "categoria": "Presente", "preco": 14, "descricao": "Com uma foto de vocês dois.", "gostam": ["fofo", "nerd"], "odeiam": ["sofisticado"] }
```

`gostam` e `odeiam` são opcionais. Sem eles, o presente é neutro para todo mundo (só vale mais para quem o tiver como favorito). Um presente novo não precisa que nenhum NPC mude.

Consumível (precisa de um efeito):

```json
{ "id": "bala-menta", "nome": "Bala de menta", "categoria": "Consumivel", "preco": 3, "efeito": "Coragem", "valorEfeito": 10, "descricao": "+10 de coragem." }
```

| `efeito` | Onde pode ser usado | O que faz |
|---|---|---|
| `Coragem` | Inventário ou conversa | Soma coragem (máximo 100) |
| `Interesse` | Conversa (1 vez por conversa) | Soma interesse do NPC |
| `Satisfacao` | Fase de encontro | Soma satisfação daquele encontro |

## Nova roupa ou local (`encontro.json`)

```json
{ "id": "boliche", "nome": "Boliche", "descricao": "pista 7, sapatos alugados" }
```

No encontro, roupa e local valem +10 se forem os preferidos do NPC e −10 se não forem. **Uma roupa ou local que nenhum NPC prefere sempre dá −10**, então combine com quem cuida dos NPCs antes de criar. Hoje nenhum NPC prefere a roupa `classico` nos gostos normais.

## Nova cantada (`flertes.json`)

Basta acrescentar uma frase na lista. As cantadas são sorteadas a cada "Flertar" e podem se repetir na partida. Hoje são 101.

## Nova notificação (`eventos.json`)

Depois de cada conversa, há 50% de chance de chegar uma notificação.

```json
{ "id": "chuva", "remetente": "Previsão do tempo", "tipo": "Coragem", "valor": -5, "mensagem": "Vai chover à noite. Ótimo..." }
```

| `tipo` | `valor` |
|---|---|
| `Dinheiro` | R$ ganhos ou perdidos (pode ser negativo) |
| `Coragem` | Coragem ganha ou perdida (pode ser negativo) |
| `Cupom` | Desconto em % na próxima compra |
| `Dica` | Use `0`. Revela uma preferência ou a personalidade de alguém com encontro marcado |
| `Nada` | Use `0`. Só a mensagem, para humor |

## Finais (`finais.json`)

São sempre 7, e o campo `"final"` de cada um precisa continuar igual (é o que o código usa). Dá para mudar livremente o `titulo` e o `texto`.

| `final` | Quando acontece |
|---|---|
| `MelhorNemTentar` | Dia dos Namorados sem nenhuma conversa |
| `NaoFoiDessaVez` | Conversou, mas não conseguiu nenhum encontro |
| `AlmasGemeas` | 1 encontro |
| `CalmaAmor` | 2 encontros |
| `SaoMuitasNamoradas` | 3 encontros |
| `NaoDeuContaDoRecado` | 4 encontros |
| `FelizesParaSempre` | Pedido de namoro aceito, com esse como único encontro da noite |

Os textos são os mesmos para qualquer jogador, então evite citar um presente específico ou palavras só no masculino ("sozinho(a)" funciona para todo mundo).
