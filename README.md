# ZoneSnap

Zonas de encaixe e encaixe de jogos para o Windows, num executável único em Rust,
com instalador opcional, sem admin e com configuração em JSON legível.

Nasceu de um problema concreto: num ultrawide 3440 x 1440, o Easy Setting Box
parou de mostrar a barra de zonas ao arrastar a janela, e o FancyZones do
PowerToys não fazia o que faltava, que era prender um jogo num tamanho fixo e
manter o resto da tela livre. O ZoneSnap faz as duas coisas: zonas fracionárias
por layout e perfis por processo, com vigilância que reencaixa sozinha.

![Interface do ZoneSnap](docs/interface.png)

## O que ele faz

- **Zonas por layout**: sete layouts prontos pensados para 3440 x 1440, com
  frações de 0 a 1 da área útil do monitor. Você troca de layout pelo menu do
  ícone, pela interface ou por atalho.
- **Prévia ao arrastar**: enquanto você arrasta uma janela com a tecla do
  encaixe apertada, o ZoneSnap desenha as zonas sobre a tela e destaca a zona sob
  o cursor. É a barra que o Easy Setting Box mostrava, só que desenhada pelo
  próprio programa.
- **Encaixe só com a tecla apertada**: segurando `Ctrl` durante o arrasto, as
  zonas aparecem e a janela encaixa ao soltar. Soltando sem a tecla, a janela
  fica exatamente onde você soltou. A tecla é escolhida na seção Layout (Ctrl,
  Shift, Alt ou `Sem tecla`, que volta a encaixar em qualquer arrasto).
- **Prévia avulsa**: `zonesnap.exe --preview` (ou `--preview --seconds 6`) mostra
  as zonas sem precisar arrastar nada.
- **Encaixe por atalho**: `Win+Alt+Shift+1` a `Win+Alt+Shift+9` manda a janela em
  foco para a zona daquele número.
- **Perfis de jogo**: um perfil por processo fixa tamanho, posição e moldura.
  Com vigilância ligada, o ZoneSnap reencaixa a janela quando ela foge (o jogo
  redimensiona ao entrar em uma partida, por exemplo) sem tocar no que você
  estiver fazendo.
- **Caso Civilization V**: modo em que o encaixe é feito pelo cliente da janela,
  com o tamanho nascendo certo no arquivo `.ini` do jogo, mais um comando que
  regrava esse `.ini` com backup. Explicado abaixo.
- **Modo vídeo**: esconde a moldura do navegador (abas, barra de endereço e a
  borda do Windows) para o vídeo ocupar a coluna inteira, sem mexer no tamanho
  nem no lugar da janela. `Ctrl+Alt+V` entra e sai; o mesmo comando está no menu
  do ícone e na seção Jogos da interface. Serve para Opera, Chrome, Edge e Brave.
- **Interface local**: uma janela do próprio programa, com uma página servida em
  `127.0.0.1`, com a planta do monitor em escala, os perfis de jogo, os atalhos
  que o Windows registrou e os caminhos dos arquivos. O que você muda ali só é
  gravado quando você clica em `Salvar`.
- **Sem telemetria**: o ZoneSnap não faz conexão de saída. A interface é servida
  na própria máquina, com token. A janela usa o WebView2 do Windows, que é o
  mesmo componente do Edge: ele carrega só o endereço local, mas o runtime tem
  as conexões próprias dele, fora do controle do ZoneSnap.

## Como usar

