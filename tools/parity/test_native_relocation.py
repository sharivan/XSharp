"""Runtime/source mappings and private WRAM execution for the second X2/X3 boot copy."""
import os
from pathlib import Path
import sys
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_lookup
from native_probe import C, I, N, V, Z, Probe


# Source, first byte in WRAM and loader. Each loader follows the last copied byte.
COPIES = {"X2": (0x00CCF2, 0x7E2680, 0x00CE41), "X3": (0x00D770, 0x7E26A0, 0x00D8BF)}
LENGTH = 0x14F


class RelocationTests(unittest.TestCase):
    def test_every_byte_round_trips_only_inside_its_verified_interval(self):
        for game, (source, target, loader) in COPIES.items():
            self.assertEqual(source + LENGTH, loader)
            for i in range(LENGTH):
                self.assertEqual(asm.runtime(game, source + i), target + i)
                self.assertEqual(asm.storage(game, target + i), source + i)
            for i in (-1, LENGTH, LENGTH + 1):
                self.assertEqual(asm.runtime(game, source + i), source + i)
                self.assertEqual(asm.storage(game, target + i), target + i)
            self.assertEqual(asm.storage("X1", target), target)
            self.assertEqual(asm.runtime("X1", source), source)
            self.assertEqual(asm.storage(game, target + 0x10000), target + 0x10000)
            self.assertEqual(asm.runtime(game, source + 0x800000), source + 0x800000)

    def test_fetch_rejects_unknown_wram_including_a_missing_operand(self):
        cpu = Probe(b"", db=0)
        with self.assertRaisesRegex(ValueError, "Uninitialised instruction"):
            cpu.run(0x7E2680)
        cpu.put(0x7E2680, 0xA9)
        with self.assertRaisesRegex(ValueError, "Uninitialised instruction"):
            cpu.run(0x7E2680)
        cpu.put(0x7E2681, 0x6080, 2)
        cpu.run(0x7E2680)
        self.assertEqual((cpu.a, cpu.pc), (128, 0x7E2682))

    def test_image_with_a_partial_boundary_instruction_is_rejected(self):
        source, _, loader = COPIES["X2"]
        image = bytearray(32768)
        image[asm.offset(loader - 1)] = 0xA9
        note = dict(id="x2-overrun", game="X2", blocks=[
            dict(at=f"{loader - 1:06X}", count=1, m=8, x=8, role="Last byte.", notes={f"{loader - 1:06X}": "Partial."})])
        with self.assertRaisesRegex(ValueError, "relocated"):
            asm.render_note(note, image, "test")


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + g) for g in COPIES),
                     "Requires the X2 and X3 USA images")
