# Interface CodeStory

A cena editável é `Assets/Scenes/MVP.unity`. O layout usa Canvas com referência 1600×900, divisão aproximada 60/40, console restrito à esquerda e cartões de história à direita. O console e os objetivos aceitam rolagem. Executar desabilita durante a execução; o botão de próxima fase continua ligado ao GameManager existente.

`StoryPresentation` altera título, progresso e cor da coluna conforme a fase. O sprite `childhood` é opcional, para uma arte futura; por enquanto o cenário inicial é reutilizado. Existem duas fases implementadas. Limpar e Dica foram implementados na segunda revisao: Limpar esvazia apenas o editor; Dica mostra orientacao especifica da fase no console, sem modificar o codigo. Nao foram adicionados controles ficticios de audio/configuracoes.

## Ferramentas do editor

- `CodeStory > Aplicar layout aprovado`: reaplica a composição em MVP salva e fora do Play. Reaplicar redefine o código inicial e textos de apresentação. Preserva as referências dos controladores existentes.
- `CodeStory > Validar layout e gerar prévias`: renderiza 1600×900, 1280×720 e 1024×768 em `Temp/CodeStoryValidation`.
- `CodeStory > Testar Python e progressão (Play)`: entra em Play, testa o caminho real por botões e controladores, escreve `play-tests.txt` no mesmo diretório e sai do Play. Requer MVP salva e Python disponível no PATH.

Os arquivos de requisição em Temp são apenas gatilhos locais de uso único para a montagem desta implementação. Não são distribuídos com o projeto.

## Arte

Arquivo: `Assets/Art/Story/nursery-approved.png`. Gerado com a ferramenta integrada ImageGen, importado como sprite com filtro Point e sem compressão. Textos, molduras e botões são objetos Unity, não uma imagem de interface.

Prompt final utilizado:

> Use case: illustration-story. Create a production game background for CodeStory, a children's programming narrative game. Landscape 3:2 composition, beautiful crisp pixel art, cozy nursery with lavender striped walls, cream and peach furniture, pale blue and mint accents. A happy baby with a tiny brown hair curl in a blue onesie sits centered on a soft oval rug, crib and teddy bear to the left, toy blocks and a rocking horse to the right, warm sunny window, smiling sun, star mobile and fluffy clouds. Match the cozy nursery aesthetic of the reference concept in this conversation. Only the nursery illustration filling the entire image. No UI, borders, text, letters, numbers, logos or watermarks. Visible square pixel clusters, restrained shading, charming polished game art. Baby fully visible with breathing room.

## Verificações

- Compilação C# externa com referências do Unity 6000.6.0f1: passou.
- Wrapper Python 3.11.9: passou em saída UTF-8, inteiro, string em quantidade, SyntaxError e NameError.
- `escrever(...)` gera NameError; cena inicial foi preparada para `print(...)`. Não há evidência suficiente para atribuir o erro histórico a essa causa.
- Compilação no próprio Unity: passou.
- Teste automatizado em Play usando TMP_InputField e Button.onClick: passou em saída acentuada, texto literal com tags, bloqueio/desbloqueio de Executar, erro de sintaxe, avanço para fase 2, avaliação de quantidade inteira e fechamento de conclusão.
- Prévias renderizadas pelo Unity e inspecionadas em 1600×900, 1280×720 e 1024×768: sem sobreposição dos painéis nem cortes nos textos iniciais. Em 4:3 a ilustracao mantem a proporcao com recorte lateral centralizado, mantendo o bebe visivel.
- O teste automatizado saiu do Play ao terminar. Não foi feito um build executável nem teste manual de digitação/rolagem por mouse, pois a automação da janela apresentou timeouts.
- O erro Python relatado na conversa anterior não foi reproduzido com print() válido; não foi alterado o PythonRunner nem o wrapper.

## Refinamento após comparação visual

A marca usa Press Start 2P; titulos usam VT323; codigo, console e corpo usam IBM Plex Mono Medium. Fontes baixadas do repositório oficial google/fonts; licenças OFL incluídas em Assets/Art/Fonts. O realce de Python é uma camada visual separada: o campo mantém código literal, inclusive textos com sinais < e >.

Prompt final da arte refinada, usando a imagem aprovada como referência (ImageGen integrado):

