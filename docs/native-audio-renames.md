# Native audio filename map

[Machine-readable map](native-audio-renames.json) with audio/individual manifest paths, encoded SHA256, PCM SHA256 and encoding keys.

Paths are relative to `XSharp/Assets/Sounds/Native`. Rules are versioned in `AudioExtractor/Data/native-sound-names.json`.
Regenerate names and both documentation files with `AudioExtractor --name-assets <native-root> --name-map <this-map.json>`.
`tools/Import-NativeAudio.ps1` updates this map automatically when importing into the native asset directory.

Individual manifests follow `<audio filename>.clip.json`; bank-level `manifest.json` files remain command indexes.
The JSON records the original/new manifest paths explicitly. A small `.clip-index.json` retains resumable lookup by the original encoding key; no duplicate hash-named manifests are retained.
Another format, encoder or quality may change original cache filenames; game/context/command rules still reproduce semantic names. Unknown sounds keep their filenames.

| Game | Original audio filename | Renamed audio filename |
| --- | --- | --- |
| X1 | `ac4c23bbb85a9a78828da3e4b516060a6d95fdb57b82d9122553620e39e3eb25.flac` | `x1-01-light-projectile-launch.flac` |
| X1 | `60c1a08364a4aa8b90d9879fe57ecd724ed838555d18e4ecd831342ea2349170.flac` | `x1-02-buster-charged-shot.flac` |
| X1 | `4107f00e1d9ae5f2b3ff0b4130d6cf516f110d457c357d30e664a3a865847911.flac` | `x1-03-buster-charge.flac` |
| X1 | `a4c345dd95608bb0cb043a6b68daa9edb2dccbd61b247f0c13578f8ecb3ad71c.flac` | `x1-04-buster-semi-charged-shot.flac` |
| X1 | `e5bedcecd9db196c918a72e0083209a8247fe1d12961dc71ed90d28ebe6c00c7.flac` | `x1-05-buster-arm-wave.flac` |
| X1 | `930a79fbd0593b724d83b5e2c7f962478f21c56a4b2740beee507c5ec7cc9a82.flac` | `x1-06-x-jump.flac` |
| X1 | `0cb1f7738a9dfb4afd8e3a2472be3954f36d2c8ebb0b4cb895857df494b169c7.flac` | `x1-08-x-dash.flac` |
| X1 | `e8bcb147dc440fa7a5bb38f6f2e2e3e29dcf3e05ff0d0b9958538b966484697b.flac` | `x1-09-damage-impact.flac` |
| X1 | `a55e6a940384ea922c128fa294c5700f1734d8f2e7d05cd76bbcc0b819353ae4.flac` | `x1-0C-health-fill-tick.flac` |
| X1 | `7e17b8a443c92ca70b3c4d3879d2e2f6bc4bd347827b9b4d23685c36dc48747e.flac` | `x1-0D-sub-tank-fill-tick.flac` |
| X1 | `d5812b4548169d18593b23be7fe4e99ab5717628b008f2f4dd3b4a54059b929c.flac` | `x1-10-weapon-ricochet.flac` |
| X1 | `d0e6007fbf12cb5741b4e92af1f98dd5a88de37b6f30ac545320a04a28c942e7.flac` | `x1-11-enemy-damage.flac` |
| X1 | `e71331309b862da9afb03c0f38affff2d6b2b4004328c73b2be0ca7076537255.flac` | `x1-13-boss-damage.flac` |
| X1 | `a7a6a698454b55bca81a5ff2b6737fe5d7d02a4d2d66199502dce468aefced7a.flac` | `x1-1E-enemy-missile-launch.flac` |
| X1 | `2338dc1c2f5704c8391a94e0b3e97b84c9241793faddd8a10483f77413c76c62.flac` | `x1-20-crag-man-terrain-landing.flac` |
| X1 | `2623d011a1122eb8b4cc92d893ec7f1dcee22c5ed871e9e2ecc6a68dcdc38ff0.flac` | `x1-21-mechanical-breakup.flac` |
| X1 | `330a653a19766234e19c2a9df86f9b764756fb45fc82e74108743fc47656a2a8.flac` | `x1-23-enemy-explosion.flac` |
| X1 | `d7b6b4e067274de0e9c6e1b7a81eb65e45c82ccca24a3aca6c963cd7a8141392.flac` | `x1-26-crusher-terrain-break.flac` |
| X1 | `5ebe82594010c7eac2b8acb7694043fc0bfe0faf4b50421f76f2d3c6181c3b20.flac` | `x1-28-extra-life-pickup.flac` |
| X1 | `e0a9ae0d012aec724070c220fea371e198daea542f692502df96f4cc401f6283.flac` | `x1-29-heart-and-sub-tank-pickup.flac` |
| X1 | `f1bd761d8b2b4546243f8d04c8fc33f7cb8e787212240528f5705b26c15b4123.flac` | `x1-2B-sub-tank-fully-charged.flac` |
| X1 | `b8ba761d6e18e7f8d7b86f368625a46b636592e1863b9dae12253b136ac09120.flac` | `x1-2C-menu-cursor-move.flac` |
| X1 | `af3421fd62bcada4e72622c10533fd992b9b55e44c6c1fdbe5637c4b4c3ef659.flac` | `x1-2D-stage-exit-confirmation.flac` |
| X1 | `b014649a590c433e2c697fc59ee4de331231d239215d9cd4fe668c2ff28afdcf.flac` | `x1-2F-planty-emergence.flac` |
| X1 | `f3b37b825fe19d3a7f2a185d304f003dc94020278f46b33ca8d0a714cb4fb7b3.flac` | `x1-33-enemy-laser-shot.flac` |
| X1 | `638955c86e96eb98bd5abe1ec5540b5916a81555b13ddb69a1f9be548ff3fc40.flac` | `x1-34-snow-shooter-projectile-launch.flac` |
| X1 | `8f69ca46ef0f4f78a8055020292ae99d6fce0216fcb26dbca1ef655dad078d78.flac` | `x1-37-mine-cart-rolling.flac` |
| X1 | `ba331eead7d76438280a7f2501e093a3e250529d337c47b4786815e11e8a7b81.flac` | `x1-38-ride-armor-jump.flac` |
| X1 | `a3170ac6b91e8a16e79927b4af89cc10c65d41cc4d57bdd442570890043a871a.flac` | `x1-39-ride-armor-landing-and-step.flac` |
| X1 | `094cf821611520e2d8e50ccbf2251f601129c63b8f48cc96d996d496f99f1986.flac` | `x1-3A-ride-armor-step.flac` |
| X1 | `19c036373ddf9261c59b561608dcdd29b0d7221656d955aceaabbc6f680e057b.flac` | `x1-3B-ride-armor-dash-and-heavy-step.flac` |
| X1 | `727655be3580e14764031d8f0a8f9cb2ea5e7bd266b1c3f63c37f4eb4fc68c21.flac` | `x1-3C-ride-armor-punch-impact.flac` |
| X1 | `fd4e2b45b12aa6b6fff35281a5225ffbd05b6ce98ec2a42916e9bf53c66886cf.flac` | `x1-3D-compressor-ground-impact.flac` |
| X1 | `c9af8af1665ef86873034f41afe07e9a268c5cb279f09021565e22cb8f6e73dd.flac` | `x1-3F-flame-pillar-emergence.flac` |
| X1 | `7e6eece4a607688d07f5cfcecb79c3c7dd7f9e03c084166e38181b7d517d738e.flac` | `x1-40-boss-door-movement.flac` |
| X1 | `d82dc42dd3d248bdeb849024ab159eb3f3ea1c604a4dae60867ec85e478efaee.flac` | `x1-41-boss-door-closing.flac` |
| X1 | `b41ae01425e61174f189cde8acee8f1de3eee9d57b75550b92579c035a2bbd51.flac` | `x1-42-mole-borer-footstep.flac` |
| X1 | `ce263a1bd6f2d92e2f8292d881325a680607a0b5a95e10e164b65b4267127f7a.flac` | `x1-43-flutter-and-mechanical-movement.flac` |
| X1 | `c06f654ac068e92a25f57204d8925cb7689b83174989d956b38148170573f600.flac` | `x1-44-gun-volt-electric-discharge.flac` |
| X1 | `5f4c8e6fdd4423782c4b349efa82ecb8ac7f988c2088e44aba0ef8734634175c.flac` | `x1-49-chill-penguin-slide.flac` |
| X1 | `e6b9f8a42dbb3a22fdc296963964536322d17a5f4adf48c18d3fe32cda7305c0.flac` | `x1-4C-large-ice-break.flac` |
| X1 | `8c9c07dde1171f1fe468e0c7a94bfe32ddaeb59088f89e55e47d729ef986f9f6.flac` | `x1-55-ray-trap-laser-shot.flac` |
| X1 | `9ccc6a91ea36860831c2b170cdb502b890a08e2b8fbf9eae1adbd11195ddd86f.flac` | `x1-57-snowball-impact-and-breakup.flac` |
| X1 | `c5d455dfdfab2bc8a9301b73fee23e72461b2baa07188f2ea778f4ccd1db02e3.flac` | `x1-5D-kuwanger-elevator-arrival.flac` |
| X1 | `fa630dcde2dac958395b56fc3579a213bad21170332b33063e760531b8ae71ef.flac` | `x1-5E-kuwanger-elevator-boarding.flac` |
| X1 | `7e4079ede1db44bdbb2a763753951e1d608ec6988638df6adc038cc5082991ba.flac` | `x1-5F-kuwanger-elevator-motor-pulse.flac` |
| X1 | `9ad179b131b9ee0426d57ed3132a6b302f2d11ec10ee3537ef5190c0cfdab99a.flac` | `x1-72-chill-penguin-freezing-breath.flac` |
| X1 | `e58fd8561462a34d4629f1d654804956eb8d4bc3934b3945164a8ac55b997128.flac` | `x1-73-chill-penguin-snowstorm.flac` |
| X1 | `eaaffafedcf310b487579120d69d43612b874c98379416fad543af3f96f6b215.flac` | `x1-74-stage-exit-unavailable.flac` |
| X1 | `10a4123ceaa388410e7fc04c169114516b663d678fc05ae29dfa9bd024beddc9.flac` | `x1-78-ice-projectile-break.flac` |
| X1 | `b355dbece8b86bf4e9d86d670d375c9aed9a40748fff4fd9f8dd6be6d63d4182.flac` | `x1-7D-axe-max-log-formation.flac` |
| X1 | `b0b31636b7cebff7b05109095cdebf9df92fdc80a8022563e9e24b1d4e968302.flac` | `x1-93-destruction-burst-1.flac` |
| X1 | `083b59a7f9a8385cd56eae7d245f4dde1bf76789a215952f7c2d14d91b6f1716.flac` | `x1-94-destruction-burst-2.flac` |
| X1 | `c7ad66e72e927e3d8ec413272461d3f756700d212008a1962e1a7a7323bac551.flac` | `x1-95-destruction-burst-3.flac` |
| X1 | `86420e3d995711ace776ae6e42a9714123761f61e0c54f4be9e01ad9f3be1f1d.flac` | `x1-96-destruction-burst-4.flac` |
| X1 | `23b014b395edc15931dc5d44a40f2b48b413961676618a744cbc517a6da18f96.flac` | `x1-AE-dr-light-capsule-theme.flac` |
| X1 | `ef79c5cfc368736b80d8742975d12b1899514cb99a84836564c8b542f09ce18c.flac` | `x1-AF-hadouken-voice.flac` |
| X2 | `a793437772a9842b585977143f4572472c6cc71ffa88ed81e6461e305ce04f61.flac` | `x2-01-light-projectile-launch.flac` |
| X2 | `b55fea0916c1282be95e47cf368bd2b2527b27323746e3e7d7fcc548ed977a23.flac` | `x2-04-buster-semi-charged-shot.flac` |
| X2 | `395647ba426b9f71b9e68c234dbe0b4e9dadb34c56ab24fdb04391b9e1f9ca91.flac` | `x2-05-buster-charged-shot.flac` |
| X2 | `b415fe0119ef52c6c090e876a52366353d299a6d937216dad4a273433ae47063.flac` | `x2-07-buster-stored-shot-ready.flac` |
| X2 | `611102597ee2e49c44c839d3b546560e321134a3d56cc6f23fe71bc44436dc37.flac` | `x2-08-x-jump.flac` |
| X2 | `d1f817c6b392211264ad2050f99cd241dec3f81461bdd426d6304cbad5ba4d76.flac` | `x2-09-enemy-landing.flac` |
| X2 | `225965c18cf8805d15a84338f3703b31154687424852c2ff25d21cdbe4f73708.flac` | `x2-0B-lift-platform-rider-movement.flac` |
| X2 | `573b1b84f507f905b03780e176cb4770e7d8d7c8d81cdb588be4987264cc9052.flac` | `x2-13-enemy-projectile-launch.flac` |
| X2 | `81e246fff951f921a2d46339fdcf2b5afc1271046931f100ad4614c942a24b89.flac` | `x2-15-health-and-weapon-energy-fill-tick.flac` |
| X2 | `84dd3a1540548f5a11da33b698983b5eb018b761b7a5a822ab5d0d7089f96ac2.flac` | `x2-16-sub-tank-fill-tick.flac` |
| X2 | `9a6bfd7cab1464c8f681deaf6110e3974fccaa2d72620ce6bd91a0f0e538019b.flac` | `x2-17-sub-tank-fully-charged.flac` |
| X2 | `ea129ee7a09d1df5578c395452a35a9c2f6df341a743b9ece752957b792e0556.flac` | `x2-19-heart-and-sub-tank-pickup.flac` |
| X2 | `c86391f0d9f7d0ff549c8f28154331ca6b9d777cc88e4c2abab965981d0ccd6d.flac` | `x2-1A-extra-life-pickup.flac` |
| X2 | `c818370542ce563e7f572115f48ef5661339de941283d4c4a05aa205e72a3cc0.flac` | `x2-1C-menu-cursor-move.flac` |
| X2 | `3e9182e0f15a31bf6f58098d72c4baebb444058a292c63ca8dd5f1478859f819.flac` | `x2-1D-stage-exit-confirmation.flac` |
| X2 | `d3d2e106bc26e50c8ebddfae88e1782f3db89cdc6ec6b279326043300a5b2e06.flac` | `x2-20-enemy-damage.flac` |
| X2 | `99a3834bf81bb07269e3e2650bc9e122ca42d6d8c7acecaa9e490657bbad1168.flac` | `x2-22-beetron-terrain-impact.flac` |
| X2 | `fc66d448102412f5a11180dfc5a886a9b8b73f8a7b2080a1aa5587956b843066.flac` | `x2-23-enemy-explosion.flac` |
| X2 | `bbc236a12dd7d3cf50e6ffb4ad9e39b40212cbf8716315da228de6678739d020.flac` | `x2-24-heavy-blast-a.flac` |
| X2 | `d6af32858833ff38fd891aee758576001d8ee959139afee6a68dca3e3458c5b3.flac` | `x2-26-heavy-blast-b.flac` |
| X2 | `00a2b7cd5f158f14a37e1fbefcb92803dd70646b62326857be71e4fe716ec630.flac` | `x2-29-vehicle-breakup.flac` |
| X2 | `069060482451b7e276ea52901a8e388df5964fc1fa2d6bbf4f060967a483dd53.flac` | `x2-2A-weapon-ricochet.flac` |
| X2 | `56cabeb49588a3c315c48940489588ac92e1ef0a4af6227417fdebc1a1419a43.flac` | `x2-2C-transformation-burst.flac` |
| X2 | `05fe168797e2be31a73952da461fd6b1e8a70d11852950f78a75c200ef92a6e0.flac` | `x2-2D-sea-canthller-searchlight-capture.flac` |
| X2 | `d058e8b4f7c506ff289bd3592b127d050a31a2f542f0e6c5ec5f6c73bcd610a7.flac` | `x2-2E-projectile-release-and-reflection.flac` |
| X2 | `af79c446f75d5adeb7cc3ba22ffcca130ce49d01ee9334379427b17d87c6fc35.flac` | `x2-2F-refleczer-beam-shot.flac` |
| X2 | `5df9d0431faf9be32c486e3822ab82e4e8109ad3e8dbe236301985e8118d0673.flac` | `x2-30-tubamail-generator-preparation.flac` |
| X2 | `6467b97d4d034fa2bb4e42a746fc4dc49317981b296b7c77e6fbc11fc85a6fbd.flac` | `x2-31-old-robot-takeoff.flac` |
| X2 | `78dadb775bd19758d3586aa4aed96bc1ed14fe1a405a12903c42c574d9bc6487.flac` | `x2-32-old-robot-landing.flac` |
| X2 | `8247648d81a81281b14617b13cd03ab2e7802e2c6ce4f7d6fdb730d7273b8f19.flac` | `x2-33-blecker-landing-impact.flac` |
| X2 | `dfcd1ff69dfe1b3f949c5617192bcef12dcac025a8a6dd7b6d1b6a9438b585e8.flac` | `x2-34-ride-armor-punch-impact.flac` |
| X2 | `6b6951556d1669a0a95f95e98c0e3420c5bc717c6caf23a60ad474e7c78b11c3.flac` | `x2-38-flame-launch.flac` |
| X2 | `c2d46aad5e6fe902ae631daa7055dd696b97e5e8360c13e2265e60e487c95f91.flac` | `x2-39-flame-burst.flac` |
| X2 | `0af8e4ad27903a8a00617ef938ac74f2c75b36d51331720587ae1260cc1186bf.flac` | `x2-3A-speed-burner-dash.flac` |
| X2 | `4f2e65f2ef67935ac3249b3aff46b53f79f9d8ba262569f6d7836e74eb5e5235.flac` | `x2-3B-disk-boy-disk-throw.flac` |
| X2 | `8a2f3e123b8f67d458539e6d4fbf65b8562c6142676ad1a475218d6ac3a2fc80.flac` | `x2-3E-disk-boy-shield-break.flac` |
| X2 | `d24d985238c8468c1b1b9fa305528ea162cd63210da2aba2f1f68821da79e661.flac` | `x2-41-hanged-reploid-projectile-impact.flac` |
| X2 | `0d0437bf9e612248fe2fc5b85e9600d12bbb737fce1cd666d2074965f2b4aa91.flac` | `x2-43-crystal-hunter-formation.flac` |
| X2 | `47b64e514908689c71173051f4527ad20ba919cbe9ff5a91c72cb3cf8985a898.flac` | `x2-45-crystal-hunter-time-pulse.flac` |
| X2 | `0113bcfc28aa0e6ac3bf7c70daab1b7a8904a4b867522be5838279028d26ba8d.flac` | `x2-46-strike-chain-launch.flac` |
| X2 | `ccb34eb9d91834a1bdbef7854a795a6fbd45d578cfb8ef4a4d7b6b8f024891e6.flac` | `x2-4D-spin-wheel-deploy.flac` |
| X2 | `b479e3477361472724e8d7005a9acbe2908a76dcedceec3fa5faf5680aae31f9.flac` | `x2-4E-spin-wheel-roll.flac` |
| X2 | `2a76307b6009b69be215047cdaa156694f49a2285185c6467bfc79fc9bd9782f.flac` | `x2-4F-spin-wheel-charged-burst.flac` |
| X2 | `62f91a9fb23d596a7d3cc16d1bf0ed9a33d9aee63fd67717e63eedbf521843c1.flac` | `x2-50-spin-wheel-ground-drill.flac` |
| X2 | `591e82ff1001f3c37c054e99674135bf9d0b18e6c5f8353364cc5eb6ab72f764.flac` | `x2-59-item-tracer-target-lock.flac` |
| X2 | `afd1c591a7000264bc5655c946317833d55bca07a28e577db94fa0eaaafe3150.flac` | `x2-5A-stage-exit-unavailable.flac` |
| X2 | `b7e4dde6f3af197679ff221c514484947a812b19d95ff23fc528b270c8764c21.flac` | `x2-5B-dr-light-capsule-theme.flac` |
| X2 | `a0d631a58c148a160079276d91431d4b7677278e0c570e4c41a2677a5f01c5e3.flac` | `x2-5D-sea-canthller-gate-movement.flac` |
| X2 | `e49ccb979e6a4928dfffd02038292bf52a19e8b35c415b4b0bb066b21dc6cad0.flac` | `x2-5E-sole-solar-primary-beam.flac` |
| X2 | `25c6110d81ccfaf932c758946826a5bd3ea6627d11d3c200753db42271cc69fb.flac` | `x2-5F-gas-pipe-ignition.flac` |
| X2 | `addd657c7b7b5e8fd69a326a8ab79840eaaa7dfb84e969333dd6764e52db5c99.flac` | `x2-70-sea-canthller-movement.flac` |
| X2 | `012b74125cc8368fe1bcbdc11867486e71a42a0239a4bfbdbb372814c1329801.flac` | `x2-71-slidame-field-movement.flac` |
| X2 | `e9530b5dc94d7adb67bbb0cfc2fa52280fa091465fb74145d7b396cc61076835.flac` | `x2-73-sea-canthller-searchlight-sweep.flac` |
| X2 | `23f6b4ce96a18c84906339b113b906d3ce5a4fda27970a09f05adc8a2441546c.flac` | `x2-74-jelly-seeker-electric-discharge.flac` |
| X2 | `644254102a5f5969e1c729c86f668af274229f5f86cd79951b13ad0fcd194069.flac` | `x2-75-pararoid-s-38-assembly-pulse.flac` |
| X2 | `c6f049b210c327368bb0232464d0a74dfab1a1f1d5a943a99e4d184c988f95d4.flac` | `x2-7C-blecker-projectile-shot.flac` |
| X3 | `ecc162984fa45a642c375576f5ae17da9472c911e83ec56b2a5b9a47998ff3c6.flac` | `x3-01-light-projectile-launch.flac` |
| X3 | `04320fd6ab99a256a81a7f127f1f9495d07221e907d362ed00c90d97b6f3558b.flac` | `x3-04-buster-semi-charged-shot.flac` |
| X3 | `b0922bf1190237ddfdcc816b51099110871303c3aaa79ba9d358727206675895.flac` | `x3-05-buster-charged-shot.flac` |
| X3 | `1c1da1086d49d6ed3ae6a03d55fbdcf2f7e1ddda264d3119ee5eb42bafbae329.flac` | `x3-07-buster-stored-shot-ready.flac` |
| X3 | `169e1afa9381f700d5aa9e29b7649f22055675a33c7b8a7703afa564cd0b19c5.flac` | `x3-08-x-jump.flac` |
| X3 | `1d541b7e6f26e1a035fa795339b4ad8621dc4c5a5b9518e87caffa12bfe9d525.flac` | `x3-13-enemy-projectile-launch.flac` |
| X3 | `2a2922a27ddce7fd7787d3f680cfe1f98a42890de599e8d96dd14603f2f30682.flac` | `x3-15-health-and-weapon-energy-fill-tick.flac` |
| X3 | `da2826aa34698b6252672ee31cfb5edfabe7c200c6c6a5bd6b8909d2645a1e37.flac` | `x3-16-sub-tank-fill-tick.flac` |
| X3 | `d5995c31bdab9a171b82794d53a23176c27a03e684833d895c3468214699e47a.flac` | `x3-17-sub-tank-fully-charged.flac` |
| X3 | `6210dc0eb2f6884882b53d5834ad8bd361b75cfd585deb46affb32bb4ebbd25a.flac` | `x3-19-heart-and-sub-tank-pickup.flac` |
| X3 | `0d36104d2293951e526b88f0f9c09b18541f3f9f1aedd2feb6c8cd523ddb768a.flac` | `x3-1A-extra-life-pickup.flac` |
| X3 | `6d929d8b12a53761cb7628d3a880fe2f5cc1b29c67923b7ca7affe2ca2698ded.flac` | `x3-1C-menu-cursor-move.flac` |
| X3 | `7f9e0c5a49ac8e2da3de3d64f944340b1a62c6a8bbe2a71a3964c679fcf24eed.flac` | `x3-1D-stage-exit-confirmation.flac` |
| X3 | `9468252d867164e7eb624d8a03f4d038ddffe0511687a6da34d48616c09bc327.flac` | `x3-1E-dialogue-text.flac` |
| X3 | `fa68730e62f339c07801b2a3011d36a4398038dca19f4ecb448ba6c862a0ea61.flac` | `x3-20-enemy-damage.flac` |
| X3 | `967c7bf3f053c808cb424e317aaebeb4692d6d0159c82536fe9356cacbe34e35.flac` | `x3-23-enemy-explosion.flac` |
| X3 | `adcdce800949c003ad3ae899689728cb4608410a769e98d263f79c44582d01b2.flac` | `x3-29-walk-blaster-projectile-launch.flac` |
| X3 | `eee54e99cac341191615ae107e8e4db259db15e4f46fe658482e0103de4f309c.flac` | `x3-2A-weapon-ricochet.flac` |
| X3 | `80a51fc2c95ee1ab295ce174c5775ba3ea86d75b6f7d1f4cd60495c240ff8d9f.flac` | `x3-2E-trapper-alarm.flac` |
| X3 | `d72f86fc8ebacbd12f746e66f7bdba3c0727b14ba9e8069a6f20566bec3de394.flac` | `x3-34-ride-armor-punch-impact.flac` |
| X3 | `ca86d8ef2f3c6de109dbb52da0231b9122cf5145f6864537bdf6a50617945eb2.flac` | `x3-38-crablaster-spark-shot.flac` |
| X3 | `ab863426b91abe46152ff22525a081d84446316912413428562a4dbecb6cab5e.flac` | `x3-42-heavy-projectile-launch.flac` |
| X3 | `da6b60c6a3a25df475ce5e8fbf6e929585e4ed04be43d136e6d4941f6e69e5e8.flac` | `x3-44-blady-blade-deployment.flac` |
| X3 | `c1f52cfabfbedd4cefa84962173766873e181204305e800b9c02636cd4c5b162.flac` | `x3-45-drill-contact-debris.flac` |
| X3 | `4318a24a2dbc8fb0db65af2e8974ebe293d2c9c4188dc12c56f3e5123db4d6a6.flac` | `x3-46-z-saber-slash.flac` |
| X3 | `1d254c6a2062e1e2c1fb39190ad6f146a7ee7dade06b89a39adc32a6330f52ac.flac` | `x3-47-wall-cancer-volley.flac` |
| X3 | `89e37c18f06cd1207525fa0a680e7e6c06338a2c44c191ba43bd1a59449af02b.flac` | `x3-58-notor-banger-shot.flac` |
| X3 | `f6289acf865f9556b1ac9d519ba9f077e438e6daa520299d0dc0044adde71f00.flac` | `x3-5A-stage-exit-unavailable.flac` |
| X3 | `38a8cd9738337c2609c8af1d35200b031020b65c84b545a65df0f66111a9fcd6.flac` | `x3-5B-dr-light-capsule-theme.flac` |

Current inventory: 142 renamed audio files and 142 renamed individual manifests.
