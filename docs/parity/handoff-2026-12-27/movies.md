# Como ficaram as 39 gravações em 27 de dezembro de 2026

A última medição usa o código da branch de correção em
`d3ac06b8d534aad156f69d75aae8aca7113f52af`. O merge de integração
é `71be14d9`. O SHA-256 do executável de medição foi
`2a917d25578d4f9e06d66e87b776ea988cc77e87d2bb8c0beafaba32721183b8`. O lote engloba 38 partidas com savestate e uma gravação
desde o reset. Em relação à referência publicada em `e442b788`, o número
de filmes com todos os seis campos observados e iguais passou de **9 para
18**. Nenhum dos filmes tem a cena inteira certificada.

## Alcance

| Perfil | Filmes lidos | Estados comparados | Estados previstos | Seis campos completos |
| --- | ---: | ---: | ---: | ---: |
| X1 | 22 de 22 | 31.247 | 31.247 | 14 |
| X2 | 10 de 11 | 32.723 | 40.324 | 1 |
| X3 | 6 de 6 | 11.455 | 11.455 | 3 |
| Total | 38 de 39 | 75.425 | 83.026 | 18 |

A coluna de estados previstos inclui o estado zero antes do primeiro
comando. O teste de um filme inteiro exige que o número de observações
seja igual ao número de entradas mais um. Não há correção do trajeto
a partir dos valores esperados. O simulador só usa a gravação como ponto
inicial e fonte de comandos. A comparação com os dados originais é posterior.

| Artefato | Como usar |
| --- | --- |
| [Comparações por campo](metrics.csv) | 1.848 linhas de dados. Cada linha soma acertos, diferenças e valores indisponíveis de uma propriedade do filme. As duas últimas colunas dão os primeiros estados com esses problemas. |
| [Vínculos por conjunto de registros](actors.csv) | 276 linhas de dados. Cada linha mede um grupo de posições nativas, inclusive registros reservados antes da criação e atores invisíveis. |
| [Histórico dos projetos](history.csv) | Os 582 commits entre os cortes descritos no balanço, com data, repositório, hash, tipo e assunto. |
| [Pendências e decisões](../../development/goal-status-2026-12-27.md) | Interpretação dos resultados e ponto de entrada das próximas investigações. |

## Evolução do diagnóstico

Cada célula é uma contagem de filmes completos em que o campo conferiu
desde o estado zero até a última entrada. A ação é a família do controlador
em execução. A imagem é a célula da animação. O contador representa a
duração restante. A câmera, as posições e as velocidades são os valores
comparados pelo adaptador de cada perfil.

| Execução | Posição | Velocidade | Câmera | Ação | Imagem | Contador | Seis juntos |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| `e442b788` | 17 | 17 | 20 | 11 | 10 | 10 | 9 |
| `6f453c90` | 18 | 18 | 21 | 15 | 16 | 14 | 12 |
| `2340aa38` | 18 | 18 | 22 | 15 | 17 | 16 | 14 |
| `d3ac06b8` | 18 | 18 | 22 | 18 | 18 | 18 | 18 |

O diagnóstico evoluiu junto com a engine. Por exemplo, o observador do X3
agora distingue o responsável pela ação durante o dash e a coleta de
corações. Os casos da Ride Armor verificam o piloto através do vínculo
ativo. Recuperar uma medida que faltava aumenta a cobertura. Só uma
diferença entre dois valores disponíveis demonstra um desvio nesse campo.

## Primeira ocorrência por gravação

**✓** indica coincidência em todos os estados. **D484** indica que o
primeiro par diferente foi o de índice 484. **A0** significa que a
primeira observação indisponível foi a inicial. As colunas podem conter
ambas as marcas, em índices independentes. **—** indica uma execução que
não chegou a ser comparada. Os nomes preservam a grafia dos arquivos e
omitem a extensão `.bk2`.