> Precise asset extraction from the attached approved game concept. Recreate ONLY the nursery illustration located in the upper right story panel as a standalone landscape 3:2 background asset. Preserve its exact charming crisp detailed pixel-art aesthetic, rich warm peach sunlight, purple striped nursery walls, teddy and crib on the left, big happy laughing baby with arms raised in a blue onesie near the center foreground, toy blocks and rocking horse right, smiling sunny window. Baby should be prominent exactly like the reference, not small. Full illustration bleed to all edges. Remove all interface framing, labels, buttons, text and borders. Do not redesign the art, match the approved illustration as closely as possible.

## Revisao de enquadramento e acabamento

- Divisao 58,5/41,5, margens consistentes e barra de titulo sem caixa externa.
- Molduras geometricas `PixelFrame`, com cantos em degraus, borda interna clara e cores especificas para narrador/objetivo.
- Icones `PixelIcon` desenhados na mesma grade, agrupados nos cabecalhos, botoes e rodapes. Sem objetos decorativos soltos entre paineis.
- `CodeLineNumbers` acompanha linhas reais e continuacoes de quebra visual; fonte e deslocamento vertical seguem o campo de codigo.
- `StoryArtwork` faz recorte UV proporcional, sem esticar o cenario.
- Textos fixos da interface/narrativa sem acentos. A entrada e a saida Python continuam aceitando Unicode e nao sofrem transliteracao.
- Exemplo de codigo separado no cartao do objetivo e atualizado para a fase 2.
- Fontes novas redistribuidas sob OFL, com licencas em Assets/Art/Fonts.

Validacao desta revisao: compilacao no Unity concluida; testes de Play passaram para gutter com 30 linhas, Limpar, Dica, Python Unicode, bloqueio de execucao, erro de sintaxe, fase 2 e conclusao. Previas inspecionadas novamente em 1600x900, 1280x720 e 1024x768.

Ajuste das bordas: removidos adornos escuros dos cantos e sombra deslocada; contorno continuo mais suave com recortes consistentes. Compilacao aprovada e previas 1280x720 e 1024x768 inspecionadas. Sem remontar ou salvar a cena nesta correcao.

## Primeiras palavras da Lia

Na fase 1, o editor inicia apenas com o comentario de convite e uma linha vazia, sem print preenchido. O exemplo no objetivo e a Dica continuam disponiveis como apoio.

Apos saida valida, SceneController mostra a narracao fixa "Lia disse suas primeiras palavras!" e a saida literal do Python no balao sobre a cabeca da Lia. O console conserva a saida completa. O balao usa ajuste de fonte e reticencias para saidas que excedam seu espaco; as regras de avaliacao existentes continuam iguais. A cada tentativa ele e ocultado, evitando fala antiga em erro/saida vazia. Ao mudar de fase ele tambem desaparece; a apresentacao da fase 2 permanece a anterior.

Testes de Play incluem codigo inicial sem print, balao inicialmente oculto, comentario sem saida sem celebracao, separacao entre narrador e fala com acentos, erro sem balao antigo e passagem para fase 2 sem o balao.

Fase 1: o wrapper valida a arvore Python antes de executar. Aceita apenas chamadas diretas de print com argumentos literais (e sep/end literais), comentarios e linhas vazias. Outros comandos retornam FASE1_APENAS_PRINT, exibido no console e narrador como algo que Lia ainda nao aprendeu. Fase 2 permanece sem esta restricao. Validacao: 5 testes Python passaram (13 casos de comandos bloqueados); compilacao C# sem erros. O teste Play foi ampliado, mas nao executado nesta alteracao.


## Arte da fase 3

A ilustração `Assets/Art/Story/picnic-apples.png` foi gerada com a ferramenta integrada ImageGen usando a imagem da infância da Lia como referência.

> Use case: illustration-story. Create the next scene for the original CodeStory game by reimagining this reference as an outdoor picnic. Keep Lia’s recognizable brown forehead curl, rosy cheeks, smiling face, and blue sweater with a small bear on it. Show Lia sitting on a blue-and-cream checkered picnic blanket, organizing red apples between two small wicker baskets, in a sunny park under a leafy apple tree. Match the reference’s crisp pixel-art clusters, warm golden sunlight, approachable children's storybook proportions, and soft lavender shadows. Landscape 3:2, full bleed. Place Lia near the horizontal center with her head, hands, apples, and baskets in the central 70%, so they remain visible when cropped. Keep the upper left quiet with blue sky so the game can overlay a speech bubble. Draw the baskets naturally without emphasizing a count of visible apples. No letters, numbers, overlays, frames, logos or watermark.

## Menu principal (dezembro de 2026)

Abra Assets/Scenes/Menu.unity e aperte Play. Menu e a primeira cena habilitada em EditorBuildSettings; MVP continua disponivel para testar as fases diretamente.

