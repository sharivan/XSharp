# Field reports received on 29 December 2026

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