| Gravação | Fase | Estados | Pos. | Vel. | Câm. | Ação | Imagem | Contador |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Basic Movements | X2/02 | 6.843 | D2006 A0 | D2166 A0 | D2006 | D2165 A0 | D2007 A0 | D2006 A0 |
| Catfish Stage (begin) | X3/05 | 1.355 | D538 A0 | D538 A0 | D538 | D541 A0 | D538 A0 | D538 A0 |
| Catfish Stage (climbing to body armor) | X3/05 | 1.364 | D155 | D155 | D155 | D173 A921 | D163 A319 | D155 A319 |
| Catfish Stage (heart tank) | X3/05 | 482 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Catfish Stage (neons to heart tank) | X3/05 | 702 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Chop Register Floor Travel With CSG | X2 | 7.601 | — | — | — | — | — | — |
| Frost Shield | X3/05 | 5.516 | D734 | D795 | D734 | D793 A350 | D736 A3170 | D734 A3170 |
| Gap Jumps | X2/02 | 4.187 | D2185 | D2185 | D2185 | D2192 | D2192 | D2185 |
| Gator Capsule | X2/08 | 7.396 | A0 | A0 | ✓ | A0 | A0 | A0 |
| Iceless | X1/07 | 419 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Kuwanger Stage (after Iceless) | X1/07 | 1.410 | D213 | D213 | D213 | D267 A669 | D214 A1007 | D213 A913 |
| Kuwanger Stage (before Iceless) | X1/07 | 1.342 | D441 | D452 | D482 | D469 A99 | D469 A99 | D469 A99 |
| Kuwanger Stage (elevator) | X1/07 | 1.574 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Kuwanger Stage | X1/07 | 1.685 | D902 | D919 | D902 | D918 A49 | D919 A49 | D902 A49 |
| Moth Stage (begin with burner) | X2/01 | 798 | A0 | A0 | ✓ | A0 | D341 A0 | D345 A0 |
| Moth Stage (begin with neons) | X2/01 | 918 | D484 A0 | D484 A0 | D484 | D535 A0 | D484 A0 | D484 A0 |
| Moth Stage (capsule) | X2/01 | 1.469 | D934 | D934 | D1126 | D945 A82 | D604 A933 | D604 A933 |
| Moth Stage (reaching the capsule) | X2/01 | 968 | D105 | D116 | D105 | D116 A449 | D116 A669 | D105 A669 |
| Moth Stage (slope jumps) | X2/01 | 569 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Penguin Fight | X1/08 | 3.254 | A3239 | A3239 | D3239 | A136 | A3147 | A3147 |
| Penguin Stage (begin) | X1/08 | 992 | A0 | A0 | ✓ | A0 | A0 | A0 |
| Penguin Stage (capsule) | X1/08 | 1.610 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Penguin Stage (ending) | X1/08 | 839 | D286 | D286 | D286 | D291 A608 | D291 A456 | D286 A456 |
| Penguin Stage (entering the cave) | X1/08 | 2.839 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Penguin Stage (non stop ostrich) | X1/08 | 702 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Penguin Stage (post capsule) | X1/08 | 733 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Penguin Stage (ride armor) | X1/08 | 605 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Penguin Stage | X1/08 | 2.745 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Sea Canthller | X2/03 | 6.087 | D249 A2618 | D249 A2618 | D249 | D547 A239 | D281 A881 | D239 A881 |
| Stag Final Climb | X2/04 | 3.488 | D216 | D216 | D216 | D364 | D219 A499 | D216 A499 |
| Tornado Fang | X3/05 | 2.036 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| X Physics Collision Regresion in XSharp | X1/07 | 1.150 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| X1 Intro Stage (cars before Vile) | X1/00 | 490 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| X1 Intro Stage (falling floor area) | X1/00 | 1.109 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| X1 Intro Stage (Jamminger area) | X1/00 | 350 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| X1 Intro Stage (TAScar) | X1/00 | 1.171 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| X1 Intro Stage (ultil first Bee Blade) | X1/00 | 2.416 | A0 | A0 | ✓ | A0 | A0 | A0 |
| X1 Intro Stage (ultil second Bee Blade) | X1/00 | 704 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| X1 Intro Stage (Vile) | X1/00 | 3.108 | A2922 | A2922 | A2922 | A781 | A637 | A637 |

- **Penguin Fight** tem imagem e contador coincidentes nas 3.147 amostras
  de 0 a 3146. A imagem armazenada em 3147 já está fora do campo visível.
  O balanço da luta termina nessa saída. O lote geral registra também o
  restante do arquivo bruto para contabilizar todos os estados. A passagem
  posterior, inclusive a troca de câmera, não avalia a demonstração de arma
  como parte da luta.
- **Gator Capsule** possui 7.396 amostras. A câmera coincide em todas.
  As 7.253 posições, velocidades, ações e imagens simultaneamente observadas
  coincidem. A imagem 0 aparece sem duração publicada em 176 e 1753.
  O total de contadores correspondentes é 7.251. Permanecem 143 amostras
  iniciais sem os campos do jogador.
- **Moth Stage (begin with neons)** diverge em posição, velocidade, câmera
  e imagem em 484. A família de ação apresenta a primeira diferença em 535.
  O comando de Release observado antes desse ponto continua como prova
  independente.
