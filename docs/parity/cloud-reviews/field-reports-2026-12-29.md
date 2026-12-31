# Field reports starting on 29 December 2026

[Working queue](field-reports-2026-12-27.md) · [Movie evidence](../packaged-replay-2026-12-29.md)

Reports below retain the reporter's wording in Portuguese. Keep each new
report, including a recurrence, separate from the subsequent diagnosis.
Times use UTC. Local directories, personal details and private attachments
are omitted.

## R01. Returning to the trilogy

> Priorize P01, X2 Morph Moth (begin with neons), com foco no primeiro retorno na coluna $19 no quadro 484 e controles 479, 483 e 490.

> Em seguida trate P02, X3 Frost Shield 733–734 e retornos posteriores, usando docs/parity/x3-frost-shield-boundary.md. Preserve P03, o trecho final de Penguin no X1, incluindo 286 e 527. Prossiga em P04 e nos relatos ainda em teste ou parciais. Entre as pendências de CF-0 está a diferença de uma visita na transferência gráfica ao retornar pelo checkpoint. A entrega já inclui a ordem das peças, a nova queda dos destroços e a saída sem pose. Não refaça correções sem regressão e evidência.

Track the admissions and controls in P01–P04. Keep the checkpoint transfer
separate from the [CF-0 exit and body controls](x2-mechaniloid.md).

## R02. X3 opening build, B157

Received at 13:00 UTC on a Windows checkout. The local path has been shortened.

> Erro de compilação:
>
> Erro (ativo) CS0122 "BaseEngine.X3WeaponPool()" é inacessível devido ao seu nível de proteção
>
> XSharp.Enemies.X3 · Intro\X3IntroShot.cs · 31

The enemy assembly at `673782f2` called an internal method in XSharp.
The validation host included a public declaration omitted from the
submitted file set. A separate Roslyn compile reported CS1061 at
the same call with the internal API and succeeded with the public API.
`8ac4b10c` exports just the existing method. `ca446c28` imports the
graphics namespace in three X2 test files which also failed a project
compile. The four X2 test groups passed 27 cases. Check the two complete
projects from a fresh build independently of the focused host.

## R03. X2 Sea Canthller beam order, B158

Received at 13:15 UTC with a private screenshot.

> Tanto o farol quanto o laser emitido pelo Sea Canthler deveriam estarem sendo renderizados antes do próprio inimigo. Da forma como está sendo renderizado, o início do farol e do laser acaba sobreponto o sprite do inimigo. Verifique se isso não é um problema de ordem de renderização ou de layer incorreto e corrija.

The screenshot shows the narrow beam crossing the opaque lower emitter.
Check the broad sweep and laser independently, with both object mask
phases and the fallback renderer. Keep B02 acquisition and aim unchanged.

## R04. X2 Strike Chain damage, B51 reopened

Received at 13:16 UTC after the previous mounted-gun checks.

> O problema do dano do Strike Chain ainda não foi corrigido.

Reopen the gameplay report. The latest message names no target or charge
level. The original report described a purple and green wall mount with
two further mounts on the ceiling. Verify actual health changes and the
path to an accepted damage event on both forms. Prior controlled visits
remain evidence only for their tested setup. Keep B65 sound and B113 weapon
position separate.

## R05. X2 Strike Chain on a Bubble Crab jellyfish, B51

Received at 13:19 UTC as a clarification of R04.

> Em uma das aguas vivas da fase do Crab. O problema parece ser talvez o dano por frame que não está sendo devidamente aplicado.

The stage has ten Jelly Seeker placements (event `$32`). Investigate the
contact cadence as well as the receiver's damage table. The charge level
and first affected frame were not specified. Check the outbound hook,
a held overlap and the return against a moving target.

At `056b3fe7` the [receiver correction](x2-jelly-chain.md) replaces generic
2/4 damage with 5/1 on admitted Strike Chain hits. Four engine cases
reproduced the problem before the change. All 30 focused cases and both
original routine tests passed. The private diagnostic ran both forms at
all ten placements. This does not identify the exact run from the report.

## R06. X2 Stag sandbox crash, B159

Received at 13:22 UTC. The supplied log and minidump are private.

> Ocorreu um crash no sandbox enquanto realizava testes na fase do Stag.

The Windows DX11 sandbox at `ca446c28` stopped on frame 17610 in stage 4,
checkpoint 1. The log identifies a missing `MorgunFlame` declaration on the
path from `Morgun.FireOne` through `EntityFactory.TryCreate` to
`RequireAssetPrecache`. The minidump includes the X2 module and the same
asset name. Check the first volley after loading, including when a previous
attempt had no free slots. Never disable the gameplay preload guard.

