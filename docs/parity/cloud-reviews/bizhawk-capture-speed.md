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

## Replays independentes no sandbox

Em 01/01/2027, com quatro núcleos disponíveis para toda a tarefa, os
nove replays locais do XSharp usaram o mesmo binário do .NET 9 e
`DOTNET_TieredPGO=0`. A entrada de cada processo se limitou ao estado
inicial e aos controles do filme. A saída de áudio permaneceu muda.

* A primeira fila executou Heart Tank, Climb, Slope Jumps e Frost Shield.
* A segunda executou Catfish Begin, Neons to Heart Tank, Burner, Begin
  with Neons e Tornado Fang.

Em série, a coleta levou 104 s. Com dois processos simultâneos, levou
45 s e 62 s em duas execuções. Havia outras suítes ativas durante as
medições. São tempos de parede do lote neste ambiente. A comparação
com `cmp` confirmou que cada um dos nove arquivos gzip era idêntico ao
correspondente em série nas duas passagens, totalizando 13.740 registros
por execução.

Para repetir a verificação, separe as saídas por execução e reserve
`TMPDIR`, `LOCALAPPDATA` e `XDG_DATA_HOME` próprios para cada fila.
Capture o retorno de cada processo com `wait` e verifique os nove
arquivos completos antes de reutilizar o lote. Se houver diferença,
isole o caso em série. Preserve a ordem interna de cada filme, o
registro inicial e as retenções. Essa divisão vale para processos do
XSharp com entradas independentes. A captura de referência no BizHawk
segue os controles específicos do núcleo e do caminho de vídeo.

## Regressões em dois processos

Para medir o VSTest, compilamos uma vez e usamos a mesma seleção local
de testes nas duas execuções, com os mesmos arquivos de referência e
`XSHARP_MUTE_AUDIO=1` e `XSHARP_TEST_AUDIO_DEVICE=0`. Em 01/01 o lote
em série levou cerca de 374 s. O lote em dois processos levou 286 s.
O tempo varia com a carga dos quatro núcleos compartilhados.

* Aplique `(<filtro>)&FullyQualifiedName~XSharp.Tests.X2` ao primeiro
  processo e `(<filtro>)&FullyQualifiedName!~XSharp.Tests.X2` ao segundo.
  A divisão usa o nome completo do teste. Classes compartilhadas podem
  exercitar os três jogos no mesmo processo.
* Dê diretórios exclusivos de resultados, temporários e dados locais
  a cada processo. Use `--Logger:console;verbosity=normal` entre aspas
  para preservar os nomes, os parâmetros e o resultado de cada teste.
* Confira o código de saída dos dois processos. Desconte apenas o tempo
  de cada linha ao comparar os registros com a execução em série.
  Verifique tanto as repetições quanto as ausências e os casos pulados.

Na medição, a primeira fila executou 2.147 testes e a segunda listou
3.045. A união preservou todos os 5.192 nomes e resultados, sem
duplicatas. Houve 5.189 aprovações e três casos do X1 sem referências
locais. A medição cobre essa seleção. Repita a conferência quando
mudar o filtro ou o ambiente.

## Releitura de replays locais

Com Python 3.14, o [comparador de cena](../../../tools/parity/compare_movie_scene.py)
também aceita `.jsonl.zst`. Use a pasta privada de replays ou indique
o arquivo por `--trace`. Em lote, mantenha um único arquivo por filme,
nomeado pelo título ou pelo SHA-256 do filme. Havendo mais de uma
variante, a comparação aponta conflito. O executor continua escrevendo
`.jsonl.gz`. Com Python anterior a 3.14, use esse formato ou `.jsonl`.

No sandbox de 1º de janeiro, arquivei quatro saídas do XSharp com
Zstandard nível 4 e checksum. Li cada uma duas vezes em cada formato,
alternando a ordem entre as repetições. Em toda leitura conferi o número
de linhas, o comprimento e o SHA-256 dos bytes descompactados.

| Replay | Registros | Bytes gzip | Bytes Zstandard | CPU gzip (s) | CPU Zstandard (s) |
| --- | ---: | ---: | ---: | ---: | ---: |
| Begin with Neons | 918 | 10.823.136 | 288.926 | 0,4195 | 0,2274 |
| Frost Shield | 5.516 | 66.702.615 | 2.249.457 | 2,6253 | 1,4125 |
| Catfish Heart Tank | 482 | 5.432.750 | 141.704 | 0,2168 | 0,1188 |
| Tornado Fang | 2.036 | 23.677.747 | 695.663 | 0,9277 | 0,5187 |

A leitura com verificação caiu de 4,1893 s para 2,2774 s de CPU.
A conversão única custou mais 1,615 s. O ganho compensa a partir
da segunda releitura neste conjunto. A conta exclui a emulação, a
análise do JSON e a comparação das entidades. Mantenha o gzip para
ensaios avulsos ou ferramentas que o abrem diretamente.

Para preparar uma cópia de um replay encerrado, use dois caminhos
privados e distintos. O destino deve estar fora da pasta do original
se ambos participarem de buscas por lote.

```bash
python3.14 - "$ORIGINAL_GZ" "$ARQUIVO_ZST" <<'PY'
from compression import zstd
import gzip, hashlib, shutil, sys
source, target = sys.argv[1:]
param = zstd.CompressionParameter
options = {param.compression_level: 4, param.checksum_flag: 1}
with gzip.open(source, 'rb') as src, zstd.open(target, 'xb', options=options) as dst:
    shutil.copyfileobj(src, dst, 1024 * 1024)
with gzip.open(source, 'rb') as src, zstd.open(target, 'rb') as dst:
    if hashlib.file_digest(src, 'sha256').digest() != hashlib.file_digest(dst, 'sha256').digest():
        raise ValueError("Conteúdo diferente após a conversão")
PY
```
