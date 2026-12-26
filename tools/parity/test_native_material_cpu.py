"""Follow the original floor selectors and special material consumers without a frame simulation."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_materials as mat
from native_materials import asm, layouts, Probe, M, X


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + g) for g in mat.SAMPLERS),
                     "Requires the three headerless USA images")
class MaterialProbes(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {g: asm.load_game(g) for g in mat.SAMPLERS}

    def layer(self, g, stage):
        image = self.images[g]
        spec = layouts.GAMES[g]
        row = layouts.pointer_rows(image, spec)[stage]
        layer = layouts.read_layer(layouts.Footprint(image), spec, row, False)
        return mat.load_cpu(g, image, layer, row[4]), layer, row[4]

    def test_all_status_variants_select_the_same_floor_slots_while_retaining_raw_material(self):
        for game, spec in mat.SAMPLERS.items():
            image = self.images[game]
            table = mat.slots(image, spec)
            cpu = Probe(image, db=layouts.GAMES[game].directory >> 16)
            destinations = []
            for index in range(256):
                mat.dispatch(cpu, spec, index, table[index % 64])
                destinations.append(cpu.pc)
                self.assertEqual(cpu.trace[-1], spec.call)
                self.assertNotIn(cpu.pc, cpu.trace)
            self.assertEqual(destinations, table * 4)
            self.assertEqual(len(set(table)), 23 if game == "X1" else 22)

    def test_x1_omitted_words_address_two_different_bus_regions(self):
        c, layer, ptr = self.layer("X1", 2)
        cells = layouts.exception_rows(layouts.GAMES["X1"], layer, False)
        observed = []
        for cell in cells:
            word = int(cell["word"], 16)
            (x, y), = cell["pixels"]
            self.assertEqual(c.word(asm.address(cell["wram"].replace(":", ""))), word)
            a = mat.sample(c, "X1", (x, y), word, ptr, seed=0xA5, dx=-1)
            b = mat.sample(c, "X1", (x + 15, y + 15), word, ptr, seed=0x5A, dy=-2)
            if (ptr + word) & 0x8000:
                self.assertEqual(a, b)
            else:
                self.assertEqual((a, b), (0xA5, 0x5A))
            observed.append(a != b)
        self.assertEqual((len(observed), sum(observed)), (104, 42))

    def test_x2_large_indices_read_low_wram_and_discard_the_neighbour_byte(self):
        c, _, ptr = self.layer("X2", 9)
        for y, word, addr in [(2032, 0x04FE, 0x17000D), (3824, 0x0BFE, 0x17070D)]:
            for seed in (0xA5, 0x5A):
                self.assertEqual(mat.sample(c, "X2", (1760, y), word, ptr, seed=seed), seed)
                self.assertEqual(c.byte(addr & 0xFFFF), seed)
                high = 1 if y == 2032 else 0xA1
                self.assertEqual(c.observed[-2:], [(addr, seed), (addr + 1, high)])

    def test_x2_manual_spotlight_reads_the_player_point_and_keeps_the_local_alarm_clear(self):
        c, layer, _ = self.layer("X2", 5)
        examples, counts = mat.cell_samples(layer)
        protected = [k for k in examples if layer.materials[k] == 15]
        self.assertEqual((len(protected), sum(counts[k] for k in protected)), (15, 118))
        # Enter only the positive-overlap arm. The player and the beam are
        # deliberately far apart to expose which integer coordinates are used.
        for key in protected + [next(k for k in examples if layer.materials[k] != 15)]:
            px, py = examples[key]
            c.d, c.p = mat.ACTOR, M | X
            c.put(c.d + 5, 0x234, 2)
            c.put(c.d + 8, 0x567, 2)
            c.put(c.d + 0x33, 7)
            c.put(0x1F57, 0)
            c.put(0x09DD, px, 2)
            c.put(0x09E0, py, 2)
            c.run(0x2999CB, stop={0x299A38})
            self.assertIn(0x08CBC4, c.trace)
            self.assertEqual((c.word(c.d + 5), c.word(c.d + 8)), (0x234, 0x567))
            self.assertEqual(c.byte(0), layer.materials[key])
            self.assertEqual((c.byte(0x1F57), c.byte(c.d + 0x33)), (0, 6) if key in protected else (1, 7))

    def test_x2_spotlight_does_not_treat_high_bit_aliases_as_fifteen(self):
        for value in (0x0F, 0x4F, 0x8F, 0xCF):
            c = Probe(self.images["X2"], db=6, d=mat.ACTOR, a=value)
            c.put(c.d + 0x33, 7)
            c.run(0x2999FB, stop={0x299A38})
            self.assertEqual((c.byte(0x1F57), c.byte(c.d + 0x33)), (0, 6) if value == 15 else (1, 7))

    def test_x2_floor_zero_and_fifteen_share_the_conditional_state_writer(self):
        spec = mat.SAMPLERS["X2"]
        for code in (0, 0x0F, 0x4F, 0x8F, 0xCF):
            for active in (0, 1):
                c = Probe(self.images["X2"], db=6)
                c.put(0x1F2E, active)
                c.put(0xA48, 3)
                mat.dispatch(c, spec, code, 0x08D22A, return_to_caller=True)
                self.assertIn(0x08D22A, c.trace)
                self.assertEqual(c.a & 255, 0)
                self.assertEqual((c.byte(0xA48), c.byte(0x9F6), c.word(0xA37)),
                                 (2, 0x40, 0xFA80) if active else (3, 0, 0))

    def test_x3_dam_codes_survive_the_sampler_and_share_a_zero_floor_result(self):
        c, layer, ptr = self.layer("X3", 4)
        examples, counts = mat.cell_samples(layer)
        for code, unique, placed in ((0x30, 24, 56), (0x31, 10, 279)):
            keys = [k for k in examples if layer.materials[k] == code]
            self.assertEqual((len(keys), sum(counts[k] for k in keys)), (unique, placed))
            for k in keys:
                self.assertEqual(mat.sample(c, "X3", examples[k], k, ptr), code)
            mat.dispatch(c, mat.SAMPLERS["X3"], code, 0x04C716, return_to_caller=True)
            self.assertEqual(c.trace[-2:], [0x04C716, 0x04C718])
            self.assertEqual((c.a & 255, c.byte(mat.ACTOR + 0x2B) & 4), (0, 0))


if __name__ == "__main__":
    unittest.main()