The [Morgun regression](x2-sandbox-recovery.md#stag-checkpoint-1-frame-17610)
now covers 25 cases with the child discovered from the parent. The real
checkpoint still needs a Windows DX11 run.

## R07. X2 Game Start ride, B107 and B160

Received at 13:23 UTC. The screenshot shows X looking left on the bike
during the approach. It does not establish the exact timing of the prompt.

> A cutscene no início da Intro Stage foi implementada de forma incorreta:
>
> - O `READY` deveria aparecer somente depois do X saltar da moto, pisar no chão e destruir as pernas do primeiro inimigo da fase. Verifique como essa cena ocorre no original, basta carregar Mega Man X2 e selecionar `Game Start`.
> - X está de costas, deveria estar de frente.
> - Se X está com partes da armadura, deveria aparecer usando partes da armadura ali na moto, correto?
> - Recomendo verificar a fundo essa cutscene no original, bastando iniciar o jogo pelo `Game Start`.

Check visible letters independently of the stage's internal start state.
Compare the pilot, the mount and the first enemy across release, landing
and leg destruction. A fresh game and an equipped sandbox start are
separate checks, as are the two checkpoint returns.

## R08. High-pitched sound in the factory, B161

Received at 13:24 UTC. The screenshot shows X above a small machine on a
brown platform, under a purple ceiling fixture and illuminated cables.
The exact sound command cannot be determined from the image.

> Nessa parte um som agudo ensurdecedor é emitido!

Check the trigger, repetitions and levels offline with output disabled
from channel creation. No screenshot, audio or machine data is included.

## R09. Relative sound levels and charging, B161

Received at 13:25 UTC as a clarification of R08.

> Tal som está presente no jogo original, mas não é tão alto e estridente assim. Tenho notado problema semelhante com outros sons, como o do próprio tiro carregando. Verifique se os jogos originais não possui um controle de volume para isso, pois no XSharp os sons parecem serem emitidos sem controle algum.

Preserve the intended effect. Check the original voice and mixer levels,
the extraction step, overlap and the playback gain for the charge loop
and the reported effect. Keep user volume settings unchanged.

## R10. X2 Moth scrap contact, B162

Received at 13:29 UTC. The screenshot shows a scrap corridor with an
orange door on the right. X stands next to a green pile at floor level,
another similar pile hangs to the left and two smaller pieces are aloft.

> Na fase do Moth, aparentemente alguns desses detritos que deveriam ser apenas parte do cenário, estão agindo como se fossem inimigos e causando dano ao X.

[The magnetic scrap study](x2-magnetic-scrap.md) identifies the three
graphics and the extra player damage call. Removing that call keeps
16 HP on all 120 managed traversals. Pararoid's actual attack still
has a separate contact path. The exact update in the supplied screenshot
remains unidentified.

## R11. Hold frame advance to resume at normal speed, B163

Received at 13:31 UTC.

> Apertar e pressionar o botão de frame advance, deveria avançar com o jogo normalmente após algum tempo pressionada tal tecla de atalho, é assim que funciona no BizHawk por exemplo.

A tap should still step exactly once. A sustained hold should switch to normal
game timing after a short delay, then leave the game paused on release.
Check keyboard repeat, focus loss, other pause commands and the configured binding.

The initial press now steps once, a 500 ms hold uses normal game timing
and releasing the key pauses again. Seven controller tests passed. Check
the actual bindings and focus transitions on a desktop host.

## R12. Location of the sharp effect, B161

Received at 13:32 UTC in response to the stage question for R08.

> X2, Intro Stage

Check the opening stage's own sound context. Counter Hunter I is a
separate control for related hardware, not the reported location.

## R13. X2 first Pararoid dive and arm order, B164 and B165

Received at 13:36 UTC. The supplied views show the insect at floor level
on the right, an antenna with no visible chassis, successive stages of the
rise and the assembled robot. No input indices were supplied.

> A cena desse primeiro miniboss da fase do Moth entrando no chão parece estar incorreta. Recomendo analisar novamente no original.
>
> Novamente percebe-se que você ainda não se atentou a ordem de renderização dos gráficos e layers, um dos braços do corpo robótico controlado pelo miniboss deveria estar sendo desenhado atrás das demais partes, enquanto aparece à frente.
>
> Recomendo instruir o agente que está realizando a análise de engenharia reversa pesquisar mais a fundo sobre ordem de renderização e layers.

Track the dive separately from the relative drawing order of both arms.
Check the insect, antenna, chassis and floor at every transition. For the
arms compare the queue, object priority, final ordering and opaque
overlap in each direction. Research request `ENG-20261229-07` also asks
for controls across the three games. Keep B94–B98 open on their existing
evidence until the corresponding behavior has been checked.

## R14. X2 Moth boss corridor crash, B166

Received at 13:38 UTC. The log and minidump remain private.

> Mais um crash, desta vez na fase do Moth enquanto estava no corredor do chefe.

In the Windows DX11 sandbox at `ca446c28`, stage 1, checkpoint 3, frame
39425, the first failing field is the horizontal pair passed by
`NativeCameraBoundsController.OnCameraUpdated` to the camera controller.
The log and dump contain `Inverted camera limits`. At the entrance edge
of the corridor the packaged lock requests equal left and right bounds.
Check how the native camera consumes that request, the following door
transition and ordinary wider bounds. The earlier Stag crash is unrelated.

[Native edge and door controls](x2-sandbox-recovery.md#morph-moth-checkpoint-3-frame-39425)
show why the two target words can cross. The fixed camera suite passes
45 cases. A desktop traversal is still open.

## R15. X2 weapon recontact and penetration, B167

Received at 13:40 UTC. This extends B51 beyond the reported jellyfish.

> Instrua o agente da análise de engenharia reversa a verificar o dano causado pelas armas nos inimigos comuns também, notei que o problema do Strike Chain também ocorre com outras armas como Spin Wheel e Speed Burner no qual mesmo que o disparo não mate um inimigo no primeiro hit, deveria causar danos contínuos até mata-lo. Talvez dependa do tipo de inimigo e da arma em si, alguma nuance ainda passada despercebida que pode controlar não apenas o dano da arma mas também sua penetração nos inimigos.

Research request `ENG-20261229-08` asks for receiver and weapon tables,
repeated contacts, vulnerability, hit-stop, continuation of the scan and
the conditions for projectile retirement. Trace each hit through both
normal and charged forms, moving and stationary contact, separation and
re-entry, a surviving target, two consecutive enemies and a blocked hit.
No input frame or second target was specified.

## R16. X2 Magna Quartz core and drones, B168

Received at 13:47 UTC. The screenshot shows X in the Crystal Snail
arena with the red core visible through the tilted crystal. The weapon
and first missed frame were not specified.

> Esse miniboss tem problemas com hitbox, na maioria das vezes não consigo atingi-lo. Lembrando que a parte que precisa ser atingia é o núcleo (que fica dentro do cristal), os drones são invencíveis e sempre refletem tiros.

Test alignment of the red core and its damage box at both orientations,
outer facets, invulnerability and drone reflection. Check shots that cross
more than one receiver on the same visit. B19 activation and B70 graphics
are separate controls.

## R17. X2 Crystal Snail shell and thruster, B169

Received at 13:51 UTC. One view shows a gap beneath the closed shell
before the life meter appears. The other shows the airborne shell,
the bright jet and several exhaust rings while the meter is visible.

> Snail não toca no chão durante sua apresentasção enquanto ainda está dentro do casco. Verifique se o posicionamento do propulsor dele está mesmo correto.

Check the initial floor, logical shell position, lowest visible tile and
first visible jet separately. Compare the exhaust anchor and released
rings as the shell changes position, including both facing directions.

## R18. X2 Ride Chaser armor on the indoor ramp, B79

Received at 13:53 UTC. The second report shows X facing right on a rising
indoor ramp in Overdrive Ostrich. The rider is blue despite equipped
parts. No inventory mask or first affected input frame was supplied.

> X continua sem armadura quando pilota uma Ride Chaser, mesmo quando ele está com armadura.

Keep B79 open. Check the actual mounted draw on level ground and on
both ramps with each individual part, mixed armor, the full set and no
parts. Verify the return to the ordinary sheet after dismount. See R07
for the separate Game Start rider.

## R19. X2 Ostrich crash on the Ride Chaser, B170

Received at 13:55 UTC with a private log and dump. The sandbox on
`ca446c28` stopped at checkpoint 2, frame 24306. An object graphics
switch requested a shared background plane after level asset loading
had closed. This is a different request from Morgun's flame in R06.

> Mais um crash, desta vez na fase do Ostrich enquanto pilotava a Ride Chaser proximo do final da fase. Me parece que suas últimas modificações foram um tanto descuidadas.

[The graphics transfer](x2-sandbox-recovery.md#overdrive-ostrich-checkpoint-2-frame-24306)
now uses the plane prepared while loading the map. All four tests of a
missing optional plane and eight cases using packaged stage graphics passed.
Check the original route again on DX11.

## R20. Recoverable sandbox failures, B171

Received at 13:56 UTC. Review the failure boundary in R06, R14 and
R19. Test whether the engine can proceed with valid state and make
the unexpected condition observable.

> Analise também se tais erros de fato deveriam causar um crash. Não seria possível o jogo simplesmente continuar correndo e apenas emitir avisos (warnings)? Tem certos tipos de erros que não precisam crashar o programa imediatamente.

## R21. Warning destinations, B171

Received at 13:57 UTC. Check the log, console and cases that warrant
a notice during play. Avoid a repeated message on each update.

> Os avisos obviamente seriam emitidos nos logs, no console e se necessário, na própria tela do jogo.

The [recovery rules](x2-sandbox-recovery.md#what-can-keep-running) and
[warning destinations](../../developer-console.md#engine-diagnostics) cover R20 and R21.
Eighteen factory and log cases passed, including a closed console, a failed
log path, rotation and a missed parent declaration. The in-game test checks
the notice text. Screen rendering remains a desktop check.

## R22. X2 Stag end of stage crash, B159

Received at 15:25 UTC. The attachment retry is the same incident.
The log and minidump stay private.

> Ainda ocorre crash no final da fase do Stag.

The DX11 host on `b278f85d` stopped on frame 6104 of stage 4,
checkpoint 1. The exception names `MorgunFlame`. The call from
`Morgun.FireOne` through the generic optional creation path and
`RequireAssetPrecache` matches [R06](#r06-x2-stag-sandbox-crash-b159).
The dump also contains the X2 module and that asset name. This build
predates the dependency fix. Keep the first-volley regression with
the cache closed, alongside the separate warning path for an optional
asset that really is unavailable. Repeat the route on Windows.

## R23. X1 Intro Stage Vile fight crash, A18

Received at 15:30 UTC with a private log and dump.

> Mais um crash, desta vez na Intro Stage do X1, na luta contra Vile.

The DX11 host at `b278f85d` stopped with a null reference on frame
12408, stage zero, checkpoint 2. `RoadAttackerCarrier.OnThink` called
`RoadAttackerPassenger.AdvanceCombat`. The first read after the
weapon scan and flash update dereferences the combat controller's sound
request. Check the lifetime of that controller when a weapon consumes
the last HP, as well as the actual rescue and armor retirement paths.

## R24. X3 opening cutscene crash, B172

Received at 15:33 UTC with a private log and dump.

> Na Intro Stage do X3 também ocorre crash, justamente no início, na cutscene.

On `b278f85d` the DX11 host stopped at frame 2039, stage zero,
checkpoint zero. The carrier spawn from `AdvancePlayerControl`
reached `ContentObjectSlotPool.TryAllocate` with an owner that already
held an allocation. Inspect the plane retirement and reuse of entity
indices between the two requests. Preserve the duplicate-owner check.
An exhausted pool is a separate outcome.

## R25. X3 Blast Hornet stage selection, B173

Received at 15:36 UTC. The selector shows game X3, level 01 (Weapons
Factory Stage), checkpoint zero. The status line only shows the generic
reflection wrapper. The image does not identify the underlying exception.

> Tentei carregar o stage do Hornet no sandbox e ocorreu uma exceção, porém os detalhes da exceção não foram exibidos em nenhum lugar (nem mesmo no console) e nem registrados nos logs.

Check startup and switching separately. Retain the actual cause, load
context and exception chain if a previous level must also be restored.
The console and local log must work while the selector is still open.
Keep the selector usable when a package is rejected.

## R26. X3 Blizzard Buffalo Snow Rider variants, B174

Received at 15:39 UTC. The report shows the ledge by the broken
overpass, with the player to the left of the mounted enemy.

> Este inimigo na fase do Buffalo deveria aparecer aqui sem o veículo que ele dirige. Não são todos que aparecem dirigindo esse veículo, apenas alguns deles. Acredito que no jogo original, algum bit da subid desse inimigo deve controlar esse comportamento.

Compare the original event IDs, subtype and placement path for the
mounted and unmounted actors, including the separate rider after the
vehicle breaks. The proposed bit is a hypothesis.

## R27. X3 Blizzard Buffalo ice during a jump, B175

Received at 15:40 UTC. The screenshot shows X off the floor over the
Snow Rider on a bridge, with ice around his feet.

> X não deveria ser congelado no ar por esse inimigo.

Trace projectile contact and the player's subsequent motion separately.
Compare a rising jump, the apex, falling, the landing visit and standing
on the same floor. Preserve legitimate ground capture and release.

## R28. X3 Gravity Beetle stage selection, B176

Received at 15:43 UTC. The selector shows game X3, level 03 (Airborne
Aircraft Carrier Stage), checkpoint 1. Like R25 it shows a generic
invocation error. The underlying failure may be different.

> Também ocorre exceção desconhecida ao tentar carregar o stage de Gravity Beatle.

Compare both initial load and a switch to this checkpoint, with
checkpoint zero as a control. Keep rollback errors distinct.

## R29. X3 Volt Catfish stage selection, B177

Received at 15:46 UTC. The selector shows game X3, level 05 (Power
Control Center Stage), checkpoint 0, and the same outer exception as
the Hornet and Gravity Beetle reports.

> Exceção desconhecida ao carregar o stage do Catfish também.

Compare the package, available variants and loading from another
stage. A matching outer exception does not prove a shared cause.

## R30. X3 Crush Crawfish stage selection, B178

Received at 15:47 UTC. The selector shows game X3, level 06
(Shipyard Stage), checkpoint 0. The message extends R25, R28 and R29.

> Crawfish também.

Include this selection in the loaded-stage and cold-start matrix.
Check the active asset set and the underlying exception.

## R31. X3 Rock carrier order, B179

Received at 15:48 UTC. The capture shows a rock suspended under a
carrier at the top left of a mine passage. A dark, circular foot
covers part of the rock. No frame number was supplied.

> Problema de ordem/layer de renderização com esse inimigo que segura essa pedra. Uma das patas dele está aparecendo à frente, sendo que deveria aparecer oculto pela pedra.

Check the rear and front attachments against the held payload,
including the first held image, both directions and the release.
Compare the hardware sprite order within the layer separately from
the priority against the background.

## R32. X2 and X3 green buster shot on bosses, B180

Received at 15:52 UTC.

> O tiro verde não deveria causar o dobro de dano nos bosses do X2 e X3.

Compare the first charge tier with a regular pellet on the same
vulnerable boss state in each game. Record damage and the number of
accepted hits separately. Include a full charge and ordinary enemies
as controls, and preserve X1. No particular boss or frame was specified.

## R33. X3 Neon Tiger stage selection, B181

Received at 15:52 UTC. The selector shows X3 level 08, Safari Park
Stage, checkpoint 0, and the same generic invocation error as R25.

> Mesmo problema de erro desconhecido, desta vez na fase do Tiger.

Check a direct load and a transition into the stage. Keep this entry
separate from the other failures until their inner exceptions are known.

## R34. X3 Vile Stage selection, B182

Received at 15:52 UTC. The selector shows X3 level 09 (Vile Mk-II),
checkpoint 0. The screenshot shows the invocation wrapper.

> Vile stage.

Exercise both direct load and a switch from a running X3 stage. This
report is independent of the X1 battle in R23.

## R35. X3 Doppler Stage 1 selection, B183

Received at 15:53 UTC. The selector shows X3 level 10, checkpoint
0. The error displays the invocation wrapper again.

> Doppler I

Check the first fortress load on its own and after loading another
stage. Preserve the cause and the attempted level in the diagnostics.

## R36. X3 Mosquitus encounter, B184

Received at 15:54 UTC. The screenshot shows X alone in the chamber
with round supports and a window over a mountain range.

> Mosquitus ainda não foi implementado.

Review the Doppler II event, entry requirements, X and Zero branches,
attack cycle, collision, destruction and the outcome for the saber.
Test the conditions where the encounter should be absent as well.

## R37. X3 player behind the climbing snail, B185

Received at 15:54 UTC. The provided image shows X standing on a
wall-mounted platform beside spikes. The upper part of the snail
overlaps his head and chest.

> X sendo renderizado atrás da cabeça desse caracol, sendo que deveria estar à frente.

Check X against the head and platform independently on both walls,
including approach, boarding and departure. Compare object order
within a layer as well as the priority against the background.

## R38. X3 Volt Kurageil entrance, B186

Received at 15:57 UTC. The screenshot shows the darkened arena in
Doppler II, with the boss health gauge visible.

> Problema na apresentação do Volt Kurageil. X ao passar pela segunda porta, ao cair na arena ele faz isso com a animação de walking ao invés da animação de falling. A música de introdução do boss não é tocada, ao invés disso a música do stage continua tocando até que a luta contra o boss comece.

Check the first unsupported update after door two through landing,
then the intro cue, life fill and fight cue in order. Test the playback
requests silently and keep the dry approach and the alternate route
as controls.

## R39. X3 Volt Kurageil projectile origin, B187

Received at 15:57 UTC. The image shows a three-lobed orange shot
to the right of Volt Kurageil near the waterline, with X on the
upper right wall.

> A origem do disparo desse tiro do Volt Kurageil está incorreta.

Identify which attack and emitter supply the initial position. Compare
the spawn, first submitted image and first movement separately with
the opposite side and adjacent poses. No input frame was provided.

## R40. X3 Volt Kurageil detached claw, B188

Received at 15:59 UTC. The screenshot shows the lower left claw
separated from the boss with its support exposed.

> Esse ataque lançado pelo Volt Kurageil (parte do corpo dele) deveria refletir tiros caso fosse atingido, a partir do momento que fosse desprendido de seu corpo.

Check an overlapping shot on the last attached update, first detached
update, outbound flight, return and reattachment. Distinguish a
reflected shot from a destroyed projectile and from a hit on the boss.

## R41. X3 Doppler Stage 2 with Vile alive, B189

Received at 16:00 UTC. The selection is X3 level 11, Vile alive
(Vile Mk-II), checkpoint 0. The message is the invocation wrapper.

> Doppler II com Vile vivo gera exceção desconhecida ao carregar.

Compare the two variants of the same package at checkpoint zero.
The previously shown Volt Kurageil fight belongs to a different
route. Do not combine the two level selections in the results.

## R42. X3 boss rush return music, B190

Received at 16:01 UTC. The image shows X back on the central pad
in the Doppler III teleporter room after defeating a refight boss.

> No boss rush do X3, ao derrotar um boss, quando X teleporta de volta para a sala das capsulas de teleport, a música de boss fight continua tocando.

Compare the defeat cue, teleport and room-entry request across the
eight destinations. Check the final return and ordinary stage
victory separately. Inspect requests with no speaker output.

## R43. X3 boss rush exit, B191

Received at 16:03 UTC. The image shows X dashing through the right-hand exit in the Doppler III teleporter hub.

> X consegue sair da sala de cápsulas de teleport do boss rush sem precisar derrotar todos os bosses. Essa porta só deveria ser ativa quando todos os 8 mavericks fossem derrotados no boss rush.

Check all 256 refight masks, including each seven-win combination, the last win and re-entry after a death. Keep ordinary stage clears separate from the current refights.

## R44. X3 ceiling attack at floor level, B192

Received at 16:04 UTC. The image shows a ceiling device emitting a vertical line of bright segments beyond the right exit of the teleporter hub.

> Verifique se a renderização do ataque desse tipo de inimigo está correta, até onde eu me lembre não deveria renderizar além do chão.

Identify the device from its placement. Measure the last emitted segment, visible pixels, floor priority and the damage region independently. Keep partial overlap and fully exposed tiles as controls.

## R45. X3 floor masking clarification, B192

Received at 16:05 UTC. Follow-up to [R44](#r44-x3-ceiling-attack-at-floor-level-b192).

> Se renderiza além do chão, deveria ficar atrás delem talvez. Cheque isso no jogo original para ter certeza.

Establish whether the original submits the last segment below the
floor and lets foreground tiles cover it. A rendered silhouette alone
does not establish where the collision ends.

## R46. X3 Doctor Doppler chamber, B193

Received at 16:05 UTC. The room has closed doors on both sides, a red lens in the center and X waiting alone on the floor.

> Doppler ainda não foi implementado.

Identify the two type 3 events for actor $48, their admission conditions and which initializes the actual encounter. Check a normal entry after all rematches separately from a direct start.

## R47. X3 final stage background gap, B194

Received at 16:06 UTC. The capture shows a full-width horizontal black band above X. The HUD remains visible, with foreground steps and a raised platform below.

> Parece ter um problema com o background nessa parte da Final Stage do X3.

Compare the room layout, background scroll registers, map wrapping, loaded tiles and visible layers across the seam, including neighboring camera rows.

## R48. X3 horizontal entrance and final battles, B195

Received at 16:07 UTC. X stands in the purple room at the horizontal opening in the floor. Neither boss is visible.

> Nem Sigma e nem Kaiser Sigma no X3 foram implementados. A porta horizontal que dá acesso à essa sala também não foi implementada.

Track three separate checks. Test activation and closure of the horizontal door, the first battle and its handoff to Kaiser Sigma. Verify the transition from a normal approach and a fresh checkpoint.

## R49. New LevelSandbox session and crash, B196

Received on 30 December at 01:55 UTC. The report refers to two logs and a dump from the same process. The attachments remain private.

> Segue em anexo os logs e crashes mais recentes do sandbox.

Correlate the session sequence with the fatal call, assembly revision and dump. Separate recoverable warnings from the error that terminated play. Check both the failing path and the next playable action.

## R50. X2 Intro rider order and armor after the jump, B197

Received at 10:30 on 30 December UTC. The four images show overlap, the jump, the landing and the return to player control.

> O personagem Green Biker Dude nessa cutscene da Intro Stage do X2 deveria aparecer atrás do X e não à frente. pós X saltar da Ride Chaser nessa cutscene, ele fica totalmente sem armadura, mesmo que ele já estivesse usando armadura antes.
>
> Ainda noto que você não está tomando cuidado com a ordem (prioridade) da renderização dos gráficos de acordo com o original. Você fez uma reavaliação sobre isso? Se não fez, recomendo fazer.

Compare object order and sprite priority in the original. Check every visible part of both riders and retain the configured equipment through takeoff, landing and release. Revisit drawing priority outside this scene as well.

## R51. X2 Intro exterior disappears at the factory entrance, B198

Received at 10:34 on 30 December UTC. The three images show the red entrance pillar at successive camera positions. A solid dark fill replaces sky and dunes on the left while the opening remains visible.

> Após X andar um pouco nessa região da Intro Stage do X2, o background some de repente, o que está incorreto.

Compare the original background scroll, tile selection and layer masks through the transition. Check walking forward and back and starting at the nearby checkpoint.

## R52. CF-0 hatch with stored charge and incoming teleport, B199

Received at 10:37 on 30 December UTC. One image shows the encounter. The four following images show a descending beam, materialization at the unopened hatch and the standing pose in the air.

> Se X entra na sala do CF-0 com o buster carregando, após a sequencia de travessia ele dispara o tiro sozinho.
>
> Quando X respawna na luta contra CF-0, ele atravessa a porta ainda no estado de chegada (teleport), mas ao tocar a porta ele deveria continuar nesse estado, porém aparentemente no XSharp ele entende que ao tocar na porta o estado de teleporting foi encerrado, o que é incorreto, ao menos da forma como está sendo feita no XSharp.

Trace charge and button transitions on the initial crossing and the separate arrival state on a checkpoint retry. Compare the original hatch, collision, camera, player requests and first actionable frame.

## R53. CF-0 respawn leaves X stuck after landing, B200

Received at 10:38 on 30 December UTC. Continuation of R52. X remains in the arrival pose on the central platform while the encounter is active.

> Ainda sobre o respawn do X na luta contra CF-0, ao tocar a plataforma ele fica nesse estado, preso, sem poder se mover, mesmo quando a luta contra o boss inicia.

Verify the player finishes arrival on the platform, regains actual movement and can shoot during combat after dying in the encounter.

## R54. CF-0 hit after a stuck arrival sends X to the ceiling, B201

Received at 10:38 on 30 December UTC. These two reports follow R53. The final view shows X against the ceiling in a hurt pose.

> Ao ser atingido, fica assim, subindo indefinidamente.
>
> Até tocar o teto.

Check gravity, recoil, animation and input recovery after a real enemy hit, from the checkpoint and after a lost life.

## R55. CF-0 defeat performance, B202

Received at 10:40 on 30 December UTC. The frame-rate drop was reported during destruction.

> Durante a explosão do CF-0 o fps caiu para baixo de 30. Analise se essa sequencia de explosão foi implementada corretamente e se não está consumindo muitos recursos de processamento de forma indevida.

Measure work and allocations across battle, destruction and departure. Check the original timing, slot use and number of visible effects. Distinguish simulation and rendering evidence from an actual Windows frame-rate measurement.

## R56. X2 Intro return past the impact, B203

Received at 10:41 on 30 December UTC. The image shows X standing in the desert with the entrance completely out of view.

> X não deveria poder se mover para além da região de impacto da Ride Chaser no primeiro inimigo da Intro Stage do X2, assim que X chegasse ali deveria ser estabelecida uma trava de câmera que limitasse seu movimento para a esquerda.

Trace the left clip, effective camera edge and marker changes as the introduction releases X and the road scroll ends. Hold left after the impact and again after entering the factory.

## R57. Morph Moth laser and body order, B204

Received at 10:48 on 30 December UTC. The active beam crosses the left leg but the leg covers it. The request also asks for a broader check of the priority mechanism.

> O laser disparado por Moth está totalmente atrás dele. Deveria sobrepor partes do corpo dele como nas pernas. Novamente o mesmo problema de prioridade de renderização, sugiro reanalisar no original como isso é feito e aplicar corretamente no XSharp.

Measure actual hardware submissions and opaque coverage of the laser, legs, body, hands and wings. Check for map priority and order within a single object as well as between objects.

## R58. Sponge rain and moving platforms, B205

Received at 10:49 on 30 December UTC. X is standing on the first rising platform. The image reports 40.28 fps and 24.83 ms per frame.

> O fps cai abruptamente nessa parte da fase do Sponge, talvez por conta da chuva.

Measure the rain, moving platforms, terrain and drawing costs separately at the same camera position. Compare dry and wet paths without reducing the visible effect.

## R59. Sponge pipe edge, B206

Received at 10:51 on 30 December UTC. X appears to stand inside the left lip of the gap between two pink pipes in rain.

> Problema de colisão aqui.

Check both sides of the opening, the surface X actually lands on and the foreground cutout, including the collision flags in the original.

## R60. Sponge sun and fog, B207

Received at 10:51 on 30 December UTC. Two additional weather states are missing from the reported scene.

> Na fase do Sponge, resta implementar outros dois tipos de climas que podem surgir ali: o de sol e o de névoa.

Check triggers, duration, transition, gameplay and drawing for both effects against the supplied original, together with the existing weather.

## R61. Stage music through the final boss door, B208

Received at 11:12 on 30 December UTC. The request concerns the door on the right of the entrance corridor.

> Quando X termina de atravessar uma porta que dá acesso ao boss do stage (a porta da ponta direita do corredor), era esperado que durante a travessia, ocorresse um fadeout do volume da trilha do stage.

Check each game's trigger, fade rate, channel handoff and completion. Compare the first door, final door and any encounter with its own introduction.

## R62. Wire Sponge whip tip and cable, B209

Received at 11:14 on 30 December UTC. The screenshot shows a leftward horizontal throw. The metal tip is several pixels beyond the green cable.

> Parece que a ponta do chicote do Sponge está desacoplada do cabo.

Check the tip, every link and the hand against the original on both sides. Include extension, contact and retraction.

## R63. Wire Sponge whip gaps during retraction, B210

Received at 11:15 on 30 December UTC. Seven screenshots show the returning tip moving through disconnected runs of green cable. Some links remain beyond the moving tip.

> Encontrei problemas na hora que ele retrai o chicote, com algumas descontinuidades ao longo do cabo e outros problemas de renderização.

Track each link before and after the turn, its retirement order and any overlay on the tip or the hand separately from the extension report.

## R64. Wire Sponge thrown spikes and sprouts, B211

Received at 11:16 on 30 December UTC. The image shows the hanging throw, a small orange projectile in flight and two rooted spikes on the left.

> Verifique também se os espinhos que ele lança estão mesmo sendo desenhados corretamente.

Check the airborne image, growth, orientation, order and placement of segments on floor and walls using the original.

## R65. Wire Sponge planted spikes when the special attack starts, B212

Received at 11:17 on 30 December UTC. Rooted spikes disappear without the expected explosion animation.

> Quando Sponge vai realizar seu desperate attack, os espinhos que estavam plantados no chão deveriam explodir (com uma animação de explosão), mas no XSharp eles simplesmente desaparecem.

Check the activation signal, which slots request explosions, order of damage removal and graphics in the original.

## R66. Wire Sponge overhead cable priority, B213

Received at 11:18 on 30 December UTC. Sponge is suspended over one rooted spike. The green tether draws across the raised hand and the upper body.

> O cabo que Sponge usa pra se pendurar no teto também sofre do mesmo problema de prioriade de renderização.

Verify body, ceiling hook and vertical links where they overlap, including ceiling tiles and the lift and release transitions.

## R67. Wire Sponge planted spikes destroyed by X, B214

Received at 11:19 on 30 December UTC. This also occurs when X destroys the rooted target with a shot.

> Os espinhos plantados no chão pelo Sponge também não explodem quando são destruídos pelo X, simplesmente desaparecem.

Compare lethal, nonlethal and rejected hits with special-attack cancellation. Check effect count and timing at each segment.

## R68. Boss body reappears after the explosion, B215

Received at 11:21 on 30 December UTC. After the explosion the intact body reappears in front of the arena with the life bar empty.

> Após Sponge terminar sua sequencia de explosão ao ser derrotado, por um frame ele reaparece, o que não deveria ocorrer. Verifique se isso não é um bug exclusivo do Sponge ou se ocorre com todos os bosses do jogo, então corrija-os.

Inspect shared and per-boss paths as well as split defeat and rematch. Check actual draws across the last burst, completion and removal.

## R69. Initial facing at Morph Moth checkpoint 3, B216

Received at 11:25 on 30 December UTC. The screenshot shows X facing right just to the left of a tall grate at the start of a route to the left.

> No spawn número 3 da fase do Moth, X não deveria aparecer de face para à esquerda após o spawn? Verifique isso no jogo original e confirme se está correto. Talvez existam spawns em que a direção para qual X aponta importa, necessitando saber o que no jogo original é usado para representar tal comportamento.

Verify the checkpoint number against the coordinates. Trace player initialization in the original with no input and compare all other starts.

## R70. Enemy volley before X in Wire Sponge, B217

Received at 11:26 on 30 December UTC. Three green shots travel into the room while READY is visible, with one still level with the beam on entry.

> Antes mesmo de X spawnar no spawn número 1 da fase do Sponge, um inimigo que estava ali já está ativo e atirando, creio que não seja esse o comportamento esperado de acordo com o jogo original.

Identify the shooter and trace event admission and AI ticks independently of rendering. Compare the original entry and ordinary in-level approach.

## R71. Player priority during teleport, B218

Received at 11:27 on 30 December UTC. The question concerns both the arrival and the departure, including frames before and after the beam.

> Verifique também no jogo original se quando o X está no estado de spawn ou teleporting (entrando ou saindo da fase), se a prioridade de rendererização dele não deve ser a maior possível.

Trace priority bits and object ordering separately. Check arrival and exit, including stage exceptions and the return to ordinary priority.

## R72. Sea Canthler during READY, B219

Received at 11:29 on 30 December UTC. Sea Canthler has entered from the lower left before READY clears and is further into the screen as the beam arrives.

> O problema apontado no spawn do Sponge parece ser geral, percebi o mesmo problema no spawn número 1 da fase do Crab. O Sea Canthler é ativado antes mesmo do X terminar de spawnar, sendo que (até onde me recorde) no jogo original isso só ocorre após X terminar de spawnar.

Compare the sandbox and campaign gates for Sponge and Crab with original player and actor visits. Check level admission as well as movement.

## R73. Bubble Crab underwater colors after checkpoint 1, B220

Received at 11:30 on 30 December UTC. Sea Canthler and X are darkened next to a purple structure. Further right the background is harsh teal and black and even the HUD appears dark.

> Percebe-se aqui também um problema de renderização dos gráficos ao fundo, exibindo cores (paletas) não esperadas.

Compare the original palette loads, brightness and color math with the scene entered from the checkpoint and from the beginning of the stage.

## R74. Recheck the original stage entry paths, B221

Received at 11:31 on 30 December UTC. The color failure may share the same cause as the earlier Morph Moth checkpoint 1 issue. Check the common path before specific rooms.

> Tal problema parece ser o mesmo que ocorria no spawn número 1 da fase do Moth, ou seja, parece ser um problema geral e não específico daquele stage, um problema com a forma como os spawns funcionam. Analise novamente como os spawns funcionam nos jogos originais e aplique as devidas correções.

Trace record data, initial graphics and palette state, spawning gates and player admission in each game. Include the third Bubble Crab image showing the brown horizon and a dark HUD to the right of the checkpoint.

## R75. Bubble Crab checkpoint 2 water line, B222

Received at 11:32 on 30 December UTC. The corridor is submerged through arrival. The water then falls when X steps forward.

> Verifique no jogo original se o spawn número 2 da fase do Crab deveria já começar inundado para só então ocorrer a drenagem da água. Aqui a drenagem ocorreu apenas quando eu avancei um pouco para frente com o X após o spawn.

Trace the original entry, camera admission and the player coordinate comparison on both sides. Separate the initial water line from its palette.

## R76. Flame Stag gas nozzles and buster contact, B223

Received at 11:37 on 30 December UTC. X fires left between two horizontal gas nozzles. A small pellet is travelling up and back toward the right.

> Verifique se esses emissores de gás deveriam mesmo repelir tiros do X.

Identify the placed housing and the emitted gas separately. Compare small, charged and returning pellets in the original receiver.

## R77. Gas Pipe flame reflects shots, B224

Received at 11:38 on 30 December UTC. A shot is deflected next to a burning nozzle while Morgun crosses the stream. The projectile travels back up to the right.

> Até mesmo as chamas estão repelindo tiros, isso não deveria ocorrer.

Check mixed overlaps, dormant and burning phases. Retain the damage inflicted on the player by contact with fire.

## R78. Morgun reappears after destruction, B225

Received at 11:39 on 30 December UTC. The vertical section with Gas Pipes has two visible Morgun bodies at different heights.

> Esses esquilos robóticos (que incendeiam os emissores de gás) não deveriam respawnar após serem destruídos.

Track each original placement independently. Compare a lethal hit with offscreen retirement and a fresh checkpoint load.

## R79. Weapon meter uses a retired texture after a renderer reset, B226

Received at 11:39 on 30 December UTC. The private log names build `17a0d9fc`, X2 stage 04, checkpoint 1, frame 182149. The SDL backend rejected a texture from another device when the weapon HUD rendered the icon. There was also a matching private minidump.

> Ocorreu um crash ali.

Trace the device reset and its preparation of the icon atlas. Keep the renderer ownership check intact and protect other graphics from the same stale reference.

## R80. Alarm and searchlight frame time in Magna Centipede, B227

Received at 11:43 on 30 December UTC. The moving cone and sentry view shows 34.90 FPS (28.66 ms). The red alarm shows 39.84 FPS (25.10 ms).

> Os alarmes da fase do Centipede ainda fazem o fps cair abruptamente.

Measure the moving searchlight window and full red alarm separately, alongside the rain and CF-0 sequence. Preserve alarm logic, masks and colors.

## R81. Flying enemy clipped by the elevator column, B228

Received at 11:44 on 30 December UTC. The screenshot shows only the rear half of the purple flying enemy as it crosses the column between the searchlight and the blue sentry.

> Aquele inimigo voador à esquerda não deveria ser renderizado atrás daqueles tiles. Novamente o clássico problema da prioridade de renderização de gráficos.

Identify the stage event and compare its OBJ and map priority with the actual column drawing pass.

## R82. Upper block in the Centipede stack, B229

Received at 11:45 on 30 December UTC. The top of the right column shows the same gray skull and red core as both supporting columns.

> O bloco de cima era pra usar uma paleta diferente dos demais.

Compare the active block and the stationary tiles in this stack. Verify which one changes palette and when.

Clarified at 11:45 UTC. The color identifies breakable blocks in every formation.

> Seriam os blocos destrutíveis, eles possuem coloração diferente dos não destrutíveis.

## R83. Installed formation repeats on camera reentry, B230

Received at 11:46 on 30 December UTC. The upper block returns to its starting height as the four lower blocks remain stacked.

> Uma vez que os blocos se movem e são montados ali, eles não deveriam reaparecer em suas posições originais e realizarem a sequencia de montagem novamente.

Compare the source placement flag after installation, removal by a shot and scroll-out during movement. Test leaving and revisiting the same columns.

## R84. Chop Register and the sprite priority audit, B231

Received at 11:48 on 30 December UTC. The sword tip is cut by the floor. The same class of overlap affects the flying enemy and other actors.

> Chop Register deveria ser renderizado à frente dos tiles do mapa. Novamente o clássico problema de prioridade de renderização de sprites que merece revisão geral de tudo que foi implementado até então.

Audit shared composition and the actor inventory. Separately check OBJ queue order, OBJ priority against the map, state transitions and exceptions.

## R85. Chop Register reward after the explosion, B232

Received at 11:49 on 30 December UTC. The report describes a guaranteed pickup on defeat.

> Chop Register no original sempre dropa algo após explodir. Verifique tal lógica no original e corrija-a no XSharp.

Check death dispatch, reward selector and allocation in the original. Preserve the explosion timing and avoid duplicates.

## R86. Blocks missing from the scanner shaft, B233

Received at 11:51 on 30 December UTC. The upper view is empty during targeting. The lower view shows a continuous wall under the shaft. The suggested source for the falling sprites is that lower wall.

> Nessa seção, ainda não foi implementado a chuva de blocos.
>
> Os blocos que me refiro que deveriam chover naquela parte, são retirados de tiles que se situam logo abaixo (fora do alcance da câmera, vide segundo print em anexo). Ao que parece, o jogo original simplesmente transporta tile por tile (talvez de forma aleatória) para cima, fazendo-os cair na forma de um sprite que ao tocar o chão, se transforma no tile original.

Trace shaft entry, source cell order, actor creation, gravity, impact and map writes, including both slot settings.

## R87. Scanner lock cue, B234

Received at 11:51 on 30 December UTC. The scanner reaches X in the shaft but does not play the expected signal.

> Quando a mira me alcança, não toca o som característico emitido por ela.

Verify the lock condition and sound command, including release and subsequent locks.

## R88. Raider Killer entrance effect, B235

Received at 11:51 on 30 December UTC. The image shows a fully opaque opponent in the entrance room with the scanner console behind it.

> A apresentação do Rider Killer não exibe o efeito esperado.

Trace the scanner to room handoff, palette and display registers during materialization in each slot mode.

## R89. Raider Killer shots pass through, B236

Received at 11:53 on 30 December UTC. Some shots pass through without damaging the enemy.

> Algumas vezes meus tiros atravessam Ride Killer sem atingi-lo. Verifique se sua hitbox foi implementada corretamente.

Check buster contact on the body, arms and other hitboxes in each pose. Include immunity gates separately.

## R90. Magna Centipede teleport presentation, B237

Received at 11:54 on 30 December UTC. Four frames show a uniform reduction around the body during the start of a teleport.

> O efeito de teleport do Centipede ainda está incorreto. Verifique no original como é feito e corrija no XSharp.

Compare the native transform command, image source, priority and visibility throughout the departure and return.

## R91. Icy slope speed through a dash or charged Speed Burner, B238

Received at 11:58 on 30 December UTC. The crystal cave image shows the charged burner leaving a downhill ice ramp immediately before a drill enemy.

> A velocidade de um declive escorregadio deveria se somar com a de um dash comum ou a de um Speed Burner carregado. Verifique como isso é feito no original e corrija no XSharp.

Trace the stored dash and slide velocities, signed external displacement and the last grounded visit. Check both directions and the transition into the air.

## R92. Weapon selection while piloting a Ride Armor, B239

Received at 11:59 on 30 December UTC. The image shows the X2 drill armor with a special weapon already selected.

> X deveria poder trocar de arma enquanto está em uma ride armor, ao menos nas ride armors do X e X2.

Verify the mounted path for weapon cycling, pause selection and retention on dismount. Keep the vehicle actions and X3 rules independent.

## R93. Ride Armor pilot priority, B240

Received at 12:00 on 30 December UTC. The pilot appears at the wrong depth while the vehicle is active. The previous image also shows the weapon meter.

> Além disso, ainda pode-se perceber um problema de prioridade de renderização do X em relação a ride armor.

Audit the pilot, body, arms and effects as a composite. Cover the reciprocal overlaps while facing either way.

## R94. Drill armor landing on the crystal bridge, B241

Received at 12:00 on 30 December UTC. The vehicle is standing on the intact narrow horizontal strip between the shaft wall and the taller cliff.

> Esse chão de cristal na fase do Snail deveria se quebrar assim que a ride armor aterrissa ali.

Locate the encounter and trace the native landing condition, map mutation, collision and debris. Check X on foot and adjacent solid tiles as controls.

## R95. Ride Chaser boarding cue, B242

Received at 12:04 on 30 December UTC. Two images show the stationary vehicle and the first downhill stretch with X aboard.

> Quando X monta em uma Ride Chaser, o som emitido no XSharp é o mesmo som que ela emite quando vira. No jogo original isso não ocorre.

Trace boarding and turning separately in the X2 sound dispatch, including command order, bank and the first running request.

## R96. Ride Chaser hull damage, B243

Received at 12:06 on 30 December UTC. The report concerns the ride through Overdrive Ostrich after boarding.

> X fica invencível quando está na Ride Chaser no XSharp, o que não deveria ocorrer.

> Explicando melhor, a Ride Chaser fica invencível.

The clarification concerns the durability of the vehicle itself. Trace
the hull receiver, damage, blinking, destruction and release of the
rider. Keep the player's HP as a separate control.

## R97. Extra life sound stops early, B244

Received at 12:07 on 30 December UTC. The report concerns the duration of the pickup sound. The preceding section is X2.

> X ao coletar uma vida, no XSharp o som toca apenas os primeiros frames do som característico e logo se encerra. Alguma coisa está fazendo esse som ser encerrado cedo demais.

Check source extent, loop and stop requests, shared channel reuse and removal of the pickup object. Compare walking and mounted pickups.

## R98. Jump under the low corridor ceiling, B245

Received at 12:08 on 30 December UTC. The four views show the stance moving down and a transient jump pose through the floor before the original stance returns. The HUD has Spin Wheel selected.

> Quando X está nesse corredor estreito, se eu pressionar pulo acontece algo que não deveria ocorrer no jogo original, conforme mostrado nas imagens em anexo.

Locate the matching ceiling. Compare jump admission, velocity, upward and supporting hits and the selected pose. Check the open edge and adjacent heights as controls.

## R99. Frozen dash jump in the same passage, B246

Received at 12:09 on 30 December UTC. A second approach is near the left lip of the same two-cell gap. The pose overlaps the floor while the player remains wedged at the upper edge.

> Se eu tentar dar um dash ali dentro e depois um pulo com dash, ocorre isso (vide imagem em anexo). Ele fica congelado nessa animação.

> Fica congelado nessa animação enquanto eu estiver segurando botão de pulo.

The freeze lasts while jump is held. Check jump admission from pre-dash
and active dash, floor and ceiling order, the release tick, movement to
open ground and restoration of the idle pose.

## R100. Missing rocket contact in Overdrive Ostrich, B247

Received at 12:10 on 30 December UTC. The first image is at the bottom left ledge in the vertical launch shaft, with the rocket still at rest.

> O foguete do stage do Ostrich está sem colisão.

> Antes tinha colisão na base dele, só não havia colisão na parte superior. Ocorreu alguma regressão. Corrija tal problema e evite que ele reapareça no futuro por meio dos testes.

The base used to block movement. Compare the earlier revision with
the actual loaded shaft. Check lower and upper boundaries separately,
including top and side contacts, lifting, release and nearby architecture.
Keep a regression at the placement as well as the contact routine.

## R101. Rocket shoulder and launch sequence, B248

Received at 12:11 on 30 December UTC. X was able to land to the right of the narrow section. The screenshot corresponds to the shoulder of the wider lower shape.

> Por algum motivo consegui pousar ali.

> A cutscene do foguete também não está totalmente correta, sugiro analisar no jogo original como ela ocorre de fato.

Check the original two-rectangle pass, the first frame of control loss, pose, camera, shake, light, attacks, transfer and fall.

## R102. Clouds after the rocket flight, B249

Received at 12:12 on 30 December UTC. The capture shows black and white clouds over dark blue rectangles. The HUD is visible and the title bar reads 37.40 FPS, 26.74 ms. The intended dunes and bright sky appear only when X later moves left.

> Após tal cutscene, quando X atinge a arena do Ostrich, isso ocorre.

> Quando andei um pouco para a esquerda, o background finalmente apareceu da forma correta.

Compare the actual shaft transfer with direct entry. Inspect palette and tile updates, transparent pixels, camera and timing at the first visible arena frame.

## R103. Ostrich not admitted after shaft drop, B250

Received at 12:12 on 30 December UTC. X remains standing near the base of the first arena slope. The landing position was suggested as a possible cause. In the next capture, X is farther right on the slope and the boss is now in view. The same sky artifact persists.

> O boss não aparece, talvez porque X pousou no local errado, sendo que o boss só é acionado quando X atinge o local correto dessa arena.

> Quando cheguei aqui o boss finalmente apareceu.

Trace the event 99 camera scan, prior phase, height and horizontal condition, grounding and the first rendering of the boss. Cover each shoulder of the rocket.

## R104. Arena restart after reaching Ostrich, B251

Received at 12:15 on 30 December UTC. The request follows a late boss activation after the rocket landed far to the right.

> Deveria haver um checkpoint na arena do Ostrich.

Verify the checkpoint-one write on transfer and the later checkpoint-three write. Test the actual restart from the shaft and again after the boss becomes active.

## R105. Violen covered during the raised fist pose, B252

Received at 12:30 on 30 December UTC. The arena has a mountain monitor. The raised gloves are clear while something obscures Violen near the head and upper torso.

> Violen não está sendo renderizado corretamente, ou talvez aqueles gráficos que aprecem na frente dele na verdade deveriam estar atrás. O clássico problema da prioridade de renderização?

Identify the specific body pose, attachments and tile plane. Compare the original drawing order and sprite attributes with both facing directions before changing the composition.

## R106. Fortress Hunter dialogue before explosions, B253

Received at 12:34 on 30 December UTC. Violen proceeds to the explosion sequence with an empty life gauge in the fortress.

> Violen após ser derrotado deveria exibir um diálogo, pra só então começar a explodir. O mesmo deve ocorrer com Serges Tank e Agile Flyer.

Trace the dialogue selection, player wait, text availability, final acknowledgement and first explosion. Exercise the packaged version independently of the HUD fixtures.

## R107. Serges battle music during the fortress explosion, B254

Received at 12:39 on 30 December UTC. The second fortress room enters the white flash with the battle music still audible. The player also reports the missed dialogue.

> Serges ao explodir, continuou tocando a música de boss durante a sequencia de explosão, o que não deveria ocorrer (além da falta do diálogo antes).

Trace the native command and its position relative to the hold, message, fall, explosions and victory. Observe the logical channel with output muted.

## R108. Counter Hunter stages one through three music, B255

Received at 12:40 on 30 December UTC. The user suspects the shared track itself was extracted incorrectly. This is separate from the volume command on boss defeat.

> A trilha das CH1, 2 e 3 ainda está com problemas. Aparentemente ela não foi extraída corretamente do original.

Audit the existing user-supplied files, identifiers, decoder output, loop interval and selection for stages 09 to 0B with B46. Keep playback muted.

## R109. Counter Hunter III freezes during checkpoint entry, B256

Received at 12:41 on 30 December UTC. The beam stops under the short hanging pipes with spikes on the right and a ladder below.

> X ao spawnar no checkpoint número 1 da CH3, fica congelado nessa parte do mapa.

Check native checkpoint and collision activation against the spawn beam on stage 0B, including retry and control on landing.

## R110. Boss Rush sandbox checkpoint selector, B257

Received at 12:43 on 30 December UTC. The LevelSandbox screenshot shows a single option for X-Hunter Stage 4, level 12.

> Boss Rush do X2 deveriam possuir dois checkpoints, mas no seletor do sandbox aparece apenas um.

Compare the stage 0C checkpoint directory, runtime rematch transfer and package metadata. Exercise direct selection, arena startup and retry.

## R111. Speed Burner on the Boss Rush pad, B258

Received at 12:43 on 30 December UTC. The right capsule shows the fire dash and a second pose while the light columns close. A second view shows the fire still visible on the central pad as X moves to its left.

> Quando X entra nessa cápsula de teleport durante o Speed Burner carregado, ocorre uma animação diferente do original.

Follow the capture request between the pad and the player action. Compare the pose, child fire, trail retirement and next-room arrival across normal and charged entries.

## R112. Reset selection after Boss Rush transfer, B259

Received at 12:44 on 30 December UTC. The transfer should clear the selected weapon after entering a capsule, even if a special weapon was active.

> No Boss Rush do X2, mesmo que X entre numa cápsula de teleport com uma arma selecionada, ao chegar no local de destino ele deveria ter a arma selecionada resetada para o X-Buster.
>
> Apenas no boss rush do X3 esse comportamento é esperado, de conservar a arma selecionada entre os teleports.

Trace the selector, weapon reserves, player action and HUD around both transfer directions, including the charged dash. Keep unlocks and earned progress.

## R113. Flame Stag missing in Boss Rush, B260

Received at 12:45 on 30 December UTC. X reaches the left side of the arena with Speed Burner still selected and no boss or gauge.

> Ao entrar na boss fight contra o Stag no Boss Rush, ele não aparece para lutar.

Exercise selector five from the playable hub, through transfer and boss admission. Compare all eight destinations and repeat after recovery.

## R114. Continue the Shoryuken after a lethal hit, B261

Received at 12:46 on 30 December UTC. The requested behavior applies to X2 and, when supported, to bosses of the other games.

> Ao finalizar um boss do X2 com Shoryuken, é esperado que mesmo após a derrota do boss, a animação do Shoryuken continue. Tal comportamento poderia ser estendido para todos os bosses, não apenas os do X2.

Trace the action state, freeze exceptions, motion and landing after a lethal uppercut. Exercise a shared player transition and check the normal nonlethal action.

## R115. Boss music retained in the X2 rematch hub, B262

Received at 12:48 on 30 December UTC. The screenshot shows the selection room after a victory, with X no longer in a fight.

> Após derrotar um boss no Boss Rush do X2, quando X volta a sala de seleção de bosses, a música de boss fight continua tocando.

Check the native music request on entry, transfer, victory and checkpoint-one return. Keep the stage track independent of each outgoing encounter and avoid restarting it on every pad.

## R116. Camera follows X out of the cocoon room in Boss Rush, B263

Received at 12:48 on 30 December UTC. A wall slide moves the view up into the ceiling and exposes the area above the fight.

> Na refight contra Moth, a câmera deveria estar travada na região da sala enquanto ele ainda estiver na forma casulo.

Check requested and effective bounds on entrance, during the cocoon, at transformation and on the return to the hub.

## R117. Diagonal scroll during the Morph Moth rematch, B264

Received at 12:49 on 30 December UTC. The view drifts left and down until the playfield leaves the screen during the transition to the winged form.

> Quando a forma evoluída de Moth vai aparecer nas refights, a câmera começa a se deslocar sozinha diagonalmente para à esquerda e para baixo.

Trace both the normal stage and stage 0C roof openings, including the minimum Y change and the effective limits one update later.

## R118. Stage music persists during the Bubble Crab rematch introduction, B265

Received at 12:50 on 30 December UTC. The stage track continues after the capsule transports X to the refight during the intro before health fills.

> Quando X acessa a refight contra Crab, a música do stage continua tocando durante a apresentação do boss.

Measure the original command and its position relative to the reader, water controller, player and gauge. Check the ordinary stage separately.

## R119. Crab disappears and the water jumps to the ceiling on player death, B266

Received at 12:52 on 30 December UTC. Three images show the last contact, the first burst and a ring over a room that abruptly becomes all water.

> Quando X morre na refight contra Crab, o boss simplesmente desaparece. Além disso, toda a sala fica totalmente inundada do nada. Verifique se tal problema não ocorre com outros bosses também, pode ser alguma regressão genérica.

Measure boss lifetime, water surface and the draw lists before the burst, through the fade and on retry in all eight rooms. Check what is shared with ordinary stages.

## R120. Crystal Snail shell clearance in the rematch introduction, B267

Received at 12:53 on 30 December UTC. The image shows the shell, including its foot, with a narrow strip of dark pixels just above the common floor.

> Snail ainda parece não tocar o chão durante sua apresentação.

Compare the actual foot row and the floor in the ordinary and rematch rooms, from landing through emergence, against the source.

## R121. Ostrich background silhouette covers the player and an engine sprite order audit, B268

Received at 12:56 on 30 December UTC. The dark runner overlaps the helmet in the rematch. This is a request to examine the engine's general ordering, as well as the specific case.

> Ostrich quando surge ao fundo como uma sombra, é renderizado na frente do X. Novamente o clássico problema da prioridade de renderização de sprites que merece uma análise e correção ampla e aprofundada em toda a engine.

Measure original OAM submission versus BG priority. Exercise overlap with player parts, composite enemies, mounts, relative layers, reordering on slot reuse, every backend and renderer, and both allocation modes. Relate to B221, B240 and B252.

## R122. Wheel Gator beam drops through the liquid during rematch entry, B269

Received at 12:58 on 30 December UTC. X stays in beam form below the liquid, dies by abyss and the presentation plays over the death sequence.

> X ao teleportar na refight contra Gator no boss rush, atravessa o liquido ali presente e morre por queda em abismo ainda durante a apresentação do boss (que só deveria ocorrer após o spawn de X terminar).

Compare the order of the original body, liquid plane and floor checks with the packaged transfer to selector nine. Separate the music request, waiting action and visible jump.

## R123. Final Stage in the X2 sandbox after Boss Rush, B270

Received at 12:59 on 30 December UTC. The stock X2 list stops at stage twelve, while the final campaign visit reuses stage five.

> A Final Stage de Mega Man X2 deveria estar disponível no seletor do sandbox, ficando logo após o Boss Rush. Esse stage nada mais do que é a fase do Centipede, com algumas modificações que ocorrem em tempo de execução. Vide o jogo original para saber quais modificações ocorrem.

Trace the native final campaign route through stage selection, effective stage and variant, events, graphics, exits, checkpoints and encounters. Share supported level data and keep the ordinary Centipede entry separate.

## R124. Sigma remains on screen when the Zero battle opens, B271

Received at 17:42 on 30 December UTC. The first final-stage arena shows X with Zero on the left and the standing Sigma on the right after the boss gauge fills.

> A luta contra Zero na Final Stage começa com o Sigma ainda em campo. No jogo original deveria haver um diálogo ali, Sigma ir embora e só então a luta contra Zero começar.

Review both native meeting branches. Check presentation, dialogue completion, Sigma's last visible piece, Zero's admission to combat, the player lock and the boss gauge through the loaded stage.

## R125. Color of the third Zero projectile, B272

Received at 17:43 on 30 December UTC. The last projectile in the three-shot attack appears as a red and green arc.

> A paleta usada pelo terceiro projetil lançado pelo Zero está incorreta.

Compare the original attributes, palette loads, sequence and all visible pieces for the two shots and the arc in both final-stage branches.

## R126. Sound for the Zero volley, B273

Received at 17:43 on 30 December UTC. The same attack has no audible firing cues.

> Os tiros lançados pelo Zero não emitem som.

Identify where the original issues each sound command. Check the event order, sound contexts and resource slots with the output device muted.

## R127. Overlapping music when Zero opens the floor, B274

Received at 17:45 on 30 December UTC. The player is left by the hole in the first final room with the two tracks audible together.

> Quando Zero libera a passagem no chão, tocam duas músicas ao mesmo tempo, a da Final Stage (que é a mesma da Intro Stage) e a da cena do Zero recuperando o controle (que é a mesma das cápsulas do X2). O esperado era tocar apenas o tema do Zero se recuperando, haver um diálogo, trocar a música pela da Final Stage e então o Zero abrir o buraco no chão.

Trace command dispatch and the physical channel transitions from defeat through recovery, text completion and the first floor change. Check both inventory routes.

## R128. Screen effect on the way down to Sigma, B275

Received at 17:47 on 30 December UTC. The descent to the lower encounters is missing its screen treatment.

> Quando X desce pelo buraco e cai em direção à luta contra Sigma, deveria haver um efeito de tela ali.

Check the event map, player and camera gates, display registers and effects during the drop, including the end of the effect and the start of the first lower encounter.

## R129. Capsule theme overlaps the lower Sigma music, B276

Received at 17:49 on 30 December UTC. Both cues can be heard while Sigma appears.

> Quando X se encontra com Sigma na parte inferior do Stage, a música da cápsula continua tocando enquanto Sigma aparece e o tema dele começa a tocar.

At 17:49 the report also identifies the first transition where it stops.

> A música da capsula finalmente para quando Sigma Virus está prestes a aparecer, substituindo pela música dele.

Carry the music-channel checks from the upper room down to the start of the Sigma music and the second form.

## R130. Wall and ceiling rebound in the first Sigma battle, B277

Received at 17:49 on 30 December UTC. X never follows the wall and ceiling trajectory during the lower fight.

> O ataque do Sigma que deveria jogar X contra a parede e faze-lo ricochetear até o teto não ocorre no XSharp.

Check the native collision descriptor and player handler for the launch, wall response, ceiling response, damage and recovery on both sides.

## R131. Charge color before Neo Sigma's special attack, B278

Received at 17:49 on 30 December UTC. The first Sigma form prepares to fire in its regular colors.

> Quando Sigma está prestes a disparar seu desperate atack, ele deveria ficar com um efeito de carga de cor amarelada, porém no XSharp esse efeito não ocorre.

Compare the native preparation steps, palette selection and layer changes with the emitted sprite and its restoration during the attack.

## R132. First Sigma Virus beam sound, B279

Received at 17:50 on 30 December UTC. The lower fight reaches the first laser but it is silent.

> Quando Sigma Virus dispara seu laser primeiro, nenhum som é emitido.

Identify the original first laser call, the effect bank in force and any preceding charge or stop requests. Compare subsequent attacks.

## R133. Smoke where the red Sigma Virus beam sweeps the floor, B280

Received at 17:50 on 30 December UTC. The red column extends from the mouth to the floor without a contact effect.

> Além disso, o laser vermelho de Sigma Virus ao varrer o chão, deveria emitir um efeito de fumaça.

Trace the scene-pool requests during the sweep and the following cooldown. Verify the contact position, frequency, movement, fade, capacity and removal.

## R134. Stage distortion on damage to Sigma Virus, B281

Received at 17:51 on 30 December UTC. The wireframe changes color but the surrounding scene appears unchanged while a shot lands.

> Quando Sigma Virus é atingido, deveria haver um efeito de distorçam no stage, porém no XSharp nada disso ocorre.

Trace writes on accepted and ignored hits. Check which layer changes and its restoration, including overlapping attacks and the final hit.

## R135. Low health Sigma Virus teleport sounds, B282

Received at 17:53 on 30 December UTC. At low health Sigma Virus moves by vanishing and returning silently.

> Quando Sigma Virus fica vermelho e começa a se teleportar, nenhum som é emitido no XSharp, diferente do original.

Inspect the original vanish and return commands with the active final-stage sound bank and compare successive teleports.

## R136. Red Virus hold length, B283

Received at 17:56 on 30 December UTC. Once the red form catches X, the attack stops after one hit.

> Quando Sigma Virus (vermelho) agarra o X, ele deveria continuar atacando ele por mais tempo, no XSharp ele só ataca uma vez e desaparece novamente.

Measure contact, repeats, interruption and release in the original and compare the player and boss together.

## R137. Sigma Virus defeat audio, B284

Received at 17:56 on 30 December UTC. The defeat sequence lacks several distinct sounds during movement.

> Quando Sigma Virus é derrotado e começa a se debater pela sala, deveria ser emitido vários outros sons próprios.

Compare all sound requests from the first hold through disappearance and the final message, including the active sound bank.

## R138. Sigma Virus wireframe, B285

Received at 17:57 on 30 December UTC. The supplied image shows the face at the centre of the room, with the background visible through its wireframe.

> Verifique se a forma como Sigma Virus sendo renderizada aqui está realmente correta, parece estar diferente do original.

Verify projection, edge order, palettes, visibility and the background against the original at the same animation phase.

## R139. Blue boss explosions, B286

Received at 17:57 on 30 December UTC. In the final Sigma Virus sequence the player sees an orange palette instead of the expected cool blue one. The report also covers ordinary boss deaths in both sequels.

> A paleta usada nas explosões deveria ser azulada. O mesmo problema ocorre com as explosões de bosses do X2 e X3.

Inspect palette upload timing and the separate paths for boss defeat, ordinary enemy bursts, laser impacts and X1.

## R140. CF-0 music exception, B287

Received at 18:00 on 30 December UTC. The first X2 encounter should retain its battle track instead of automatically fading every boss on defeat.

> Na Intro Stage do X2, quando CF-0 é derrotado, a música da boss fight contra ele deveria continuar tocando. Nem todos os bosses a música entre em fadeout após a derrota deles, esse caso é uma exceção a esse tipo de regra.

Verify the encounter's actual audio commands during the clear and the following transition. Protect existing fades where the original requests one.

## R141. Breakable column explosion, B288

Received at 18:02 on 30 December UTC. The two frames show a vertical green segmented obstruction immediately in front of X disappearing with a single short burst. The walking gunner behind the ledge remains alive.

> Esse inimigo (que está de frente para o X) deveria exibir uma animação de explosão longa quando é destruído e não uma explosão curta.

Identify the stage event from the supplied geometry, then trace the original lethal dispatch, delay, emitted effects, sound and cleanup.

## R142. Octopus underwater scenery, B289

Received at 18:03 on 30 December UTC. The screenshot shows dark rows interrupted by sandy rectangles between the tall seaweed and the floor near two coral plants.

> No stage do Octupus, essa parte do background é renderizada incorretamente.

Locate the pictured foreground and inspect the matching background selector, tile residency, scrolling and water composition in the original.

## R143. Octopus background movement, B290

Received at 18:04 on 30 December UTC. The second picture locates the camera between the spike pit and the flat coral platform. The player asks to check whether a distortion is missing.

> Além disso, salvo engano, aqui deveria existir um efeito animado de distorção no fundo.

Inspect the stage's original per-line scroll and tile animation, and separate any distortion from water tint and ordinary movement of the camera.

## R144. Octopus submarine attacks, B291

Received at 18:04 on 30 December UTC. The image shows the right-side purple submarine firing several long spindle-shaped objects horizontally through the water.

> Os ataques lançados por esse miniboss estão incorretos.

Identify the active encounter and compare its body, projectile allocation, hitboxes, movement, timing and graphics with original dispatches.

## R145. Anglerge defeat performance, B292

Received at 18:06 on 30 December UTC. A second screenshot shows the arena with floor pillars and spikes. The user observes a frame-rate drop during destruction.

> Quando esse miniboss é derrotado, sua sequencia de explosões faz o fps cair.

Profile the defeat workload and the rendering path with multiple simultaneous effects. Separate managed allocation and frame times from device-specific display performance.

## R146. Whirlpool sound, B293

Received at 18:06 on 30 December UTC. X is inside a stage whirlpool near the surface. The player hears no corresponding sound.

> Esse redemoinho dágua deveria emitir som.

Trace the event 16 owner and the water contact routines, logging start, repeat and stop commands independently of music.

## R147. Missing surface ship, B294

Received at 18:07 on 30 December UTC. In the vicinity of the previous water-column screenshot, the surface vessel is missing.

> O barco situado na superficie dagua nessa região do mapa está invisível.

Inspect ship placement, the trigger on the surface, its foreground and background submission and the interaction with the submerged room.

## R148. Launch Octopus deck support, B295

Received at 18:07 on 30 December UTC. As X reaches the sea surface from the column, there is no deck support beneath him. A bomb and another enemy remain visible.

> X não consegue ficar em pé em cima desse barco.

Check ship admission and terrain as separate outcomes, from the ascent past the waterline through landing and the subsequent ride.

## R149. Sea dragon segment priority, B296

Received at 18:09 on 30 December UTC. The image shows X on the right-facing dragon with the tail on the lower left. At each overlap a piece nearer the tail seems to cover the one nearer the head.

> A ordem de renderização das partes desse miniboss dragão parecem estar sendo renderizadas na ordem inversa. O clássico problema da prioridade de renderização.

Inspect both the original actor queues and OAM layout at contact, including occupied or reused slots, changes of direction and X above the body.

## R150. Sunken ship tiles, B297

Received at 18:10 on 30 December UTC. In the screenshot near the floor spikes and metal wall, multiple strips of the ship are missing or displaced under water.

> O barco após afundar, ficou com partes faltando.

Compare the ship at sea level and at rest, its collision and scroll bands, and map changes during and after destruction.

## R151. Cannot leave the wreck, B298

Received at 18:10 on 30 December UTC. After reaching the sunken ship the player cannot leave the position shown in the preceding image near the spikes. The follow-up shows the player over the aft edge only after bypassing collision.

> Além disso, X não consegue sair dali, parece que algo o prende.
>
> Precisei usar noclip para sair de lá.

Reproduce movement past the wreck and distinguish collision, camera limits, water-column ownership and a stale input lock at the encounter handoff.

## R152. Upper Utuboros sand, B299

Received at 18:11 on 30 December UTC. The upper Utuboros emerges through a sandy slope. The player identifies the missing effect as churned sand beneath the dragon.

> Quando o miniboss dragão da parte de cima sai, deveria haver efeitos de poeira/fumaça logo abaixo.
>
> Efeito de areia sendo revirada.

Trace the emergence and active boundary in both routes, including the effect type, surface probe, coordinates and slot exhaustion.

## R153. Upper Utuboros slope occlusion, B300

Received at 18:12 on 30 December UTC. In the second upper encounter image the tail is above the slope and the intervening link is missing. The report suspects opaque pixels in the nominally transparent area.

> Outro problema identificado, parte do dragão nao é renderizada quando ele está saindo ou entrando no chão. Parece ser aquele mesmo problema dos slopes que tinham partes que deveriam ser transparentes, mas na verdade estão opacas.

Trace link submission, transparent indices and priority against the actual slope artwork on both crossings before choosing a fix.

## R154. Ceiling ambush falling pose, B301

Received at 18:15 on 30 December UTC. The screenshot shows the stone-covered attacker descending in a cave beside falling stones. Its upright fighting pose appears well above the floor.

> Esse inimigo está caindo do teto usando a animação incorreta, ele só deveria ficar nessa pose após já estar no chão.

Match the actor by its art and ceiling event. Trace release, free fall and the first floor contact and include the displayed animation in the regression.

## R155. Crag Man grounded vulnerability, B302

Received at 18:16 on 30 December UTC. The reported defect leaves Crag Man vulnerable only with a falling rock in his hands just before throwing it. The earlier pose report concerns the same actor.

> Além disso, os tiros sempre se refletem nele mesmo quando ele já está nessa pose no chão, os tiros só o atingem quando ele está segurando uma pedra que cai do teto e está prestes a jogar em você.

Trace the defense row and actual weapon response from the fall through first support, opening, catch, release and reload. Keep shield, weapon and contact decisions independent where required.

## R156. X1 lethal hit and explosion onset, B303

Received at 18:18 on 30 December UTC. The user noticed an early start on Launch Octopus and Sting Chameleon. They requested original-game confirmation before generalizing the observation.

> Quando X derrota um boss do X1, a sequencia de explosão se inicia muito rápida, ao menos foi o que eu percebi com Octupus e Chamaleon. O esperado era uma pequena pausa enquanto o som do boss tomando hit ainda toca ressoa para só então começar a sequencia de explosão. Verifique isso no jogo original para confirmação.

Measure lethal scan, sound commands, first visible explosion and first explosion command in the two X1 arenas. Distinguish hold state from a sprite and compare the remaining X1 owners.

## R157. First Armadillo cart wall rebound, B304

Received at 18:20 on 30 December UTC. X is standing on the cart between the first pit and the facing column in the Armored Armadillo stage.

> Era esperado que o primeiro minicart na fase do Armadillo, ao chegar nessa parte, caisse no primeiro buraco após rebater na parede da frente, porém no XSharp isso não ocorre. Isso é um indicio que a física desse minicart não está totalmente pareada com o original.

Compare the original cart step, wall and floor probes, post-contact velocity and rider carry on the actual track, including adjacent carts.

## R158. Minecart height at rest and boarding, B305

Received at 18:22 on 30 December UTC. Two views of the same Armadillo rail show the idle wheel inside the track. It moves up when X lands on the deck.

> Há um problema no posicionamento do minicart em relação aos slopes, veja a diferença que o mesmo veículo demonstra quando está em repouso (sem X estar em cima) e quando X pousa em cima dele.

Compare the marker, idle, rider admission and first moving visits with the common X1 object, including slope fractions and the top support of the cart.

## R159. Armadillo charged shot absorption, B306

Received at 18:24 on 30 December UTC. The image shows Armadillo in the armored battle phase and X shooting across the room. The suspected missing response is the radial counterattack.

> Aparentemente Armadilo não tem a capacidade de absorver tiros médios e carregados para realizar seu ataque que dispara vários projéteis para todos os lados.

Probe both charge columns and ordinary shots against the original facing, shield, moving and armorless states. Check the real weapon path through the actor and the emitted counter volley.

## R160. Factory ceiling chute actors, B307

Received at 18:25 on 30 December UTC. Two actors should come out above the conveyor near the mechanical claws. One can attack. The other is harmless and X can climb and stand on it.

> Os inimigos que são lançados por essa saída no teto ainda não foram implementados. São dois tipos de inimigos, um que ataca e outro que não tem hitbox de dano, no qual X pode usar pra escalar e subir em cima.

Locate the emitter event in the X1 factory and trace both outputs from the original spawn table through carried motion and cleanup. Check the non-damaging climbing and top surfaces independently of enemy attacks.

## R161. Factory press alignment, B308

Received at 18:26 on 30 December UTC. Two views of the factory chute show a press extending through the left belt into the lava and the next press at the right of the raised belt.

> Essa prensa está posicionada incorretamente.

Identify both placements and verify their shaft anchor, body, active span and solid surface against the X1 terrain and object data.

## R162. Factory pipe crawler palette, B309

Received at 18:27 on 30 December UTC. The screenshot shows a small white and grey sprite next to the ladder, with another extended one below the lower gold pipe in the Mammoth factory.

> A paleta usada por esses inimigos está incorreta.

Match each body, extension and projectile to the factory events. Compare the sprite palette selection and actual colors throughout the attack.

## R163. Storm Eagle moving deck bounds, B310

Received at 18:29 on 30 December UTC. One view shows X standing entirely beside the right deck on the paired vertical rails, and another shows side contact below its edge.

> Aparentemente a caixa de colisão dessa plataforma móvel da fase do Storm Eagle está incorreta.

Check the original moving-deck top, horizontal support tests and side response at the two edges. Compare positions before and after the carry step and distinguish deck collision from scenery.

## R164. Airport glass breaking cue, B311

Received at 18:29 on 30 December UTC. X is at the left edge of the tower after the blue glass pane has shattered.

> Ao quebrar esse vidr, não foi emitido nenhum som.

Check the shatter visit, command and bank selection against the X1 object. Follow the actual sample request to a muted channel and check duplicate and unrelated hits.

## R165. Airport platform passengers, B312

Received at 18:30 on 30 December UTC. The report shows the yellow and pink decks above the green lattice, distinct from the small paired rail platforms.

> Algumas dessas plataformas móveis deveriam carregar inimigos.

Identify the route and payload selector in the source event list. Exercise carrying, occupant defeat, replacement, full slots and empty platforms in the packaged stage.

## R166. Airport claw carry pose, B313

Received at 18:32 on 30 December UTC. The screenshot shows X held above a runway in his standing animation.

> Quando esse inimigo agarra o X ele deveria ficar no estado de falling (ou algo semelhante), como se estivesse pendurado.

Trace the grab, lift, release and interruption. Compare player pose, movement ownership, input and recovery on the ground and in the air.

## R167. Airport boss lift facing, B314

Received at 18:32 on 30 December UTC. The last approach to the aircraft shows the cylinder on the right of the deck.

> A orientação desse elevador que dá acesso à fight contra Eagle está orientado para o lado errado.

Check the native facing flag, asymmetric deck and tile flip at the first, moving and final poses. Keep the collision surface aligned with the art.

## R168. Airport gate visibility in transit, B315

Received at 18:33 on 30 December UTC. The screenshot identifies the door to the right of the lift inside the aircraft.

> Ao passar por essa porta, ela ficou invisível durante a travessia do X.

Trace the open, scroll and close updates. Compare the displayed gate parts, source cell edits, priority and collision across camera motion and transfer.

## R169. Airport lift grounding, B316

Received at 18:34 on 30 December UTC. In the first screenshot X retains an airborne pose on arrival.

> Quando X pisa no elevador que leva ao Storm Eagle, ao invés de estar no estado landed ele fica no estado falling. Durante a apresentação de Eagle, aqueles canhões que ficam logo acima não deveriam mais estarem ali. Salvo engano, esses inimigos nem deveriam ser respawnaveis, mas recomendo que confirme isso no jogo original.

Separate physical support, animation and scripted motion. Test first contact, the rise, exit and transfer to the fight.

## R170. Airport cannons during the entrance, B317

Received at 18:34 on 30 December UTC. The second image shows both turrets and a round behind the boss. The reporter asks for original-game confirmation of the respawn rule.

> Quando X pisa no elevador que leva ao Storm Eagle, ao invés de estar no estado landed ele fica no estado falling. Durante a apresentação de Eagle, aqueles canhões que ficam logo acima não deveriam mais estarem ali. Salvo engano, esses inimigos nem deveriam ser respawnaveis, mas recomendo que confirme isso no jogo original.

Test destroyed and untouched placements, column exit and re-entry, checkpoint reload and boarding cleanup against the original spawn and retirement routines. Distinguish permanent removal from room suppression.

## R171. Thunder Slimer protective bubble, B318

Received at 18:35 on 30 December UTC. The attached frame shows the red body, blue arcs and two outgoing pairs of bubbles but no surrounding shell.

> Thuner Slimer continua sem a bolha protetora em volta dele.

Identify the shield owner and display path independently of the projectile pairs. Check shielding, damage, phase changes, priority and layout on the packaged stage.

## R172. Ground glue jump pose, B319

Received at 18:36 on 30 December UTC. X is caught in a pool at floor height and visible below the waterline of the glue.

> Quando X é pego por uma das colas que Thunder Slimer solta no chão, se ele tenta pular fica nessa pose. Isso não deveria ocorrer conforme o jogo original.

Compare actor and player position and pose between a fresh jump, held input, repeated presses and escape. Separate floor glue from sky capture.

## R173. Thunder Slimer defeat, B320

Received at 18:37 on 30 December UTC. The supplied frame shows Thunder Slimer in the powered room at the end of the fight.

> Quando Thunder Slimer é derrotado, sua sequencia de explosão parece estar incorreta.

Trace the lethal visit, body and shell visibility, offsets, individual effect lifetimes, sound calls and unlock in the original before changing this encounter.

## R174. Mandrill entrance fade color, B321

Received at 18:39 on 30 December UTC. Three frames show the room and HUD brightening, a completely white viewport and the boss becoming visible.

> Ao entrar na fight contra Mandril, durante sua apresentação a tela deveria escurecer (fade para preto) e não clarear (faed para branco).

Check the fight entrance brightness registers independently of the stage power state and genuine lightning flashes. Test both endpoints, intermediate frames and recovery.

## R175. Mandrill spark palette, B322

Received at 18:40 on 30 December UTC. Two travelling arcs have pink centers with yellow, green and blue edges.

> A paleta das centelhas lançadas pelo Mandril parecem estar incorreta.

Read the original OBJ palette selectors and resident colors across the relevant animations, floors and walls. Separate actor colors from the entrance effect.

## R176. Mandrill defeat pose, B323

Received at 18:40 on 30 December UTC. The boss is at zero HP, still upright at the left edge of the room and partly covered by explosions.

> Mandril fica numa pose incorreta após ser derrotado.

Read the lethal selector, mapped pose and animation hold during the restricted boss clock. Test defeat from distinct motions and the post-hit delay.

## R177. Kuwanger lift camera regression, B324

Received at 18:42 on 30 December UTC. Two screenshots show identical background anchors. The elevator disappears above the frame and X is visible at the lower right. The reporter remembers working behavior on older builds.

> A câmera não acompanha a subida desse elevador na fase do Kuwanger. Em alguns commits anteriores ela estava funcionando, provavelmente ocorreu alguma regressao aqui.

Run the loaded tower lift and vertical camera constraints through entry, ascent and exit. Compare earlier repository behavior to the current and original camera owner for the same events.

## R178. Kuwanger wall platform artwork, B325

Received at 18:43 on 30 December UTC. Two frames show the same red platform with the green cannon emerging through the tower wall and white or yellow fragments in the assembly.

> Esse inimigo que sai de dentro da parede, além de estar sendo renderizado de forma incorreta (prioridade incorreta), exibe alguns tiles não esperados em seu corpo.

Compare the native assembly, tile page, palette, clipping and BG priority while the platform slides in and out. Check the cannon separately from the deck.

## R179. Kuwanger wall gun tracking, B326

Received at 18:45 on 30 December UTC. The shot shows the red wall-mounted enemy above X at the right ladder, alongside two floating green platforms.

> Esse inimigo que está na parede direita, deveria descer ao invés de subir, já que X está abaixo dele.

Identify the wall placement and confirm the native signed vertical pursuit at admission, retarget and near equality. Check both walls and the collision limits.

## R180. X1 Ride Armor pilot appearance, B327

Received at 18:47 on 30 December UTC. The image shows blue unarmored pilot art inside the green suit in the snowy area. X already had equipment before boarding.

> X quando pilota a ride armor do X1 fica sem armadura, mesmo que ele já tivesse armadura antes.

Track the equipped components through boarding, rendering, piloting and exit. Check the pilot sheet, visible helmet, body and arms separately from the vehicle and test partial sets.

## R181. First fortress greeting facing, B328

Received at 18:48 on 30 December UTC. In the provided frame Zero stands to the right of X and looks to the right while the first conversation is on screen.

> No diálogo da Sigma Stage I do X1, Zero aparece de costas pro X, deveria aparecer de frente para ele.

Compare the native direction bit and the presentation of the greeting and departure. Keep the portrait independent of the actor.

## R182. First fortress dash facing, B329

Received at 18:50 on 30 December UTC. The follow-up shows both the character and the dash wake reversed as Zero leaves the opening conversation.

> Além disso, quando ele sai com um dash, a animação do dash fica invertida.

Test the actual horizontal rendering transform of the body and the wake across the turn and movement.

## R183. First fortress moving platform graphics, B330

Received at 18:50 on 30 December UTC. Several hovering platforms at the start of X1 stage nine show the airport deck with a large round flare.

> O sprite usado por essas plataformas móveis no início da Sigma I estão incorretas.

Compare the stage graphics loads, the platform events, body shape, animation and exhaust with the original.

## R184. Fortress hallway pursuit, B331

Received at 18:51 on 30 December UTC. X reaches the hallway from the ladder and the door is shut. Neither the expected conversation nor the pursuit starts.

> Aqui deveria ter um diálogo em que Vile aparce e Zero o persegue.

Check route flags, event dispatch, dialogue and the exit through the door against the original actors.

## R185. First fortress offscreen battle audio, B332

Received at 18:52 on 30 December UTC. After the door, X stands in the corridor and the stage music continues. The effects of the offscreen fight are missing.

> Aqui a música do stage deveria sofrer fadeout e um som característico de Zero e Vile lutando deveria ser emitido.

Check music fade, command delivery and audio routing at the threshold and through the whole encounter.

## R186. First fortress corridor camera, B333

Received at 18:52 on 30 December UTC. In the following view X has reached the right edge of the purple corridor and the camera no longer advances.

> A câmera não vai além desse ponto.

Check the intended camera windows and progression events, both before and after the offscreen encounter.

## R187. First fortress rematch, B334

Received at 18:53 on 30 December UTC. X has made it into the closed rematch room and there is no boss or health bar.

> Kuwanger não surgiu na refight.

Compare rematch events and their entrance conditions in the original room, package, checkpoint and ordinary route.

## R188. First fortress spider room background, B335

Received at 18:54 on 30 December UTC. The supplied encounter view shows the four vertical rails, room edges and both HUD bars. All space behind the rails is black.

> Salvo engano, deveria haver um background na fight contra Bospider.

Verify the actual map and the layer masks selected during the original encounter.

## R189. Spider body rendering, B336

Received at 18:55 on 30 December UTC. The capture shows the spider near the top of the leftmost rail with its horizontal threads visible.

> A renderização do Bospider está incorreta.

Check component positions, mirroring, ordering, palette and image selection for the spider itself.

## R190. Spider animation, B337

Received at 18:55 on 30 December UTC. Follow-up to the previous rendering report.

> Sua animação também.

Compare the pose clocks while waiting, moving, changing rails and exposing the eye.

## R191. Complete Bosspider animation review, B338

Received at 18:55 on 30 December UTC. The requested scope includes the full animation controller, beyond the single reported frame.

> Reanalize novamente toda a lógica de animação desse boss no jogo original e corrija no XSharp.

Audit every state, transition and image source against the original execution, then apply and test the general fixes.

## R192. Second fortress black screen, B339

Received at 18:56 on 30 December UTC. After selecting the stage the XSharp window continues to display a black image.

> Tentei carregar o stage do Rangda Banga, mas a tela ficou preta e não saiu esse estado.

The player clarified the entry route at 19:39 UTC.

> Pelo F8, depois da luta contra o Bosspider

Check stage selection, checkpoint setup, spawn, fade and the first visible and controllable frame.

## R193. Two LevelSandbox log reviews, B340

Received at 18:57 on 30 December UTC. The first log records a demo build mismatch and failure to restore MechaniloidControl. The other records a missing slot and an active demo load guard. Neither contains a level load exception.

> Esses são os logs de hoje do XSharp. Verifique se ocorreram erros e os corrija.

Reproduce save and restore through the X2 opening. Handle missing slots and incompatible demos without violating the deterministic playback boundary. Keep local paths private.

## R194. Rangda Bangda eye attacks and color selection, B341

Received at 19:50 on 30 December UTC. The report associates one stationary shot with green, three shots and optional travel with red and a guaranteed charge without a shot with blue.

> As cores dos olhos do Rangda Bangda estão invertidas. No original, o verde não se move e lança um tiro. O vermelho lança três tiros e pode ou não se mover em sua direção. O Azul sempre se move em sua direção e não lança tiros.

Trace the native pose sequence and palette selection alongside shot creation, targeting and both movement branches.

## R195. Rangda Bangda moving walls and wall sliding, B342

Received at 19:51 on 30 December UTC. The closing walls lack their moving edge. Wall climbing may also fail.

> Quando as paredes do Rangda Bangda se fecham, suas bordas não são desenhadas durante o fechamento. Aparentemente X não consegue escala-las também.

Review the order of sprite and map submissions and the side-contact service for both walls. Exercise sliding and jumping with a moving limit.

## R196. Full Rangda Bangda encounter review, B343

Received at 19:52 on 30 December UTC. The eye and wall reports follow the F8 transition issue after Bosspider.

> Sugiro reavaliar por completo a partir do original a fight contra Rangda Bangda.

Follow the original room from admission and palette steps through the command draws, wall and nose visits, damage, retirement and transition. Separate measured clocks from visual evidence.

## R197. Launch Octopus rematch explosion priority, B344

Received at 20:00 on 30 December UTC. The report concerns the object order after the killing hit in the third fortress.

> Na luta contra Octupus na Sigma III, após ele ser derrotado, aparentemente as explosões eram criadas por trás de seu sprite e não pela frente como era de se esperar.

Compare the body, particle slots, queue selectors and foreground planes during rematch defeat with the ordinary stage. Check the render order on the same update.

## R198. Flame Mammoth rematch trunk retirement, B345

Received at 20:00 on 30 December UTC. The remaining trunk disappears only when the defeat sequence completes.

> Mais à frente, quando derrotei Mamooth, após ele explodir, sua tromba continuou inteira, desaparecendo só após a cutscene das explosões terminar.

Check the child and body during the freeze, explosions and final removal, both intact and after the trunk has been cut. Compare the rematch and ordinary stage.

## R199. D Rex fortress introduction and combat tracks, B346

Received at 20:01 on 30 December UTC. Both fortress cues were missing on the approach to the final fight in Sigma III.

> Quando D-Rex se apresenta, a música do stage continua tocando, não foi reproduzida em nenhum momento a música de apresentação de boss de fortaleza e nem a música de fight contra boss de fortaleza.

Trace the entry gate, music channel owner, gauge and stage-return clock. Verify the fortress intro and battle commands on the live encounter.

## R200. Missing D Rex lower body, B347

Received at 20:01 on 30 December UTC. The room, moving upper jaw, HUD and X are visible, with only the arena beneath the head.

> A base do D-Rex não aparece, está invisível.

Compare the arena background placement, local palette and the active D-Rex lower-body offset during the introduction and the chase.

## R201. D Rex hit flash, B348

Received at 20:01 on 30 December UTC. The report concerns the feedback to an accepted hit.

> D-Rex não exibe iframes quando atingido.

Distinguish damage cooldown from the object palette latch and verify the first eligible follow-up hit.

## R202. D Rex projectile colors, B349

Received at 20:01 on 30 December UTC. The shot appears dark red beneath the upper jaw.

> Sua bola de energia está usando paleta incorreta.

Trace the shot slot palette bits, their source rows and changing image independently of the upper jaw.

## R203. D Rex defeat shading, B350

Received at 20:02 on 30 December UTC. The body is expected to darken while the explosions continue.

> Durante a sequencia de explosões do D-Rex, seu corpo não sofreu o efeito de sombra (fade para preto) como era de se esperar.

Trace the two component palettes, lower-body scroll and the timed exposure separately from the explosion colors.

## R204. Sigma final chamber entry, B351

Received at 20:05 on 30 December UTC. X should ascend through the hatch and then automatically walk left to the intended fight mark.

> X cai ao atravessar a porta horizontal que dá acesso a sala da luta contra Sigma do X1. O esperado era ele atravessar a porta verticalmente e depois andar para à esquerda até um determinado ponto.

Compare the upper traversal and the introduction handshake against the X1 door and stage-twelve actor slots. Check controls, gravity, stride and stop position.

## R205. Sigma shaft after the crossing, B352

Received at 20:06 on 30 December UTC. The shaft below the final room remains visible when camera limits are disabled. X is still alive there and cannot move.

> Estranhamente X não morre por queda de abismo. Quando eu desabilito a trava de câmera, consigo vê-lo, porém ele continua imóvel, sem que eu possa controla-lo, afinal isso é consequência da travessia de portas.

Trace the door motion before changing pit detection. Check whether there is still a floor below the trigger, and confirm X is in the upper room when the lock passes to the encounter.

## R206. X1 final encounter, B353

Received at 20:07 on 30 December UTC. Complete the partial Jedi Sigma controller and the dog and final form together with their handoffs.

> Eu cheguei a começar a implementação da lógica do Jedi Sigma, mas estava incompleta. Se você ainda não a implementou, termine de implementar sua lógica, assim como de seu cachorro (Velguarder) e de sua forma final (Wolf Sigma).

Reuse the native controller work for actors 65, 26 and 6B, the effect slots and the stage 12 map. Exercise all three phases and transitions, including damage and the final defeat.

## R207. X3 opening READY, B354

Received at 20:09 on 30 December UTC. The first READY appears against the empty sky. It should follow both landings and the X and Zero conversation.

> Na Intro Stage do X3, o `READY` não deveria aparecer logo no início mas sim após o diálogo entre X e Zero após eles pousarem.

Inspect the opening stage scene and READY dispatches in the sandbox and campaign. Check the dialogue gate and retain normal respawns.

## R208. X3 opening aircraft shots, B355

Received at 20:09 on 30 December UTC. Shots aimed at the bee aircraft and other opening effects are missing.

> Ainda nessa cutscene, eram esperado mais alguns efeitos aqui, como os dos tiros disparados contra essas naves abelhas.

Compare the opening aircraft and bullet slots, projectile lifetimes, layer and renderer queue at the time of the first hit.

## R209. X3 opening rider orientation and eyes, B356

Received at 20:10 on 30 December UTC. Two screenshots show X facing left while riding the aircraft, including the shot pose next to Zero.

> Nessa parte da cutscene, X além de aparecer com orientação inversa (deveria estar virado para o outro lado), há um problema aparentemente com o desenho de seus olhos.

Review the flight rider object assembly, eye tile upload, palette and facing on the carry and firing poses.

## R210. X3 opening saber, B357

Received at 20:12 on 30 December UTC. Zero's opening slash uses a pink color row instead of the green sequence.

> A paleta da cor do sabre do Zero está incorreta, deveria ser verde.

Check the native saber object palette, any simultaneous uploads and the emitted sheet. Keep the carrier flash distinct.

## R211. X3 dialogue rider orientation and eyes, B358

Received at 20:12 on 30 December UTC. X should face Zero with the correct eye layer in the opening conversation.

> Após X e Zero pousarem, X se mantem virado para o lado errado e com seu problema aparentemente no desenho dos olhos.

Follow the flight pose transition to standing, including player assembly, eye overlay and direction during the text window.

## R212. X3 speaking animation, B359

Received at 20:14 on 30 December UTC. The mouth should move as speech advances, including Zero in the opening conversation.

> Enquanto diálogo corre, Zero aparece sempre com a boca aberta. O esperado era ela se mexer, já que no X3 os personagens que possuem diálogos também possuem animação da boca se mexendo enquanto o diálogo corre.

Trace the X3 window's mouth clock, the partner pose and the actual tile selection between characters, pages and waits.

## R213. Mac capture and Zero handoff, B360

Received at 20:15 on 30 December UTC. At the indoor crossing Mac should capture X. Zero should enter from the ceiling and become the controlled pilot.

> Aqui deveria haver uma cutscene onde aparece Mac, que por sua vez captura X e logo em seguida aparece Zero a partir do teto, assumindo a missão e sendo controlado pelo jogador.

Compare normal and mixed pilot profiles in the packaged stage, including the opening, the interior gate, capture and the transition back to X.

## R214. Mac room background and combat, B361

Received at 20:16 on 30 December UTC. The next chamber contains unrelated tile strips and blank areas. Mac is absent.

> A sala da luta contra Mac está toda bagunçada, além do próprio Mac não estar implementado aqui também.

Check the room background page, the source tile and palette transfer and the paired rescue actors. Test after crossing the door in the active pilot profile.

## R215. Maoh the Giant, B362

Received at 20:17 on 30 December UTC. The four screenshots show the entrance, the crossing and two heights of the rising boss. The encounter is incomplete.

> A luta contra Maoh The Giant não foi devidamente implementada.

Compare the stage-00 door, camera, palette, body components, damage, attacks and exit against the original controllers and available captures.

## R216. Buffalo rooftop updraft, B363

Received at 20:24 on 30 December UTC. The rooftop gap propels the player above the visible area and prevents a normal exit.

> Nessa parte do stage do Buffalo, esse redemoinho me empurrou muito pra cima e não consigo sair do local de onde ele me empurrou.

> Quando desativo a trava de câmera, esse foi o local pra onde eu fui empurrado.
>
> X não deveria poder chegar ali, no jogo original isso jamais aconteceria.

The second screenshot shows a separate indoor area above the roof after unlocking the camera.

Identify the placed actor and check vertical reach, ejection, steerability and camera retention against the original updates.

## R217. Buffalo horn carry, B364

Received at 20:27 on 30 December UTC. The player is obscured by Buffalo while carried on his horns.

> Quando Buffalo carrega o X com seus chifres, X fica atrás do sprite do Buffalo ao invés de aparecer na frente.

Compare actor submission and the attached player layer through the catch, carry, wall impact, throw and interruption.

## R218. Buffalo carried pose, B365

Received at 20:27 on 30 December UTC. The held animation also appears incorrect.

> Além disso, a pose do X parece não ser a esperada enquanto ele está sendo carregado pelo Buffalo.

Compare the active player request, direction, armor overlays and release against the horn attachment in the original.

## R219. Buffalo airborne freeze, B366

Received at 20:28 on 30 December UTC. The desperation beam suspends an airborne target.

> Quando Buffalo usa seu desperate (um raio que congela o X), se X está no ar, ele fica parado no ar enquanto congelado, o que não deveria ocorrer.

Review the X3 freeze request, movement, gravity and floor handling separately from the carry.

## R220. Buffalo wall ice, B367

Received at 20:29 on 30 December UTC. The image shows an inverted left wall spike beside a normal floor spike.

> Uma das estacas de gelo lançadas pelo Buffalo ficou com a orientação incorreta ao atingir a parede.

Check terrain side, motion and drawing direction at the sticking update and all later cells.

## R221. Beetle duplicate arrival, B368

Received at 20:30 on 30 December UTC. The sandbox spawns X before and after READY on a stage selection after defeat.

> Ocorreu um bug no sandbox, após morrer contra Buffao, troque para a fase do Beatle pelo seletor de fases, isso resultou no X spawnando duas vezes, uma antes do `READY`e outra depois do `READY`.

Reproduce a sandbox selection across the X3 death and retry timers. Track active bodies and the READY gate separately.

## R222. Hotareeca Shoryuken aftermath, B369

Received at 20:36 on 30 December UTC. The screenshot shows X standing with lingering red pixels during the X3 miniboss explosion.

> Após derrotar Hotareca com um Shoryuken, durante sua explosão, X ficou incorretamente com essa animação.

Examine the lethal technique, update holds, partial sprite effects, release and player animation at ground contact in the Toxic Seahorse encounter (stage 04, event 96).

## R223. Toxic Seahorse splash, B370

Received at 20:38 on 30 December UTC. The reported impact image sits above the visible floor.

> O respingo do ácido (desperate move) do Toxic Seahorse não ocorre no chão, mas um pouco acima dele, o que é incorreto.

Compare the falling shot, collision probe, split request and effect origin with the original terrain and graphics.

## R224. Vile shaft rocks, B371

Received at 20:39 on 30 December UTC. The screenshot shows the shaft with two hanging cables and a small platform on the right.

> Na fase secreta do Vile, era esperado que pedras caíssem nessa seção do stage.

Identify the shaft events and compare the original conditions, spawn slots, collision, and retirement.

## R225. Vile arena music and text, B372

Received at 20:41 on 30 December UTC. On reaching the Vile secret arena, the stage track continues through dialogue and the generic white text overlay replaces the X3 characters.

> Ao chegar na sala em que se enfrenta Vile (stage secreto), a música do stage não para de tocar (nem ocorre fadeout), ela continua tocando normalmente.

O diálogo está usando fontes genéricas ao invés da fonte do próprio jogo.

Trace door, message requests and audio handoff, exercise the sandbox and native X3 profiles.

## R226. Vile armor destruction, B373

Received at 20:42 on 30 December UTC. The screenshot shows Vile on foot on the left at the end of the faulty Ride Armor destruction.

> A sequencia de destrução da ride armor do Vile está incorreta.

Check the breakup, pilot, part lifetimes, position, health meter and control on the transition that starts the unmounted fight.

## R227. Boss impact sound, B374

Received at 20:43 on 30 December UTC. Some boss impacts use the regular enemy impact sound.

> Algo que tenho notado em alguns bosses, o som de hit está incorreto, tocando o mesmo som de hit em inimigos comuns incorretamente ao invés do som próprio de boss hit.

Trace accepted and blocked hits, special reactions, last HP and damage redirectors. Keep genuine game-specific or boss overrides.

## R228. Vile escape lift priority, B375

Received at 20:44 on 30 December UTC. During the timed return the opaque lift covers X in the lower part of the shaft.

> X está sendo renderizado com prioridade incorreta nessa parte do stage do Vile.

Compare lift, rider and player submission queues alongside high and low tile passes, including the active countdown.

## R229. Vile countdown palette, B376

Received at 20:45 on 30 December UTC. The number 34 appears in beige against the red escape tint.

> A paleta usada no timer está incorreta.

Trace the BG3 digit graphics, their palette row and the red escape effect separately from the lift.

## R230. Catfish charge orbs, B377

Received at 20:49 on 30 December UTC. While the electric disks are active the two bright orbs overlap on the same side of the head.

> As duas bolas de energia que aparecem acima do Catfish estão posicionadas incorretamente.
>
> Acredito que seja um problema de orientação, pois quando ele está apontando para a esquerda, elas ficam posicionadas corretamente.
>
> Ao contrário de quando ele está apontando pra direita.

Trace both child slots, facing and sprite anchors during charging and firing.

## R231. Crawfish submarine core shot, B378

Received at 20:53 on 30 December UTC. X continues to show a firing pose while the core is exploding in the Crawfish submarine.

> Na fase do Crawfish, após destruir o núcleo do submarino, X fica travado na animação de tiro, o que não deveria ocorrer.

Check the core damage route, incoming wait request and authoritative shot and movement timers for the equipped profile.

## R232. Crawfish core explosion performance, B379

Received at 20:53 on 30 December UTC. The attached frame during the flash reads 34.55 FPS and 28.94 ms.

> Além disso, ocorreu uma queda de fps considerável durante a cutscene da explosão do núcleo.

Compare equivalent idle and explosion draws at the same camera, including texture uploads, room changes and effect count.

## R233. Crawfish claw carry, B380

Received at 20:55 on 30 December UTC. The screenshot shows X standing upright on the raised claw instead of reacting to the grab.

> Quando Crawfish agarra o X, X fica em uma animação incorreta.

Trace the incoming player action, the claw lift, repeated attacks and release for both profiles.

## R234. Rhino mud tiles, B381

Received at 20:57 on 30 December UTC. The falling column ends in two solid dark rectangles above the spikes.

> Essa lama na fase do Rhino está tendo alguns de seus tiles sendo desenhado de forma estranha enquanto ela atinge o chão.

Trace the falling and impact images, tile source and room-layer overwrite in the shaft.

## R235. Rhino drill shot deflection, B382

Received at 21:00 on 30 December UTC. The launched drills can be destroyed by shots instead of deflecting them.

> As furadeiras disparadas por esse inimigo deveriam sempre repetir tiros, mas no XSharp elas podem ser destruídas.

Check projectile collision responses separately from carrier health.

## R236. Hell Crusher arm on defeat, B383

Received at 21:00 on 30 December UTC. An extended punch retracts into X during the explosion sequence and still deals contact damage.

> Hell Crusher havia esticado um de seus braços antes de morrer, porém seu braço voltou até ele mesmo enquanto ele explodia, o que fez com que X tomasse dano durante essa cutscene.

Check parent defeat and child update order with an extended arm and X in its return path.

## R237. Work Seeker silhouette, B384

Received at 21:02 on 30 December UTC. The screen turns white, yet the machine retains all its colors beneath the explosions.

> Work Seeker não teve o efeito de fadeout para preto aplicado nele próprio durante sua sequencia de explosão.

Check the transferred artwork of Worm Seeker and all five independently drawn links against the room palette job.

## R238. Ceiling enemy priority, B385

Received at 21:03 on 30 December UTC. A ceiling-mounted enemy overlaps solid roof art in the outdoor forest section.

> Esse inimigo no teto está sendo renderizado sobre os tiles do próprio teto, o que não deveria ocorrer. Problema de prioridade de renderização.

Inspect the body of Meta Capsule (event $16), the separate mounting effect and the priority bits of the roof tiles.

## R239. Floor enemy priority, B386

Received at 21:04 on 30 December UTC. The floor-mounted version of the recessed emitter is also drawn over the terrain.

> O mesmo vale para quando ele está no chão.

Use the two screenshots and assembly of event $16 to check both directions of its body and its cover.

## R240. Double buster player palette, B387

Received at 21:06 on 30 December UTC. The arm, helmet and leg colors change while X fires the second charge in the air, on the X3 forest stage.

> A paleta do X disparando o segundo tiro carregado da buster está incorreto (armadura completa do X2).

Compare the pose-specific player palettes with the X2 release for full armor and check gameplay on a different stage bank.

## R241. Neon Tiger desperate attack, B388

Received at 21:07 on 30 December UTC. The supplied frame shows the claws and body at the right wall in the late attack.

> Verifique se a paleta e os efeitos usados pelo Tiger durante seu desperate move está correto.

Compare both orientations, palette changes, afterimages and claw trails to the original routines.

## R242. Doppler I Rex entrance, B389

Received at 21:09 on 30 December UTC. The introduction and colors during the Zero dialogue appear wrong in the first Doppler stage.

> A cutscene de introdução desse miniboss da Doppler Stage I está incorreta, além das paletas usadas parecerem incorretas também.

Follow the body, gate and partner scripts and the palette jobs from room admission through the end of the dialogue.

## R243. Rex dialogue input, B390

Received at 21:09 on 30 December UTC. Player input can still move X while the dialogue is visible.

> X também consegue se mover durante esse diálogo, o que não deveria ocorrer.

Check the dialogue owner, player state and transfer to the battle in both profiles.

## R244. Rex hit flash, B391

Received at 21:09 on 30 December UTC. The Doppler I miniboss stays in its normal colors after damage.

> Esse miniboss ao ser atingido, não exibe iframes.

Check damage acceptance and draw-time palette changes on all the linked objects.

## R245. Rex scripted walk shot pose, B392

Received at 21:10 on 30 December UTC. The scripted approach occurs but X remains in the firing pose up to the final dialogue.

> Após X derrotar esse miniboss, ele fica travado na animação de tiro enquanto anda em direção ao Zero (faz parte da cutscene ele andar ate lá).

Compare the post-fight approach command with the same action in the submarine room.

## R246. Doppler spiked balls, B393

Received at 21:12 on 30 December UTC. Common shots should reflect from the spiked balls. The user asks whether only ride armor attacks can destroy them.

> Essas bolas de espinho deveriam refletir tiros comuns, apesar delas serem destrutíveis. Salvo engano, apenas golpes de ride armor as destrói. Recomendo análise no jogo original para confirmação.

Identify the actor and its receiver from the placement, original spawn code and damage lookup before making any change.

## R247. Bit and Bite introduction, B394

Received at 21:13 on 30 December UTC. The stage track continues after the door and Bit and Bite speak through a generic dialogue window.

> Durante a apresentação de Bit e Bite na Doppler I, a música do stage não para de tocar após X atravessar a porta, além do diálogo usado não usar as fontes do próprio jogo original.

Exercise the shared high-bit door and native message display with the dual introduction path.

## R248. Bit and Bite fusion frames, B395

Received at 21:13 on 30 December UTC. The formation and motion of the combined boss look different from the original.

> A fusão de Bit e Bite parece ter ocorrida diferente do original, sugiro verificação frame a frame no original para confirmação.

Check the individual pose scripts, movements, relative parts and palette events through the handoff to the combined boss.

## R249. Godkarmachine hit flash, B396

Received at 21:16 on 30 December UTC. The lower body disappears on alternate frames while the upper part independently switches colors.

> Quando Godkarmachine toma dano, sua animação de iframes está sendo exibida de forma totalmente incorreta.

Follow the post-hit palette selection and BG enable mask of actor $5D.

## R250. Godkarmachine battle music, B397

Received at 21:16 on 30 December UTC. The user reports missing elements during the Godkarmachine battle and asks for a source comparison.

> A música que toca nessa boss fight não parece estar correta, há elementos faltando nela. Sugiro re-analise no original para verificar se algo de errado ocorreu na extração dela.

Compare the native cue and routing to the local playback path, extracted bank metadata and voice activity.

## R251. Godkarmachine split wave, B398

Received at 21:17 on 30 December UTC. The wave hits the left wall but no smaller waves travel up and down.

> Quando a onda de energia lançada por Godkarmachine atinge a parece, ela deveria se dividir em duas ondas menores onde uma vai pra cima e outra pra baixo. Isso não ocorre no XSharp.

Check the horizontal receiver, split slots, vertical velocities and alternate image scripts.

## R252. Godkarmachine open hand, B399

Received at 21:19 on 30 December UTC. The upper open palm stays at head height on its return instead of travelling diagonally toward the boss.

> O ataque em que ele lança as mãos está incorreto, a mão com punho aberto deveria retornar diagonalmente pro boss e não horizontalmente na altura da cabeça.

Inspect the shared launch, the two independent palm paths and the position, direction and velocity at the turn.
