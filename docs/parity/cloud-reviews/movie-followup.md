# Próximas comparações por gravação

A medição de [27 de dezembro](../handoff-2026-12-27/movies.md) cobre 75.425 dos 83.026 estados previstos. Duas execuções de [Chop Register Floor Travel With CSG desde o reset](../x2-opening-entry.md#power-on-reference-on-linux-29-december) confirmaram as 7.601 amostras de memória e os 43 sinais de lag no BSNES. Falta conectar esse início ao XSharp. As tabelas preservam os resultados de `d3ac06b8`.

O primeiro desvio inclui todos os campos individuais empatados no menor índice de diferença. A primeira lacuna considera apenas campos com pelo menos uma observação disponível. O índice zero representa o estado inicial. Um traço indica ausência de ocorrência nessa categoria.

A coluna **Seis campos** conta os estados consecutivos desde o início com posição, velocidade, câmera, família da ação, imagem e contador de imagem iguais. A contagem para na primeira diferença ou leitura indisponível. O denominador é o total de estados da gravação. Outros campos de [metrics.csv](../handoff-2026-12-27/metrics.csv) podem divergir mesmo com esses seis completos. Nenhum resultado desta tabela certifica a cena inteira.

A última coluna identifica o grupo com mais registros ocupados sem correspondência única do tipo esperado em [actors.csv](../handoff-2026-12-27/actors.csv). Cada registro é contado por quadro. Os vínculos ocultos, lógicos e pendentes já participam dos totais. Os vínculos com posições vazias ficam separados. Um vínculo ainda requer a comparação das propriedades do ator.

## X1

A [verificação posterior de Penguin](../x1-penguin-end-boundary.md#continuous-ending) cobre as 839 amostras do final da fase, inclusive a pausa em 286 e a troca de checkpoint em 810. Dois percursos contínuos conferem movimento, câmera, vida, checkpoint, contadores e RNG em 3.830 e 5.413 amostras. A cápsula tem um teste separado com 662 entradas reconstruídas. Os [testes da arma](../x1-penguin-end-boundary.md#buster-and-blink-clocks) conferem os contadores e a paleta nas 10.853 amostras desses três percursos, inclusive na entrada da Ride Armor, no gelo e durante a proteção após o dano. Ainda faltam registros de atores, efeitos e a comparação visual. Os números da tabela continuam sendo os da medição de 27 de dezembro.

O [teste de Kuwanger](x1-port-replay.md) confirma a câmera e os limites em Iceless e no percurso das paredes com três inimigos já derrotados. As duas entradas da cápsula também preservam os quatro limites em 5.312 amostras. A rota isolada da cápsula identifica todas as 9.916 ocupações e confere 65.336 campos dos objetos. Após a saída, o teste segue o mesmo endereço até a vitória. A reserva da Ride Armor completa os 11.262 registros ocupados do grupo de inimigos. O temporizador de invencibilidade coincide nas 3.689 amostras comparáveis, inclusive ao desembarcar. A propriedade de Shotgun Ice e o brilho coincidem até a última amostra da vitória. As 210 diferenças globais restantes nesse percurso são do estado próprio de X na armadura. As [duas portas](x1-port-replay.md#eventos-das-portas) preservam os controles de câmera e as reservas de gráficos. Os 6.569 registros de eventos e os 32.122 campos comparáveis coincidem. As [portas e os itens](x1-port-replay.md#portas-no-grupo-de-itens) têm 2.825 ocupações identificadas, com 19.319 campos iguais. Conferir a alavanca de Penguin, os projéteis e os efeitos.

Os seis campos coincidem em 14 de 22 gravações.

| Gravação | Fase e ponto | Seis campos | Primeiro desvio | Primeira lacuna | Grupo a verificar |
| --- | --- | --- | --- | --- | --- |
| Iceless | X1/07, 1 | 419/419 | — | 0 | — |
| Kuwanger Stage (after Iceless) | X1/07, 1 | 213/1410 | 213 (camera, chargeClock, chargePaletteTimer, imageTimer, logicCounter, position, rng, taskCounter, velocity, x1ChargePaletteIndex, x1PreviousScroll) | 0 | enemy (3652) |
| Kuwanger Stage (before Iceless) | X1/07, 1 | 99/1342 | 441 (position) | 0 | event (2692) |
| Kuwanger Stage (elevator) | X1/07, 0 | 1574/1574 | — | 0 | — |
| Kuwanger Stage | X1/07, 0 | 49/1685 | 359 (rng) | 0 | enemy (2418) |
| Penguin Fight | X1/08, 2 | 136/3254 | 1857 (chargePaletteTimer) | 0 | event (3239) |
| Penguin Stage (begin) | X1/08, 0 | 0/992 | — | 0 | effect (127) |
| Penguin Stage (capsule) | X1/08, 0 | 1610/1610 | 98 (bounds, rawStateFamily) | 0 | effect (3442) |
| Penguin Stage (ending) | X1/08, 1 | 286/839 | 286 (camera, imageTimer, logicCounter, position, rng, taskCounter, velocity, x1BusterTimer, x1PreviousScroll) | 0 | effect (1979) |
| Penguin Stage (entering the cave) | X1/08, 0 | 2839/2839 | 1848 (bounds, rawStateFamily) | 0 | effect (4974) |
| Penguin Stage (non stop ostrich) | X1/08, 0 | 702/702 | 207 (x1ChargedBusterActive) | 0 | item (618) |
| Penguin Stage (post capsule) | X1/08, 0 | 733/733 | 663 (chargeClock, rawStateFamily, x1ChargePaletteIndex) | 0 | item (651) |
| Penguin Stage (ride armor) | X1/08, 1 | 605/605 | 0 (chargeClock, rawStateFamily, x1ChargePaletteIndex) | 0 | item (605) |
| Penguin Stage | X1/08, 0 | 2745/2745 | — | 0 | effect (4647) |
| X Physics Collision Regresion in XSharp | X1/07, 0 | 1150/1150 | — | 0 | — |
| X1 Intro Stage (Jamminger area) | X1/00, 1 | 350/350 | — | 0 | — |
| X1 Intro Stage (TAScar) | X1/00, 1 | 1171/1171 | 845 (chargePaletteTimer) | 0 | event (185) |
| X1 Intro Stage (Vile) | X1/00, 2 | 637/3108 | 0 (rawStateFamily) | 0 | — |
| X1 Intro Stage (cars before Vile) | X1/00, 2 | 490/490 | 478 (rawStateFamily) | 0 | — |
| X1 Intro Stage (falling floor area) | X1/00, 0 | 1109/1109 | — | 0 | effect (1) |
| X1 Intro Stage (ultil first Bee Blade) | X1/00, 0 | 0/2416 | — | 0 | effect (164) |
| X1 Intro Stage (ultil second Bee Blade) | X1/00, 0 | 704/704 | — | 0 | — |

<details>
<summary>Campos ausentes na primeira lacuna de cada gravação</summary>

- **Iceless** — 0 (x1ActionTimer, x1DashTimer, x1SavedControllerFamily, x1SlideTimer, x1WallKickSubstate, x1WallSide)
- **Kuwanger Stage (after Iceless)** — 0 (x1ActionTimer, x1BusterTimer, x1DashTimer, x1SlideTimer, x1WallKickSubstate, x1WallSide)
- **Kuwanger Stage (before Iceless)** — 0 (x1ActionTimer, x1BusterTimer, x1DashTimer, x1SlideTimer, x1WallKickSubstate, x1WallSide)
- **Kuwanger Stage (elevator)** — 0 (x1ActionTimer, x1BusterTimer, x1DashTimer)
- **Kuwanger Stage** — 0 (x1ActionTimer, x1BusterTimer, x1DashTimer, x1SlideTimer, x1WallKickSubstate, x1WallSide)
- **Penguin Fight** — 0 (x1ActionTimer, x1BusterTimer, x1DashTimer, x1SavedControllerFamily, x1SlideTimer, x1WallKickSubstate, x1WallSide)
- **Penguin Stage (begin)** — 0 (bounds, chargeClock, chargePaletteTimer, chargePhase, controllerFamily, health, image, imageTimer, invincibilityTimer, position, rawStateFamily, requestedBounds, resourceKey, selectedWeaponOffset, velocity, x1ActionTimer, x1BusterShooting, x1BusterTimer, x1ChargeCue, x1ChargePaletteIndex, x1ChargePaletteLevel, x1ChargedBusterActive, x1Facing, x1PreviousScroll, x1ResourceRequest, x1WalkingResume)
- **Penguin Stage (capsule)** — 0 (x1ActionTimer, x1BusterTimer, x1DashTimer)
- **Penguin Stage (ending)** — 0 (x1ActionTimer, x1BusterTimer, x1DashTimer)
- **Penguin Stage (entering the cave)** — 0 (x1ActionTimer, x1BusterTimer, x1SlideTimer, x1WallKickSubstate, x1WallSide)
- **Penguin Stage (non stop ostrich)** — 0 (x1ActionTimer, x1BusterTimer, x1DashTimer)
- **Penguin Stage (post capsule)** — 0 (x1ActionTimer, x1BusterTimer, x1DashTimer, x1RideArmorCursor, x1SlideTimer, x1WallKickSubstate, x1WallSide)
- **Penguin Stage (ride armor)** — 0 (invincibilityTimer, x1ActionTimer, x1BusterShooting, x1BusterTimer, x1DashTimer, x1Facing, x1SlideTimer, x1WalkingResume, x1WallKickSubstate, x1WallSide)
- **Penguin Stage** — 0 (x1ActionTimer, x1BusterTimer, x1SlideTimer, x1WallKickSubstate, x1WallSide)
- **X Physics Collision Regresion in XSharp** — 0 (x1ActionTimer, x1DashTimer)
- **X1 Intro Stage (Jamminger area)** — 0 (x1BusterTimer)
- **X1 Intro Stage (TAScar)** — 0 (x1ActionTimer, x1BusterTimer)
- **X1 Intro Stage (Vile)** — 0 (x1ActionTimer, x1BusterShooting, x1BusterTimer, x1Facing, x1WalkingResume)
- **X1 Intro Stage (cars before Vile)** — 0 (x1ActionTimer, x1BusterTimer)
- **X1 Intro Stage (falling floor area)** — 0 (x1BusterTimer)
- **X1 Intro Stage (ultil first Bee Blade)** — 0 (bounds, chargeClock, chargePaletteTimer, chargePhase, controllerFamily, health, image, imageTimer, invincibilityTimer, position, rawStateFamily, readyRemaining, requestedBounds, resourceKey, selectedWeaponOffset, velocity, x1ActionTimer, x1BusterShooting, x1BusterTimer, x1ChargeCue, x1ChargePaletteIndex, x1ChargePaletteLevel, x1ChargedBusterActive, x1Facing, x1PreviousScroll, x1ResourceRequest, x1WalkingResume)
- **X1 Intro Stage (ultil second Bee Blade)** — 0 (x1ActionTimer, x1BusterTimer)

</details>

| Grupo | Ocupados | Vinculados | Sem vínculo | Ambíguos | Sem definição | Tipo distinto | Vazios com vínculo |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| effect | 55887 | 35202 | 13520 | 0 | 6199 | 966 | 1669 |
| enemy | 62865 | 53428 | 3925 | 0 | 2695 | 2817 | 5898 |
| event | 45444 | 36761 | 5224 | 0 | 1545 | 1914 | 5894 |
| item | 9976 | 4135 | 3267 | 0 | 2560 | 14 | 212 |
| child | 14215 | 8613 | 4873 | 0 | 224 | 505 | 1885 |
| shot | 7113 | 6999 | 75 | 0 | 0 | 39 | 185 |

## X2

Comparar a primeira mudança de imagem de Burner com Neon. Inspecionar as outras entradas de Moth e a primeira chamada de Stag com os mesmos controles de pausa, fila e câmera.

Os seis campos coincidem em 1 de 10 gravações.

| Gravação | Fase e ponto | Seis campos | Primeiro desvio | Primeira lacuna | Grupo a verificar |
| --- | --- | --- | --- | --- | --- |
| Basic Movements | X2/02, 0 | 0/6843 | 2006 (camera, chargePhase, imageTimer, logicCounter, position, rng, x2BaseCharging) | 0 | effect (5470) |
| Gap Jumps | X2/02, 1 | 2185/4187 | 2185 (camera, imageTimer, logicCounter, position, rng, velocity) | — | event (2293) |
| Gator Capsule | X2/08, 0 | 0/7396 | — | 0 | stage (7450) |
| Moth Stage (begin with burner) | X2/01, 0 | 0/798 | 341 (image) | 0 | effect (581) |
| Moth Stage (begin with neons) | X2/01, 0 | 0/918 | 484 (camera, image, imageTimer, logicCounter, position, rng, velocity) | 0 | effect (314) |
| Moth Stage (capsule) | X2/01, 0 | 82/1469 | 604 (image, imageTimer) | 81 | effect (5168) |
| Moth Stage (reaching the capsule) | X2/01, 0 | 105/968 | 105 (camera, chargeClock, chargePaletteTimer, imageTimer, logicCounter, position, rng) | 449 | effect (6143) |
| Moth Stage (slope jumps) | X2/01, 0 | 569/569 | — | — | — |
| Sea Canthller | X2/03, 0 | 239/6087 | 239 (imageTimer) | 239 | effect (33319) |
| Stag Final Climb | X2/04, 1 | 216/3488 | 216 (camera, imageTimer, logicCounter, position, rng, velocity) | 499 | effect (4028) |

<details>
<summary>Campos ausentes na primeira lacuna de cada gravação</summary>

- **Basic Movements** — 0 (chargeClock, chargePaletteTimer, chargePhase, controllerFamily, health, image, imageTimer, invincibilityTimer, position, rawStateFamily, selectedWeaponOffset, velocity, x2BaseCharging)
- **Gator Capsule** — 0 (chargeClock, chargePaletteTimer, chargePhase, controllerFamily, health, image, imageTimer, invincibilityTimer, position, rawStateFamily, selectedWeaponOffset, velocity, x2BaseCharging)
- **Moth Stage (begin with burner)** — 0 (chargeClock, chargePaletteTimer, chargePhase, controllerFamily, health, image, imageTimer, invincibilityTimer, position, rawStateFamily, readyRemaining, selectedWeaponOffset, velocity)
- **Moth Stage (begin with neons)** — 0 (chargeClock, chargePaletteTimer, chargePhase, controllerFamily, health, image, imageTimer, invincibilityTimer, position, rawStateFamily, readyRemaining, selectedWeaponOffset, velocity)
- **Moth Stage (capsule)** — 81 (invincibilityTimer)
- **Moth Stage (reaching the capsule)** — 449 (controllerFamily, rawStateFamily)
- **Sea Canthller** — 239 (controllerFamily, rawStateFamily)
- **Stag Final Climb** — 499 (image, imageTimer)

</details>

| Grupo | Ocupados | Vinculados | Sem vínculo | Ambíguos | Sem definição | Tipo distinto | Vazios com vínculo |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| effect | 175272 | 118022 | 39343 | 0 | 6041 | 11866 | 11925 |
| event | 66089 | 51343 | 11897 | 0 | 0 | 2849 | 11137 |
| enemy | 86726 | 73746 | 8906 | 0 | 0 | 4074 | 15411 |
| stage | 14380 | 4176 | 2688 | 0 | 7450 | 66 | 919 |
| weapon | 10249 | 5721 | 2953 | 0 | 911 | 664 | 1082 |
| projectile | 15704 | 12691 | 2785 | 0 | 137 | 91 | 1838 |
| pool0B48 | 7386 | 6110 | 700 | 0 | 574 | 2 | 708 |
| pool0AE8 | 10326 | 10326 | 0 | 0 | 0 | 0 | 0 |
| pool0CC8 | 0 | 0 | 0 | 0 | 0 | 0 | 0 |

## X3

O [teste de Frost Shield](../x3-frost-shield-boundary.md#two-shots-with-the-camera-and-actors-running) confere a câmera e os dois disparos até 733. O controle com os atores da sala ainda adianta o segundo tiro em 734. A plataforma de Gravity Well ocupa o primeiro espaço de inimigo mesmo fora da tela. O leitor agora compara sua posição e velocidade. As tabelas mantêm a contagem histórica anterior a essa mudança.

Comparar as interrupções na abertura e na subida de Catfish com Frost Shield. Verificar a ação bruta separadamente quando os seis campos já coincidem.

Os seis campos coincidem em 3 de 6 gravações.

| Gravação | Fase e ponto | Seis campos | Primeiro desvio | Primeira lacuna | Grupo a verificar |
| --- | --- | --- | --- | --- | --- |
| Catfish Stage (begin) | X3/05, 0 | 0/1355 | 538 (bounds, camera, image, imageTimer, logicCounter, position, rng, taskCounter, velocity) | 0 | pool0AE8 (2230) |
| Catfish Stage (climbing to body armor) | X3/05, 0 | 155/1364 | 155 (camera, chargePaletteTimer, imageTimer, logicCounter, position, rng, taskCounter, velocity) | 100 | event (2804) |
| Catfish Stage (heart tank) | X3/05, 0 | 482/482 | 209 (rawStateFamily) | 82 | event (1802) |
| Catfish Stage (neons to heart tank) | X3/05, 0 | 702/702 | 49 (rawStateFamily) | 190 | pool0AE8 (1404) |
| Frost Shield | X3/05, 0 | 350/5516 | 734 (camera, chargeClock, chargePaletteTimer, imageTimer, logicCounter, position, rng, taskCounter) | 350 | pool0AE8 (11032) |
| Tornado Fang | X3/05, 0 | 2036/2036 | 869 (rawStateFamily) | — | pool0AE8 (4072) |

<details>
<summary>Campos ausentes na primeira lacuna de cada gravação</summary>

- **Catfish Stage (begin)** — 0 (chargeClock, chargePaletteTimer, chargePhase, controllerFamily, health, image, imageTimer, invincibilityTimer, position, rawStateFamily, readyRemaining, selectedWeaponOffset, velocity)
- **Catfish Stage (climbing to body armor)** — 100 (rawStateFamily)
- **Catfish Stage (heart tank)** — 82 (rawStateFamily)
- **Catfish Stage (neons to heart tank)** — 190 (rawStateFamily)
- **Frost Shield** — 350 (controllerFamily, rawStateFamily)

</details>

| Grupo | Ocupados | Vinculados | Sem vínculo | Ambíguos | Sem definição | Tipo distinto | Vazios com vínculo |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| pool0AE8 | 22430 | 0 | 22430 | 0 | 0 | 0 | 0 |
| effect | 51377 | 34063 | 7014 | 0 | 9309 | 991 | 4955 |
| enemy | 19044 | 8706 | 1457 | 0 | 7552 | 1329 | 2562 |
| event | 15500 | 8331 | 5620 | 0 | 0 | 1549 | 1852 |
| projectile | 10636 | 7402 | 2608 | 0 | 0 | 626 | 4170 |
| pool0B48 | 2808 | 0 | 2808 | 0 | 0 | 0 | 0 |
| stage | 1350 | 835 | 356 | 0 | 159 | 0 | 292 |
| weapon | 8397 | 7903 | 483 | 0 | 0 | 11 | 448 |
| pool0CC8 | 0 | 0 | 0 | 0 | 0 | 0 | 0 |

Confira com `python3 -B tools/parity/movie_followup.py`. Use `--write` para regenerar a partir das duas tabelas históricas.
