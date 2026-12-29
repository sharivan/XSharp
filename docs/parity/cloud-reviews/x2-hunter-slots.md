# X-Hunter room. Poll the saved child address

The room actor delegates the Serges and Violen battles to another slot.
At `$04:BC19` it reads the activity byte through the saved address. The
address can have a different owner by then. A reference to the original
body expires too soon when another actor has claimed the same slot.

The allocator separately tests the entire leading word. A zero low byte
and nonzero high byte therefore end the parent's wait even though the
allocator cannot reuse the slot. Both checks use the live pool. Without a
hardware address, the room follows the managed child.

`test_x2_hunter_slots.py` polls the second and last actor addresses with
five different activity values. `X2HunterSlotTests.cs` compares replacement
and retirement with both pool providers, with and without the original
limits. It also checks a nonzero high byte, a nonzero low byte and addresses
outside the valid slot sequence.

The tests exercise the room's occupancy primitive. The timing of each
Hunter's exit and the restoration of the surrounding stage are separate
checks.
