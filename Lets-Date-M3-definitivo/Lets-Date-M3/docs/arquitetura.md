# Arquitetura

Na M2, `Jogo.cs` concentrava telas, leitura do teclado, decisões e atualização de dados, e a tela atual era um texto livre (`"MenuInicial"`, `"Conversa"`...). Na M3 o código foi dividido por responsabilidade:

| Pasta | Responsabilidade | Exemplos |
|---|---|---|
| `Dominio` | Dados do jogo, sem lógica de tela | `EstadoPartida`, `DadosSalvos`, `Campanha`, `Relacionamento`, `Npc`, `Item`, `Tela` (enum) |
| `Dados` | Conteúdo em JSON, leitura e validação | `CatalogoJogo`, `CarregadorCatalogo`, `npcs.json` |
| `Regras` | Regras do documento, sem `Console` (por isso são testáveis) | `RegrasConversa`, `RegrasEncontro`, `RegrasCampanha`, `RegrasRelacionamento` |
| `Telas` | O que cada tela mostra e pergunta; devolvem a próxima `Tela` | `TelaMenuInicial`, `TelaConversa`, `TelaEncontros`, `TelaFimDoDia` |
| `Interface` | Entrada validada e saída formatada | `EntradaConsole`, `SaidaConsole` |
| `Persistencia` | Arquivo de save | `PersistenciaJogo` |

`Jogo` só guarda a tela atual e chama a tela correspondente até chegar em `Tela.Encerrar`:

```csharp
while (TelaAtual != Tela.Encerrar)
{
    TelaAtual = _telas[TelaAtual].Executar(_contexto);
}
```

### Classes de regras

| Classe | O que decide |
|---|---|
| `RegrasConversa` | Início da conversa, respostas, flerte (D20), convite e bloqueio |
| `RegrasBiografia` | Palavra-chave em comum entre a biografia do jogador e o NPC (+10 de interesse) |
| `RegrasLoja` | Preço com descontos e cupom, compra de itens e da conversa extra |
| `RegrasItens` | Uso de consumíveis (coragem, interesse, satisfação) |
| `RegrasEncontro` | Satisfação do encontro e faixa de resultado (Odiou a Adorou) |
| `RegrasRelacionamento` | Nível (Match, Ficando, Namorando), interesse inicial, repetição de presente e lugar e pedido de namoro |
| `RegrasCampanha` | Dias até o Dia dos Namorados por dificuldade e a dica do convite |
| `RegrasDia` | Começo de um dia novo e conversas guardadas |
| `RegrasEventos` | Notificações do celular |
| `RegrasFinais` | Qual dos 7 finais o jogador alcançou |

## Diagrama de classes

