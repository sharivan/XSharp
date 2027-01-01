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