class OriginalCopies(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {g: asm.load_game(g) for g in COPIES}

    def load(self, game, **opts):
        source, target, loader = COPIES[game]
        cpu = Probe(self.images[game], db=6, **opts)
        cpu.put(target - 1, 0xD4)
        cpu.put(target + LENGTH, 0x5A)
        cpu.run(loader, limit=1400)
        return cpu

    def test_loader_descends_in_bytes_without_overrun(self):
        for g, (source, target, loader) in COPIES.items():
            image = self.images[g]
            self.assertEqual(asm.read(image, 0x8016, 4), b"\x22" + loader.to_bytes(3, "little"))
            cpu = self.load(g, a=0x5300, y=0xAB, p=C | V)
            data = asm.read(image, source, LENGTH)
            self.assertEqual(cpu.writes, [(target + i, data[i]) for i in reversed(range(LENGTH))])
            self.assertEqual(bytes(cpu.byte(target + i) for i in range(LENGTH)), data)
            self.assertEqual((cpu.byte(target - 1), cpu.byte(target + LENGTH)), (0xD4, 0x5A))
            self.assertEqual((cpu.pc, cpu.a, cpu.x, cpu.y, cpu.m, cpu.ix, cpu.db),
                             (loader + 18, 0x5382, 0xFF, 0xAB, 8, 8, 6))
            self.assertEqual(cpu.p & (N | Z | C | V), N | C | V)
        self.assertEqual(*(asm.read(self.images[g], src, LENGTH) for g, (src, _, _) in COPIES.items()))

    def test_seven_brl_vectors_execute_the_copied_code_with_independent_registers(self):
        for game, (source, target, _) in COPIES.items():
            for index, (body, stores, masked, result) in enumerate([
                (0x15, [(0x7F4D, 2), (0x7F4E, 0), (0x7F48, 3), (0x7F4F, 5)], 0, 0x81),
                (0x55, [(0x7F4D, 2), (0x7F4E, 0), (0x7F4F, 5)], 2, 0x81),
                (0xAA, [(0x7F4D, 2), (0x7F4E, 0), (0x7F48, 3)], 0, 0x81),
                (0xFF, [(0x7F47, 2)], 0, 0x81),
                (0x127, [(0x7F4F, 2)], 0, 0x81),
                (0xDD, [(0x7F4D, 2), (0x7F4E, 0), (0x7F48, 3)], None, 0),
                (0x88, [(0x7F4D, 2), (0x7F4E, 0), (0x7F4F, 5)], None, 0),
            ]):
                with self.subTest(game=game, selector=index):
                    entry = target + 3 * index
                    op = asm.decode(self.images[game], source + 3 * index, 8, 8)
                    self.assertEqual(asm.destination(game, op), target + body)
                    cpu = self.load(game, a=0x9900, y=5, d=0x0D18, p=C | V)
                    cpu.a, cpu.x = 0x9902, 3
                    cpu.put(0xC3, 0x81)
                    cpu.put(0x7F5E, 0xBF)  # bit 6 clear despite other set bits
                    cpu.run(entry)
                    if masked is not None:
                        stores.insert(masked, (0x4200, 1))
                        stores.append((0x064200, 0x81))
                    self.assertEqual(cpu.writes, [(0x1FF, 2), *stores])
                    self.assertEqual(cpu.trace[:2], [entry, target + body])
                    self.assertEqual((cpu.a, cpu.x, cpu.y, cpu.d, cpu.db, cpu.s, cpu.m, cpu.ix),
                                     (0x9900 | result, 3, 5, 0x0D18, 6, 0x1FF, 8, 8))
                    self.assertEqual(cpu.p & (N | Z | C | V), (N if result else Z) | C | V)
                    self.assertTrue(all(target <= pc < target + LENGTH for pc in cpu.trace))

    def test_busy_poll_precedes_device_writes_and_long_loads_ignore_the_direct_page(self):
        for game, (_, target, _) in COPIES.items():
            for index in range(7):
                cpu = self.load(game, d=0x1000)
                cpu.put(0x7F5E, 0x40)
                with self.assertRaisesRegex(ValueError, "Instruction limit"):
                    cpu.run(target + 3 * index, limit=24)
                self.assertEqual(cpu.writes, [(0x1FF, 0x82)])
                self.assertEqual(cpu.s, 0x1FE)

    def test_wide_descriptor_cursor_survives_the_first_submission(self):
        # Exercise both sides of the descriptor loop via real WRAM calls.
        # Bank $05 mirrors these synthetic descriptors in low WRAM.
        for game, entry, vector in (("X2", 0x08CA5C, 0x7E2689), ("X3", 0x04BD4F, 0x7E26A9)):
            cpu = self.load(game, d=0x0D18)
            cpu.put(0xC3, 0xB0)
            cpu.put(0x7F5E, 0)
            cpu.put(cpu.d + 0x17, 0x82)
            cpu.put(cpu.d + 0x31, 0x1000, 2)
            cpu.put(0x1004, 0x168, 2)
            for base, length, source, dest in [(0x1168, 3, 0x012345, 0x0600),
                                                (0x116E, 5, 0x023456, 0x8900)]:
                cpu.put(base, length)
                cpu.put(base + 1, source, 3)
                cpu.put(base + 4, dest, 2)
            before = cpu.p
            cpu.run(entry)
            self.assertEqual(cpu.trace.count(vector), 2)
            self.assertEqual((cpu.db, cpu.s, cpu.x, cpu.y, cpu.p), (6, 0x1FF, 0x6E, 4, before))
            self.assertEqual(cpu.byte(cpu.d + 0x17), 2)
            self.assertEqual([(bus, v) for bus, v in cpu.writes
                              if bus in (0x4200, 0x7F47, 0x054200)],
                             [(0x4200, 0), (0x7F47, 0), (0x054200, 0xB0)] * 2)
            self.assertEqual([v for bus, v in cpu.writes if bus in (0x057F45, 0x057F46)],
                             [0, 6, 0, 9])

    def test_delayed_status_and_second_shadow_read_use_the_current_value(self):
        for game, (_, target, _) in COPIES.items():
            cpu = self.load(game, d=0x0D18, p=I | V | C)
            cpu.a, cpu.x, cpu.y = 0xCA04, 5, 6
            cpu.put(0x0DDB, 0x40)
            cpu.put(0xC3, 0x81)
            read = cpu.byte
            busy = iter([0x40, 0, 0x44, 0x40, 1, 0x40, 0])
            waits = []

            def fixture(bus):
                if bus == 0x7F5E:
                    waits.append(len(cpu.writes))
                    if len(waits) == 7:
                        cpu.put(0xC3, 0x20)
                    return next(busy)
                return read(bus)

            with patch.object(cpu, "byte", fixture):
                cpu.run(target)
            self.assertEqual(waits, [1, 1, 5, 5, 5, 6, 6])
            self.assertEqual(cpu.writes[1:], [(0x4200, 1), (0x7F4D, 4), (0x7F4E, 0),
                                             (0x7F48, 5), (0x7F4F, 6), (0x064200, 0x20)])
            self.assertEqual((cpu.a, cpu.p & (I | N | V | C | Z)), (0xCA20, I | V | C))

    def test_either_program_five_submitter_owns_irq_masking(self):
        for game, caller in (("X2", 0x0780B7), ("X3", 0x0780B6)):
            for site, port in ((caller, 0x7F48), (caller + 0x29, 0x7F4F)):
                cpu = self.load(game, p=I)
                cpu.put(0x7F5E, 0)
                cpu.run(site - 10, stop=(site + 5,))
                self.assertEqual([(a, b) for a, b in cpu.writes if a >= 0x2000],
                                 [(0x064200, 0x31), (0x7F4D, 5), (0x7F4E, 0), (port, 0)])
                self.assertEqual(cpu.p & (I | N | Z), Z)  # CLI even if initially masked.
                self.assertEqual(cpu.s, 0x1FF)

    def boot(self, game):
        image = self.images[game]
        cpu = Probe(image, db=0)
        cpu.run(0x008016, stop=(0x008047,), limit=6000)
        end = {"X2": 0x85DE, "X3": 0x8624}[game]
        self.assertEqual(bytes(cpu.byte(0x7E2000 + i) for i in range(end - 0x8000)),
                         asm.read(image, 0x088000, end - 0x8000))
        nmi_stub = cpu.word(0xFFEA)
        self.assertEqual(bytes(cpu.byte(nmi_stub + i) for i in range(12)), asm.read(image, 0x068075, 12))
        self.assertEqual((cpu.db, cpu.m, cpu.ix, cpu.s), (6, 8, 8, 0x1FF))
        return cpu

    def test_irq_trampoline_replacement_and_restore_are_specific_to_x2(self):
        x2 = self.boot("X2")
        irq = x2.word(0xFFEE)
        self.assertEqual(irq, 0x1FF3)
        x2.run(irq, stop={0x7E23C1})
        self.assertEqual(x2.trace, [irq, 0x7E23C0])
        self.assertEqual(x2.writes, [])
        with self.assertRaisesRegex(ValueError, "Instruction limit"):
            x2.run(irq, limit=7)
        self.assertEqual(x2.trace, [irq, 0x7E23C0] + [0x7E23C1] * 5)
        self.assertEqual(x2.writes, [])
        x2.run(0x078035, stop=(0x07803F,))
        self.assertEqual((x2.word(irq + 1), x2.byte(irq + 3)), (0x2468, 0x7E))
        x2.run(irq, stop=(0x7E2468,))
        self.assertEqual(x2.trace, [irq])
        x2.run(0x00885F)
        self.assertEqual((x2.word(irq + 1), x2.byte(irq + 3)), (0x23C0, 0x7E))
        self.assertEqual((x2.byte(0xC3), x2.p & I), (0x81, I))
        x3 = self.boot("X3")
        self.assertEqual(x3.word(0xFFEE), 0x1FF7)
        x3.run(0x1FF7, stop=(0x7E23C2,))
        self.assertEqual((x3.trace, x3.m, x3.ix), ([0x1FF7, 0x7E23C0], 16, 16))

    def test_both_interrupt_copies_submit_exactly_one_dma_for_nonzero_gate(self):
        for game in COPIES:
            cpu = self.boot(game)
            data = asm.read(self.images[game], 0x088388, 0x38)
            self.assertEqual(data, asm.read(self.images["X2"], 0x088388, 0x38))
            for gate in (0, 1, 2, 0x80, 0xFF):
                cpu.x, cpu.y = 0x44, 0x66
                cpu.put(0x1F67, gate)
                cpu.put(0x1F68, 0x5A)
                cpu.put(0x1F73, 0x34CD, 2)
                cpu.run(0x7E2311, stop=(0x7E2314,))
                self.assertIn(0x7E2388, cpu.trace)
                self.assertEqual(cpu.word(0x1F67), 0x5A00)
                self.assertEqual((cpu.a & 255, cpu.x, cpu.y, cpu.m, cpu.ix, cpu.p & (N | Z)),
                                 (1, 0, 0x66, 8, 8, 0) if gate else (0, 0x44, 0x66, 8, 8, Z))
                expected = [(0x1F67, 0), (0x2115, 0x80), (0x2116, 0xCD), (0x2117, 0x34),
                            (0x4300, 1), (0x4301, 0x18), (0x4302, 0), (0x4303, 0x63),
                            (0x4304, 0), (0x4305, 0), (0x4306, 9), (0x420B, 1)]
                self.assertEqual(cpu.writes[2:], [(0x060000 | bus, v) for bus, v in expected] if gate else [])
                cpu.run(0x7E2388)
                self.assertEqual(cpu.writes, [])

    def test_from_real_actor_pair_to_one_interrupt_transfer_without_mocking_the_wrappers(self):
        for g, actor, drain, vector, destination in (
                ("X2", 0x04CB8E, 0x08E48E, 0x7E2680, 0x1000),
                ("X3", 0x05A216, 0x04DA7E, 0x7E26A0, 0)):
            cpu = self.boot(g)
            cpu.put(0x7F5E, 0)
            cpu.put(0xC3, 0x81)
            for previous in (0, 5, 0xFF):
                cpu.d = 0x0D18
                cpu.put(0x1F67, previous)
                cpu.put(0x1F73, 0x1234, 2)
                cpu.run(actor)
                self.assertEqual((cpu.word(0x1F73), cpu.byte(0x1F69)), (destination, 16))
                cpu.d = 0
                cpu.run(drain)
                self.assertEqual([pc for pc in cpu.trace if pc in (vector, vector + 6)],
                                 [vector, vector, vector + 6])
                self.assertEqual([v for bus, v in cpu.writes if bus == 0x7F4D], [8, 8, 2])
                self.assertEqual([v for bus, v in cpu.writes if bus == 0x7F48], [1, 1, 0])
                self.assertEqual([v for bus, v in cpu.writes if bus == 0x7F4F], [1, 0])
                self.assertEqual([v for bus, v in cpu.writes if bus & 0xFFFF == 0x4200], [1, 0x81] * 3)
                self.assertEqual((cpu.byte(0x1F69), cpu.byte(0x1F67)), (0, (previous + 1) & 255))
                cpu.run(0x7E2311, stop=(0x7E2314,))
                self.assertEqual([v for bus, v in cpu.writes if bus == 0x06420B],
                                 [] if previous == 0xFF else [1])
                self.assertEqual([v for bus, v in cpu.writes if bus in (0x062116, 0x062117)],
                                 [] if previous == 0xFF else [0, destination >> 8])
                self.assertEqual(cpu.byte(0x1F67), 0)

    def test_runtime_search_includes_existing_x2_instruction_and_pointer_users(self):
        note = asm.read_note(asm.SOURCE / "x2-service-00d25a.json")
        image = self.images["X2"]
        result = native_lookup.listing("X2", image, note, bus=0x7E2680)
        self.assertEqual(result, native_lookup.listing("X2", image, note, bus=0x00CCF2))
        self.assertTrue(any(row["source"] == "00:CCF2" and row["runtime"] == "7E:2680"
                            and "instruction" in row["match"] for row in result["instructions"]))
        self.assertTrue(any("control transfer" in row["match"] for row in result["instructions"]))
        self.assertIsNone(native_lookup.listing("X2", image, note, bus=0x7E27CF))


if __name__ == "__main__":
    unittest.main()
