# Rabisco Run — Rabisco Run

## 1. Identificação

| Campo         | Informação                                       |
| ------------- | ------------------------------------------------ |
| Nome do jogo  | Rabisco Run                                      |
| Nome do grupo | Rabisco Run                                      |
| UC            | Usabilidade, desenvolvimento web, mobile e jogos |
| Professor     | Elzo Brito dos Santos Filho                      |

| Integrante | Nome completo                    | RA        |
| ---------- | -------------------------------- | --------- |
| 1          | Gabriel Gomes Sales              | 823120040 |
| 2          | Gustavo Guimarães Lins de Araújo | 824132497 |
| 3          | Mauricio dos Santos Silva        | 824214507 |
| 4          | Nicolas Galvão                   | 824117735 |
| 5          | Ricardo Costa Palmeira Santana   | 82427561  |

## 2. Descrição e história

Rabisco Run é um jogo de plataforma 2D de sobrevivência com visual de papel e lápis.
O jogador controla um personagem desenhado em um caderno e avança por plataformas geradas durante a partida.
Uma borracha gigante persegue o personagem, enquanto buracos, espinhos e inimigos dificultam a fuga.
O objetivo é sobreviver, coletar moedas, usar poderes e superar o próprio recorde em uma fase infinita.

### Premissa, conflito e desfecho

- **Personagem e cenário:** um pequeno personagem de rabisco em um mundo de folhas, desenhos e plataformas.
- **Objetivo:** continuar avançando e evitar ser apagado pela borracha.
- **Conflito:** a perseguição obriga o jogador a se movimentar, enquanto os obstáculos exigem saltos e dash bem calculados.
- **Desfecho atual:** a derrota encerra a tentativa e mostra distância, moedas, inimigos derrotados, pontuação e recorde. É possível tentar novamente ou voltar ao menu.

A identidade do jogo combina cenário de caderno, arte procedural, borracha perseguidora, poderes e melhorias permanentes. O gênero é conhecido, mas essa combinação define a proposta do projeto.

## 3. Como rodar

**Pré-requisitos:** computador com Windows 64 bits, teclado, mouse e saída de áudio. O executável inclui o runtime necessário; não exige Python nem instalação do Unity Editor.

1. Extraia o pacote completo para uma pasta local.
2. Mantenha `My project.exe`, `My project_Data/`, `UnityPlayer.dll`, `MonoBleedingEdge/` e os demais arquivos distribuídos juntos, com a estrutura original.
3. Abra `My project.exe` com duplo clique
4. No menu, clique em **JOGAR** ou pressione `Enter`.

Não mova somente o `.exe`: ele depende dos arquivos que o acompanham. Para encerrar a janela, use o comando de fechar do Windows ou `Alt + F4`.

**Dependências e reprodução:** esta pasta contém scripts e uma build, mas não contém o projeto Unity completo nem `Packages/manifest.json`, `Packages/packages-lock.json` e `ProjectSettings/ProjectVersion.txt`.

### Verificação em outro computador

O jogo foi testado em outro computador e tudo funcionou corretamente.

## 4. Controles

| Tecla ou comando              | Contexto                            | Ação                                                              |
| ----------------------------- | ----------------------------------- | ----------------------------------------------------------------- |
| `A` / `D` ou `←` / `→`        | Partida                             | Mover para a esquerda/direita                                     |
| `W`, `Espaço` ou `↑`          | Partida                             | Pular; segurar aumenta a altura e soltar antecipa a queda         |
| Tecla de pulo novamente no ar | Com Asas de Papel                   | Executar pulo duplo                                               |
| `Shift` esquerdo ou direito   | Partida                             | Dash com invulnerabilidade temporária; elimina inimigos atingidos |
| `Esc` ou `P`                  | Partida/pausa                       | Pausar ou continuar                                               |
| `Enter` ou `Espaço`           | Menu                                | Iniciar partida                                                   |
| `S`                           | Menu ou fim de jogo                 | Abrir loja                                                        |
| `R`, `Enter` ou `Espaço`      | Fim de jogo                         | Jogar novamente                                                   |
| `Esc` ou `P`                  | Fim de jogo                         | Voltar ao menu                                                    |
| `Esc` ou `P`                  | Loja                                | Voltar à tela anterior                                            |
| Clique esquerdo               | Menus                               | Acionar botões, comprar melhorias, continuar ou voltar ao menu    |
| `F9`                          | Somente Editor ou development build | Adicionar 500 moedas para teste                                   |

