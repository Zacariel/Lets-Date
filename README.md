# Let's Date!

> *"O Dia dos Namorados está chegando! Mas, infelizmente, você está sozinho... mas por pouco tempo. Com nosso novo app de encontros, o "Let's Date!", você terá um par até lá!"*

Jogo textual em C#/.NET para console, feito na disciplina de **Lógica de Programação** (Design de Games, 2026-02).

**Equipe:** Kimberly Bernardo da Silva, Lucas Gonçalves e Rau Guerreiro Weiss
**Professor:** Marcelo
**Página no itch.io:** https://rauweiss.itch.io/lets-date

## O jogo

Você usa um aplicativo de encontros nos dias que antecedem o Dia dos Namorados. A cada dia tem **3 conversas** (4 com a conversa extra) para escolher boas respostas, flertar com a sorte do D20 e decidir a hora certa de **convidar** alguém para sair. À noite, escolhe **roupa, presente e local** de cada encontro.

- **Campanha com dificuldade:** Fácil (1 semana), Médio (3 dias) ou Difícil (só o próprio Dia dos Namorados).
- **12 personagens** (6 mulheres e 6 homens), cada um com personalidade, gostos e diálogos próprios.
- **Relacionamentos:** encontros bons levam de Match a Ficando e a Namorando, com diálogos novos (capítulos) a cada nível.
- **Presentes por personalidade:** cada personagem ama, gosta ou odeia certos presentes, e enjoa se você repetir.
- Loja, inventário, anotações sobre cada pessoa, notificações do celular, descontos nas lojas dos personagens e velocidade do texto ajustável.
- **7 finais**, uma galeria de finais e um histórico de avaliações.

## Como jogar

### Opção 1: executável (sem instalar nada)

1. Baixe o `LetsDate-Windows.zip` (na página do itch.io ou em *Releases* aqui no GitHub).
2. Extraia o zip numa pasta.
3. Abra o `LetsDate.exe`. A pasta `Dados` precisa ficar junto dele.

### Opção 2: pelo código

Requisitos: [.NET SDK 9](https://dotnet.microsoft.com/download) ou mais recente.

```powershell
git clone https://github.com/Zacariel/Lets-Date.git
cd Lets-Date\Lets-Date-M3-definitivo\Lets-Date-M3
dotnet run --project src/JogoTextual
```

> O projeto fica dentro de `Lets-Date-M3-definitivo\Lets-Date-M3`. Rodar `dotnet build` ou `dotnet run` na raiz do repositório dá erro, porque o arquivo `LetsDate.sln` está nessa pasta.

Se os acentos aparecerem errados no CMD, use o **Windows Terminal** ou rode `chcp 65001` antes.

### Gerar o executável

Na raiz do repositório, dê dois cliques em **`gerar-executavel.bat`**. Ele:

1. baixa a versão mais nova do GitHub (`git pull`);
2. roda os testes (se algum falhar, para por aí);
3. gera o `LetsDate.exe` na pasta `executavel`;
4. cria o `LetsDate-Windows.zip`, pronto para enviar.

O executável inclui o .NET, então quem for jogar não precisa instalar nada. Se preferir fazer à mão, na pasta do projeto:

```powershell
dotnet publish src\JogoTextual\JogoTextual.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o executavel
```

## Testes automatizados

Na pasta `Lets-Date-M3-definitivo\Lets-Date-M3`:

```powershell
dotnet test
```

São 117 testes: as regras de conversa, loja, itens, encontros, presentes, relacionamentos, campanha e finais; a entrada de dados; o save; e a conferência dos arquivos de conteúdo. Incluem os três cenários pedidos na devolutiva da M2 (idade e opções inválidas, compra repetida da conversa extra e convite com interesse 59, 60 e 100).

### Partida repetível (para a apresentação)

Defina a variável `LETSDATE_SEMENTE` para que os sorteios (personagens, D20, convite, presentes e notificações) se repitam sempre iguais:

```powershell
$env:LETSDATE_SEMENTE = "7"
dotnet run --project src/JogoTextual
```

## Estrutura do projeto

```text
Lets-Date-M3-definitivo/Lets-Date-M3/
├── LetsDate.sln
├── src/JogoTextual/
│   ├── Program.cs              ponto de entrada: carrega dados e save e inicia o Jogo
│   ├── Jogo.cs                 ciclo principal: só faz as transições entre telas
│   ├── Dominio/                classes de dados (estado, campanha, relacionamento, NPC, item, enums, resultados)
│   ├── Dados/                  conteúdo em JSON + leitura e validação
│   │   ├── npcs.json           personagens, diálogos, personalidades, capítulos e lojas
│   │   ├── itens.json          presentes (com quem gosta e quem odeia) e itens especiais
│   │   ├── encontro.json       roupas e locais
│   │   ├── flertes.json        cantadas sorteadas no flerte
│   │   ├── eventos.json        notificações do celular
│   │   └── finais.json         textos dos sete finais
│   ├── Regras/                 regras puras e testáveis (conversa, loja, encontro, presentes, campanha...)
│   ├── Telas/                  uma classe por tela (Login, Menu, Conversa, Matches, Loja, Encontros, Final...)
│   ├── Interface/              entrada validada e saída formatada do console
│   └── Persistencia/           save em JSON
├── tests/JogoTextual.Tests/    testes xUnit das regras, da entrada e dos dados
└── docs/                       arquitetura, guia de conteúdo, roteiro de testes e registro de uso de IA
```

## Adicionar personagens e itens

Não é preciso mexer no código: basta editar os arquivos JSON da pasta `src/JogoTextual/Dados`. O jogo confere tudo ao abrir e avisa se alguma preferência, item, personalidade ou id estiver errado. Passo a passo: [como adicionar conteúdo](Lets-Date-M3-definitivo/Lets-Date-M3/docs/como-adicionar-conteudo.md).

## Documentação

- [Arquitetura e diagramas](Lets-Date-M3-definitivo/Lets-Date-M3/docs/arquitetura.md)
- [Como adicionar conteúdo](Lets-Date-M3-definitivo/Lets-Date-M3/docs/como-adicionar-conteudo.md)
- [Roteiro de testes manuais](Lets-Date-M3-definitivo/Lets-Date-M3/docs/roteiro-de-testes.md)
- [Registro de uso de IA](Lets-Date-M3-definitivo/Lets-Date-M3/docs/registro-uso-ia.md)