```mermaid
classDiagram
    direction LR

    class Program { +Main() int }
    class Jogo {
        -ContextoJogo contexto
        -Dictionary~Tela, ITelaJogo~ telas
        +Tela TelaAtual
        +Iniciar()
    }
    class ITelaJogo { <<interface>> +Executar(ContextoJogo) Tela }
    class ContextoJogo {
        +CatalogoJogo Catalogo
        +DadosSalvos Salvos
        +EstadoPartida Partida
        +EntradaConsole Entrada
        +SaidaConsole Saida
        +IAleatorio Aleatorio
        +RegrasConversa RegrasConversa
        +RegrasLoja RegrasLoja
        +RegrasItens RegrasItens
        +RegrasEventos RegrasEventos
        +Salvar()
    }

    class TelaLogin
    class TelaMenuInicial
    class TelaConversa
    class TelaMatches
    class TelaLoja
    class TelaInventario
    class TelaPerfil
    class TelaAvaliacoes
    class TelaSair
    class TelaEncontros
    class TelaFimDoDia
    class TelaFinal
    class LeitorEscolhasEncontro { +Ler() EscolhasEncontro }
    class FluxoCompraConversa { +Executar(ContextoJogo) bool }

    class EntradaConsole {
        +LerOpcao(min, max) int
        +LerInteiro(pergunta, erro) int
        +LerTexto(pergunta, max) string
        +LerSimNao(pergunta) bool
    }
    class SaidaConsole { +int VelocidadeTexto +Fala(quem, texto) }

    class CatalogoJogo {
        +List~Npc~ Npcs
        +List~Item~ Itens
        +OpcoesEncontro Encontro
        +List~string~ Flertes
        +List~EventoCelular~ Eventos
        +List~TextoFinal~ Finais
    }
    class CarregadorCatalogo { +Carregar(pasta) CatalogoJogo +Validar(catalogo) List~string~ }

    class RegrasConversa { +IniciarConversa() Npc +Responder() int +Flertar() ResultadoFlerte +Convidar() ResultadoConvite }
    class RegrasLoja { +Preco() int +Comprar() ResultadoCompra +ComprarConversaExtra() ResultadoCompraConversa }
    class RegrasItens { +Usar(item, partida, momento) ResultadoUsoItem }
    class RegrasEncontro { +Calcular() ResultadoEncontro +Classificar(satisfacao) AvaliacaoEncontro }
    class RegrasRelacionamento { +RegistrarEncontro() Relacionamento +ConfirmaNamoro() bool }
    class RegrasCampanha { +Nova(dificuldade) Campanha +AvancarDia() bool }
    class RegrasFinais { +Determinar(conversas, encontros, namoro) FinalJogo }
    class RegrasDia { +NovoDia(salvos) EstadoPartida +GuardarConversas() }
    class RegrasEventos { +TalvezSortear() EventoCelular +Aplicar() string }
    class IAleatorio { <<interface>> +Entre(min, max) int }

    class DadosSalvos {
        +PerfilJogador Perfil
        +int ConversasGuardadas
        +int VelocidadeTexto
        +Campanha Campanha
        +List~string~ DescontosDesbloqueados
        +List~RegistroAvaliacao~ Avaliacoes
        +List~FinalJogo~ FinaisDesbloqueados
    }
    class Campanha {
        +Dificuldade Dificuldade
        +int DiaAtual
        +int DiasTotais
        +Dictionary Relacionamentos
    }
    class Relacionamento {
        +string NpcId
        +int Nivel
        +int EncontrosRealizados
        +List~string~ PresentesDados
        +List~string~ LocaisVisitados
    }
    class EstadoPartida {
        +int Conversas
        +int Coragem
        +int Dinheiro
        +Dictionary Inventario
        +List~string~ EncontrosMarcados
        +EstadoConversa ConversaAtual
    }
    class EstadoConversa { +string NpcId +int Interesse +int Capitulo +int ProximoTopico }
    class Npc {
        +string Id
        +Genero Genero
        +PreferenciasNpc Preferencias
        +List~TopicoDialogo~ Topicos
        +List~CapituloNpc~ Capitulos
        +LojaNpc Loja
    }
    class Item { +string Id +CategoriaItem Categoria +int Preco +TipoEfeito Efeito }
    class PersistenciaJogo { +Salvar(DadosSalvos) +Carregar() DadosSalvos }

    Program --> Jogo
    Program --> CarregadorCatalogo
    Program --> PersistenciaJogo
    Jogo --> ITelaJogo
    Jogo --> ContextoJogo
    ITelaJogo <|.. TelaLogin
    ITelaJogo <|.. TelaMenuInicial
    ITelaJogo <|.. TelaConversa
    ITelaJogo <|.. TelaMatches
    ITelaJogo <|.. TelaLoja
    ITelaJogo <|.. TelaInventario
    ITelaJogo <|.. TelaPerfil
    ITelaJogo <|.. TelaAvaliacoes
    ITelaJogo <|.. TelaSair
    ITelaJogo <|.. TelaEncontros
    ITelaJogo <|.. TelaFimDoDia
    ITelaJogo <|.. TelaFinal
    TelaEncontros --> LeitorEscolhasEncontro
    TelaEncontros --> RegrasEncontro
    TelaEncontros --> RegrasRelacionamento
    TelaLoja --> FluxoCompraConversa
    TelaPerfil --> FluxoCompraConversa
    ContextoJogo --> CatalogoJogo
    ContextoJogo --> DadosSalvos
    ContextoJogo --> EstadoPartida
    ContextoJogo --> EntradaConsole
    ContextoJogo --> SaidaConsole
    ContextoJogo --> RegrasConversa
    ContextoJogo --> RegrasLoja
    RegrasConversa --> IAleatorio
    RegrasEventos --> IAleatorio
    CarregadorCatalogo --> CatalogoJogo
    CatalogoJogo "1" *-- "*" Npc
    CatalogoJogo "1" *-- "*" Item
    DadosSalvos "1" o-- "0..1" Campanha
    Campanha "1" *-- "*" Relacionamento
    EstadoPartida "1" o-- "0..1" EstadoConversa
    PersistenciaJogo --> DadosSalvos
```

## Fluxo de telas

```mermaid
stateDiagram-v2
    [*] --> Login
    Login --> MenuInicial : perfil criado (escolhe a dificuldade) ou continuado
    Login --> Encerrar : menor de 18 / Sair

    MenuInicial --> Conversa : Buscar encontro!
    MenuInicial --> Matches : Meus matches
    MenuInicial --> Loja
    MenuInicial --> Inventario
    MenuInicial --> Perfil : Configurações
    MenuInicial --> Avaliacoes
    MenuInicial --> Sair
    MenuInicial --> Encontros : acabaram as conversas ou os perfis

    Matches --> Conversa : conversar de novo com um match
    Matches --> MenuInicial
    Loja --> MenuInicial
    Inventario --> MenuInicial
    Perfil --> MenuInicial
    Avaliacoes --> MenuInicial

    Conversa --> Conversa : conversar / flertar / usar item
    Conversa --> MenuInicial : convite, bloqueio ou -60 de interesse
    Conversa --> Encontros : conversas acabaram e não há compra possível

    Sair --> Encontros : Sair para encontro
    Sair --> Final : Sair do aplicativo no Dia dos Namorados sem ter conversado (Final 1)
    Sair --> Encerrar : Sair do aplicativo (guarda as conversas)

    Encontros --> FimDoDia : dia comum
    Encontros --> Final : Dia dos Namorados
    FimDoDia --> MenuInicial : começar o próximo dia
    FimDoDia --> Encerrar : fechar (progresso salvo)
    Final --> MenuInicial : nova campanha
    Final --> Encerrar
    Encerrar --> [*]
```

