# Evidências de integração dos chefes de X1, X2 e X3

Revisão estática do XSharp em `6c8c77d6`. O [catálogo do Sandbox](README.md#playable-encounter-inventory) conta cada adversário uma vez. Uma rota é uma combinação de adversário e sala jogável, incluindo revancha ou outra fase. Trocas de forma na mesma sala, checkpoints, perfis e variações de execução não aumentam a contagem. Esta revisão identificou os testes no código. Não houve nova execução da suíte nem leitura das ROMs.

| Jogo | Adversários | Rotas | Com teste de dados da ROM | Com teste de linha própria de dano | Rotas no roteiro geral | Rotas com teste separado |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| [X1](X1.md) | 10 | 18 | 10 | 7 | 17 | 1 |
| [X2](X2.md) | 8 | 9 | 8 | 8 | 9 | 0 |
| [X3](X3.md) | 12 | 13 | 12 | 12 | 11 | 2 |
| **Total** | **30** | **40** | **30** | **27** | **37** | **3** |

As duas colunas de ROM contam adversários. A primeira exige pelo menos uma comparação com dados originais do encontro. A segunda exige que um teste específico compare as colunas de pelo menos uma linha de resposta a armas com a ROM. Esse critério não cobre automaticamente todas as fases de imunidade, colisões ou combinações de armas.

## Como reproduzir a contagem

[SandboxContent.CreateModules](../../XSharp.LevelSandbox/SandboxContent.cs) registra os três módulos. Confira as fábricas abaixo e as opções de [LevelSmoke](../../tests/XSharp.LevelSmoke/Program.cs) em [Test-Regressions.ps1](../../tools/Test-Regressions.ps1). As fases são decimais. Os códigos de evento entre parênteses são hexadecimais.

| Módulo | Fases 01 a 08, em ordem | Outras rotas |
| --- | --- | --- |
| [X1](../../XSharp.Bosses.X1/Module.cs) | Launch Octopus (07), Sting Chameleon (0A), Armored Armadillo (14), Flame Mammoth (0C), Storm Eagle (20), Spark Mandrill (31), Boomer Kuwanger (05), Chill Penguin (02) | 09 reúne Kuwanger e Bosspider (63). 10 reúne Penguin, Eagle e [Rangda Bangda](encounters/X1-Rangda.md) (5D). 11 traz as outras cinco revanches. |
| [X2](../../XSharp.Bosses.X2/Module.cs) | Morph Moth (3B), Wire Sponge (23), Bubble Crab (1E), Flame Stag (38), Magna Centipede (34), Crystal Snail (1D), Overdrive Ostrich (35), Wheel Gator (3C) | Só [Ostrich](review/X2-OverdriveOstrich.md) admite a revanche na fase 12. O foguete (3E), a arena de Gator (45) e a transformação de Moth pertencem aos respectivos encontros. |
| [X3](../../XSharp.Bosses.X3/Module.cs) | Blast Hornet (53), Blizzard Buffalo (52), Gravity Beetle (59), Toxic Seahorse (57), Volt Catfish (58), Crush Crawfish (54), Tunnel Rhino (55), Neon Tiger (56) | [Vile Mk-II em 09](encounters/X3-VileFortress.md) (49). Em 10, Godkarmachine (45) ou Press Disposer (5A). Em 11, Volt Kurageil (4A) ou [Vile Mk-II](encounters/X3-VileMkII.md) (63, fluxo nativo 14). As duas salas de Vile contam um adversário. |

[LevelEntityLoader](../../XSharp/Engine/IO/LevelEntityLoader.cs) encaminha o evento de tipo 2 de Eagle para `logic_storm_eagle_room`. A contagem de registros de tipo 3 sozinha perderia esse encontro. As [variantes de X3](../levels/native-stage-variants.md) selecionam apenas um chefe por rota de Doppler.

## Recebimento de dano e evidência original

Confira em [XSharp.Tests](../../XSharp.Tests/) os testes abaixo. As revisões USA estão identificadas pelo SHA-1 esperado nos testes de [Bosspider](../../XSharp.Tests/BosspiderRomTests.cs), [Ostrich](../../XSharp.Tests/X2OverdriveOstrichControlTests.cs) e [Hornet](../../XSharp.Tests/X3BlastHornetContactTests.cs).

- **X1** usa 30 colunas. Procure `X1KuwangerContactTests` (diretório `$86:EF37`), `X1LaunchOctopusControlTests`, `X1FlameMammothControlTests` e os quatro `AtlasTests` de Armadillo, Chameleon, Eagle e Mandrill. [RangdaPart](../../XSharp.Bosses.X1/RangdaPart.cs) compartilha `X1BossCombat.Row7` com Eagle e preserva a coluna 27 na recuperação. `X1RangdaTests` compara ataques e mapas. `ChillPenguinAttackTests` compara escolhas e poses. `BosspiderRomTests` compara trajetórias e caixas de colisão. Penguin e Bosspider usam a política de [Boss.OnTakeDamage](../../XSharp/Engine/Entities/Enemies/Bosses/Boss.cs), com reflexão durante o deslize ou fora da janela do olho, respectivamente.
- **X2** usa 38 colunas. Os sete `X2<Nome>ContactTests` dos Mavericks consultam `$06:F3A4`. `X2OverdriveOstrichControlTests` lê os deslocamentos diretamente. A seleção da linha depende do estado, como guarda de Gator e recuperação de Moth.
- **X3** usa 38 colunas em `$06:E4A5`. Aos oito `X3<Nome>ContactTests` somam-se `GodkarmachineTests`, `PressDisposerTests`, `VoltKurageilTests` e `VileMkIITests`. Este último compara as linhas `1C` e `1D` do piloto e da armadura. [VileMkII.OnTakeDamage](../../XSharp.Bosses.X3/VileMkII.cs) distingue a fase e a arma que acertou.

## O que a suíte alcança

Na raiz, `./tools/Test-Regressions.ps1` sem filtro inclui os testes de sala quando o host do Sandbox e os três pacotes estão disponíveis. Confira os casos ignorados e as variáveis `XSHARP_TEST_ROM_X1`, `XSHARP_TEST_ROM_X2` e `XSHARP_TEST_ROM_X3`. O roteiro procura também os arquivos locais padrão. Com `-TestFilter`, executa apenas o projeto gerenciado selecionado. Consulte os [pré-requisitos](../development/regression-testing.md).

- **37 rotas no roteiro**. A lista de fase, checkpoint e opção contém 16 casos de X1, 9 de X2 e 11 de X3 para os adversários acima. Some Penguin em 08 via `sandbox-victory-after-map-switch` com `--boss-victory`. O caso da demonstração repete essa rota. Desconsidere repetições com outra configuração de slots ou desfecho.
- **3 rotas separadas**. [BosspiderSmoke](../../tests/XSharp.BosspiderSmoke/Program.cs) exercita a sala de 09, vulnerabilidade, recuo e restauração. Para X3/10, LevelSmoke aceita [`--godkarmachine`](encounters/X3-Godkarmachine.md) no checkpoint 2 e [`--press-disposer`](encounters/X3-PressDisposer.md) no 3. Os testes aplicam dano controlado. A verificação da escolha de rota após Byte não exercita essas duas lutas.

## Fora da contagem e lacunas

[Bit](encounters/X3-Bit.md) e [Byte](encounters/X3-Byte.md) já têm encontros intermediários, testes de resistência e opções `--bit-room` e `--byte-room` em 01 e 02. O catálogo de 30 exclui esses confrontos, os minichefes e as sequências de introdução.

Permanecem fora das lutas integradas de X1 o Vile da fortaleza, D-Rex, Velguarder e a sequência completa de Sigma. [BossHandoffSmoke](../../tests/XSharp.LevelSmoke/BossHandoffSmoke.cs) cobre a câmera e o agendamento de D-Rex até a criação do ator. Em X2 faltam sete revanches em 12, os confrontos dos X-Hunters e a sequência final. Em X3 as oito fábricas rejeitam a fase 12. Dr. Doppler e Sigma seguem fora do catálogo integrado.

**Nenhuma luta está certificada como cena completa** no [registro de filmes](../parity/verified-movies.json). A [comparação de Penguin](../parity/penguin-fight/README.md) usa cadência capturada. Dano injetado, invulnerabilidade e restauração determinística verificam aspectos específicos. A paridade exige comparar desde o quadro zero X, câmera, todos os atores, inclusive os invisíveis, e os demais estados a cada entrada, sem corrigir a simulação.
