# X1 em cinco percursos com os controles registrados na memória

O [relatório por campo](x1-port-replay.json) cobre 12.422 amostras de nove
capturas, incluindo o estado inicial de cada percurso. A comparação usa a
fase empacotada, a física estrita de X1 e os seis grupos de objetos. Os
[totais de 27 de dezembro](movie-followup.md) continuam separados deste
ensaio. Nenhum desses resultados certifica um filme inteiro.

| Percurso | Amostras | Campos do jogador e do cenário iguais / diferentes | Ocupações identificadas / observadas | Campos dos objetos iguais / diferentes |
| --- | ---: | ---: | ---: | ---: |
| Iceless, Heart Tank de Kuwanger | 419 | 17.011 / 0 | 1.404 / 1.404 | 8.089 / 0 |
| Paredes de Kuwanger, controle com três inimigos derrotados | 1.150 | 46.068 / 0 | 3.546 / 3.546 | 18.645 / 0 |
| Início de Penguin e caverna | 3.830 | 142.384 / 960 | 13.506 / 20.016 | 83.182 / 17 |
| Cápsula de Penguin, início independente | 1.610 | 56.605 / 1.366 | 5.188 / 9.916 | 16.166 / 0 |
| Saída da cápsula, Ride Armor, portas e luta | 5.413 | 201.214 / 872 | 23.135 / 36.217 | 177.807 / 9.428 |

Uma ocupação é um endereço ocupado durante uma amostra. O leitor exige um
único proprietário ativo no endereço e o mesmo seletor de rotina. As
comparações de campos dos objetos abrangem apenas os proprietários assim
identificados. O JSON separa ausências de leitura, endereços vazios com
proprietário, identificações ambíguas e divergências. A posição de um ator
pode coincidir sem que exista uma leitura da sua próxima animação.

## Reprodução

A partir da raiz do XSharp, com as dependências de teste instaladas e o
pacote de níveis disponível, use uma pasta temporária vazia. Os testes
recusam sobrescrever os arquivos de diagnóstico. O processo abaixo não
abre emulador nem requer o arquivo BK2.

```bash
export XSHARP_TEST_X1_PORT_DIR="$(mktemp -d)"
export XSHARP_MUTE_AUDIO=1 XSHARP_TEST_AUDIO_DEVICE=0
dotnet test XSharp.Tests -c Release -p:EnableWindowsTargeting=true \
  --filter 'FullyQualifiedName~X1KuwangerPortTests|FullyQualifiedName~X1PenguinEndingRouteTests'
python3 -B tools/parity/x1_port_replay.py "$XSHARP_TEST_X1_PORT_DIR"
unset XSHARP_TEST_X1_PORT_DIR
(cd tools/parity && python3 -B -m unittest test_x1_port_replay test_compare_movie_scene)
```

Sem essa variável, os mesmos testes de movimento são executados sem
gravar arquivos. O [leitor](../../../tools/parity/x1_port_replay.py) verifica
a soma SHA-256 de cada captura descompactada, os 8 KiB da amostra em comum
em cada junção, o histórico do controle e a sequência completa de saída.
Na exportação local, o campo `movieSha256` identifica as amostras de memória
usadas pelo teste. O núcleo consta como `unspecified`. Esses arquivos não
são entradas do verificador de filmes. Mantenha os arquivos temporários fora
do repositório. Use `--write` apenas depois de conferir as alterações.

## O que o teste estabelece

O [reprodutor de teste](../../../XSharp.Tests/X1PortReplay.cs) fornece o estado
inicial e as teclas. Não corrige posições, contadores, pausas, velocidade ou
eventos nos quadros seguintes. Cada leitura de $A7 deve ser compatível com
$A9 e $AB. O [comparador](../../../tools/parity/compare_movie_scene.py)
compartilha com a análise de filmes as verificações de identidade, campos,
ordem, controles e extensão dos registros.

- Em Iceless, a campanha mantém seu próprio inventário. Esse modo deixava a
  Shotgun Ice ausente nas 419 leituras. A reprodução isolada importa a arma
  e as 28 unidades. O Heart Tank retém X de 229 a 317. A subida retorna em
  318, a queda começa em 319 e o pouso ocorre em 324. O [teste de
  Kuwanger](../../../XSharp.Tests/X1KuwangerPortTests.cs) verifica também
  os endereços vazios, a reserva do item, seu desaparecimento, os disparos
  do Turn Cannon e as imagens e tempos dos efeitos.
- O [teste de paredes](../x1-collision-regression/README.md) precisa dos
  registros de admissão acima de $7E:F800, fora dos 8 KiB capturados. Sem
  eles uma Mega Tortoise volta ao mapa e a vida cai de 13 para 9 na amostra
  2. Antes de iniciar o controle, o teste monta a tabela a partir do mapa
  com as entradas 22, 25 e 28 consumidas, verificadas anteriormente no
  estado salvo. A tabela reduzida não representa todos os bytes da original.
- Na [cápsula](../x1-penguin-end-boundary.md#the-occupied-capsule), o jogo
  sobrescreve o controle. Há 662 entradas controladas. A primeira conserva
  a direção anterior e as outras 661 são neutras. O jogo executa a caminhada.
  As ações efetivas coincidem nas 1.610 amostras. O estado de locomoção
  isolado diverge em 1.320 porque a cena assume o controle. Os limites
  efetivos da câmera diferem em 46 amostras e faltam em 798. A entrada pela
  caverna também exige revisão a partir da amostra 2.839.
- No último percurso, o teste termina antes das 15 amostras da próxima
  cena. Posição, velocidade, câmera, vida e gerador aleatório coincidem em
  5.413 amostras. O contador de invulnerabilidade diverge pela primeira vez
  em 873, a posse da arma em 4.850 e o brilho em 5.382. Há lacunas em itens,
  efeitos e eventos, inclusive objetos sem correspondência no corredor
  da porta e na sala da luta. A análise do último trecho deve preservar
  as [transições já cobertas](../x1-penguin-end-boundary.md).