## Campanha e relacionamentos

Ao criar o perfil, o jogador escolhe quanto falta para o Dia dos Namorados. A campanha tem os dias anteriores mais o próprio dia:

| Dificuldade | Dias antes | Total | Dica no botão de convite |
|---|---|---|---|
| Fácil | 7 | 8 | Mostra a chance exata |
| Médio | 3 | 4 | Diz só se "pode aceitar" |
| Difícil | 0 | 1 | Nenhuma |

Cada dia comum termina na `TelaFimDoDia`, que avança a contagem e **guarda as conversas que sobraram** (somadas às 3 do dia seguinte, no máximo 4). O Dia dos Namorados termina na `TelaFinal`.

A `Campanha` guarda um `Relacionamento` por NPC com quem o jogador já saiu. O nível sobe com um encontro bom (61+ pontos) e desce com um ruim (40 ou menos):

| Nível | Nome | Interesse ao começar a conversa |
|---|---|---|
| 0 | Sem match | 20 |
| 1 | Match | 35 |
| 2 | Ficando | 50 |
| 3 | Namorando | 65 |

Com nível 1 ou mais, o NPC aparece em "Meus matches" (uma conversa por dia com cada um) e usa os **capítulos** do nível, se existirem: diálogos novos e, opcionalmente, outros gostos (`Npc.TopicosDoNivel` e `Npc.PreferenciasDoNivel`). No Dia dos Namorados, um encontro bom com nível 3 vira pedido de namoro; se esse for o único encontro da noite, o final é o 7.

## Encontro: satisfação

A satisfação começa em 70:

- **roupa, presente e local:** +10 se forem os preferidos do NPC (ou os do capítulo atual), −10 se não forem (ir sem presente conta como errado);
- **correria:** −10 para cada encontro além do primeiro na mesma noite;
- **presente ou lugar repetido** com a mesma pessoa: −5 cada;
- **perfume:** +10.

O resultado fica entre 0 e 100.

## Velocidade do texto

As falas dos NPCs (`SaidaConsole.Fala`) aparecem letra por letra. A velocidade é escolhida em Configurações (Desligado, Rápido, Normal ou Lento) e fica salva em `DadosSalvos.VelocidadeTexto`. O `Program` aplica o valor salvo na `SaidaConsole` depois de carregar o save. Menus, barras, narração e finais continuam instantâneos.

A `SaidaConsole` começa com velocidade 0 e escreve sempre pelo `TextWriter` recebido. Assim os testes capturam a saída sem esperar nada.

## Saves antigos

Campos novos do save (`Campanha`, `VelocidadeTexto`) têm valor padrão. Quando um save antigo não tem o campo, o jogo usa esse padrão em vez de quebrar. Se o arquivo estiver corrompido, ele é copiado para `save_letsdate.json.bak` e um perfil novo é criado.

## Alterações da M2 para M3

Principais Alterações:

- **Campanha:** a principal mudança da M2 para M3 foi a adição de níveis de "dificuldade", onde o jogador pode começar a sete, três ou zero dias até o dia dos namorados;
- **Match:** disponível na tela inicial do aplicativo, agora o jogador pode acessar perfis de pessoas com quem já saiu caso tenha escolhido uma dificuldade diferente da difícil;
- **Níveis de diálogo:** caso o jogador tenha dado match pelo menos uma vez, e ainda tenha dias sobrando, ele pode continnuar as suas conversas e desbloquear novos níveis de diálogos com os NPCs;
- **Loja:** a loja foi totalmente implementada.

Alterações Gerais:

- Foram feitas as correções dos problemas observados e informados pelo professor por meio do feedback da M2;
- Reorganização do arquivo para uma melhor compreenção do projeto;
- Adição de cores para um visual mais interessante ao "aplicativo";
- Implementação de novos personagens, itens para loja e opções de encontro.

Para além disso, o grupo manteve a base do projeto e a ideia desenvolvida durante a M1 e M2.


## Por que as regras não usam `Random`

As classes da pasta `Regras` recebem e devolvem dados (`ResultadoConvite`, `ResultadoEncontro`...). As telas decidem o que escrever a partir desses resultados. Assim os testes conseguem conferir as regras sem simular o teclado, e o sorteio pode ser controlado com `IAleatorio`: nos testes, o `AleatorioFixo` escolhe o resultado do D20 e do convite.