Os atalhos de fim de jogo são liberados após aproximadamente 0,9 segundo, evitando reinício acidental. `R` não reinicia durante a partida: nessa situação, pause, clique em **MENU** e inicie outra tentativa.

## 5. Regras e progresso

### Objetivo e derrota

O jogo é infinito e não possui uma condição de vitória final. O desafio é superar o recorde; cada tentativa termina em derrota quando o personagem:

- cai abaixo do limite inferior acompanhado pela câmera;
- é alcançado pela borracha;
- recebe um golpe de espinho ou inimigo sem escudo ou invulnerabilidade ativa.

Um escudo absorve um golpe e concede breve invulnerabilidade. **Escudo e dash não impedem a derrota por queda ou pela borracha.** Inimigos podem ser eliminados ao pisar sobre eles ou atravessá-los com dash.

### Pontuação e moedas

| Ação                                                                     | Pontuação base                                       |
| ------------------------------------------------------------------------ | ---------------------------------------------------- |
| Avançar para a direita além da maior distância já alcançada na tentativa | 1 ponto por unidade de distância, exibida como metro |
| Coletar moeda                                                            | 10 pontos                                            |
| Derrotar inimigo                                                         | 50 pontos                                            |

O total soma os pontos de distância, moedas e inimigos. Voltar e percorrer novamente um trecho não gera novos pontos de distância. A **Estrela x2** dobra os pontos obtidos enquanto estiver ativa. **Moedas Valiosas** aumenta os pontos por moeda e a quantidade creditada na carteira ao fim da partida; a estrela não dobra essa carteira.

O HUD mostra pontos, distância, moedas coletadas, escudos, duração de poderes e recarga do dash. Ao morrer, as moedas da tentativa são creditadas e o recorde é atualizado. Voltar ao menu pela pausa abandona a tentativa sem passar por esse fechamento de resultados.

### Dificuldade e poderes

A dificuldade da geração aumenta com a distância, com referência de dificuldade máxima em 500 metros. A borracha acelera com o tempo. Os limites dos saltos orientam os vãos e desníveis gerados.

| Poder         | Efeito                                        | Duração base          |
| ------------- | --------------------------------------------- | --------------------- |
| Escudo        | Absorve um golpe; acumula até três            | Até consumir o escudo |
| Asas de Papel | Permite pulo duplo                            | 12 segundos           |
| Ímã           | Atrai moedas próximas                         | 12 segundos           |
| Estrela x2    | Dobra os pontos obtidos                       | 10 segundos           |
| Turbo         | Reduz a espera entre dashes para 0,25 segundo | 8 segundos            |

### Loja e persistência

As moedas compram **Poderes Duradouros**, **Sorte de Papel**, **Ímã Forte**, **Recarga do Dash**, **Moedas Valiosas** e **Escudo Inicial**. As melhorias têm níveis e custo crescente. Recorde, saldo de moedas e níveis são salvos localmente por `PlayerPrefs`, em `Upgrades.cs`, e persistem entre sessões. Não há conta online nem sincronização entre computadores.

## 6. Divisão de tarefas

| Integrante | Responsabilidade sugerida     |
| ---------- | ----------------------------- |
| Gustavo    | Sprites e Audios              |
| Gabriel    | Power Ups e Buffs permanentes |
| Nicolas    | Código do jogo                |
| Ricardo    | Testes e correção de bugs     |
| Mauricio   | Mecanicas do jogo             |
| Gustavo    | Documentação e organização    |

