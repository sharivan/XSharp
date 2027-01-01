# Como escolher a captura mais rápida no BizHawk

Use a captura local verificada se ela já contiver todas as medições pedidas.
Para uma captura nova, meça o custo do processo e confira o resultado
no mesmo núcleo, com o mesmo filme, estado inicial, revisão e firmware.
O critério vale para qualquer análise. A vantagem de um modo depende do
computador, do observador e da carga concorrente.

## Vídeo

Em Linux, execute a partir da raiz do XSharp com as variáveis de
[ambiente](../../development/cloud-resume.md) e uma pasta privada nova.

```sh
python -B tools/parity/linux_movie_audit.py \
  --emulator "$EMUHAWK" --movie "$XSHARP_TEST_MOVIES/Moth Stage (slope jumps).bk2" \
  --rom "$XSHARP_TEST_ROM_X2" --cx4 "$XSHARP_TEST_CX4" \
  --output "$PRIVATE/moth-video" --benchmark-inputs 300 --timeout 360
```

A opção mede quatro processos independentes. Cada um recebe uma cópia
privada dos arquivos e do emulador. Reserve espaço para as quatro pastas.
O tempo inclui a preparação, a inicialização e a captura. A leitura
posterior e a comparação ficam fora da medição. Sem a opção permanece a
auditoria anterior de 61 amostras e três processos.

Todos os modos de vídeo mantêm o som desligado, 100% de velocidade,
`Unthrottled=false`, zero saltos de quadro e renderização ativa. Os modos
`paused` pausam após cada chamada a `emu.frameadvance()`. Os modos
`no-wait` retiram somente a espera do relógio do computador. A captura
normal serve de referência. O programa confere os índices a partir
de zero, controles de execução, estado, lag, domínios, tamanho, pixels
RGBA e PNG de cada quadro. Qualquer diferença interrompe a validação.
Escolha a execução mais rápida que passe nesses testes. Repita a medição
em caso de disputa de CPU. Revalide ao trocar de núcleo ou caminho de
captura. Em medições novas de X1 use Snes9x e um estado compatível.

### Ensaio de 01/01/2027 em Linux, BizHawk 2.11 e BSNESv115+

Foram 300 entradas mais o quadro inicial por ensaio. Dois controles
com pausa sem espera repetiram a mesma sequência. Os tempos em
segundos incluem carga concorrente de compilação e testes.

| Cena | Normal | Pausado | Pausado sem espera | Repetição sem espera | Contínuo sem espera |
| --- | ---: | ---: | ---: | ---: | ---: |
| X2, Moth Stage (slope jumps) | 34,357 | 57,379 | 46,254 | 65,742 | 55,592 |
| X3, Catfish Stage (climbing to body armor) | 39,071 | 40,760 | 44,968 | 39,793 | 34,723 |

As 301 imagens de cada caminho coincidiram com a referência. Foram
286 imagens distintas em X2 e 293 em X3. A primeira imagem de cada
filme coincide com o framebuffer incorporado. WRAM, VRAM, CGRAM, OAM
e APURAM também conferem. Cada processo registrou um aviso de hash
Waterbox e dois avisos X11 BadMatch. O ensaio mede a captura do emulador.
A verificação integral das cenas no XSharp continua pendente.

| Cena | SHA-256 da sequência de hashes RGBA | SHA-256 de `domains.csv` |
| --- | --- | --- |
| X2 | `653f20a3eb2b132b7fae3f3d9beeff2a4da45672c217d9107dcbbeb5997d774d` | `1b5b244b1722a54d7968a88a87377e8ee7fc106caa865e344fca23cfe91029c1` |
| X3 | `38be443e0c54813d89c5d6df6753afa34e0474f1b6b251e82588f697becebabd` | `4e8e988d3364b12c2dbc96287b2888e509da8acdba62760745473acc95f2ff9c` |

Em ensaios negativos, ocultar a renderização com
`client.invisibleemulation(true)` preservou os cinco domínios e o
estado observado, mas alterou os pixels no quadro 3 de X2 e no quadro
1 de X3, com e sem pausa. Descarte essas imagens.

## Comparação de capturas já gravadas

