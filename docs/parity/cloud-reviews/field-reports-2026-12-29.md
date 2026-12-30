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
