# Prioridades de 01/01 · Spark Mandrill, Crystal Snail e veículos

Atualização de [B321–B323 e B238–B243](field-reports-2026-12-29.md).
As verificações de CPU usam os recursos locais. A reprodução automatizada
do motor permanece muda. O [índice](indice-2027-01-01.md) mantém as demais
pendências, inclusive a associação entre B68 e B240.

## Spark Mandrill

Os [dois cenários](b321-mandrill-planes.md) e o [estudo da versão anterior](b321-mandrill-profile.md)
separam a programação da entrada, os tiros e a derrota. No pacote da
fase 6, ponto 2, os três testes novos falharam antes das mudanças.
O controle da derrota no perfil estrito já passava.

* **B321.** Antes, a primeira amostra RGB (0, 248, 128) no cenário ficava
  inalterada, enquanto o efeito global tendia a branco. A rotina agora
  subtrai oito unidades por nível com saturação em zero, preservando alfa.
  A cena usa fundo preto. O corpo não aparece na seleção da pose em t60.
  Os pulsos começam em t61, t100 e t140. O efeito inclui o corpo em t180
  e chega a zero em t211. Os 32 níveis de teste por atualização conferem
  nos dois planos e no chefe até t212. O teste verifica também que o
  controle de tela inteira não altera as cores. Conferir os pixels finais
  em ambos os encontros e a compilação dos shaders de Direct3D 9.
* **B322.** A montagem usa uma terceira linha de cores em OBJ 6.
  A exportação e o teste de origem cobrem os 96 bytes a partir de
  $85:C840. O teste observa os dois disparos naturais por 120 atualizações.
  A linha do gelo continua separada. Conferir a composição com o corpo
  durante a descarga e ao virar nos cantos.
* **B323.** No perfil X1 comum o segundo passo após o impacto mantinha
  a imagem 3 em vez da 4. A animação do corpo agora avança também nesse
  perfil. A física de X e o tipo de explosão continuam seguindo a escolha
  do jogador. Os testes injetam o dano pendente após a apresentação e
  comparam a pose e a visibilidade em u0–375. Os dois perfis estabilizam
  na imagem 5 em u16 e deixam de desenhar o corpo em u374. Repetir na
  revanche com o disparo efetivo do jogador.

## Cristais e veículos

* **B238 em aberto.** Medir $08:C624 e a sequência de suporte na rampa
  de Snail, com dash e Speed Burner carregado nos dois sentidos. Separar
  a velocidade própria, o deslizamento e a última amostra apoiada antes
  de alterar `PlayerTerrainMotion`.
* **B239.** O bloqueio de movimento do piloto também bloqueava os botões
  de troca. Os testes falhavam mantendo a primeira arma. A Ride Armor
  de X1 e a Rabbit autorizam os ombros com o piloto ainda oculto e travado.
  Verificamos uma troca por pressão, o retorno ao Buster com os dois botões,
  a direção contrária e a arma ao sair. A Ride Chaser e os veículos de X3
  conservam a regra anterior. Repetir a seleção pelo menu e comparar
  o indicador, o traje e o comportamento do original.
* **B240 e B68.** O último desenho usava a paleta do casco nas duas
  direções. A Rabbit agora desenha o piloto por último. A [referência](b68-rabbit-cockpit.md)
  tem 241 pixels do piloto básico e 256 com todas as peças, dos quais
  118 disputados com a máquina. Os testes em memória conferem a ordem.
  A suíte de vídeo atualizada ainda precisa rodar em Windows, inclusive
  embarque, salto, soco e saída.
* **B241 em aberto.** Identificar o trecho horizontal de cristal da fase
  6 e rastrear o primeiro apoio da Rabbit, a alteração dos blocos e a
  emissão de detritos. Comparar com X a pé e os blocos sólidos vizinhos.
* **B242 em teste.** Nos eventos 15 e 68 de Ostrich, $00:8549 recebe
  $75 e $03 na visita 2. Ao manter esquerda desde 21, recebe somente
  $75 na visita 23. O motor pede Song-17 e Common no embarque e só
  Song-17 na virada. Preservamos os comandos. Comparar a sobreposição
  real das vozes e o primeiro som do motor em movimento.
* **B243.** Antes o casco permanecia em 10 HP no contato e desmontava
  X imediatamente ao receber dano letal direto. Na CPU é preciso executar
  o jogador depois do veículo para que $0A62 encaminhe o contato a
  $08:DA72. $02:A166 libera a colisão na visita 20. Um golpe de 2 deixa
  8 HP no casco e 16 em X. A proteção começa em 121. Após o primeiro
  desconto o corpo fica visível em 120 e invisível em 119. Dano letal
  inicia dois contadores de 30 em $02:A083. $02:A810 atinge a fase
  terminal na atualização 494 sem interrupções. O jogador pode saltar
  antes disso. A rotina compartilhada de contato exclui inimigos que
  controlam a própria colisão. Ainda faltam o percurso completo, esses
  controladores individuais e os efeitos visuais do aviso.

## Verificação

Em Release, a suíte de XSharp.Tests passou em 10.066 dos 10.067 casos.
O teste de Penguin pulado exige capturas históricas.
Os 567 testes selecionados passaram. Incluem os dois perfis
de X1, a troca de armas e regressões dos veículos de X3. A seleção de
Python 3.14 passou em 79 testes e pulou quatro. A reprodução nativa
adicional da Ride Chaser passou em cinco e pulou três que exigem a
compilação histórica. Manter separadas as comparações com código antigo.

```sh
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release -p:EnableWindowsTargeting=true \
  --filter 'FullyQualifiedName~X1Mandrill|FullyQualifiedName~MountedArmorCycles|FullyQualifiedName~RabbitDrawsThePilot|FullyQualifiedName~X2RideChaser'
PYTHONPATH=tools/parity python3.14 -B -m unittest test_x1_mandrill_planes test_x1_mandrill_profile test_x2_chaser_contact test_x2_bank02_vehicle test_x2_rabbit_cockpit
python3.14 -B tools/parity/test_x2_ride_chaser_gear.py --replay
```