## 7. Créditos e autoria dos recursos

Não foram utilizados recursos externos de terceiros no desenvolvimento do jogo.

| Recurso/arquivo                                                             | Autor ou origem          | Fonte                                                      | Licença/situação              |
| --------------------------------------------------------------------------- | ------------------------ | ---------------------------------------------------------- | ----------------------------- |
| Sprites, ícones e texturas procedurais                                      | Grupo                    | `Scripts/SketchArt.cs`, `Scripts/SketchCanvas.cs`          | Produção do projeto           |
| Fundo de caderno e animação dos desenhos                                    | Grupo                    | `Scripts/SketchBackground.cs`, `Scripts/SketchRenderer.cs` | Produção do projeto           |
| Efeitos de pulo, moeda, inimigo, dano/derrota, poder, dash, compra e clique | Grupo                    | `Scripts/Sfx.cs`                                           | Síntese procedural no projeto |
| Fonte padrão e estilos-base de IMGUI                                        | Recurso interno do Unity | `GUI.skin`, utilizado em `Scripts/GameUI.cs`               | Recurso da engine             |

## 8. Tecnologia e organização

| Tecnologia                               | Uso                                                                |
| ---------------------------------------- | ------------------------------------------------------------------ |
| C#                                       | Lógica, regras, geração de mundo, interface e recursos procedurais |
| Unity 6                                  | Execução, renderização, física 2D, áudio e distribuição            |
| `UnityEngine` e bibliotecas padrão de C# | APIs usadas pelos scripts                                          |
| IMGUI (`OnGUI`)                          | Menu, HUD, pausa, loja e fim de jogo                               |
| Input System ou entrada legada           | Leitura de teclado em `GameInput.cs`                               |
| `AudioSource` e `AudioClip`              | Reprodução e geração de efeitos sonoros                            |
| `PlayerPrefs`                            | Recorde, moedas e melhorias persistentes                           |

**Justificativa técnica para Unity em vez de pygame:** a engine fornece física 2D, câmera, áudio e ferramentas de geração de executável integradas, adequadas ao jogo de plataforma e à arte procedural. O código separa responsabilidades em scripts e usa o ciclo do Unity para entrada, atualização e desenho. Os estados explícitos são menu, partida, pausa, fim de jogo e loja. A escolha mantém a possibilidade de inspecionar e explicar a lógica em C#.

### Estrutura do pacote atual

```text
RabiscoRun/
├── README.md                # Documentação da A3
├── u.md                     # Documento anterior do projeto
├── Scripts/                 # Código-fonte C#
├── My project.exe           # Executável Windows
├── My project_Data/         # Dados e bibliotecas da build
├── MonoBleedingEdge/        # Runtime distribuído com a build
├── D3D12/                   # Componentes gráficos da build
└── ...                      # DLLs e demais arquivos da distribuição
```

`GameConfig.cs` centraliza os parâmetros; `GameManager.cs` controla estados e pontuação; `PlayerController.cs` cuida do personagem; `LevelGenerator.cs` gera o cenário; `GameUI.cs` desenha a interface. Os demais scripts separam câmera, inimigos, itens, poderes, áudio e arte.

Não existem `assets/img/` e `assets/sons/` porque os recursos visuais e sonoros são gerados pelos scripts.

## 9. Declaração de uso de IA

Durante o desenvolvimento do jogo, usamos inteligência artificial (GPT da OpenAI) para auxiliar no desenvolvimento do código e auxiliar na identificação e correção de bugs.

## 10. Capturas de tela

### Tela inicial

![Tela inicial do Rabisco Run](prints/menu.png)

### Partida

![Partida do Rabisco Run](prints/ingame.png)

### Fim de jogo

![Tela de fim de jogo do Rabisco Run](prints/gameover.png)