- **Chop Register Floor Travel With CSG** começa no reset do console.
  O host recusa esse início explicitamente. Nenhum estado desse arquivo
  foi incluído como acerto.

## Atores

| Jogo | Ocupados | Vinculados | Ocultos | Lógicos | Pendentes | Sem vínculo | Ambíguos | Sem definição | Tipo distinto | Vazios com vínculo |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| X1 | 195.500 | 145.138 | 25.015 | 40.439 | 780 | 30.884 | 0 | 13.223 | 6.255 | 15.743 |
| X2 | 386.132 | 282.135 | 20.927 | 181.950 | 606 | 69.272 | 0 | 15.113 | 19.612 | 43.020 |
| X3 | 131.542 | 67.240 | 5.988 | 32.564 | 285 | 42.776 | 0 | 17.020 | 4.506 | 14.279 |
| TOTAL | 713.174 | 494.513 | 51.930 | 254.953 | 1.671 | 142.932 | 0 | 45.356 | 30.373 | 73.042 |

As medidas são observações de registros por quadro. Um inimigo que ocupa o
mesmo endereço por dez quadros gera dez observações. Das 713.174 posições
ocupadas, 494.513 tiveram um vínculo único com o tipo esperado.
`matched` contabiliza a associação. A comparação das propriedades do objeto
vem depois. Ocultos, lógicos e pendentes qualificam vínculos existentes.
A última coluna registra separadamente o caso inverso em que a engine
alegou um vínculo com uma posição nativa vazia.

O relatório cobre as posições analisadas pelo adaptador. Não presume que
uma entidade sem memória mapeada esteja correta. Não some os vínculos
às comparações de posição ou aos testes unitários para criar uma nota
geral de paridade.

## Repetir no Windows

Use uma compilação Release do `tests/XSharp.LevelSmoke` e um pacote de
conteúdo compatível com todos os mapas. A leitura do diretório de filmes
não recria automaticamente as referências nativas. Confira antes o
[inventário](../movie-coverage.md) e os [recibos de WRAM](../movie-wram-receipts.json).
O diretório de execução precisa ser novo. Use as variáveis do
[guia de regressões](../../development/regression-testing.md) e defina
`XSHARP_PROGRESS_MOVIES`, `XSHARP_PROGRESS_CAPTURES` e `XSHARP_TIMELINE_RUN`
no processo. Separe diretórios de capturas com o separador de caminhos
da plataforma. Os exemplos pressupõem execução na raiz do XSharp.

```powershell
$env:XSHARP_MUTE_AUDIO = '1'
$movies = $env:XSHARP_PROGRESS_MOVIES
$run = $env:XSHARP_TIMELINE_RUN
$captures = foreach ($folder in $env:XSHARP_PROGRESS_CAPTURES.Split([IO.Path]::PathSeparator)) {
    if ($folder) { '--captures', $folder }
}
if (Test-Path -LiteralPath $run) { throw 'Escolha uma nova pasta de resultados' }
python -B tools/parity/run_movie_scene.py --movies $movies --output $run `
    --trace-x1-transfers --trace-x2-animation --original-ground-jumps @captures
$batchExit = $LASTEXITCODE
Get-Content -LiteralPath (Join-Path $run 'report.json') -Raw |
    ConvertFrom-Json | Select-Object movieCount, comparedStates, byStatus
```

Use `--host` e `--content-root` para apontar para uma compilação ou pacote
de conteúdo isolados. Não recompile o host nem altere os pacotes durante
as execuções. Nesta rodada `$batchExit` é 1 pela rejeição do início desde
o reset. Inspecione cada falha e não transforme erros em sucesso.

```powershell
python -B tools/parity/check_movie_world_state.py --with-timelines `
    --movies $movies --run $run @captures
if ($LASTEXITCODE) { throw 'Divergência no mundo ou nas séries protegidas' }
python -B tools/parity/check_movie_actor_pools.py `
    --movies $movies --run $run @captures
if ($LASTEXITCODE) { throw 'Divergência nos registros de entidades' }
```

Os perfis do lote são `x1-strict`, `x2` e `x3`. A opção de transferências
é aplicada a X1, a coleta de animação adicional a X2 e a regra de salto
no chão a X2 e X3. O manifesto [de mundo](../movie-world-state.json), as
[séries de X e câmera](../movie-timeline-progress.json), [seus atores](../movie-timeline-actors.json)
e os [grupos adicionais](../movie-actor-pools.json) protegem subconjuntos
diferentes. Cada verificação relê os dados da execução e da referência.
A [lista de paridade integral](../verified-movies.json) continua vazia.
