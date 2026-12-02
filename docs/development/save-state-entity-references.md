# Entity references to later restored slots

The ordinary X3 Arms capsule walkout fires the buster after its hologram has
retired. Full-state restoration exposed a factory bug: a restored capsule could
retain a reference to the retired hologram's index, then resolve that reference
to a `BusterLemon` after the slot was reused. Cleanup consequently threw an
`InvalidCastException`. Reuse by another actor of the same type could silently
target the wrong actor instead.

While restoring the entity array, several fields can reference an entity whose
slot has not been read yet. The generic indexed factory only recognizes cached
references for occupied slots. Each forward read therefore created a different
placeholder and replaced the cached one. Removal invalidated only the final
factory handle, leaving the earlier placeholders orphaned.

`EntityFactory.GetOrCreateReferenceTo` now reuses the already registered handle
during entity restoration, including before the target slot is populated.
Ordinary creation retains the existing behavior, choosing the actual actor's
reference type rather than an earlier empty-slot fallback. A `finally` restores
normal lookup after loading. The binary stream layout is unchanged.

The regression test first failed on the canonical-handle identity assertion.
It now restores two forward aliases, removes their target, reuses its slot with
either the same or a different actor type, and verifies that both aliases stay
cleared. A separate test preserves ordinary typed creation after an empty-slot
placeholder. See `EntityFactoryStateTests`. Full-state capsule host validation
also exercises hologram callback restoration and the later buster walkout.

This fixes duplicate forward handles during restoration. It is not a claim of
a new generational-reference system or a complete audit of every reference API.
