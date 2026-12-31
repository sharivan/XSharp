# Armadura de X no voo, na captura e no resgate de X3

B440 e B441. No voo, o jogador fornece o ponto de desenho. Na captura,
Mac oculta o jogador e move um segundo ator. Na sala de resgate, X está
no suporte enquanto o jogador controla Zero. Os três caminhos liam só
a imagem de base. Antes da correção, os testes das duas salas contaram
uma única chamada de desenho quando o inventário pedia quatro.

## Origem e composição

O [controle de CPU](../../../tools/parity/test_x3_intro_armor.py) executa
`$04:BCA2` da revisão USA fornecida. As tabelas em `$06:B268` e
`$06:B26C` apontam para `$05:CE45` e `$05:D334`. O teste aplica os envios
de cada pose, projeta as peças na ordem de OAM e calcula assinaturas das
duas orientações em relação ao ponto do ator. O
[registro](b440-b441-x3-intro-armor.json) guarda apenas os resultados.

| Conjunto | Corpo simples | Com capacete | Braços | Pernas | Tronco |
| --- | --- | --- | --- | --- | --- |
| Voo, espera e transporte | `$00` | `$18` | `$5D` | `$5F` | `$5E` |
| Paralisia | `$33` | `$34` | `$35` | `$37` | `$36` |

* A imagem 2 da espera reutiliza a transferência da imagem 1 e conserva
  sua própria montagem. O banco permite acesso direto às duas.
* As imagens 42 e 43 de `$33` compartilham os ponteiros de corpo e
  os envios de gráficos das imagens 51 e 52 de `$00`. O capacete
  secundário da imagem 43 lê os blocos `$24..$27`, além do último
  bloco enviado, `$21`. Usamos as montagens primárias para os dois
  pares. A composição das 20 poses requer 18 conjuntos de equipamento.
* O capacete substitui a base. Cada peça adicional mantém seu próprio
  ponto e usa a mesma orientação da base. A linha azul vem de
  `$0C:A400`. A dourada usa o recurso `$01B8` em `$90` sem a permuta de
  brancos do atlas comum. X nunca herda a paleta de Zero.
* Exibir o inventário nessas cenas é uma extensão do XSharp. Para
  visitas com peças de X1 e X2, cada peça ocupada recebe o desenho
  da pose de X3 durante a cena. O jogo mantém a origem, as habilidades
  e os chips de cada peça no inventário. Um pacote antigo sem o banco
  adicional continua a usar o desenho de base.

## Como conferir

Com a revisão local de X3, execute `python -B -m unittest test_x3_intro_armor`
em `tools/parity`. No projeto `XSharp.Tests`, execute
`X3IntroArmorStageTests`, `X3MacStageTests`, `X3MacRoomTests` e
`X3ZeroCellStageTests`. O teste de textura compara os índices de 72
camadas, 144 vistas e 31.874 pixels opacos, além das 15 cores usadas.
O teste do voo observa nove poses com os 16 conjuntos de peças, uma
combinação de X1 e X2 e os quatro chips juntos. A captura e o resgate
também verificam a ordem das chamadas de desenho e o sentido da imagem
com a armadura completa. São verificações em memória do motor. A
[referência de Mac](b442-b444-mac-handoff.md) registra o percurso
original sem equipamento adicional.