Em `linux_x3_tunnel.check_frame`, usado também na entrada de X2, cada
par passa por uma leitura completa dos dois PNGs. Bytes iguais permitem
uma decodificação. Se qualquer byte diferir, os dois arquivos são
decodificados e os buffers RGBA precisam coincidir. O verificador mantém
a exigência de PNG a 256 × 224, a leitura dos cinco domínios e o resumo
da sequência RGBA na ordem de apresentação. A verificação também
rejeita dois arquivos igualmente danificados.

No controle de 800 pares do CF-0, a cada 12 campos desde o primeiro,
as duas passagens originais consumiram 1,418 e 1,545 s de CPU para
ler, decodificar, comparar e calcular SHA-256. As duas passagens com
uma decodificação consumiram 0,759 e 0,733 s. Todos os 800 pares tinham
bytes iguais. O resumo RGBA foi o mesmo nas quatro execuções.
A economia de aproximadamente 50% se refere a essa etapa. O tempo
de emulação e a verificação de memória são independentes.

Na auditoria geral de filmes do BizHawk, a reutilização dura um único
quadro. No mesmo índice, cada PNG distinto é decodificado separadamente.
A auditoria exige também a igualdade dos resumos dos PNGs, mesmo se a
compressão for diferente e os pixels coincidirem. Um arquivo anterior nunca
substitui a leitura do quadro seguinte.

Repetimos os quatro modos de vídeo sobre as pastas já capturadas, com
301 amostras por modo. Medimos o tempo de CPU da auditoria completa,
sem iniciar o emulador. As quatro execuções por jogo produziram o mesmo
relatório, inclusive a imagem inicial e todas as sequências de hashes.

| Cena | Duas auditorias anteriores (s) | Duas auditorias com reúso (s) |
| --- | --- | --- |
| X2, Slope Jumps | 1,728 e 1,414 | 0,399 e 0,390 |
| X3, subida de Catfish | 1,604 e 1,351 | 0,417 e 0,432 |

O mesmo leitor de pares atende aos observadores de holograma e CX4
em X2, seleção de fase e pausa em X3. Cada captura conserva sua
configuração, seus registros e seus próprios resumos. A remoção do
último arquivo do segundo modo interrompe a auditoria mesmo após uma
passagem bem-sucedida pelas mesmas pastas.

## Somente memória e lógica

`tools/parity/linux_wram_reference.py --fast` desliga a renderização
e o limite de velocidade somente no observador de baixa WRAM. Para
rever a pasta use o mesmo sinalizador. Sea Canthller mantém seu
observador normal. O teste confere a identidade dos arquivos, o script,
a sequência contínua, os dados de cada campo e os hashes de referência
disponíveis. Este modo não produz evidência visual.

Em Slope Jumps, as 569 amostras de baixa WRAM conferiram byte a byte
com a série histórica e a nova execução normal. Em Catfish Stage
(heart tank), as 482 também conferiram. Os processos sem limite
levaram 37,490 e 21,003 segundos, contra 19,071 e 16,786 na execução
normal. Mantivemos o padrão normal. Para uma análise nova, use o modo
sem limite quando a medição local comprovar ganho e preservar os dados.

## Análise de CPU com os arquivos já capturados

O [executor de trechos](../../../tools/parity/native_probe.py) reutiliza
o operando, o banco e o endereço da próxima instrução quando a imagem
de entrada é imutável. O endereço de execução e as larguras M e X fazem
parte da chave. Os registradores, o estado do desvio, os dados lidos e
os endereços efetivos continuam sendo calculados em cada visita. Trocar
a imagem invalida a tabela. Instruções em WRAM e imagens modificáveis
são decodificadas a cada visita.

Em 1º de janeiro, medi o tempo de CPU com Python 3.14 na subida de
Catfish, nas atualizações 1 a 285. Inverti a ordem dos dois processos
na repetição. A soma das duas execuções caiu de 13,270 s para 10,850 s.
As quatro produziram o mesmo resumo das sequências de execução, dos
registradores, das escritas e dos resultados dos desvios. Cada uma
também passou nas comparações da memória da cena. Os 2.180.838 endereços
comparados por execução são os que o observador conservou ao fim de cada
atualização. Esse tempo mede o trabalho local após a captura.

Os [testes sintéticos](../../../tools/parity/test_native_probe.py)
incluem o reuso do mesmo operando com bancos e dados diferentes,
o deslocamento relativo negativo, as duas larguras e a troca de imagem.
Para repetir esses controles, execute
`python -B tools/parity/test_native_probe.py` na raiz do XSharp.