O controlador MainMenuController constroi os botoes sobre a arte aprovada, preservando a proporcao 16:9 com margens em telas diferentes. Jogar abre a selecao de capitulos; escolher Lia carrega MVP. Opcoes abre as configuracoes compartilhadas com o jogo; Creditos mostra equipe, arte e fontes; Sair encerra o aplicativo (ou Play no editor). Escape fecha os paineis do menu ou retorna da selecao de capitulos.

Arte: Assets/Art/Menu/menu-background.png. Gerada com a ferramenta integrada de imagens a partir da proposta aprovada. Instrucao usada: remover apenas os quatro botoes e seus textos, preenchendo com a parede lavanda, mantendo titulo codeStory, mobiliario, cores, iluminacao, pixel art e enquadramento.

Validacao: scripts runtime e editor compilados sem erros usando as referencias do Unity instalado. A verificacao visual pode ser executada em CodeStory > Validar menu e gerar previas; resultados em Temp/MenuPreviews. Ainda e necessario conferir Jogar, Opcoes e Sair no Play apos a importacao.

Menu animado: todos os botoes principais usam creme. MenuButtonHover aumenta a escala para 1.04 em aproximadamente 0.13 s quando o mouse entra e retorna ao sair; botoes desabilitados nao expandem e o estado e reiniciado ao fechar paineis. MenuTitleFloat desloca apenas o titulo em +/-5 pixels, ciclo de 4 segundos, usando tempo independente da escala de tempo.

Camadas separadas em Assets/Art/Menu/Resources/CodeStoryMenu: background.png (sem titulo) e title.png (RGBA transparente). Criadas pela ferramenta integrada de imagens com as instrucoes de remover somente o titulo da parede e extrair codeStory preservando letras, cores e sombra em fundo transparente. A arte original permanece preservada. Nenhuma cena existente foi modificada neste ajuste.

Validacao deste ajuste: compilacao C# sem erros; transparencia do titulo confirmada (alpha 0..255). Movimento e hover ainda precisam ser conferidos no Play apos a importacao.

Configuracoes compartilhadas: o painel original da MVP foi extraido, preservando seus 13 objetos e 59 registros serializados, para Assets/Resources/UI/SettingsPanel.prefab. Menu e jogo agora instanciam esse mesmo prefab por SharedSettingsPanel. O controlador das fases continua bloqueando Sair durante a execucao de Python. Opcoes no menu usa o painel original com Idioma do jogo, Portugues, Fechar e Sair do jogo; a antiga opcao exclusiva de tela cheia do menu foi removida. A musica pertence a cena e nao e reiniciada ao abrir ou fechar o painel. A barra de volume ainda nao foi implementada.

Verificacoes: compilacao C# sem erros; referencias internas da extracao conferidas (sem referencias a objetos externos da cena). Ainda falta conferir os cliques no Play apos importar o prefab.

Volume compartilhado: SettingsVolumeControl adiciona ao painel original a barra de musica (0..100%), icone pixelado de alto-falante/mudo e porcentagem. O painel foi ampliado em altura para manter espaco entre idioma, volume e botoes. BackgroundMusic aplica o valor salvo a cada nova faixa e atualiza a fonte atual em tempo real. PlayerPrefs grava CodeStory.MusicVolume; a persistencia em disco ocorre ao fechar o painel, pausar o aplicativo ou sair, evitando gravacoes em disco durante cada movimento do slider. A navegacao por teclado permite subir dos botoes para o slider, usar as setas e voltar para Fechar. Compilacao C# aprovada; falta verificacao visual e auditiva no Play.

Selecao de capitulos: Jogar abre tres cards. Lia inicia MVP com as fases existentes; os outros dois mostram cadeado e estatica discreta, sem acao. Voltar/Escape restaura o menu. A musica do menu continua na selecao e para somente ao escolher Lia. Estatica procedural 48x64 a 8 atualizacoes/s; textura liberada ao destruir a tela.
Retrato aprovado: Assets/Art/Menu/Resources/CodeStoryMenu/lia-portrait.png. Segunda versao criada com ImageGen integrado. Prompt da revisao: reduzir somente as orelhas, torna-las naturais e parcialmente cobertas pelo cabelo, preservando identidade, roupa, pose, fundo, cores e estilo.
Validacao: runtime e editor compilados com referencias Unity; hash do retrato identico ao aprovado. Validador de previas ampliado para verificar os dois cards bloqueados, retrato carregado e retorno ao menu. Esse validador e o fluxo em Play ainda nao foram executados nesta alteracao.
