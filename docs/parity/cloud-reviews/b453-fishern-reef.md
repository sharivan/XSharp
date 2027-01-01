# B453 · Fishern preso sob a rocha em Bubble Crab

Relato de 01/01/2027. O peixe que nada junto à superfície sobre o
primeiro poço é Fishern, evento $19 de X2. A posição compatível com a
imagem é a do registro 5 da fase 03, (373, 645). O limite direito
da rocha é o pixel 367. Com raio horizontal 13, a borda esquerda do
corpo começa oito pixels dentro dela.

## Reprodução e correção

Antes do ajuste, o teste com o cenário de 03.xlevel devolvia X = 373,125
na segunda atualização. A CPU de referência devolve 381,125. A física
genérica bloqueava a tentativa de nado sem resolver a sobreposição.
Fishern agora usa a varredura de terreno de X2, com os raios 13 e 9 e o
recuo 5 de $06:C500. O contato lateral preserva a fração. A sondagem à
frente e a detecção de canto usam a posição corrigida e os dois grupos
de bits de contato.

A [rotina de virada](../native-code/x2/x2-actor-fishern.md) é assimétrica.
Ao nadar para a esquerda, $04:93A6 usa o indicador de zero de BIT em
$04:939A. Com os campos da entrada de fase zerados, o peixe gira já
com velocidade de −480 subpixels por atualização. Ao nadar para a
direita a subtração determina esse indicador e a frenagem chega a zero.
A última imagem da virada aparece antes do fim da animação.

| Atualização desde a entrada | Resultado com X em (348, 708) |
| --- | --- |
| 1 e 2 | Solicita a virada e encosta em X = 381,125 e Y = 645 com pose 6. |
| 22 a 28 | Pose 9. O sinal de fim só aparece em 28. |
| 29 a 44 | Vira para a direita, passa à pose 3 e acelera até a velocidade chegar a zero. |
| 60, 61 e 79 | A posição horizontal chega a 398, 400 e 436. O primeiro sorteio ocorre em 79. |
| 291 e 350 | Atinge a parede outra vez na altura 657 e volta a sair, chegando a 406. |

## Testes e limites

O ensaio de CPU usa a fonte local de X2 USA, a entrada de câmera em
$00:DC50 e o despacho de um corpo em $00:D211. Após a entrada, fixa
a câmera em (288, 606), a semente inicial em $0D37 e o jogador à
esquerda ou à direita. O teste .NET usa o ator real e a região do mapa
carregada pelo motor sem dispositivo de vídeo. Os [oito resultados](../native-code/x2/fishern-reef.csv)
comparam posição com fração, velocidade nos dois eixos, direção e
imagem em 699 atualizações. São 500 no caso do relato e mais 199 até
a primeira escolha nos sete casos vizinhos.

```sh
PYTHONPATH=tools/parity python3.14 -B -m unittest test_x2_fishern_reef test_x2_tiranos_slopes test_x2_morgun_path test_x2_bank2a_services
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release -p:EnableWindowsTargeting=true --filter 'FullyQualifiedName~X2Fishern'
```

**Percurso desde READY.** Em `X2FishernStageTests`, carregue a fase 3
no ponto zero. X usa só o controle, pode sofrer dano, pula os dois
degraus e desce o poço até a parede esquerda. Saltos sucessivos mantêm
o primeiro peixe na área ativa. O mesmo registro passa de X=500 para
a direita, retorna abaixo de 405 e cruza 425 de novo para a direita.
A verificação passou com os dois modos de alocação. O peixe entra
voltado para a direita nesta aproximação. O ensaio isolado cobre
também a entrada com X à esquerda.

Defina XSHARP_TEST_ROM_X2 para a prova de CPU. Mantenha a fonte fora
do Git. O print não contém uma sequência de comandos. Para conferir
a cena completa, desça pela parede esquerda e aguarde o peixe sob a
rocha. Ele deve virar, nadar para a direita e conseguir repetir o
percurso quando voltar. A prova isolada não cobre a ordem dos demais
inimigos, o peixe criado por projétil em outra fase ou a apresentação
final no Windows.