1. Baixe o instalador `zonesnap-<versão>-setup.exe` na página de
   [releases](https://github.com/VRamses/zonesnap/releases). Quem prefere compilar
   tem as instruções no fim deste arquivo.
2. Rode o instalador. Ele instala só para o seu usuário, sem pedir administrador.
   Quem não quer instalar nada pode pegar o `zonesnap-<versão>-portatil.zip` e
   rodar o `zonesnap.exe` de qualquer pasta.
3. Abra pelo atalho do Menu Iniciar. Ele fica no ícone ao lado do relógio.
4. Clique no ícone para abrir o menu (clique esquerdo também abre).
5. Arraste a janela segurando `Ctrl`: as zonas aparecem e a janela encaixa na
   zona sob o cursor ao soltar. Sem a tecla, ela fica onde você soltou.
   `Win+Alt+Shift+1` a `9` encaixa direto, sem arrastar.

O programa não escreve nada fora de `%APPDATA%\ZoneSnap`, do cache do WebView2 em
`%LOCALAPPDATA%\ZoneSnap` e da pasta que você mandar ele abrir.

## Instalador

O script é o `installer/zonesnap.iss`, feito em
[Inno Setup 6](https://jrsoftware.org/isinfo.php).

- Instala em `%LOCALAPPDATA%\Programs\ZoneSnap` sem pedir elevação. No registro
  fica só a entrada de desinstalação do seu usuário, em
  `HKCU\Software\Microsoft\Windows\CurrentVersion\Uninstall`.
- Cria atalho no Menu Iniciar e, se ficar marcado, também na área de trabalho.
- A opção `Iniciar o ZoneSnap junto com o Windows` é o mesmo atalho em
  `shell:startup` descrito mais abaixo. Ela vem desmarcada.
- Se o ZoneSnap estiver aberto, o instalador o fecha para trocar o executável, e
  não o reabre sozinho: quem abre é você, ou a última tela do instalador.
- Aparece em Configurações > Aplicativos como `ZoneSnap`. Na desinstalação ele
  pergunta se pode apagar também a configuração; respondendo `Não`, o programa sai
  e os seus ajustes ficam para uma reinstalação.
- O executável não é assinado, então o SmartScreen pode avisar que o Windows
  protegeu o PC: em `Mais informações` há a opção de executar mesmo assim. O
  código é aberto, MIT, e cada arquivo da release tem o seu SHA-256 no
  `SHA256SUMS.txt` publicado junto.


## Menu do ícone

| Item | O que faz |
|---|---|
| Desligar zonas / religar | liga e desliga o encaixe ao arrastar |
| Layout | escolhe entre os layouts configurados |
| Abrir interface | abre a interface numa janela do próprio programa |
| Abrir no navegador | abre a mesma interface no navegador padrão |
| Jogos | prender ou soltar cada perfil, pausar a vigilância, soltar todas as janelas presas |
| Esconder a moldura do navegador | modo vídeo: tira abas e barra de endereço do navegador que está em uso |
| Abrir config.json | abre a configuração no editor padrão |
| Recarregar config | relê o arquivo sem reiniciar |
| Sair | fecha o programa e solta as janelas presas |

## Atalhos

Os atalhos valem com a janela que você quer encaixar em foco.

| Atalho | O que faz |
|---|---|
| `Win+Alt+L` | próximo layout |
| `Win+Alt+Z` | liga ou desliga a vigilância |
| `Win+Alt+Shift+1` a `9` | manda a janela em foco para a zona N |
| `Ctrl+Alt+Z` | prende o jogo em foco (usa o perfil do processo) |
| `Ctrl+Alt+X` | solta o jogo em foco e devolve a janela ao estado anterior |
| `Ctrl+Alt+B` | manda o jogo em foco para a área livre, à direita da faixa |
| `Ctrl+Alt+S` | pausa ou retoma a vigilância |
| `Ctrl+Alt+V` | modo vídeo: esconde a moldura do navegador em foco (aperte de novo para voltar) |

Se outro programa já tomou um atalho `Ctrl+Alt+*`, o ZoneSnap registra a versão
com `Shift` e escreve no registro qual foi usada (`Ctrl+Alt+Z ocupada; usei
Ctrl+Alt+Shift+Z`). O log fica em `%APPDATA%\ZoneSnap\zonesnap.log`.

A seção **Atalhos** da interface mostra o que o Windows aceitou de fato neste
computador, não o que o programa pretendia: se um atalho caiu para a variação com
`Shift`, é a variação que aparece na lista. Tecla que nem assim pôde ser
registrada aparece riscada, com o aviso de que outro programa já usa a
combinação.

## Interface

`zonesnap.exe --ui` abre a interface numa janela do próprio programa, já com o
token no endereço. Se o programa já estiver rodando, esse comando pede para a
instância existente mostrar a janela dela, em vez de abrir uma segunda.

A janela é do ZoneSnap, não uma aba do navegador: tem título e ícone na barra de
tarefas, entra no `Alt+Tab`, abre centralizada e no tamanho de 1240x900 (menor
que isso só se o monitor for pequeno). Fechar a janela não fecha o programa: ele
continua no ícone ao lado do relógio, e a próxima vez que você abrir a interface
a janela é criada de novo.

Por dentro dela roda o WebView2, o mesmo componente de navegador que o Windows 11
já traz instalado (Microsoft Edge WebView2 Runtime). Se esse componente não
estiver na máquina, o programa escreve no log e abre a interface no navegador
padrão, para você não ficar sem interface. O `Abrir no navegador`, no menu do
ícone, faz isso de propósito.

A página tem quatro seções, escolhidas na coluna da esquerda:

- **Layout**: a planta do monitor em escala, com a régua em pixels no topo e cada
  zona escrita com o tamanho que vai receber. Abaixo ficam os sete layouts em
  miniatura, com o nome embaixo de cada um, o espaço entre zonas e o painel
  `Arrastar`, com a prévia e a tecla que libera o encaixe.
- **Jogos**: um cartão por perfil, com tamanho, posição, os quatro interruptores
  (`Vigiar`, `Barra de título`, `Cliente exato` e `Nascer sem moldura`),
  `Prender agora`, `Soltar`, `Remover` e o aviso do `.ini` do jogo, com o botão
  `Corrigir o .ini`. No fim da seção fica o painel do modo vídeo, com o atalho e o
  botão que esconde ou traz de volta a moldura do navegador.
- **Atalhos**: as teclas que o Windows aceitou registrar nesta máquina e o que
  cada uma faz.
- **Programa**: versão, licença, repositório e os caminhos da configuração, do
  registro e do `.ini` do Civilization V, cada um com um botão que copia.

Com o jogo encaixado, o cartão mostra embaixo dos campos o que a janela ficou de
fato: `agora: janela 2300x1440, área de jogo 2300x1440`. São duas medidas porque
são duas coisas: a janela é o retângulo que o Windows posiciona, a área de jogo é
o que sobra dela depois da moldura. Com a barra de título ligada sobram 6 pixels
de largura e 29 de altura, e é essa diferença que faz o jogo parecer menor do que
a zona. Com `Nascer sem moldura` ligado as duas medidas saem iguais desde a
abertura do jogo, e é isso que alinha o clique. `Prender agora` grava o que
estiver pendente antes de encaixar, então o tamanho que ele aplica é o que está
escrito na tela, não o do arquivo antigo.

O que você muda na interface fica pendente até clicar em `Salvar`, no rodapé; aí
o `config.json` é reescrito e o encaixe passa a usar os valores novos.
`Descartar` volta ao que está gravado. A seção aberta também aparece no endereço
(`.../#jogos`), então recarregar a página não devolve você para o começo.

A interface conversa com um servidor HTTP preso em `127.0.0.1`, numa porta entre
47121 e 47160, e exige o cabeçalho `X-ZoneSnap` com o token que está em
`%APPDATA%\ZoneSnap\ui.token`. O token existe para impedir que outra página
aberta no navegador mexa na sua configuração; ele não protege contra outro
programa rodando na mesma conta de usuário, que pode ler o arquivo. Se isso for
relevante para você, feche a interface quando não estiver usando.

### Quando a interface parece travada

Encaixar a janela de outro programa é uma chamada que pode demorar: um jogo
ocupado, uma janela que não responde, um navegador carregando página seguram a
resposta por segundos. Até a 0.6.0 essa espera acontecia no mesmo thread que
desenha a interface, e o Windows escrevia `ZoneSnap (Não está respondendo)` e
registrava um `Application Hang` no visualizador de eventos.

Da 0.6.1 em diante:

- o tique periódico da interface não espera: se a configuração está na mão de
  outra ação naquele instante, ele passa em branco e volta 1 segundo depois;
- `Prender agora`, `Soltar`, os itens do menu do ícone e os atalhos que mexem em
  janela de jogo rodam num thread separado, então a janela do programa continua
  respondendo enquanto eles terminam, e o resultado vai para o log;
- se a interface parar de atender por mais de 4 segundos, uma linha aparece no
  `zonesnap.log` dizendo em que passo ela parou e qual thread estava com a
  configuração. É a primeira coisa a olhar se voltar a acontecer.

Da 0.7.0 em diante a espera saiu de dentro da configuração:

- o `estado` que a interface lê a cada meio segundo não pergunta mais nada sobre
  janela de outro programa com a configuração na mão. Ele copia o que precisa,
  solta a trava e só então mede janelas, então um jogo travado não segura mais
  esse pedido;
- o menu do ícone e os atalhos também desistem no tique em que a configuração
  está ocupada, em vez de esperar a ação demorada terminar.

O `config.json` também passou a ser gravado num arquivo temporário e trocado de
uma vez, então desligar o programa no meio de um salvamento não deixa mais o
arquivo pela metade. O erro `JSON invalido` que aparecia no log depois de um
travamento vinha justamente de um arquivo cortado.

### Registro de diagnóstico

Da 0.7.1 em diante, quem precisa investigar por que a sobreposição das zonas não
apareceu pode ligar o registro detalhado. Feche o ZoneSnap, abra um terminal e
rode:

```
set ZONESNAP_DEBUG=1
"%LOCALAPPDATA%\Programs\ZoneSnap\zonesnap.exe"
```

A partir daí cada início e fim de arrasto, a leitura da tecla, o pedido de
mostrar a sobreposição e o resultado dele (com tamanho, posição e se a janela
ficou visível) vão para `%APPDATA%\ZoneSnap\zonesnap-debug.log`, com o horário em
milissegundos na frente de cada linha. Fechar o terminal não desliga o programa:
para voltar ao normal, feche o ZoneSnap e abra pelo atalho, sem a variável. O
arquivo só é escrito com essa variável ligada.

## Configuração

O arquivo é criado na primeira execução em `%APPDATA%\ZoneSnap\config.json`.
Editar com o programa aberto funciona: ele relê o arquivo a cada 2 segundos.

```json
{
  "layout": 0,
  "gap": 8,
  "show_overlay": true,
  "tecla": "ctrl",
  "jogo_largura": 2300,
  "layouts": [
    {
      "name": "Duas metades",
      "zones": [[0.0, 0.0, 0.5, 1.0], [0.5, 0.0, 0.5, 1.0]]
    }
  ],
  "jogos": [
    {
      "processo": "CivilizationV_DX11.exe",
      "nome": "Civilization V (DX11)",
      "largura": 2300,
      "altura": 1440,
      "x": 0,
      "y": 0,
      "vigiar": true,
      "borda": false,
      "alinhar_cliente": false,
      "nascimento": true,
      "preparar": "civ5"
    }
  ]
}
```

- `zones`: cada zona é `[x, y, largura, altura]` em fração da área útil do
  monitor, de 0 a 1. `[0, 0, 0.5, 1]` é a metade esquerda inteira.
- `gap`: fresta em pixels entre zonas, dividida meio a meio na divisa. Com `0`,
  as zonas se encostam e cada uma avança 1 px sobre a vizinha que começa
  exatamente onde ela termina. Esse 1 px existe porque o Windows desenha uma
  borda translúcida na janela encaixada e ela deixa o papel de parede aparecer:
  avançando, a borda cai sobre o conteúdo da vizinha em vez de virar uma linha
  colorida entre as duas janelas.
- `layout`: índice do layout em uso.
- `tecla`: tecla que libera o encaixe ao arrastar, entre `ctrl`, `shift`, `alt` e
  `nenhuma`. Ela é lida no momento em que você solta a janela, então apertar no
  meio do arrasto vale, e soltar antes de soltar a janela cancela o encaixe.
  `nenhuma` volta ao comportamento antigo, de encaixar em qualquer arrasto. Também
  aceita `control` e `controle` para `ctrl`, `none` e `sempre` para `nenhuma`.
- `show_overlay`: desenha as zonas na tela durante o arrasto.
- `jogo_largura`: largura padrão da faixa do jogo quando o perfil não define uma.
- `processo`: nome do executável, como aparece no Gerenciador de Tarefas.
- `vigiar`: reencaixa a janela quando ela sai do lugar.
- `borda`: mantém a moldura e a barra de título. Desligado, a janela fica sem
  moldura e ocupa a zona inteira. O tamanho do perfil é sempre o da janela, nos
  dois modos: medido no Civilization V, a mesma zona de 2300x1440 dá 2294x1411 de
  área de jogo com a barra ligada e 2300x1440 com ela desligada.
- `alinhar_cliente`: encaixa pelo cliente da janela em vez de pelo retângulo
  total, e desiste se o cliente não couber exatamente. É o plano B para jogo que
  mede o cursor contra o cliente do momento em que foi criado, quando o
  `nascimento` não pode ser usado.
- `nascimento`: chama o ajudante que injeta um gancho no processo do jogo no
  instante em que ele abre, para a janela nascer sem moldura e já no tamanho da
  zona. Só vale para jogo de 32 bits e só age em processo que aparece depois de o
  ZoneSnap subir. É o modo certo do Civilization V.
- `preparar`: receita de preparação. Hoje só `civ5`.

## Civilization V: por que ele precisa de um modo próprio

O Civilization V mede a posição do mouse contra a área de cliente que existia
quando a janela foi criada no Direct3D. Se você tira a moldura e redimensiona
depois, o jogo estica a imagem e os cliques passam a cair no lugar errado: o
mapa responde a um ponto deslocado do cursor. Isso não é bug do ZoneSnap nem do
AutoHotkey, é como o jogo foi escrito.

A receita que funciona tem três partes, e o ZoneSnap faz as três:

1. O jogo precisa **nascer** sem moldura e com a área de jogo do tamanho da
   zona. É o que o `nascimento: true` faz, e é o único jeito de não sobrar
   esticamento nenhum. A seção seguinte explica.
2. O `.ini` do jogo precisa estar com `FullScreen = 0`, `WindowResX = 2300` e
   `WindowResY = 1440` **antes** de abrir, porque é de lá que o jogo tira o
   tamanho que pede na criação da janela. O comando abaixo recusa rodar com o
   jogo aberto e guarda uma cópia com data antes de escrever:

```
zonesnap.exe --preparar-civ
```

3. O perfil precisa estar com `borda: false` e `alinhar_cliente: false`. Com o
   gancho a janela já nasce sem barra de título, então janela e área de jogo são
   o mesmo retângulo: medido com o jogo aberto, 2300x1440 dos dois lados contra
   2294x1411 de área de jogo quando a barra fica ligada. `alinhar_cliente: true`
   é o plano B, para quando o gancho não pode ser usado: ele prende pela área de
   jogo sem tocar no estilo, mas com a barra ligada não tem como dar certo,
   porque o Windows não deixa uma janela com barra passar de 1460 pixels de
   altura e os 29 pixels da barra saem da área de jogo.

### O nascimento sem moldura

Quem tira a moldura ou redimensiona depois que a janela existe paga duas contas:
o jogo já criou o dispositivo gráfico no tamanho antigo, então a imagem estica,
e a posição do mouse passa a ser convertida pelo tamanho errado. Medido no Civ V
numa zona de 2300x1440: fator 1,0206 na vertical, clique adiantado até 29 pixels
no pé da tela e uns 6 pixels na borda direita.

O `nascimento` resolve na origem. Com ele ligado, o ZoneSnap vigia processos
novos e, quando o jogo aparece, chama dois binários pequenos de 32 bits que vão
embutidos no programa:

* `nascimento.exe` acha o processo e injeta a DLL nas threads dele;
* `nascimento-hook.dll` instala um gancho de criação de janela (`WH_CBT`) que
  roda dentro do próprio `CreateWindowEx` do jogo: infla o tamanho pedido pelo
  tamanho da moldura e, no primeiro foco, tira a legenda e fixa a janela no
  tamanho da zona. Quando o `CreateWindowEx` devolve, a área de jogo já é a da
  zona, então o jogo mede certo e não há nada para esticar.

O jogo que já estava aberto quando o ZoneSnap subiu não é tocado: o ajudante só
age em processo que aparece depois. Feche o jogo e abra de novo para o gancho
valer. Na primeira abertura o registro ganha a linha `nascimento: ajudante
extraído em ...`, e a pasta `%APPDATA%\ZoneSnap\nascimento` guarda os dois logs,
que são a prova de que o gancho entrou:

```
nascimento.log        CivilizationV_DX11.exe nascimento: processo visto (pid 12345) em 31 ms de ajudante
nascimento.log        CivilizationV_DX11.exe nascimento: gancho cbt instalado (12 thread(s))
nascimento-hook.log   gancho: pedido 2347x1440 nasce com 2353x1469 (cliente cheio), estilo 0x12C80000
nascimento-hook.log   gancho: no foco, estilo 0x16C80000 virou 0x16000000, cliente 2347x1440
```

As duas primeiras linhas saem sempre que a injeção funciona; as duas últimas só
quando o jogo cria uma janela grande o bastante para o gancho agir (800x500 para
cima, com legenda, sem dono). Se nenhuma aparecer, o gancho não entrou, e
antivírus que bloqueia injeção de DLL é a causa mais comum. O fonte dos dois
binários e o comando que os gera estão em `assets/nascimento/fonte/`.

### A conferência do `.ini`

O `.ini` é a única peça dessa receita que mora fora do ZoneSnap, então ele é
vigiado. A cada 10 segundos, e de novo a cada atualização da interface, o
programa lê o `GraphicsSettingsDX11.ini`, compara `FullScreen`, `WindowResX` e
`WindowResY` com a largura e a altura do perfil e escreve no registro uma linha
por mudança de conclusão:

```
ini de Civilization V (DX11): ini em 2347x1440, mas o perfil pede 2300x1440.
Com o jogo aberto não dá para corrigir: ele regrava o arquivo ao sair.
```

No cartão do jogo a mesma frase aparece em dois estados. Quando o `.ini` combina
com o perfil, ela sai em tom apagado, com a régua neutra e sem botão. Quando
diverge, vira uma faixa âmbar com o problema em texto claro e o botão
`Corrigir o .ini` ao lado, que só habilita com o jogo fechado; com ele aberto o
botão fica apagado e a própria frase explica por quê (`ele regrava o arquivo ao
sair`). Se o `.ini` ainda não existe, a frase diz que falta abrir o jogo uma vez
em modo janela. A mesma conferência está no menu do ícone, em `Jogos` >
`Conferir o .ini do Civ V`, com o resultado numa caixa de aviso.

Pelo terminal, sem abrir a interface e sem tocar no arquivo:

```
zonesnap.exe --checar-ini
ini existe=true jogo_aberto=false fullscreen=0 janela=2300x1440 alvo=2300x1440 divergente=false pode_corrigir=false
```

O comando não sobe o programa nem briga com a instância que já está rodando,
então serve para diagnosticar com o jogo aberto.

Fluxo completo, do zero:

1. Feche o Civilization V.
2. Rode `zonesnap.exe --preparar-civ`.
3. Abra o jogo pelo Steam, em DirectX 11.
4. Com o jogo aberto, `Ctrl+Alt+Z` (ou o botão `Prender agora` na interface).

Se você mudar a largura da faixa no perfil, rode o passo 2 de novo: o `.ini`
precisa combinar com o perfil, senão o encaixe é recusado de propósito, para não
esticar a imagem.

## Modo vídeo

O navegador não tem um modo de vídeo que respeite uma zona: a tela cheia dele
(`F11`) cobre o monitor inteiro, e em janela comum as abas e a barra de endereço
continuam em cima. O atalho `Ctrl+Alt+V` resolve isso com o navegador em foco: o
ZoneSnap mede a distância entre a janela e a página renderizada dentro dela,
esconde a moldura e empurra a página para começar exatamente no topo da tela. O
vídeo ocupa a coluna da zona do pé ao teto, sem faixa de abas em cima e sem
mostrar a área de trabalho.

O mesmo comando tira de volta: a moldura, a posição e o tamanho voltam ao que
estavam. O menu do ícone tem o item `Esconder a moldura do navegador` e a seção
Jogos da interface tem o painel do modo vídeo, que mostra quantas janelas estão
sem moldura neste momento.

Detalhes que valem saber:

- Funciona com navegadores do Chromium: Opera, Chrome, Edge, Brave e Vivaldi. O
  alvo é o navegador em foco. Quando quem está em foco é a própria interface do
  ZoneSnap, o menu do ícone ou uma janela que não tem moldura para medir (um app
  Electron, por exemplo), o comando pega o navegador logo atrás dessa janela e,
  se não houver, o maior navegador aberto. É isso que faz o botão da interface
  acertar o navegador que você estava usando.
- Se nenhum navegador estiver aberto, o atalho não mexe em nada e explica o
  motivo.
- Se a janela já estiver em tela cheia do navegador (`F11`), o ZoneSnap não faz
  nada e pede para você apertar `F11` antes.
- Com o navegador em segundo plano, o comando o traz para a frente para poder
  medir a página; é o comportamento esperado, já que a intenção é ver o vídeo.
- Se o programa fechar de repente, a janela pode ficar sem moldura. O que ela era
  antes fica guardado em `%APPDATA%\ZoneSnap\video.estado`, então basta abrir o
  ZoneSnap de novo e usar o comando na mesma janela para a moldura voltar ao
  lugar. O encerramento normal pelo menu devolve sozinho e apaga esse arquivo.

## Iniciar com o Windows

O caminho curto é marcar `Iniciar o ZoneSnap junto com o Windows` no instalador.
Sem instalador, `Win+R`, digite `shell:startup` e ponha um atalho para
`zonesnap.exe` na pasta que abrir. Não precisa de tarefa agendada nem de
administrador.

## Onde ficam os arquivos

| O que | Onde |
|---|---|
| Programa instalado | `%LOCALAPPDATA%\Programs\ZoneSnap` |
| Configuração | `%APPDATA%\ZoneSnap\config.json` |
| Registro | `%APPDATA%\ZoneSnap\zonesnap.log` |
| Token e porta da interface | `%APPDATA%\ZoneSnap\ui.token`, `ui.port` |
| Cache do WebView2 da janela | `%LOCALAPPDATA%\ZoneSnap\webview` |
| Ajudante do nascimento, seu log e o log do gancho | `%APPDATA%\ZoneSnap\nascimento` |
| `.ini` do Civ V | `Documents\My Games\Sid Meier's Civilization 5\GraphicsSettingsDX11.ini` |

A pasta de documentos é resolvida pelo Windows, então funciona com OneDrive e com
o nome traduzido (`Documentos`).

## Privacidade

O ZoneSnap não tem telemetria e não manda nada para fora. A interface é uma página
servida por ele mesmo em `127.0.0.1`, com o token de `%APPDATA%\ZoneSnap\ui.token`
no cabeçalho, e só esta máquina a alcança. Não há conta, cadastro, cobrança nem
e-mail.

O que ele grava fica no seu computador: o `config.json` com os seus ajustes, o
`zonesnap.log` com o que o programa fez e os arquivos de estado. O log registra o
processo alvo (`CivilizationV_DX11.exe`, por exemplo), o layout iniciado, os
atalhos registrados e o endereço da interface com o token. É isso que a vigilância
usa para reconhecer o jogo; nada disso sai da máquina.

A única conexão que pode existir sem você pedir é a do WebView2, o runtime do Edge
que desenha a janela: ele tem atualização e diagnóstico próprios, fora do controle
do ZoneSnap.

Para apagar tudo, saia do programa e apague `%APPDATA%\ZoneSnap` e
`%LOCALAPPDATA%\ZoneSnap`. O desinstalador faz isso para você quando você responde
`Sim` à pergunta final.


## Limites conhecidos

- Só Windows 10 e 11, x64. Usa API do Windows direto, sem camada de
  compatibilidade.
- Uma instância por vez, garantida por mutex.
- Monitor virtual de streaming (Sunshine, Moonlight, VDD) é ignorado de
  propósito: encaixar janela num monitor que não existe fisicamente faz o jogo
  sumir da tela.
- Janela de jogo que ignora `SetWindowPos` não tem como ser encaixada. O
  ZoneSnap tenta três vezes, desiste e escreve o motivo no log.
- Jogos em tela cheia exclusiva não são afetados: eles não são janelas comuns.
  Use janela sem borda.
- O gancho do `nascimento` só entra em programa de 32 bits, porque o ajudante é
  de 32 bits para caber no Civilization V. Antivírus que bloqueia injeção de DLL
  derruba o gancho em silêncio, e o log do ajudante mostra até onde ele foi.
- O gancho age na criação da janela, então não conserta um jogo que já estava
  aberto: feche e abra de novo depois de ligar `nascimento` no perfil.
- Os atalhos são globais. Se outro programa já usa a combinação, o ZoneSnap cai
  para a variante com `Shift`; se as duas estiverem ocupadas, ele avisa no log e
  segue sem aquele atalho.
- A interface é uma página só, embutida no executável. Não tem autenticação de
  usuário, só o token local descrito acima.

## Comparação com o PowerToys FancyZones

| | ZoneSnap | FancyZones |
|---|---|---|
| Zonas por layout | sim, em JSON | sim, no editor |
| Encaixe ao arrastar | com a tecla apertada, `Ctrl` por padrão | com a tecla apertada, `Shift` por padrão |
| Encaixe por atalho numerado | sim | sim |
| Prender jogo num tamanho fixo com vigilância | sim | não |
| Janela do jogo nascer sem moldura, no tamanho da zona | sim, para jogo de 32 bits | não |
| Encaixe pelo cliente da janela (Civ V) | sim | não |
| Regravar o `.ini` do jogo | sim | não |
| Modo vídeo (navegador sem moldura dentro da zona) | sim | não |
| Instalação | instalador próprio de 2,4 MB, opcional, ou um `.exe` solto | instalador do PowerToys |
| Customização do código | Rust, MIT | C++, MIT |

## Ícone

O ícone é desenhado em código, em `examples/icone.rs`, e gravado em
`res/zonesnap.ico` com oito tamanhos, de 16 a 256 px. O desenho é refeito em cada
tamanho em vez de reduzir uma imagem grande: assim o de 16 px, que é o da
bandeja, sai com contorno de 1 px em vez de borrado.

```
cargo run --release --example icone
```

O `build.rs` embute esse `.ico` no executável com o `rc.exe` do Windows SDK, e é
isso que faz o Explorer, a barra de tarefas e o Alt+Tab mostrarem o ícone do
ZoneSnap em vez do genérico. A bandeja pede o tamanho pequeno da métrica do
sistema e a janela pede o grande, ambos do mesmo recurso. Máquina sem o SDK
compila igual, o programa cai no ícone genérico e o `cargo` só avisa.

Para conferir o desenho sem instalar nada:

```
cargo run --release --example icone -- --previa
```

Isso grava `target/previa-icone.png` com os tamanhos pequenos ampliados quatro
vezes e os tamanhos reais embaixo, sobre o cinza do Windows e sobre o azul da
barra de tarefas.

## Recompilar

Precisa de Rust estável e Node 20 ou mais novo.

```
cd ui
pnpm install
pnpm build
cd ..
cargo build --release
```

O `cargo` embute `ui/dist/index.html` no executável com `include_str!`, então a
interface precisa ser gerada antes. Se o `cargo` reclamar que não achou
`../ui/dist/index.html`, é isso que faltou.

O resultado é `target\release\zonesnap.exe`, um arquivo só, de cerca de 1,5 MB
(1,45 MB, com o ícone e o ajudante do nascimento embutidos).

Para gerar o instalador e os arquivos da release, com o
[Inno Setup 6](https://jrsoftware.org/isinfo.php) instalado:

```
powershell.exe -NoProfile -ExecutionPolicy Bypass -File installer\gerar.ps1
```

Ele compila, lê a versão do `Cargo.toml`, chama o `ISCC` e grava em `dist\` o
`zonesnap-<versão>-setup.exe`, o `zonesnap-<versão>-portatil.zip` e o
`SHA256SUMS.txt`. Para publicar os três numa release:

```
gh release create v<versão> dist/*.exe dist/*.zip dist/SHA256SUMS.txt --title "ZoneSnap <versão>" --notes-file <arquivo>
```

### Assinatura do executável

Sem certificado o build sai sem selo, como sempre. Com um certificado Authenticode
instalado na máquina (o selo que o Windows usa para saber quem publicou o
arquivo), o `gerar.ps1` assina o exe, o instalador e o desinstalador:

```
powershell.exe -NoProfile -ExecutionPolicy Bypass -File installer\gerar.ps1 -Thumbprint <thumbprint>
```

O thumbprint sai de `Get-ChildItem Cert:\CurrentUser\My` e também pode vir na
variável `ZONESNAP_THUMBPRINT`. O `signtool.exe` do Windows SDK precisa estar
instalado, e o script o procura sozinho. O carimbo de tempo (timestamp) é o da
DigiCert, então as releases antigas continuam válidas depois que o certificado
vence.

O Inno Setup 6 não tem seção `[SignTools]`: o `gerar.ps1` passa a ferramenta por
`-s` na linha de comando do `ISCC` e liga o bloco `#ifdef Assinar` do
`installer\zonesnap.iss`, que assina o desinstalador também
(`SignedUninstaller=yes`), o que faz o instalador recusar um desinstalador
adulterado.

Para assinar sem certificado próprio, existe o workflow
`.github/workflows/build.yml`, que compila no GitHub Actions e, quando o
repositório tem o segredo `SIGNPATH_API_TOKEN` e a variável
`SIGNPATH_ORGANIZATION_ID`, manda o exe e o instalador para o
[SignPath](https://signpath.org) assinar. Sem esses dois, o workflow roda igual,
sem assinar, e publica os arquivos como artefato do run: ele não cria release,
quem publica é o mantenedor.

```
gh workflow run build.yml
```


## Licença

MIT. Os componentes de interface vieram do [shadcn/ui](https://github.com/shadcn-ui/ui),
também MIT, e mantêm o aviso de copyright nos arquivos. A lista completa de
componentes de terceiros e suas licenças está em [THIRD-PARTY.md](THIRD-PARTY.md).
