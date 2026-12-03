import importlib.util
from pathlib import Path
import unittest

spec = importlib.util.spec_from_file_location("pause_capture", Path(__file__).with_name("capture_pause_menu.py"))
capture = importlib.util.module_from_spec(spec)
spec.loader.exec_module(capture)


class PauseCaptureTests(unittest.TestCase):
    def test_item_tracer_probe_sets_inventory_and_menu_without_forcing_target_or_motion(self):
        import runpy,re
        probe=runpy.run_path(str(Path(__file__).with_name("item_tracer_probe.py")))["item_tracer_probe"]
        with self.assertRaises(ValueError):probe("X1")
        source=probe("X2")
        addresses=re.findall(r'memory\.write_u(?:8|16_le)\((0x[0-9A-Fa-f]+)',source)
        self.assertEqual({"0x1FD0","0x1FCC","0x1EE2","0x1EDA","0x1EDB"},set(addresses))
        self.assertIn('0xFF00',source)
        self.assertIn('slot+14,"WRAM")&1',source) # Initial script selection has no draw yet.
        self.assertIn('Y=tick==100 or tick==300',source)

    def test_original_game_selects_the_requested_core(self):
        self.assertEqual("Snes9x",capture.preferred_core("X1"))
        self.assertEqual("BSNESv115+",capture.preferred_core("X2"))
        self.assertEqual("BSNESv115+",capture.preferred_core("X3"))

    def test_incompatible_states_are_rejected_before_emulator_launch(self):
        import tempfile,zipfile,json
        with tempfile.TemporaryDirectory() as folder:
            state=Path(folder)/"prepared.State"
            with zipfile.ZipFile(state,"w") as archive:
                archive.writestr("SyncSettings.json",json.dumps({"o":{"$type":"Nintendo.BSNES.BsnesCore+SnesSyncSettings"}}))
            capture.validate_state_core(state,"BSNESv115+")
            with self.assertRaisesRegex(ValueError,"recreate a prepared state"):
                capture.validate_state_core(state,"Snes9x")
            with zipfile.ZipFile(state,"w") as archive:
                archive.writestr("SyncSettings.json",json.dumps({"o":{"$type":"Nintendo.SNES9X.Snes9x+SyncSettings"}}))
            capture.validate_state_core(state,"Snes9x")
            with self.assertRaises(ValueError):capture.validate_state_core(state,"BSNESv115+")
    def test_hyper_setup_never_forces_player_motion_or_controller_state(self):
        import runpy,re
        probe=runpy.run_path(str(Path(__file__).with_name("hyper_charge_probe.py")))["hyper_charge_probe"]
        with self.assertRaises(ValueError):probe("X2")
        source=probe("X3")
        addresses=re.findall(r'memory\.write_u(?:8|16_le)\((0x[0-9A-Fa-f]+)',source)
        self.assertEqual({"0x1FD1","0x1FD7","0x1FCB","0xA0B"},set(addresses))
        self.assertIn('tick==26',source)
        self.assertIn('0x04AA46',source)
        self.assertNotIn("@",source)

    def test_charge_particle_probe_only_sets_inventory_and_labels_the_previous_draw(self):
        for game, writes in (("X1", 1), ("X2", 1), ("X3", 2)):
            source = capture.charge_particle_probe(game)
            self.assertEqual(writes, source.count("memory.write_"))
            self.assertIn('for _,p in ipairs(previous)', source)
            self.assertIn('p.frame,emu.framecount()', source)
            self.assertIn('memory.read_u8(at+1,"WRAM")==1', source)
            self.assertIn('tick<=225', source)
            self.assertNotIn('@', source)
        self.assertIn("0xC98",capture.charge_particle_probe("X1"))
        self.assertIn("0x1F99",capture.charge_particle_probe("X1"))

    def test_player_armor_images_are_input_driven_and_only_change_inventory(self):
        for game, address, writes in [("X2", "0x1FD0", 1), ("X3", "0x1FD1", 2)]:
            source = capture.player_armor_pose_probe(game)
            self.assertEqual(writes, source.count("memory.write_"))
            self.assertIn(f'memory.write_u8({address},equipment,"WRAM")', source)
            self.assertIn("local p=previous", source)
            self.assertIn("previous=cpuPose()", source)
            self.assertIn('captureStep(case,{Y=i==secondPress,B=airborne})', source)
            self.assertIn('{"ground-unbuffered",2,40}', source)
            self.assertIn('{"air-full",15,17}', source)
            self.assertNotIn("@", source)
        with self.assertRaises(ValueError):
            capture.player_armor_pose_probe("X1")

    def test_player_pose_checkpoint_reload_is_opt_in_and_uses_the_native_dispatch(self):
        for game in ("X2", "X3"):
            default = capture.player_armor_pose_probe(game)
            self.assertNotIn('memory.write_u8(0xD2', default)
            source = capture.player_armor_pose_probe(game, True, 1)
            self.assertIn('memory.write_u8(0xD2,6,"WRAM")', source)
            self.assertIn('memory.write_u8(0xD6,1,"WRAM")', source)
            self.assertIn('Requested checkpoint is outside the original stage table', source)
            self.assertIn('Native reload changed stages', source)
            self.assertIn('memory.read_u8(0xA46,"WRAM")==0', source)
            self.assertNotIn('@', source)
            for invalid in (-1, 32):
                with self.assertRaises(ValueError): capture.player_armor_pose_probe(game, True, invalid)
            with self.assertRaises(ValueError): capture.player_armor_pose_probe(game, False, 1)

    def test_x1_arm_capture_uses_its_own_slots_and_only_writes_inventory(self):
        source = capture.buster_arms_probe("X1")
        self.assertIn('local p=0xBA8', source)
        self.assertIn('local b=0x1228+slot*64', source)
        self.assertEqual(1, source.count('memory.write_'))
        self.assertIn('memory.write_u8(0x1F99,case[3],"WRAM")', source)
        self.assertIn('Left=case[4] and tick<=2', source)
        self.assertNotIn('@', source)

    def test_body_barrier_probe_is_explicitly_a_controlled_hurt_protocol(self):
        source = capture.armor_body_probe("X3")
        self.assertIn('memory.write_u8(0x1FD1,4,"WRAM")', source)
        self.assertIn('memory.write_u8(0x9DA,14,"WRAM")', source)
        self.assertIn('previousImage', source)
        self.assertIn('0xB48,0xCA8,32', source)
        self.assertNotIn('memory.write_u16', source)
        self.assertNotIn('memory.write_u24', source)
        with self.assertRaises(ValueError): capture.armor_body_probe("X2")

    def test_neon_probe_equips_arms_and_boots_and_uses_a_fresh_jump_on_release(self):
        source = capture.armor_neon_probe("X3")
        self.assertIn('memory.write_u8(0x1fd1,0x0A,"WRAM")',source)
        self.assertIn('memory.write_u8(0x1FD7,0,"WRAM")',source)
        self.assertIn('tick>=224 and tick<255',source)
        self.assertIn('tick>=10 and tick<224',source)
        self.assertNotIn('memory.write_u16',source)
        self.assertNotIn('memory.write_u24',source)
        self.assertIn('memory.write_u8(0x1fd0,0x0A,"WRAM")',capture.armor_neon_probe("X2"))
        with self.assertRaises(ValueError): capture.armor_neon_probe("X1")

    def test_saber_neon_probe_uses_boots_only_and_never_forces_player_motion(self):
        import runpy
        from pathlib import Path
        probe = runpy.run_path(str(Path(capture.__file__).with_name("saber_neon_probe.py")))["saber_neon_probe"]
        source = probe("X3")
        self.assertIn('memory.write_u8(0x1FD1,8,"WRAM")', source)
        self.assertIn('memory.write_u8(0x1FB2,0x80,"WRAM")', source)
        self.assertIn('for _,dashEnd in ipairs({23,30})', source)
        self.assertNotIn('memory.write_u16', source)
        self.assertNotIn('memory.write_u24', source)
        with self.assertRaises(ValueError): probe("X2")

    def test_upgraded_arm_probe_equips_arms_and_includes_the_ninth_weapon_slot(self):
        source=capture.buster_arms_probe("X3")
        self.assertIn('memory.write_u8(0x1FD1,case[4] or 2,"WRAM")',source)
        self.assertIn('{"charged",110,0,0}', source)
        self.assertIn('memory.write_u8(0x1FD7,0,"WRAM")',source)
        self.assertEqual(2,source.count('for slot=0,8 do'))
        self.assertIn('"cross",201,224',source)
        self.assertNotIn('memory.write_u16',source)
        self.assertNotIn('memory.write_u24',source)
        self.assertIn('memory.write_u8(0x1FD0,case[4] or 2,"WRAM")',capture.buster_arms_probe("X2"))
        self.assertEqual(2,capture.buster_arms_probe("X2").count('for slot=0,7 do'))
        with self.assertRaises(ValueError):capture.buster_arms_probe("X4")
    def test_charge_probe_uses_equipped_arms_only_for_the_upgraded_cases(self):
        source = capture.buster_charge_probe("X3")
        self.assertIn('{"arms140",140,2}',source)
        self.assertIn('{"arms141",141,2}',source)
        self.assertIn('{"arms201",201,2}',source)
        self.assertIn('memory.write_u8(0x1FD1,case[3],"WRAM")',source)
        self.assertIn('memory.write_u8(0x1FD7,0,"WRAM")',source)
        self.assertIn('before_7d',source)
        self.assertNotIn('memory.write_u24',source)
        self.assertNotIn('memory.write_u16',source)
        with self.assertRaises(ValueError): capture.buster_charge_probe("X2")
    def test_basic_x3_buster_probe_reads_the_weapon_pool_and_real_image_fields(self):
        source = capture.buster_probe("X3")
        self.assertIn("0x10D8+slot*64", source)
        self.assertIn('memory.read_u8(b+23,"WRAM")', source)
        self.assertIn('memory.read_u8(0x9EF,"WRAM")', source)
        self.assertIn('event.on_bus_write', source)
        self.assertNotIn("memory.write_u24", source)
        self.assertNotIn("memory.write_u16", source)
        with self.assertRaises(ValueError): capture.buster_probe("X2")
    def test_armor_dash_probe_is_controlled_and_rejects_a_nonplayable_setup(self):
        source=capture.armor_dash_probe('X2')
        self.assertIn('memory.write_u8(8144,case[2],"WRAM")',source)
        self.assertIn('assert(observedAirDash',source)
        self.assertIn('armor-dash.csv',source)
        self.assertNotIn('memory.write_u24',source)
        self.assertNotIn('memory.write_u16',source)
        self.assertNotIn('GAME',source)
        with self.assertRaises(ValueError):capture.armor_dash_probe('X1')
    def test_music_volume_probe_reads_the_independent_apu_without_mutating_audio_state(self):
        source=capture.music_volume_probe('X1')
        self.assertIn('memory.getmemorydomainlist()',source)
        self.assertIn('for at=0xD9,0xDF',source)
        self.assertIn('for relative=0,159',source)
        self.assertIn('relative<2 and {Start=true}',source)
        self.assertNotIn('memory.write',source)
    def test_lua_keeps_private_muted_inputs_and_never_writes_native_memory(self):
        source = capture.lua(Path("C:/capture"), 2, False, probe=capture.page_probe(), trace=capture.control_trace("X3"))
        self.assertIn("client.SetSoundOn(false)", source)
        self.assertIn("Start=false,Select=false", source)
        self.assertIn('ipairs({"R","L","Right","Left"})', source)
        self.assertIn('savestate.load(ROOT.."/opened.State",true)', source)
        self.assertIn('traceLabel=label', source)
        self.assertIn('0x800000', source)
        self.assertNotIn('memory.write', source)
        self.assertNotIn('%s', source)
        self.assertLess(source.index('client.unpause()'), source.index('for i=1,2 do'))

    def test_lua_delimiters_are_rejected_before_execution(self):
        with self.assertRaises(ValueError):
            capture.lua(Path("C:/bad]]path"), 0, False)

    def test_bounded_buffer_probe_preserves_native_frame_rows(self):
        source = capture.buffer_probe("X2", 42, 43)
        self.assertIn('for offset=42,43 do', source)
        self.assertIn('for relative=0,95 do', source)
        self.assertIn('memory.read_u24_le(2520+4', source)
        self.assertIn('buffer-"..action.."-"..style', source)
        self.assertNotIn('@PLAYER@', source)

    def test_exit_probes_keep_variants_separate_and_restore_before_resource_loading(self):
        for game in ('X1', 'X2', 'X3'):
            source = capture.exit_eligibility_probe(game)
            self.assertIn('stage,variant,inventory,allowed', source)
            self.assertIn('slot==owned-2', source)
            self.assertNotIn('@', source)
            timing = capture.exit_timing_probe(game)
            self.assertIn('if relative==0 then', timing)
            self.assertIn('originalStage,"WRAM")', timing)
            self.assertNotIn('@', timing)

    def test_opening_probe_restores_before_start_and_includes_pulse_and_held_inputs(self):
        for game in ('X1', 'X2', 'X3'):
            source = capture.opening_input_probe(game)
            self.assertIn('/before.State', source)
            self.assertIn('{"pulse","held"}', source)
            self.assertIn('Start=relative==0', source)
            self.assertNotIn('@', source)

    def test_reserve_probe_uses_native_navigation_and_records_sound_and_raw_inventory(self):
        for game in ('X2', 'X3'):
            source = capture.reserve_transfer_probe(game)
            self.assertIn('transfer-navigate', source)
            self.assertIn('Native reserve route selected the wrong slot', source)
            self.assertIn('event.on_bus_exec', source)
            self.assertIn('ownership-gap', source)
            self.assertNotIn('@', source)
            self.assertNotIn('memory.write_u8(0x1EE2', source)
        focused = capture.reserve_transfer_probe('X3', images_only=True)
        self.assertIn('ipairs({layouts[3]})', focused)
        self.assertIn('ipairs({31})', focused)

    def test_zero_parts_probe_keeps_x2_progress_separate_from_character_selection(self):
        source = capture.zero_parts_probe('X2')
        self.assertIn('parts=0,7', source)
        self.assertIn('0x1FD6+part', source)
        self.assertIn('for inventory=0,1', source)
        with self.assertRaises(ValueError): capture.zero_parts_probe('X3')

    def test_native_capture_rejects_failed_menu_admission(self):
        source = capture.lua(Path("C:/capture"), 0, False, game='X2')
        self.assertIn('memory.read_u8(7897,"WRAM")==2', source)
        self.assertLess(source.index('Native equipment menu did not open'), source.index('dump("opened")'))

    def test_restore_trace_distinguishes_object_decompression_from_background_transfers(self):
        source = capture.restore_queue_probe('X2')
        self.assertIn('0x818C,"decompression-yield"', source)
        self.assertIn('0xAE17,"graphics-upload"', source)
        self.assertIn('0xB123,"background-entry"', source)
        self.assertIn('decompressed_remaining,scheduler_signal', source)
        self.assertIn('memory.read_u8(at,"WRAM")', source)
        self.assertNotIn('memory.write', source)
        with self.assertRaises(ValueError): capture.restore_queue_probe('X3')

    def test_restore_workloads_are_bounded_repeated_and_restore_before_gameplay(self):
        source = capture.restore_context_probe('X2', [dict(stage=4, objectTile=3, backgroundTile=0)])
        self.assertIn('ipairs({{4,3,0}})', source)
        self.assertIn('repeatIndex=1,2', source)
        self.assertIn('for relative=0,255', source)
        self.assertIn('fade=relative break', source)
        self.assertNotIn('@', source)
        for cases in ([], [dict(stage=13, objectTile=0, backgroundTile=0)],
                      [dict(stage=2, objectTile=-1, backgroundTile=0)],
                      [dict(stage=2, objectTile=True, backgroundTile=0)]):
            with self.assertRaises(ValueError): capture.restore_context_probe('X2', cases)
        for game, address in [('X1', 0x1F08), ('X3', 0x1F18)]:
            source = capture.restore_context_probe(game, [dict(stage=0, objectTile=0, backgroundTile=0)])
            self.assertIn(f'memory.write_u8({address},context[2]', source)
            self.assertNotIn('@', source)

    def test_escape_workloads_stop_at_black_handoff_and_preserve_mapped_history(self):
        for game in ('X1', 'X2', 'X3'):
            source = capture.exit_restore_context_probe(game, [dict(stage=1, objectTile=0, backgroundTile=0)])
            self.assertIn('repeatIndex=1,2', source)
            self.assertIn('pending==0 then ready=relative break', source)
            self.assertIn('loadInput,ready', source)
            self.assertNotIn('@', source)
        with self.assertRaises(ValueError):
            capture.exit_restore_context_probe('X3', [dict(stage=0, objectTile=0, backgroundTile=0)])

    def test_x3_restore_supplies_the_admission_header_and_keeps_timeout_diagnostics(self):
        source = capture.restore_context_probe('X3', [dict(stage=2, objectTile=0, backgroundTile=0)])
        self.assertIn('if context[1]==2 then memory.write_u8(0x1F5B,15,"WRAM") end', source)
        self.assertIn('dump("restore-failed")', source)
        self.assertNotIn('0x1F5B', capture.restore_context_probe('X2', [dict(stage=2, objectTile=0, backgroundTile=0)]))

    def test_scene_lighting_uses_native_admission_and_restores_zero_availability(self):
        source = capture.lighting_probe('X3')
        self.assertIn('for target=0,15 do', source)
        self.assertIn('for relative=0,95 do', source)
        self.assertIn('memory.write_u8(0xB4,target,"WRAM")', source)
        self.assertNotIn('memory.write_u8(0x1F5B', source)
        self.assertIn('0xCBB2', source)
        self.assertIn('0xCC03', source)
        self.assertIn('memory.write_u8(0x1F5D,savedAvailability,"WRAM")', source)
        self.assertIn('Native admission did not preserve the requested brightness', source)
        self.assertNotIn('@', source)
        with self.assertRaises(ValueError): capture.lighting_probe('X2')

    def test_navigation_video_captures_consecutive_frames_with_cpu_input_separate(self):
        for game in ('X1','X2','X3'):
            source = capture.navigation_video_probe(game)
            self.assertIn('for relative=0,2 do', source)
            self.assertIn('relative==0 and {[button]=true}', source)
            self.assertIn('memory.read_u16_le', source)
            self.assertIn('dump("navigation-video-"', source)
            self.assertNotIn('memory.write', source)
            self.assertNotIn('@', source)

    def test_x2_navigation_table_includes_the_tenth_weapon_and_its_own_dispatch(self):
        source=capture.navigation_probe('X2')
        self.assertIn('0x00C1C1,0x00C253,0x00C301', source)
        self.assertIn('for slot=0,9 do', source)
        self.assertIn('0x1FBB+slot*2', source)
        self.assertIn('0x1FB6+slot', source)
        self.assertNotIn('cursor~=10', source)
        self.assertIn('cursor~=10',capture.navigation_probe('X3'))


if __name__ == "__main__":
    unittest.main()
