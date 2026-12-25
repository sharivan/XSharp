# X3 direct calls and jumps

23,553 distinct instruction addresses covering 52,495 bytes, 2,240 pointer locations and 2,369 field descriptions. Descriptions can refer to the same field in different contexts.

The first column gives the runtime destination. The middle column links to the review that contains the destination, when available. The final column links to the source instruction in one of its reviews. Addresses in RAM are mapped to their ROM source only for the interrupt copy established by the reset code.

The counts fold LoROM mirrors and overlapping reviews. An instruction reached with different register widths counts once when its bytes agree. The table covers direct JSR, JSL, JMP and JML instructions. Relative branches are checked for landing inside a known operand but omitted from this index. See each routine's pointer table for reviewed indirect calls. A destination outside this index can still be covered in a separate study.

## Targets with a listing (558)

| Target | Reviews | Sites |
| --- | --- | --- |
| `04:B967` | [x3-gravity-beetle](x3/x3-gravity-beetle.md), [x3-service-04b497](x3/x3-service-04b497.md), [x3-wall-contact](x3/x3-wall-contact.md), [x3-z-saber](x3/x3-z-saber.md) | [00:CA26](x3/x3-pause-open.md), [00:CA55](x3/x3-pause-open.md), [01:869D](x3/x3-armor-shield.md), [01:86E1](x3/x3-armor-shield.md), [01:86ED](x3/x3-armor-shield.md), [01:890E](x3/x3-buster-hit.md), [01:9C68](x3/x3-service-018ca4.md), [01:9D42](x3/x3-triad-thunder.md), [01:9D70](x3/x3-triad-thunder.md), [01:9E06](x3/x3-triad-thunder.md), [01:A077](x3/x3-service-018ca4.md), [01:A768](x3/x3-frost-shield.md), [01:A79D](x3/x3-frost-shield.md), [01:A833](x3/x3-frost-shield.md), [01:A8BA](x3/x3-frost-shield.md), [01:E0A9](x3/x3-boss-door.md), [01:E1D4](x3/x3-boss-door.md), [01:E888](x3/x3-life-cycle.md), [01:F4FF](x3/x3-service-04d757.md), [01:F5EE](x3/x3-service-04b497.md), [01:F5FD](x3/x3-service-04b497.md), [02:DFEF](x3/x3-service-03cde0.md), [03:AD54](x3/x3-service-04bca2.md), [03:CA40](x3/x3-boss-damage.md), [03:CA86](x3/x3-boss-damage.md), [03:CB0B](x3/x3-blizzard-buffalo.md), [03:CB17](x3/x3-blizzard-buffalo.md), [03:CBAC](x3/x3-boss-damage.md), [03:CC3D](x3/x3-blizzard-buffalo.md), [03:CC7B](x3/x3-blizzard-buffalo.md), [03:CCCF](x3/x3-blizzard-buffalo.md), [03:CCDF](x3/x3-blizzard-buffalo.md), [03:CD11](x3/x3-boss-damage.md), [03:CD20](x3/x3-boss-damage.md), [03:CD4E](x3/x3-boss-damage.md), [03:CED5](x3/x3-blizzard-buffalo.md), [03:D258](x3/x3-crush-crawfish.md), [03:D459](x3/x3-crush-crawfish.md), [03:D477](x3/x3-crush-crawfish.md), [03:D495](x3/x3-crush-crawfish.md), [03:D6EA](x3/x3-ride-dock.md), [04:B8F6](x3/x3-boss-victory.md), [05:9754](x3/x3-event-20.md), [05:A8DF](x3/x3-doppler-route.md), [08:A33C](x3/x3-blast-hornet.md), [08:A360](x3/x3-blast-hornet.md), [08:A645](x3/x3-gravity-beetle.md), [08:A6E2](x3/x3-gravity-beetle.md), [08:A87A](x3/x3-crush-crawfish.md), [08:A8AA](x3/x3-crush-crawfish.md), [08:AC5C](x3/x3-tunnel-rhino.md), [08:AC87](x3/x3-tunnel-rhino.md), [08:ADD0](x3/x3-tunnel-rhino.md), [13:C228](x3/x3-capsule.md), [13:DE7D](x3/x3-service-02df64.md), [13:E1B4](x3/x3-neon-tiger.md), [13:E1D1](x3/x3-neon-tiger.md), [13:E1F4](x3/x3-neon-tiger.md), [13:E20C](x3/x3-neon-tiger.md), [13:E247](x3/x3-neon-tiger.md), [13:E259](x3/x3-neon-tiger.md), [13:E274](x3/x3-neon-tiger.md), [13:E5B2](x3/x3-toxic-seahorse.md), [13:E5E1](x3/x3-toxic-seahorse.md), [13:E5EF](x3/x3-toxic-seahorse.md), [13:E681](x3/x3-service-02df64.md), [13:E6A9](x3/x3-toxic-seahorse.md), [13:E702](x3/x3-toxic-seahorse.md), [13:E73A](x3/x3-toxic-seahorse.md), [13:E74D](x3/x3-toxic-seahorse.md), [13:E77E](x3/x3-toxic-seahorse.md), [13:E7EC](x3/x3-toxic-seahorse.md), [13:E802](x3/x3-toxic-seahorse.md), [13:E834](x3/x3-service-018000.md), [13:E84A](x3/x3-toxic-seahorse.md), [13:E871](x3/x3-toxic-seahorse.md), [13:E8BE](x3/x3-toxic-seahorse.md), [13:E8CD](x3/x3-toxic-seahorse.md), [13:E8DC](x3/x3-toxic-seahorse.md), [13:E8F5](x3/x3-toxic-seahorse.md), [13:E915](x3/x3-toxic-seahorse.md), [13:E93D](x3/x3-toxic-seahorse.md), [13:EF0B](x3/x3-volt-catfish.md), [13:EF1D](x3/x3-volt-catfish.md), [13:EF31](x3/x3-volt-catfish.md), [13:EF55](x3/x3-volt-catfish.md), [13:EF71](x3/x3-volt-catfish.md), [13:EF8F](x3/x3-volt-catfish.md), [13:EFCB](x3/x3-volt-catfish.md), [13:F022](x3/x3-volt-catfish.md), [13:F051](x3/x3-volt-catfish.md), [39:9BC6](x3/x3-service-02df64.md), [39:9C50](x3/x3-service-02df64.md), [39:9EC3](x3/x3-blast-hornet.md), [39:9F17](x3/x3-blast-hornet.md), [39:9F24](x3/x3-blast-hornet.md), [39:9FFE](x3/x3-blast-hornet.md), [39:A031](x3/x3-blast-hornet.md), [39:A06E](x3/x3-blast-hornet.md), [39:A07D](x3/x3-blast-hornet.md), [39:A0AB](x3/x3-blast-hornet.md), [39:A0C7](x3/x3-blast-hornet.md), [3F:E7D4](x3/x3-service-3feb94.md), [3F:E818](x3/x3-service-3feb94.md), [3F:E820](x3/x3-service-3feb94.md), [3F:E875](x3/x3-tunnel-rhino.md), [3F:E884](x3/x3-tunnel-rhino.md), [3F:E8CD](x3/x3-tunnel-rhino.md), [3F:E964](x3/x3-service-3feb94.md), [3F:E9D4](x3/x3-service-3feb94.md), [3F:EA15](x3/x3-tunnel-rhino.md), [3F:EA24](x3/x3-tunnel-rhino.md), [3F:EB9C](x3/x3-service-3feb94.md) |
| `01:802B` | [x3-service-01802b](x3/x3-service-01802b.md) | [00:C3B2](x3/x3-stage-route.md), [00:C3E2](x3/x3-stage-route.md), [00:C4CA](x3/x3-doppler-route.md), [00:C504](x3/x3-doppler-route.md), [00:C6FC](x3/x3-pause-open.md), [00:C7E1](x3/x3-pause-open.md), [00:C89A](x3/x3-pause-open.md), [00:C90B](x3/x3-pause-open.md), [00:C971](x3/x3-pause-open.md), [00:C9FE](x3/x3-pause-open.md), [00:CF16](x3/x3-pause-open.md), [01:9D21](x3/x3-triad-thunder.md), [01:9D4C](x3/x3-service-01802b.md), [01:A95C](x3/x3-frost-shield.md), [01:A9F1](x3/x3-frost-shield.md), [01:BE9E](x3/x3-service-01802b.md), [01:D856](x3/x3-sub-tanks.md), [01:D885](x3/x3-sub-tanks.md), [01:D8EF](x3/x3-sub-tanks.md), [01:D927](x3/x3-sub-tanks.md), [01:DAB1](x3/x3-life-cycle.md), [01:E162](x3/x3-boss-door.md), [01:E1F6](x3/x3-boss-door.md), [01:E1FD](x3/x3-boss-door.md), [01:E9B0](x3/x3-life-cycle.md), [01:E9EC](x3/x3-life-cycle.md), [03:805C](x3/x3-stage-route.md), [03:AA7B](x3/x3-service-04b6d0.md), [03:D46D](x3/x3-crush-crawfish.md), [03:D8F0](x3/x3-ride-dock.md), [03:D8FC](x3/x3-ride-dock.md), [04:8470](x3/x3-air-dash.md), [04:85D5](x3/x3-service-04a6fe.md), [04:8852](x3/x3-wall-contact.md), [04:896B](x3/x3-wall-contact.md), [04:8A3A](x3/x3-service-04a6fe.md), [04:8AC4](x3/x3-air-dash.md), [04:8C67](x3/x3-vertical-dash.md), [04:8E9A](x3/x3-service-04b6d0.md), [04:920D](x3/x3-checkpoint-loader.md), [04:92C4](x3/x3-service-04a89d.md), [04:9CD2](x3/x3-service-04ad76.md), [04:9D38](x3/x3-boss-victory.md), [04:9E5E](x3/x3-boss-victory.md), [04:9E74](x3/x3-boss-victory.md), [04:A393](x3/x3-service-04a32f.md), [04:A46C](x3/x3-service-04a407.md), [04:AABA](x3/x3-hyper-charge.md), [04:AB21](x3/x3-hyper-charge.md), [04:AC04](x3/x3-service-04ad76.md), [04:AD81](x3/x3-service-04ad76.md), [04:B858](x3/x3-service-04a32f.md), [04:CDC8](x3/x3-armor-shield.md), [04:CDF7](x3/x3-armor-shield.md), [04:D0BA](x3/x3-armor-shield.md), [08:A336](x3/x3-blast-hornet.md), [08:A6C0](x3/x3-gravity-beetle.md), [08:ACE6](x3/x3-tunnel-rhino.md), [08:ADFB](x3/x3-tunnel-rhino.md), [13:E1FF](x3/x3-neon-tiger.md), [13:E241](x3/x3-neon-tiger.md), [13:E61C](x3/x3-toxic-seahorse.md), [13:E734](x3/x3-toxic-seahorse.md), [13:E94D](x3/x3-toxic-seahorse.md), [13:EF6B](x3/x3-volt-catfish.md), [13:EF7C](x3/x3-volt-catfish.md), [13:EFAF](x3/x3-volt-catfish.md), [13:EFD9](x3/x3-volt-catfish.md), [3F:E8B2](x3/x3-tunnel-rhino.md), [3F:EA89](x3/x3-tunnel-rhino.md) |
| `02:D636` | [x3-gravity-beetle](x3/x3-gravity-beetle.md) | [00:C1FE](x3/x3-stage-route.md), [80:DB4B](x3/x3-service-04b497.md), [00:DC3A](x3/x3-armor-shield.md), [01:86F4](x3/x3-armor-shield.md), [01:8713](x3/x3-armor-shield.md), [01:8904](x3/x3-buster-hit.md), [01:893B](x3/x3-buster-hit.md), [01:895B](x3/x3-buster-hit.md), [01:9DE4](x3/x3-triad-thunder.md), [01:9E6E](x3/x3-triad-thunder.md), [01:9E81](x3/x3-triad-thunder.md), [01:A9CD](x3/x3-frost-shield.md), [01:BEAA](x3/x3-tornado-fang.md), [01:DA78](x3/x3-life-cycle.md), [01:DC07](x3/x3-sub-tanks.md), [01:E14A](x3/x3-boss-door.md), [01:E17D](x3/x3-boss-door.md), [01:E212](x3/x3-boss-door.md), [01:E87E](x3/x3-life-cycle.md), [01:E940](x3/x3-life-cycle.md), [01:F544](x3/x3-service-04d757.md), [01:F564](x3/x3-service-04d757.md), [01:F623](x3/x3-service-04b497.md), [02:DB59](x3/x3-service-02df64.md), [02:E0E2](x3/x3-boss-victory.md), [02:F36B](x3/x3-service-03cde0.md), [03:8106](x3/x3-stage-route.md), [03:8155](x3/x3-stage-route.md), [03:AD5C](x3/x3-service-04bca2.md), [03:AD6C](x3/x3-service-04bca2.md), [03:B863](x3/x3-additional-checkpoints-00.md), [03:CA53](x3/x3-boss-damage.md), [03:D26B](x3/x3-crush-crawfish.md), [05:9525](x3/x3-event-20.md), [05:977F](x3/x3-event-20.md), [05:9DEE](x3/x3-event-20.md), [05:A96C](x3/x3-doppler-route.md), [05:A9C7](x3/x3-doppler-route.md), [05:AA02](x3/x3-doppler-route.md), [07:BA27](x3/x3-event-0c.md), [07:F7A6](x3/x3-event-20.md), [07:F7F2](x3/x3-event-20.md), [07:FEE6](x3/x3-service-04c0f7.md), [08:A6E6](x3/x3-gravity-beetle.md), [08:A87E](x3/x3-crush-crawfish.md), [08:A8B2](x3/x3-crush-crawfish.md), [08:A8D8](x3/x3-crush-crawfish.md), [08:ABF9](x3/x3-tunnel-rhino.md), [08:AD5B](x3/x3-tunnel-rhino.md), [13:E59A](x3/x3-toxic-seahorse.md), [13:E6BC](x3/x3-toxic-seahorse.md), [39:9E6E](x3/x3-blast-hornet.md), [3F:E3A1](x3/x3-boss-victory.md), [3F:E7E7](x3/x3-service-3feb94.md) |
| `02:D928` | [x3-additional-checkpoints-14](x3/x3-additional-checkpoints-14.md), [x3-armor-shield](x3/x3-armor-shield.md), [x3-boss-door](x3/x3-boss-door.md), [x3-boss-victory](x3/x3-boss-victory.md), [x3-capsule](x3/x3-capsule.md), [x3-event-00](x3/x3-event-00.md), [x3-event-03](x3/x3-event-03.md), [x3-event-04](x3/x3-event-04.md), [x3-event-07](x3/x3-event-07.md), [x3-event-09](x3/x3-event-09.md), [x3-event-0b](x3/x3-event-0b.md), [x3-event-1b](x3/x3-event-1b.md), [x3-event-1e](x3/x3-event-1e.md), [x3-event-20](x3/x3-event-20.md), [x3-event-21](x3/x3-event-21.md), [x3-event-dispatch](x3/x3-event-dispatch.md), [x3-fortress-boss](x3/x3-fortress-boss.md), [x3-map-animation](x3/x3-map-animation.md), [x3-proximity](x3/x3-proximity.md), [x3-service-03cde0](x3/x3-service-03cde0.md), [x3-service-04b497](x3/x3-service-04b497.md), [x3-service-04d757](x3/x3-service-04d757.md), [x3-service-04d8cf](x3/x3-service-04d8cf.md) | [01:8728](x3/x3-armor-shield.md), [01:D92E](x3/x3-sub-tanks.md), [01:DA9C](x3/x3-life-cycle.md), [01:DAE8](x3/x3-sub-tanks.md), [01:DCAD](x3/x3-sub-tanks.md), [01:E053](x3/x3-boss-door.md), [01:E44F](x3/x3-event-0d.md), [01:E84F](x3/x3-life-cycle.md), [01:EA20](x3/x3-life-cycle.md), [01:EBE6](x3/x3-additional-checkpoints-12.md), [01:F540](x3/x3-service-04d757.md), [01:F56A](x3/x3-service-04d757.md), [01:F61F](x3/x3-service-04b497.md), [02:F35F](x3/x3-service-03cde0.md), [03:C201](x3/x3-event-03.md), [03:CDAD](x3/x3-additional-checkpoints-12.md), [03:D097](x3/x3-additional-checkpoints-12.md), [03:D5C4](x3/x3-additional-checkpoints-12.md), [05:9E71](x3/x3-event-20.md), [05:A99D](x3/x3-doppler-route.md), [05:AA33](x3/x3-doppler-route.md), [07:97C6](x3/x3-additional-checkpoints-00.md), [07:BAA5](x3/x3-event-0c.md), [07:E279](x3/x3-event-03.md), [13:C06D](x3/x3-capsule.md), [13:C46B](x3/x3-capsule.md), [13:DCF5](x3/x3-additional-checkpoints-12.md), [13:E3BB](x3/x3-additional-checkpoints-12.md), [13:E4E6](x3/x3-additional-checkpoints-12.md), [13:E9D8](x3/x3-additional-checkpoints-12.md), [13:F0CF](x3/x3-additional-checkpoints-12.md), [13:F28E](x3/x3-additional-checkpoints-12.md), [13:F7D2](x3/x3-additional-checkpoints-12.md), [32:F2E4](x3/x3-event-02.md), [39:A15C](x3/x3-additional-checkpoints-12.md), [39:B7EF](x3/x3-event-07.md), [39:BF58](x3/x3-event-13.md), [39:BF7C](x3/x3-event-13.md), [39:C08D](x3/x3-event-1b.md), [39:C099](x3/x3-event-1b.md), [3A:FA78](x3/x3-event-21.md), [3D:F87B](x3/x3-event-1f.md), [3F:E638](x3/x3-additional-checkpoints-12.md), [3F:EB23](x3/x3-additional-checkpoints-12.md) |
| `04:B8F4` | [x3-boss-victory](x3/x3-boss-victory.md), [x3-wall-contact](x3/x3-wall-contact.md), [x3-z-saber](x3/x3-z-saber.md) | [04:8108](x3/x3-service-04b645.md), [04:82F4](x3/x3-player-states.md), [04:8395](x3/x3-player-states.md), [04:83FE](x3/x3-player-states.md), [04:847C](x3/x3-air-dash.md), [04:84FB](x3/x3-air-dash.md), [04:8505](x3/x3-air-dash.md), [04:85DE](x3/x3-service-04a6fe.md), [04:887B](x3/x3-wall-contact.md), [04:8939](x3/x3-wall-contact.md), [04:898F](x3/x3-wall-contact.md), [04:8A46](x3/x3-service-04a6fe.md), [04:8AD0](x3/x3-air-dash.md), [04:8B48](x3/x3-service-04a6fe.md), [04:8B9D](x3/x3-air-dash.md), [04:8BE9](x3/x3-vertical-dash.md), [04:8C19](x3/x3-vertical-dash.md), [04:9213](x3/x3-checkpoint-loader.md), [04:922A](x3/x3-checkpoint-loader.md), [04:923C](x3/x3-additional-checkpoints-00.md), [04:928B](x3/x3-service-04a89d.md), [04:9295](x3/x3-service-04a89d.md), [04:9391](x3/x3-service-04a63c.md), [04:93A1](x3/x3-service-04a63c.md), [04:93B5](x3/x3-service-04a63c.md), [04:9427](x3/x3-service-04a63c.md), [04:94A4](x3/x3-service-04a63c.md), [04:9504](x3/x3-z-saber.md), [04:9B65](x3/x3-z-saber.md), [04:9D51](x3/x3-boss-victory.md), [04:9DE6](x3/x3-boss-victory.md), [04:9E46](x3/x3-boss-victory.md), [04:9E56](x3/x3-boss-victory.md), [04:9E85](x3/x3-boss-victory.md), [04:9ECC](x3/x3-service-04b723.md), [04:9EFE](x3/x3-service-04a89d.md), [04:9F34](x3/x3-service-04a89d.md), [04:9F6A](x3/x3-service-04a407.md), [04:A3EA](x3/x3-service-04a32f.md), [04:A4C2](x3/x3-service-04a407.md), [04:A5F5](x3/x3-wall-contact.md), [04:A61F](x3/x3-service-04a89d.md), [04:B92F](x3/x3-service-04a63c.md), [04:B943](x3/x3-service-04a63c.md) |
| `04:B900` | [x3-boss-door](x3/x3-boss-door.md), [x3-boss-victory](x3/x3-boss-victory.md), [x3-player-states](x3/x3-player-states.md), [x3-service-04a89d](x3/x3-service-04a89d.md), [x3-vertical-dash](x3/x3-vertical-dash.md), [x3-z-saber](x3/x3-z-saber.md) | [04:8138](x3/x3-service-04b645.md), [04:813F](x3/x3-service-04b645.md), [04:815C](x3/x3-service-04b645.md), [04:822B](x3/x3-boss-door.md), [04:8335](x3/x3-player-states.md), [04:833E](x3/x3-player-states.md), [04:83D8](x3/x3-player-states.md), [04:9ED5](x3/x3-service-04b723.md), [04:A08D](x3/x3-service-04a407.md), [04:A6FB](x3/x3-service-04a6fe.md), [04:A710](x3/x3-service-04a6fe.md), [04:A71B](x3/x3-service-04a6fe.md), [04:A74C](x3/x3-service-04a6fe.md), [04:A75F](x3/x3-player-states.md), [04:A771](x3/x3-service-04a6fe.md), [04:A78A](x3/x3-wall-contact.md), [04:A797](x3/x3-wall-contact.md), [04:A7A5](x3/x3-air-dash.md), [04:A7AC](x3/x3-vertical-dash.md), [04:A7B9](x3/x3-air-dash.md), [04:A7C0](x3/x3-vertical-dash.md), [04:A7CD](x3/x3-vertical-dash.md), [04:A7F1](x3/x3-service-04a407.md), [04:A7F9](x3/x3-service-04a407.md), [04:A801](x3/x3-service-04a407.md), [04:A859](x3/x3-boss-victory.md), [04:A869](x3/x3-service-04a89d.md), [04:A870](x3/x3-boss-victory.md), [04:A885](x3/x3-z-saber.md), [04:A89A](x3/x3-z-saber.md), [04:A8A9](x3/x3-service-04a89d.md), [04:A8B0](x3/x3-service-04a89d.md), [04:A8B7](x3/x3-service-04a89d.md), [04:A8BE](x3/x3-service-04a89d.md), [04:A8C5](x3/x3-service-04c988.md) |
| `00:8162` | [x3-boot-scheduler](x3/x3-boot-scheduler.md), [x3-event-03](x3/x3-event-03.md) | [00:81DF](x3/x3-boot-scheduler.md), [00:8869](x3/x3-additional-checkpoints-00.md), [00:998C](x3/x3-additional-checkpoints-00.md), [00:9AAC](x3/x3-stage-route.md), [00:9AB9](x3/x3-stage-route.md), [00:9B12](x3/x3-additional-checkpoints-14.md), [00:9B2B](x3/x3-additional-checkpoints-14.md), [00:9E17](x3/x3-additional-checkpoints-12.md), [00:9F7C](x3/x3-additional-checkpoints-12.md), [00:A1A1](x3/x3-life-cycle.md), [00:A27F](x3/x3-checkpoint-loader.md), [00:A28B](x3/x3-additional-checkpoints-00.md), [00:A298](x3/x3-additional-checkpoints-00.md), [00:A2A7](x3/x3-additional-checkpoints-00.md), [00:A55D](x3/x3-additional-checkpoints-00.md), [00:A588](x3/x3-additional-checkpoints-00.md), [00:A5A0](x3/x3-additional-checkpoints-12.md), [00:ABAB](x3/x3-additional-checkpoints-00.md), [00:ABB3](x3/x3-additional-checkpoints-00.md), [00:ABBB](x3/x3-additional-checkpoints-00.md), [00:ADC9](x3/x3-additional-checkpoints-00.md), [00:ADDF](x3/x3-additional-checkpoints-00.md), [00:B12B](x3/x3-additional-checkpoints-00.md), [00:B292](x3/x3-service-00b1dc.md), [00:B49B](x3/x3-boot-scheduler.md), [00:B541](x3/x3-event-11.md), [00:B602](x3/x3-event-03.md), [00:B655](x3/x3-event-03.md), [00:C247](x3/x3-stage-route.md), [00:C24F](x3/x3-stage-route.md), [00:C32E](x3/x3-stage-route.md), [00:EF0D](x3/x3-stage-route.md), [00:EF19](x3/x3-stage-route.md), [00:EFB9](x3/x3-stage-route.md) |
| `04:B94A` | [x3-service-04b497](x3/x3-service-04b497.md), [x3-wall-contact](x3/x3-wall-contact.md), [x3-z-saber](x3/x3-z-saber.md) | [01:8738](x3/x3-armor-shield.md), [01:8943](x3/x3-buster-hit.md), [01:9DC3](x3/x3-triad-thunder.md), [01:9E1A](x3/x3-triad-thunder.md), [01:9E35](x3/x3-triad-thunder.md), [01:9E72](x3/x3-triad-thunder.md), [01:A744](x3/x3-frost-shield.md), [01:A7DE](x3/x3-frost-shield.md), [01:A8A3](x3/x3-frost-shield.md), [01:A8CB](x3/x3-frost-shield.md), [01:A92C](x3/x3-frost-shield.md), [01:DA97](x3/x3-life-cycle.md), [01:DC1A](x3/x3-sub-tanks.md), [01:E16D](x3/x3-boss-door.md), [01:E202](x3/x3-boss-door.md), [01:F528](x3/x3-service-04d757.md), [01:F627](x3/x3-service-04b497.md), [02:F363](x3/x3-service-03cde0.md), [03:8102](x3/x3-stage-route.md), [03:8151](x3/x3-stage-route.md), [03:AD64](x3/x3-service-04bca2.md), [03:CA57](x3/x3-boss-damage.md), [03:D26F](x3/x3-crush-crawfish.md), [04:9369](x3/x3-boss-door.md), [04:B8FB](x3/x3-boss-victory.md), [08:A6EA](x3/x3-gravity-beetle.md), [08:A810](x3/x3-crush-crawfish.md), [08:ABFD](x3/x3-tunnel-rhino.md), [08:AD5F](x3/x3-tunnel-rhino.md), [13:C466](x3/x3-capsule.md), [13:E59E](x3/x3-service-04bca2.md), [13:E6C0](x3/x3-service-04bca2.md), [39:9E72](x3/x3-blast-hornet.md), [3F:E7EB](x3/x3-service-3feb94.md) |
| `02:D917` | [x3-additional-checkpoints-14](x3/x3-additional-checkpoints-14.md), [x3-boss-door](x3/x3-boss-door.md), [x3-event-00](x3/x3-event-00.md), [x3-event-03](x3/x3-event-03.md), [x3-event-04](x3/x3-event-04.md), [x3-event-07](x3/x3-event-07.md), [x3-event-09](x3/x3-event-09.md), [x3-event-0b](x3/x3-event-0b.md), [x3-event-1e](x3/x3-event-1e.md), [x3-event-20](x3/x3-event-20.md), [x3-event-dispatch](x3/x3-event-dispatch.md), [x3-map-animation](x3/x3-map-animation.md), [x3-proximity](x3/x3-proximity.md) | [01:D713](x3/x3-sub-tanks.md), [01:D974](x3/x3-life-cycle.md), [01:DB29](x3/x3-sub-tanks.md), [01:E04E](x3/x3-boss-door.md), [01:E44A](x3/x3-event-0d.md), [01:E893](x3/x3-life-cycle.md), [01:FE6F](x3/x3-event-01.md), [02:FEB7](x3/x3-map-animation.md), [03:C1FD](x3/x3-event-03.md), [03:C483](x3/x3-event-04.md), [03:C515](x3/x3-event-05.md), [03:C61B](x3/x3-event-09.md), [03:C816](x3/x3-event-0c.md), [03:DE3E](x3/x3-event-00.md), [03:F98D](x3/x3-event-06.md), [04:E1EC](x3/x3-event-1e.md), [04:E274](x3/x3-event-1e.md), [07:F7B0](x3/x3-event-20.md), [07:F7FE](x3/x3-event-20.md), [32:F205](x3/x3-event-02.md), [39:B6DE](x3/x3-event-07.md), [39:B84A](x3/x3-event-07.md), [39:BA11](x3/x3-event-07.md), [39:BB0F](x3/x3-event-0d.md), [39:BB7A](x3/x3-event-0e.md), [39:BCB9](x3/x3-event-0f.md), [39:BF18](x3/x3-event-11.md), [39:BF88](x3/x3-event-13.md), [39:BF9D](x3/x3-event-14.md), [39:C122](x3/x3-event-20.md), [3D:FF2E](x3/x3-additional-checkpoints-14.md), [3D:FF5C](x3/x3-additional-checkpoints-14.md), [3D:FF66](x3/x3-additional-checkpoints-14.md) |
| `04:C0F7` | [x3-checkpoint-loader](x3/x3-checkpoint-loader.md), [x3-service-04c0f7](x3/x3-service-04c0f7.md) | [01:A73A](x3/x3-frost-shield.md), [01:A801](x3/x3-frost-shield.md), [01:A888](x3/x3-frost-shield.md), [01:A899](x3/x3-frost-shield.md), [01:A8C1](x3/x3-frost-shield.md), [01:A900](x3/x3-frost-shield.md), [03:CB59](x3/x3-service-03cde0.md), [03:CC67](x3/x3-blizzard-buffalo.md), [03:CC8D](x3/x3-blizzard-buffalo.md), [03:CCB3](x3/x3-blizzard-buffalo.md), [03:CD75](x3/x3-boss-damage.md), [04:B597](x3/x3-checkpoint-loader.md), [05:9743](x3/x3-event-20.md), [05:A8CE](x3/x3-doppler-route.md), [08:A6AF](x3/x3-gravity-beetle.md), [08:A889](x3/x3-crush-crawfish.md), [08:ACB2](x3/x3-tunnel-rhino.md), [08:ADD9](x3/x3-tunnel-rhino.md), [13:E231](x3/x3-neon-tiger.md), [13:E370](x3/x3-service-02df64.md), [13:E5CD](x3/x3-toxic-seahorse.md), [13:E718](x3/x3-toxic-seahorse.md), [13:E97B](x3/x3-service-02df64.md), [13:EF39](x3/x3-volt-catfish.md), [13:F02E](x3/x3-volt-catfish.md), [39:9C22](x3/x3-service-02df64.md), [39:9F03](x3/x3-blast-hornet.md), [3F:E898](x3/x3-tunnel-rhino.md) |
| `04:A63C` | [x3-boss-victory](x3/x3-boss-victory.md), [x3-service-04a63c](x3/x3-service-04a63c.md) | [04:8103](x3/x3-service-04b645.md), [04:81A9](x3/x3-service-04b645.md), [04:82E9](x3/x3-player-states.md), [04:838D](x3/x3-player-states.md), [04:83F6](x3/x3-player-states.md), [04:8474](x3/x3-air-dash.md), [04:84E3](x3/x3-air-dash.md), [04:85C5](x3/x3-service-04a6fe.md), [04:8868](x3/x3-wall-contact.md), [04:8987](x3/x3-wall-contact.md), [04:8A3E](x3/x3-service-04a6fe.md), [04:8AC8](x3/x3-air-dash.md), [04:8B40](x3/x3-service-04a6fe.md), [04:8B95](x3/x3-air-dash.md), [04:91F5](x3/x3-checkpoint-loader.md), [04:9286](x3/x3-service-04a89d.md), [04:937F](x3/x3-service-04a63c.md), [04:941F](x3/x3-service-04a63c.md), [04:9D86](x3/x3-boss-victory.md), [04:9EA3](x3/x3-service-04b723.md), [04:B926](x3/x3-service-04a63c.md), [04:B93A](x3/x3-service-04a63c.md) |
| `04:D8CF` | [x3-additional-checkpoints-12](x3/x3-additional-checkpoints-12.md), [x3-boss-victory](x3/x3-boss-victory.md), [x3-service-04d8cf](x3/x3-service-04d8cf.md) | [03:C8A1](x3/x3-additional-checkpoints-12.md), [03:C8E0](x3/x3-additional-checkpoints-12.md), [03:CD94](x3/x3-additional-checkpoints-12.md), [03:D082](x3/x3-additional-checkpoints-12.md), [03:D5AB](x3/x3-additional-checkpoints-12.md), [13:DCE0](x3/x3-additional-checkpoints-12.md), [13:DD21](x3/x3-additional-checkpoints-12.md), [13:E3A2](x3/x3-additional-checkpoints-12.md), [13:E4D1](x3/x3-additional-checkpoints-12.md), [13:E512](x3/x3-additional-checkpoints-12.md), [13:E9BF](x3/x3-additional-checkpoints-12.md), [13:EAA5](x3/x3-additional-checkpoints-12.md), [13:EADB](x3/x3-additional-checkpoints-12.md), [13:F0B6](x3/x3-additional-checkpoints-12.md), [13:F279](x3/x3-additional-checkpoints-12.md), [13:F2C5](x3/x3-additional-checkpoints-12.md), [13:F7B9](x3/x3-additional-checkpoints-12.md), [39:9C7F](x3/x3-additional-checkpoints-12.md), [39:9CB7](x3/x3-additional-checkpoints-12.md), [39:A143](x3/x3-additional-checkpoints-12.md), [3F:EB0A](x3/x3-additional-checkpoints-12.md) |
| `02:D78E` | [x3-gravity-beetle](x3/x3-gravity-beetle.md), [x3-service-04b871](x3/x3-service-04b871.md), [x3-tunnel-rhino](x3/x3-tunnel-rhino.md) | [01:9E7D](x3/x3-triad-thunder.md), [01:F548](x3/x3-service-04d757.md), [02:F367](x3/x3-service-03cde0.md), [03:C980](x3/x3-service-03cde0.md), [03:CB52](x3/x3-service-03cde0.md), [03:CC42](x3/x3-blizzard-buffalo.md), [03:CC80](x3/x3-blizzard-buffalo.md), [03:CCAC](x3/x3-blizzard-buffalo.md), [04:B871](x3/x3-boss-victory.md), [08:A312](x3/x3-blast-hornet.md), [08:A69D](x3/x3-gravity-beetle.md), [08:A885](x3/x3-crush-crawfish.md), [08:A8BB](x3/x3-crush-crawfish.md), [08:AC67](x3/x3-tunnel-rhino.md), [08:ADD5](x3/x3-tunnel-rhino.md), [08:ADEB](x3/x3-tunnel-rhino.md), [13:E5BB](x3/x3-toxic-seahorse.md), [39:9EFF](x3/x3-blast-hornet.md), [39:9F9A](x3/x3-blast-hornet.md) |
| `04:9CF7` | [x3-service-04b723](x3/x3-service-04b723.md), [x3-service-04c988](x3/x3-service-04c988.md), [x3-service-04d06f](x3/x3-service-04d06f.md) | [04:94E0](x3/x3-z-saber.md), [04:9913](x3/x3-service-04b723.md), [04:9931](x3/x3-service-04c988.md), [04:9950](x3/x3-service-04c988.md), [04:9962](x3/x3-service-04c988.md), [04:9969](x3/x3-service-04c988.md), [04:9973](x3/x3-service-04c988.md), [04:997E](x3/x3-service-04c988.md), [04:9995](x3/x3-service-04c988.md), [04:9A68](x3/x3-service-04b723.md), [04:9A86](x3/x3-service-04c988.md), [04:9AA5](x3/x3-service-04c988.md), [04:9AB7](x3/x3-service-04c988.md), [04:9ABE](x3/x3-service-04c988.md), [04:9AC8](x3/x3-service-04c988.md), [04:9AD3](x3/x3-service-04c988.md), [04:9AEA](x3/x3-service-04c988.md), [04:9BDA](x3/x3-service-04c988.md), [04:9BE1](x3/x3-service-04c988.md) |
| `00:DD59` | [x3-boss-victory](x3/x3-boss-victory.md) | [00:9C16](x3/x3-additional-checkpoints-12.md), [00:9C5A](x3/x3-additional-checkpoints-12.md), [00:9CEB](x3/x3-additional-checkpoints-00.md), [00:9D6A](x3/x3-additional-checkpoints-00.md), [00:9EC7](x3/x3-stage-route.md), [00:9EDB](x3/x3-stage-route.md), [00:9FE5](x3/x3-additional-checkpoints-12.md), [00:A08B](x3/x3-additional-checkpoints-12.md), [00:A141](x3/x3-additional-checkpoints-00.md), [00:A155](x3/x3-additional-checkpoints-00.md), [00:AC5D](x3/x3-additional-checkpoints-00.md), [00:AD94](x3/x3-additional-checkpoints-00.md), [00:BF00](x3/x3-stage-route.md), [00:C225](x3/x3-stage-route.md), [00:C5DD](x3/x3-pause-open.md), [00:CB76](x3/x3-pause-open.md), [00:EF0A](x3/x3-stage-route.md), [00:EF16](x3/x3-stage-route.md) |
| `00:B47A` | [x3-boot-scheduler](x3/x3-boot-scheduler.md) | [00:81DC](x3/x3-boot-scheduler.md), [00:9AB6](x3/x3-stage-route.md), [00:9ACA](x3/x3-additional-checkpoints-14.md), [00:9B0C](x3/x3-additional-checkpoints-14.md), [00:9B28](x3/x3-additional-checkpoints-14.md), [00:9E14](x3/x3-additional-checkpoints-12.md), [00:9F76](x3/x3-additional-checkpoints-12.md), [00:A295](x3/x3-additional-checkpoints-00.md), [00:A2A4](x3/x3-additional-checkpoints-00.md), [00:A585](x3/x3-additional-checkpoints-00.md), [00:A59D](x3/x3-additional-checkpoints-12.md), [00:ABA8](x3/x3-additional-checkpoints-00.md), [00:ABB0](x3/x3-additional-checkpoints-00.md), [00:ABB8](x3/x3-additional-checkpoints-00.md), [00:ADC6](x3/x3-additional-checkpoints-00.md), [00:C244](x3/x3-stage-route.md), [00:C24C](x3/x3-stage-route.md) |
| `04:A75B` | [x3-player-states](x3/x3-player-states.md) | [04:82FE](x3/x3-player-states.md), [04:83C7](x3/x3-player-states.md), [04:8435](x3/x3-player-states.md), [04:8494](x3/x3-air-dash.md), [04:84A4](x3/x3-air-dash.md), [04:84B0](x3/x3-air-dash.md), [04:88DE](x3/x3-wall-contact.md), [04:893D](x3/x3-wall-contact.md), [04:89F3](x3/x3-service-04d06f.md), [04:8A8A](x3/x3-service-04c988.md), [04:8BB9](x3/x3-air-dash.md), [04:8BF6](x3/x3-vertical-dash.md), [04:952B](x3/x3-z-saber.md), [04:9B9C](x3/x3-service-04c988.md), [04:9BF6](x3/x3-z-saber.md), [04:9C18](x3/x3-z-saber.md), [04:9FE5](x3/x3-service-04a89d.md) |
| `04:CB74` | [x3-buster-hit](x3/x3-buster-hit.md), [x3-service-04d8cf](x3/x3-service-04d8cf.md) | [03:CA0D](x3/x3-blizzard-buffalo.md), [03:D1EF](x3/x3-service-04d8cf.md), [05:9529](x3/x3-event-20.md), [05:9B5D](x3/x3-event-20.md), [05:A52D](x3/x3-doppler-route.md), [07:BA3F](x3/x3-event-0c.md), [07:BA62](x3/x3-event-0c.md), [07:FF06](x3/x3-service-04c0f7.md), [08:A808](x3/x3-crush-crawfish.md), [08:ABEF](x3/x3-tunnel-rhino.md), [08:AD51](x3/x3-tunnel-rhino.md), [13:DE4D](x3/x3-service-02df64.md), [13:E64E](x3/x3-service-02df64.md), [13:EBF9](x3/x3-service-04d8cf.md), [13:F3F7](x3/x3-service-04d8cf.md), [39:9E03](x3/x3-blast-hornet.md), [3F:E7A7](x3/x3-service-04d8cf.md) |
| `01:8000` | [x3-service-018000](x3/x3-service-018000.md) | [03:CA61](x3/x3-boss-damage.md), [04:CF34](x3/x3-buster-hit.md), [04:CF48](x3/x3-buster-hit.md), [04:D003](x3/x3-service-018000.md), [04:D6E3](x3/x3-crush-crawfish.md), [13:DE83](x3/x3-service-02df64.md), [13:E68F](x3/x3-service-02df64.md), [13:E7E6](x3/x3-toxic-seahorse.md), [13:E82C](x3/x3-service-018000.md), [39:9BE9](x3/x3-service-02df64.md), [39:9BFF](x3/x3-service-02df64.md), [39:9C3E](x3/x3-service-02df64.md), [39:9E3B](x3/x3-service-02df64.md), [3F:E245](x3/x3-boss-victory.md), [3F:E826](x3/x3-service-3feb94.md), [3F:E8D3](x3/x3-tunnel-rhino.md) |
| `02:E13F` | [x3-volt-catfish](x3/x3-volt-catfish.md) | [03:CB29](x3/x3-blizzard-buffalo.md), [03:D103](x3/x3-crush-crawfish.md), [03:D448](x3/x3-crush-crawfish.md), [05:A8F6](x3/x3-doppler-route.md), [13:E54D](x3/x3-toxic-seahorse.md), [13:E6E1](x3/x3-toxic-seahorse.md), [13:E758](x3/x3-toxic-seahorse.md), [13:F004](x3/x3-volt-catfish.md), [39:9EA0](x3/x3-blast-hornet.md), [39:9ED9](x3/x3-blast-hornet.md), [39:9FDA](x3/x3-blast-hornet.md), [39:A036](x3/x3-blast-hornet.md), [3F:E939](x3/x3-service-3feb94.md), [3F:EA05](x3/x3-tunnel-rhino.md), [3F:EA6D](x3/x3-tunnel-rhino.md), [3F:EB3C](x3/x3-tunnel-rhino.md) |
| `00:BB6C` | [x3-service-01e317](x3/x3-service-01e317.md) | [01:E2A3](x3/x3-service-01e317.md), [01:E2B4](x3/x3-service-01e317.md), [01:E2CF](x3/x3-service-01e317.md), [01:E2E0](x3/x3-service-01e317.md), [01:E2FF](x3/x3-service-01e317.md), [01:E310](x3/x3-service-01e317.md), [01:E353](x3/x3-service-01e317.md), [01:E369](x3/x3-service-01e317.md), [01:E383](x3/x3-service-01e317.md), [01:E3A6](x3/x3-service-01e317.md), [01:E3BC](x3/x3-service-01e317.md), [01:E3D6](x3/x3-service-01e317.md), [32:F265](x3/x3-event-02.md), [32:F29D](x3/x3-event-02.md), [32:F2D6](x3/x3-event-02.md) |
| `02:D8DE` | [x3-blast-hornet](x3/x3-blast-hornet.md), [x3-crush-crawfish](x3/x3-crush-crawfish.md), [x3-gravity-beetle](x3/x3-gravity-beetle.md), [x3-volt-catfish](x3/x3-volt-catfish.md) | [03:D5F6](x3/x3-crush-crawfish.md), [13:E403](x3/x3-neon-tiger.md), [13:E9DE](x3/x3-toxic-seahorse.md), [13:E9EF](x3/x3-toxic-seahorse.md), [13:EA06](x3/x3-toxic-seahorse.md), [13:F119](x3/x3-volt-catfish.md), [13:F12A](x3/x3-volt-catfish.md), [13:F141](x3/x3-volt-catfish.md), [13:F8AB](x3/x3-gravity-beetle.md), [13:F8E6](x3/x3-gravity-beetle.md), [39:A1A3](x3/x3-blast-hornet.md), [39:A1DC](x3/x3-blast-hornet.md), [39:A213](x3/x3-blast-hornet.md), [3F:EC04](x3/x3-tunnel-rhino.md), [3F:EC1C](x3/x3-tunnel-rhino.md) |
| `04:BEC0` | [x3-service-01e317](x3/x3-service-01e317.md), [x3-service-04be4f](x3/x3-service-04be4f.md) | [01:E29F](x3/x3-service-01e317.md), [01:E2B0](x3/x3-service-01e317.md), [01:E2CB](x3/x3-service-01e317.md), [01:E2DC](x3/x3-service-01e317.md), [01:E2FB](x3/x3-service-01e317.md), [01:E30C](x3/x3-service-01e317.md), [01:E34F](x3/x3-service-01e317.md), [01:E365](x3/x3-service-01e317.md), [01:E37F](x3/x3-service-01e317.md), [01:E3A2](x3/x3-service-01e317.md), [01:E3B8](x3/x3-service-01e317.md), [01:E3D2](x3/x3-service-01e317.md), [32:F261](x3/x3-event-02.md), [32:F299](x3/x3-event-02.md), [32:F2D2](x3/x3-event-02.md) |
| `02:D58A` | [x3-additional-checkpoints-14](x3/x3-additional-checkpoints-14.md), [x3-boss-door](x3/x3-boss-door.md), [x3-boss-victory](x3/x3-boss-victory.md), [x3-event-04](x3/x3-event-04.md), [x3-event-07](x3/x3-event-07.md), [x3-event-0b](x3/x3-event-0b.md), [x3-service-02df64](x3/x3-service-02df64.md), [x3-service-04b871](x3/x3-service-04b871.md) | [01:D709](x3/x3-sub-tanks.md), [01:D96A](x3/x3-life-cycle.md), [01:DB23](x3/x3-sub-tanks.md), [01:E048](x3/x3-boss-door.md), [01:E444](x3/x3-event-0d.md), [01:E88D](x3/x3-life-cycle.md), [02:DB5D](x3/x3-service-02df64.md), [03:C47D](x3/x3-event-04.md), [04:9E8F](x3/x3-boss-victory.md), [13:C45C](x3/x3-capsule.md), [39:B816](x3/x3-event-07.md), [39:BF82](x3/x3-event-13.md), [39:BF97](x3/x3-event-14.md), [3D:FF60](x3/x3-additional-checkpoints-14.md) |
| `04:CC5C` | [x3-buster-hit](x3/x3-buster-hit.md) | [01:C014](x3/x3-tornado-fang.md), [01:D6AF](x3/x3-life-cycle.md), [01:DA8D](x3/x3-life-cycle.md), [01:E0E8](x3/x3-boss-door.md), [01:EC1F](x3/x3-additional-checkpoints-12.md), [03:AA73](x3/x3-service-04b6d0.md), [03:CC53](x3/x3-blizzard-buffalo.md), [04:BF96](x3/x3-ride-dock.md), [04:BFC7](x3/x3-ride-dock.md), [04:CB50](x3/x3-blizzard-buffalo.md), [04:CBAA](x3/x3-buster-hit.md), [04:D784](x3/x3-service-04d757.md), [08:9E2C](x3/x3-service-04d5a2.md), [08:A328](x3/x3-blast-hornet.md) |
| `04:D1CA` | [x3-boss-door](x3/x3-boss-door.md), [x3-boss-victory](x3/x3-boss-victory.md), [x3-service-04d8cf](x3/x3-service-04d8cf.md) | [01:E1EC](x3/x3-boss-door.md), [01:EC47](x3/x3-additional-checkpoints-12.md), [02:E0D5](x3/x3-boss-victory.md), [03:C8B4](x3/x3-service-04d8cf.md), [03:D0A0](x3/x3-service-04d8cf.md), [05:A58C](x3/x3-doppler-route.md), [13:DCFE](x3/x3-service-04d8cf.md), [13:E4EF](x3/x3-service-04d8cf.md), [13:EAB8](x3/x3-service-04d8cf.md), [13:F297](x3/x3-service-04d8cf.md), [39:9C92](x3/x3-service-04d8cf.md), [3C:A8A4](x3/x3-service-04d5a2.md), [3F:E641](x3/x3-service-04d8cf.md), [3F:EB83](x3/x3-service-3feb94.md) |
| `00:B1DC` | [x3-service-00b1dc](x3/x3-service-00b1dc.md) | [03:C53A](x3/x3-event-05.md), [03:C8EB](x3/x3-additional-checkpoints-12.md), [03:D0CF](x3/x3-additional-checkpoints-12.md), [05:AA1F](x3/x3-doppler-route.md), [13:DD2C](x3/x3-additional-checkpoints-12.md), [13:E51D](x3/x3-additional-checkpoints-12.md), [13:EAE6](x3/x3-additional-checkpoints-12.md), [13:F2D0](x3/x3-additional-checkpoints-12.md), [39:9CC2](x3/x3-additional-checkpoints-12.md), [39:BD41](x3/x3-event-0f.md), [39:BD79](x3/x3-event-0f.md), [39:C033](x3/x3-event-14.md), [3F:E670](x3/x3-additional-checkpoints-12.md) |
| `01:805B` | [x3-service-04b6d6](x3/x3-service-04b6d6.md) | [00:9179](x3/x3-additional-checkpoints-00.md), [00:9AA8](x3/x3-stage-route.md), [00:A19D](x3/x3-life-cycle.md), [00:ABCB](x3/x3-additional-checkpoints-00.md), [00:ABD1](x3/x3-additional-checkpoints-00.md), [00:ADD4](x3/x3-additional-checkpoints-00.md), [00:B662](x3/x3-event-03.md), [04:B6E8](x3/x3-service-04b6d6.md), [04:B6FB](x3/x3-service-04b6d6.md), [04:B716](x3/x3-service-04b6d6.md), [05:C79A](x3/x3-capsule.md), [05:C848](x3/x3-service-04b6d0.md), [13:C390](x3/x3-service-04b6d0.md) |
| `02:D6F8` | [x3-air-dash](x3/x3-air-dash.md), [x3-neon-tiger](x3/x3-neon-tiger.md), [x3-service-04b871](x3/x3-service-04b871.md) | [01:8917](x3/x3-buster-hit.md), [01:A878](x3/x3-frost-shield.md), [04:B86C](x3/x3-air-dash.md), [05:973F](x3/x3-event-20.md), [05:A8CA](x3/x3-doppler-route.md), [13:E1D6](x3/x3-neon-tiger.md), [13:E211](x3/x3-neon-tiger.md), [13:E220](x3/x3-neon-tiger.md), [13:E22D](x3/x3-neon-tiger.md), [13:E36C](x3/x3-service-02df64.md), [13:E714](x3/x3-toxic-seahorse.md), [13:E977](x3/x3-service-02df64.md), [13:EF35](x3/x3-volt-catfish.md) |
| `02:D859` | [x3-boss-victory](x3/x3-boss-victory.md), [x3-event-0e](x3/x3-event-0e.md), [x3-frost-shield](x3/x3-frost-shield.md), [x3-proximity](x3/x3-proximity.md), [x3-service-03cde0](x3/x3-service-03cde0.md), [x3-service-04a89d](x3/x3-service-04a89d.md), [x3-service-04d757](x3/x3-service-04d757.md) | [01:9F0D](x3/x3-service-018ca4.md), [02:D9B5](x3/x3-frost-shield.md), [02:DF8C](x3/x3-service-03cde0.md), [03:CDB3](x3/x3-service-03cde0.md), [03:DAC6](x3/x3-ride-dock.md), [04:92F1](x3/x3-service-04a89d.md), [04:B12D](x3/x3-boss-victory.md), [04:B49E](x3/x3-service-04b497.md), [04:B5FB](x3/x3-service-04ca52.md), [04:D6B3](x3/x3-crush-crawfish.md), [04:D75C](x3/x3-service-04d757.md), [13:F1FB](x3/x3-volt-catfish.md), [39:BC14](x3/x3-event-0e.md) |
| `04:A6EA` | [x3-player-states](x3/x3-player-states.md) | [04:83BE](x3/x3-player-states.md), [04:83CF](x3/x3-player-states.md), [04:842C](x3/x3-player-states.md), [04:8441](x3/x3-player-states.md), [04:85F6](x3/x3-service-04a6fe.md), [04:89E2](x3/x3-wall-contact.md), [04:8B60](x3/x3-service-04a6fe.md), [04:94E3](x3/x3-z-saber.md), [04:9510](x3/x3-z-saber.md), [04:954D](x3/x3-z-saber.md), [04:9B86](x3/x3-z-saber.md), [04:9F0F](x3/x3-service-04a89d.md), [04:9FF5](x3/x3-service-04a89d.md) |
| `04:AF67` | [x3-boss-victory](x3/x3-boss-victory.md), [x3-player-states](x3/x3-player-states.md), [x3-service-04b871](x3/x3-service-04b871.md) | [04:82E1](x3/x3-player-states.md), [04:8386](x3/x3-player-states.md), [04:83F3](x3/x3-player-states.md), [04:84F0](x3/x3-air-dash.md), [04:88A1](x3/x3-wall-contact.md), [04:896F](x3/x3-service-04b871.md), [04:8A35](x3/x3-service-04a6fe.md), [04:9394](x3/x3-service-04a63c.md), [04:9D4A](x3/x3-boss-victory.md), [04:9F5F](x3/x3-service-04a407.md), [04:A713](x3/x3-service-04a6fe.md), [04:A736](x3/x3-service-04a6fe.md), [04:A758](x3/x3-service-04a6fe.md) |
| `04:B8FB` | [x3-boss-victory](x3/x3-boss-victory.md), [x3-wall-contact](x3/x3-wall-contact.md), [x3-z-saber](x3/x3-z-saber.md) | [04:86B3](x3/x3-armor-shield.md), [04:8C02](x3/x3-vertical-dash.md), [04:8C70](x3/x3-service-04b497.md), [04:9248](x3/x3-checkpoint-loader.md), [04:93A4](x3/x3-service-04a63c.md), [04:94E6](x3/x3-z-saber.md), [04:9567](x3/x3-z-saber.md), [04:9C1B](x3/x3-z-saber.md), [04:9E65](x3/x3-boss-victory.md), [04:9E88](x3/x3-boss-victory.md), [04:A5FD](x3/x3-wall-contact.md), [04:A627](x3/x3-service-04a89d.md), [04:B946](x3/x3-service-04a63c.md) |
| `04:D3E8` | [x3-event-03](x3/x3-event-03.md), [x3-event-09](x3/x3-event-09.md), [x3-event-0c](x3/x3-event-0c.md), [x3-event-1e](x3/x3-event-1e.md), [x3-event-20](x3/x3-event-20.md), [x3-event-21](x3/x3-event-21.md), [x3-fortress-boss](x3/x3-fortress-boss.md) | [03:C186](x3/x3-event-03.md), [03:C4E7](x3/x3-event-05.md), [03:C5B0](x3/x3-event-09.md), [03:C7C7](x3/x3-event-0c.md), [03:F967](x3/x3-event-06.md), [04:E1F6](x3/x3-event-1e.md), [39:BAD9](x3/x3-event-0d.md), [39:BB6C](x3/x3-event-0e.md), [39:BC88](x3/x3-event-0f.md), [39:BF0A](x3/x3-event-11.md), [39:C0DD](x3/x3-event-20.md), [3A:FA62](x3/x3-event-21.md), [3D:F812](x3/x3-event-1f.md) |
| `01:A9CB` | [x3-frost-shield](x3/x3-frost-shield.md) | [01:A6FF](x3/x3-service-00872f.md), [01:A74F](x3/x3-frost-shield.md), [01:A78D](x3/x3-frost-shield.md), [01:A7AE](x3/x3-frost-shield.md), [01:A80B](x3/x3-frost-shield.md), [01:A866](x3/x3-frost-shield.md), [01:A896](x3/x3-frost-shield.md), [01:A8BE](x3/x3-frost-shield.md), [01:A8D6](x3/x3-frost-shield.md), [01:A8F7](x3/x3-frost-shield.md), [01:A90A](x3/x3-frost-shield.md), [01:A930](x3/x3-frost-shield.md) |
| `04:BE35` | [x3-blast-hornet](x3/x3-blast-hornet.md), [x3-event-0e](x3/x3-event-0e.md) | [00:9C4D](x3/x3-additional-checkpoints-12.md), [13:E760](x3/x3-toxic-seahorse.md), [13:E81A](x3/x3-service-018000.md), [13:E906](x3/x3-toxic-seahorse.md), [13:E91A](x3/x3-toxic-seahorse.md), [39:9EB1](x3/x3-blast-hornet.md), [39:9F28](x3/x3-blast-hornet.md), [39:BC0B](x3/x3-event-0e.md), [39:BC6A](x3/x3-event-0e.md), [3F:EB5A](x3/x3-tunnel-rhino.md), [3F:EBA9](x3/x3-service-3feb94.md), [3F:EBB1](x3/x3-service-3feb94.md) |
| `04:CB31` | [x3-blizzard-buffalo](x3/x3-blizzard-buffalo.md) | [03:CA2E](x3/x3-blizzard-buffalo.md), [05:9535](x3/x3-event-20.md), [05:9B69](x3/x3-event-20.md), [07:F7A2](x3/x3-event-20.md), [07:FF00](x3/x3-service-04c0f7.md), [08:A6EE](x3/x3-gravity-beetle.md), [08:A80C](x3/x3-crush-crawfish.md), [08:ABF5](x3/x3-tunnel-rhino.md), [08:AD57](x3/x3-tunnel-rhino.md), [13:DE60](x3/x3-service-02df64.md), [13:E65A](x3/x3-service-02df64.md), [3F:E7C2](x3/x3-service-3feb94.md) |
| `00:B5A5` | [x3-event-03](x3/x3-event-03.md), [x3-event-05](x3/x3-event-05.md), [x3-event-09](x3/x3-event-09.md), [x3-event-1e](x3/x3-event-1e.md) | [03:C26A](x3/x3-event-03.md), [03:C28D](x3/x3-event-03.md), [03:C54D](x3/x3-event-05.md), [03:C672](x3/x3-event-09.md), [03:C695](x3/x3-event-09.md), [04:E295](x3/x3-event-1e.md), [04:E2B8](x3/x3-event-1e.md), [39:B7A4](x3/x3-event-07.md), [39:B7C7](x3/x3-event-07.md), [39:BD5F](x3/x3-event-0f.md), [39:C048](x3/x3-event-14.md) |
| `00:D957` | [x3-event-dispatch](x3/x3-event-dispatch.md) | [00:8D6C](x3/x3-event-dispatch.md), [00:8DE4](x3/x3-event-dispatch.md), [00:9C51](x3/x3-additional-checkpoints-12.md), [00:9CE5](x3/x3-additional-checkpoints-00.md), [00:9D67](x3/x3-additional-checkpoints-00.md), [00:9EC4](x3/x3-stage-route.md), [00:9ED8](x3/x3-stage-route.md), [00:A13E](x3/x3-additional-checkpoints-00.md), [00:A152](x3/x3-additional-checkpoints-00.md), [00:AC5A](x3/x3-additional-checkpoints-00.md), [00:AD91](x3/x3-additional-checkpoints-00.md) |
| `02:DF64` | [x3-boss-damage](x3/x3-boss-damage.md), [x3-service-02df64](x3/x3-service-02df64.md) | [03:C9FB](x3/x3-boss-damage.md), [03:D1E6](x3/x3-service-04d8cf.md), [05:951C](x3/x3-event-20.md), [05:9B51](x3/x3-event-20.md), [13:DE44](x3/x3-neon-tiger.md), [13:E645](x3/x3-service-02df64.md), [13:EBF0](x3/x3-service-04d8cf.md), [13:F3EE](x3/x3-service-04d8cf.md), [39:9BF1](x3/x3-service-02df64.md), [39:9DFA](x3/x3-blast-hornet.md), [3F:E797](x3/x3-service-04d8cf.md) |
| `04:A6FE` | [x3-service-04a6fe](x3/x3-service-04a6fe.md) | [04:831F](x3/x3-player-states.md), [04:83B3](x3/x3-player-states.md), [04:841C](x3/x3-player-states.md), [04:8568](x3/x3-service-04c988.md), [04:85FF](x3/x3-service-04a6fe.md), [04:8A7E](x3/x3-service-04c988.md), [04:8B69](x3/x3-service-04a6fe.md), [04:9536](x3/x3-z-saber.md), [04:9976](x3/x3-service-04c988.md), [04:9ACB](x3/x3-service-04c988.md), [04:9BEB](x3/x3-service-04c988.md) |
| `04:B645` | [x3-service-04b645](x3/x3-service-04b645.md) | [04:81AF](x3/x3-service-04b645.md), [04:82DE](x3/x3-player-states.md), [04:8A7B](x3/x3-service-04c988.md), [04:8A87](x3/x3-service-04c988.md), [04:8B39](x3/x3-service-04a6fe.md), [04:8B86](x3/x3-air-dash.md), [04:8BD6](x3/x3-service-04b645.md), [04:91F8](x3/x3-checkpoint-loader.md), [04:9382](x3/x3-service-04a63c.md), [04:94FC](x3/x3-z-saber.md), [04:9B47](x3/x3-z-saber.md) |
| `04:D1EF` | [x3-boss-door](x3/x3-boss-door.md), [x3-event-20](x3/x3-event-20.md) | [01:E22E](x3/x3-boss-door.md), [05:9E5A](x3/x3-event-20.md), [05:A0CE](x3/x3-event-20.md), [05:AA2F](x3/x3-doppler-route.md), [13:E630](x3/x3-toxic-seahorse.md), [39:B876](x3/x3-event-07.md), [3C:A88F](x3/x3-service-04d5a2.md), [3F:E91A](x3/x3-tunnel-rhino.md), [3F:E9C8](x3/x3-service-3feb94.md), [3F:EB73](x3/x3-service-3feb94.md), [3F:EB8F](x3/x3-service-3feb94.md) |
| `04:A617` | [x3-service-04a89d](x3/x3-service-04a89d.md), [x3-wall-contact](x3/x3-wall-contact.md) | [04:8376](x3/x3-player-states.md), [04:83E0](x3/x3-player-states.md), [04:8893](x3/x3-wall-contact.md), [04:8B77](x3/x3-service-04a6fe.md), [04:8BC7](x3/x3-air-dash.md), [04:9EDA](x3/x3-service-04b723.md), [04:9F14](x3/x3-service-04a89d.md), [04:9F4E](x3/x3-service-04a89d.md), [04:A005](x3/x3-service-04a89d.md), [04:A097](x3/x3-service-04a407.md) |
| `04:D8D5` | [x3-boss-damage](x3/x3-boss-damage.md), [x3-service-04d8cf](x3/x3-service-04d8cf.md) | [03:C9F7](x3/x3-boss-damage.md), [03:D1E2](x3/x3-service-04d8cf.md), [05:9518](x3/x3-event-20.md), [05:9B4D](x3/x3-event-20.md), [13:DE40](x3/x3-neon-tiger.md), [13:E641](x3/x3-service-02df64.md), [13:EBEC](x3/x3-service-04d8cf.md), [13:F3EA](x3/x3-service-04d8cf.md), [39:9DF6](x3/x3-blast-hornet.md), [3F:E793](x3/x3-service-04d8cf.md) |
| `01:8CA4` | [x3-service-018ca4](x3/x3-service-018ca4.md) | [01:8C81](x3/x3-service-018ca4.md), [01:9F4D](x3/x3-service-018ca4.md), [01:9F72](x3/x3-service-018ca4.md), [01:A081](x3/x3-service-018ca4.md), [01:A09A](x3/x3-service-018ca4.md), [01:A75E](x3/x3-frost-shield.md), [01:A77B](x3/x3-frost-shield.md), [01:A7A6](x3/x3-frost-shield.md), [01:BFCE](x3/x3-service-018ca4.md) |
| `01:8CB3` | [x3-service-018ca4](x3/x3-service-018ca4.md) | [01:9C79](x3/x3-service-018ca4.md), [01:9C82](x3/x3-service-018ca4.md), [01:9D9B](x3/x3-triad-thunder.md), [01:9DDA](x3/x3-triad-thunder.md), [01:9E64](x3/x3-triad-thunder.md), [01:9F5A](x3/x3-service-018ca4.md), [01:9F8B](x3/x3-service-018ca4.md), [01:A089](x3/x3-service-018ca4.md), [01:A0A3](x3/x3-service-018ca4.md) |
| `02:D7F3` | [x3-boss-door](x3/x3-boss-door.md), [x3-player-states](x3/x3-player-states.md), [x3-tunnel-rhino](x3/x3-tunnel-rhino.md) | [01:A736](x3/x3-frost-shield.md), [01:A928](x3/x3-frost-shield.md), [01:E1C1](x3/x3-boss-door.md), [04:B862](x3/x3-player-states.md), [08:ACAC](x3/x3-tunnel-rhino.md), [08:ACD3](x3/x3-tunnel-rhino.md), [13:F02A](x3/x3-volt-catfish.md), [3F:E889](x3/x3-tunnel-rhino.md), [3F:E8DC](x3/x3-tunnel-rhino.md) |
| `02:D933` | [x3-crush-crawfish](x3/x3-crush-crawfish.md), [x3-gravity-beetle](x3/x3-gravity-beetle.md) | [01:896F](x3/x3-buster-hit.md), [01:9F9C](x3/x3-triad-thunder.md), [01:A936](x3/x3-frost-shield.md), [08:A523](x3/x3-blast-hornet.md), [08:A535](x3/x3-blast-hornet.md), [08:A603](x3/x3-gravity-beetle.md), [08:AA6C](x3/x3-crush-crawfish.md), [08:AA74](x3/x3-crush-crawfish.md), [08:AE26](x3/x3-tunnel-rhino.md) |
| `03:DAA4` | [x3-ride-dock](x3/x3-ride-dock.md) | [03:D787](x3/x3-ride-dock.md), [03:D7CB](x3/x3-ride-dock.md), [03:D81E](x3/x3-ride-dock.md), [03:D889](x3/x3-ride-dock.md), [03:D8AE](x3/x3-ride-dock.md), [03:D91B](x3/x3-ride-dock.md), [03:D92D](x3/x3-ride-dock.md), [03:D952](x3/x3-ride-dock.md), [03:D976](x3/x3-ride-dock.md) |
| `04:A32F` | [x3-service-04a32f](x3/x3-service-04a32f.md) | [04:840D](x3/x3-player-states.md), [04:848B](x3/x3-air-dash.md), [04:8514](x3/x3-air-dash.md), [04:85ED](x3/x3-service-04a6fe.md), [04:88D5](x3/x3-wall-contact.md), [04:899E](x3/x3-wall-contact.md), [04:8A6C](x3/x3-service-04c988.md), [04:8B04](x3/x3-air-dash.md), [04:AE94](x3/x3-hyper-charge.md) |
| `04:A407` | [x3-service-04a407](x3/x3-service-04a407.md) | [04:8310](x3/x3-player-states.md), [04:83A4](x3/x3-player-states.md), [04:888E](x3/x3-wall-contact.md), [04:8B57](x3/x3-service-04a407.md), [04:8BAC](x3/x3-air-dash.md), [04:96D9](x3/x3-service-04a407.md), [04:9F7C](x3/x3-service-04a407.md), [04:A092](x3/x3-service-04a407.md), [04:AE89](x3/x3-hyper-charge.md) |
| `04:A77D` | [x3-wall-contact](x3/x3-wall-contact.md) | [04:8534](x3/x3-service-04c988.md), [04:854D](x3/x3-service-04c988.md), [04:88F2](x3/x3-wall-contact.md), [04:890B](x3/x3-service-04d06f.md), [04:89D9](x3/x3-wall-contact.md), [04:9934](x3/x3-service-04c988.md), [04:9953](x3/x3-service-04c988.md), [04:9A89](x3/x3-service-04c988.md), [04:9AA8](x3/x3-service-04c988.md) |
| `04:B6D6` | [x3-service-04b6d6](x3/x3-service-04b6d6.md) | [04:81AC](x3/x3-service-04b645.md), [04:9273](x3/x3-service-04a89d.md), [04:9D33](x3/x3-boss-victory.md), [04:AA8B](x3/x3-hyper-charge.md), [04:AD85](x3/x3-service-04ad76.md), [04:AD96](x3/x3-service-04ad76.md), [04:ADA6](x3/x3-service-04b6d6.md), [04:AF37](x3/x3-service-04b6d6.md), [04:B6D1](x3/x3-service-04b6d0.md) |
| `04:BE53` | [x3-service-04be4f](x3/x3-service-04be4f.md) | [04:BE4F](x3/x3-service-04be4f.md), [04:C99D](x3/x3-service-04c988.md), [04:C9B1](x3/x3-service-04c988.md), [04:C9C5](x3/x3-service-04c988.md), [04:CA04](x3/x3-player-states.md), [04:CA20](x3/x3-player-states.md), [04:CA94](x3/x3-service-04ca52.md), [04:CAAA](x3/x3-service-04ca52.md), [04:CAC0](x3/x3-service-04ca52.md) |
| `04:C988` | [x3-service-04c988](x3/x3-service-04c988.md) | [04:8319](x3/x3-player-states.md), [04:83AD](x3/x3-player-states.md), [04:8416](x3/x3-player-states.md), [04:8537](x3/x3-service-04c988.md), [04:88F5](x3/x3-service-04d06f.md), [04:8A75](x3/x3-service-04c988.md), [04:9937](x3/x3-service-04c988.md), [04:9A8C](x3/x3-service-04c988.md), [04:9BB6](x3/x3-service-04c988.md) |
| `00:872F` | [x3-service-00872f](x3/x3-service-00872f.md) | [00:C688](x3/x3-pause-open.md), [01:86A7](x3/x3-armor-shield.md), [01:8751](x3/x3-armor-shield.md), [01:A6FB](x3/x3-service-00872f.md), [01:A70B](x3/x3-frost-shield.md), [04:92B1](x3/x3-service-04a89d.md), [04:B129](x3/x3-boss-victory.md), [05:A05D](x3/x3-event-20.md) |
| `00:8841` | [x3-stage-route](x3/x3-stage-route.md) | [00:8905](x3/x3-additional-checkpoints-00.md), [00:9A13](x3/x3-stage-route.md), [00:9A9D](x3/x3-stage-route.md), [00:9D4D](x3/x3-life-cycle.md), [00:9F6E](x3/x3-additional-checkpoints-12.md), [00:A1B1](x3/x3-life-cycle.md), [00:C236](x3/x3-stage-route.md), [00:EF27](x3/x3-stage-route.md) |
| `00:DE3A` | [x3-event-dispatch](x3/x3-event-dispatch.md), [x3-proximity](x3/x3-proximity.md) | [00:8D6F](x3/x3-event-dispatch.md), [00:8DE7](x3/x3-event-dispatch.md), [00:9B6F](x3/x3-additional-checkpoints-14.md), [00:9C54](x3/x3-additional-checkpoints-12.md), [00:9CE8](x3/x3-additional-checkpoints-00.md), [00:9E7F](x3/x3-additional-checkpoints-00.md), [00:A026](x3/x3-additional-checkpoints-12.md), [00:A0F9](x3/x3-additional-checkpoints-00.md) |
| `01:804A` | [x3-service-00b1dc](x3/x3-service-00b1dc.md), [x3-service-04b6d6](x3/x3-service-04b6d6.md) | [00:A197](x3/x3-life-cycle.md), [00:B261](x3/x3-service-00b1dc.md), [00:D677](x3/x3-pause-open.md), [04:81A5](x3/x3-service-04b645.md), [04:AF2B](x3/x3-service-04b6d6.md), [05:97E4](x3/x3-event-20.md), [05:9E2A](x3/x3-event-20.md), [05:A9A9](x3/x3-doppler-route.md) |
| `02:E15C` | [x3-event-20](x3/x3-event-20.md), [x3-ride-dock](x3/x3-ride-dock.md) | [03:C8F5](x3/x3-boss-damage.md), [03:D6C4](x3/x3-ride-dock.md), [05:C842](x3/x3-service-04b6d0.md), [07:B9DA](x3/x3-event-0c.md), [07:F739](x3/x3-event-20.md), [07:F7C7](x3/x3-event-20.md), [13:C071](x3/x3-capsule.md), [13:E52E](x3/x3-toxic-seahorse.md) |
| `04:A5D9` | [x3-wall-contact](x3/x3-wall-contact.md) | [04:8458](x3/x3-player-states.md), [04:84CE](x3/x3-air-dash.md), [04:85B5](x3/x3-air-dash.md), [04:8610](x3/x3-service-04a6fe.md), [04:8945](x3/x3-wall-contact.md), [04:89A3](x3/x3-wall-contact.md), [04:8AB3](x3/x3-service-04a6fe.md), [04:8B2D](x3/x3-air-dash.md) |
| `04:A62A` | [x3-player-states](x3/x3-player-states.md) | [04:8328](x3/x3-player-states.md), [04:83CA](x3/x3-player-states.md), [04:8438](x3/x3-player-states.md), [04:86BE](x3/x3-armor-shield.md), [04:9F77](x3/x3-service-04a407.md), [04:A916](x3/x3-vertical-dash.md), [04:A925](x3/x3-vertical-dash.md), [04:AFA9](x3/x3-air-dash.md) |
| `04:B5AD` | [x3-service-04b645](x3/x3-service-04b645.md), [x3-service-04d06f](x3/x3-service-04d06f.md) | [04:8355](x3/x3-player-states.md), [04:9F8F](x3/x3-service-04a89d.md), [04:9FC9](x3/x3-service-04a89d.md), [04:9FEC](x3/x3-service-04a89d.md), [04:B538](x3/x3-service-04b645.md), [04:B731](x3/x3-service-04b723.md), [04:B73C](x3/x3-service-04b723.md), [04:B747](x3/x3-service-04b723.md) |
| `04:CA52` | [x3-service-04ca52](x3/x3-service-04ca52.md) | [04:853D](x3/x3-service-04c988.md), [04:88FB](x3/x3-service-04d06f.md), [04:89C6](x3/x3-wall-contact.md), [04:993D](x3/x3-service-04c988.md), [04:9A92](x3/x3-service-04c988.md), [04:9BBC](x3/x3-service-04c988.md), [04:A901](x3/x3-vertical-dash.md), [04:A9B5](x3/x3-service-04ca52.md) |
| `04:D6E0` | [x3-crush-crawfish](x3/x3-crush-crawfish.md) | [08:A5FF](x3/x3-gravity-beetle.md), [08:AA70](x3/x3-crush-crawfish.md), [08:AC04](x3/x3-tunnel-rhino.md), [08:AD66](x3/x3-tunnel-rhino.md), [08:AE22](x3/x3-tunnel-rhino.md), [32:F23E](x3/x3-event-02.md), [32:F276](x3/x3-event-02.md), [32:F2AE](x3/x3-event-02.md) |
| `04:D8E1` | [x3-additional-checkpoints-12](x3/x3-additional-checkpoints-12.md), [x3-boss-victory](x3/x3-boss-victory.md), [x3-service-04d8cf](x3/x3-service-04d8cf.md) | [03:CDA4](x3/x3-additional-checkpoints-12.md), [03:D5BB](x3/x3-additional-checkpoints-12.md), [13:E3B2](x3/x3-additional-checkpoints-12.md), [13:E9CF](x3/x3-additional-checkpoints-12.md), [13:F0C6](x3/x3-additional-checkpoints-12.md), [13:F7C9](x3/x3-additional-checkpoints-12.md), [39:A153](x3/x3-additional-checkpoints-12.md), [3F:EB1A](x3/x3-additional-checkpoints-12.md) |
| `39:BF8D` | [x3-event-14](x3/x3-event-14.md) | [80:F766](x3/x3-event-14.md), [80:F76B](x3/x3-event-14.md), [80:F770](x3/x3-event-14.md), [80:F775](x3/x3-event-14.md), [80:F77A](x3/x3-event-14.md), [80:F77F](x3/x3-event-14.md), [80:F789](x3/x3-event-14.md), [80:F78E](x3/x3-event-14.md) |
| `02:D8C4` | [x3-hyper-charge](x3/x3-hyper-charge.md), [x3-z-saber](x3/x3-z-saber.md) | [01:9AA9](x3/x3-triad-thunder.md), [01:A0CA](x3/x3-service-018ca4.md), [04:9554](x3/x3-z-saber.md), [04:9AF4](x3/x3-service-04ad76.md), [04:9BFD](x3/x3-z-saber.md), [04:A371](x3/x3-hyper-charge.md), [04:A44A](x3/x3-hyper-charge.md) |
| `04:B86C` | [x3-air-dash](x3/x3-air-dash.md), [x3-boss-victory](x3/x3-boss-victory.md), [x3-service-04b871](x3/x3-service-04b871.md) | [04:84C6](x3/x3-air-dash.md), [04:8599](x3/x3-air-dash.md), [04:8940](x3/x3-wall-contact.md), [04:8BC2](x3/x3-air-dash.md), [04:8BFF](x3/x3-vertical-dash.md), [04:93B8](x3/x3-service-04a63c.md), [04:9D95](x3/x3-boss-victory.md) |
| `04:B905` | [x3-player-states](x3/x3-player-states.md) | [04:82E6](x3/x3-player-states.md), [04:83F0](x3/x3-player-states.md), [04:85CC](x3/x3-service-04a6fe.md), [04:897A](x3/x3-service-04b871.md), [04:8B36](x3/x3-service-04a6fe.md), [04:9F62](x3/x3-service-04a407.md), [04:A716](x3/x3-service-04a6fe.md) |
| `04:D06F` | [x3-service-04d06f](x3/x3-service-04d06f.md) | [04:8558](x3/x3-service-04c988.md), [04:8916](x3/x3-service-04d06f.md), [04:8A05](x3/x3-service-04b645.md), [04:995E](x3/x3-service-04c988.md), [04:9AB3](x3/x3-service-04c988.md), [04:9BD6](x3/x3-service-04c988.md), [04:C05B](x3/x3-service-04d06f.md) |
| `00:856D` | [x3-service-01802b](x3/x3-service-01802b.md) | [00:CAD5](x3/x3-pause-open.md), [01:E156](x3/x3-boss-door.md), [01:E15C](x3/x3-boss-door.md), [05:A588](x3/x3-doppler-route.md), [05:C891](x3/x3-service-04b6d0.md), [3F:E1ED](x3/x3-boss-victory.md) |
| `02:E016` | [x3-service-02e016](x3/x3-service-02e016.md) | [02:E224](x3/x3-service-02e016.md), [02:E23D](x3/x3-service-02e016.md), [05:97D4](x3/x3-event-20.md), [13:E7D8](x3/x3-service-02e016.md), [13:E889](x3/x3-service-02e016.md), [13:F80B](x3/x3-service-02e016.md) |
| `04:A85D` | [x3-service-04a89d](x3/x3-service-04a89d.md) | [04:8561](x3/x3-service-04c988.md), [04:891F](x3/x3-service-04a89d.md), [04:8A0E](x3/x3-service-04a89d.md), [04:996C](x3/x3-service-04c988.md), [04:9AC1](x3/x3-service-04c988.md), [04:9BE4](x3/x3-service-04c988.md) |
| `04:AD76` | [x3-service-04ad76](x3/x3-service-04ad76.md) | [04:AC16](x3/x3-service-04ad76.md), [04:AC4C](x3/x3-service-04ad76.md), [04:ACBE](x3/x3-service-04ad76.md), [04:AD38](x3/x3-service-04ad76.md), [04:B04D](x3/x3-service-04ad76.md), [04:B0BF](x3/x3-hyper-charge.md) |
| `04:AFA6` | [x3-air-dash](x3/x3-air-dash.md) | [04:846B](x3/x3-air-dash.md), [04:849D](x3/x3-air-dash.md), [04:858E](x3/x3-air-dash.md), [04:98F4](x3/x3-service-04c988.md), [04:9A49](x3/x3-service-04c988.md), [04:9BA5](x3/x3-service-04c988.md) |
| `04:B6D0` | [x3-service-04b6d0](x3/x3-service-04b6d0.md) | [00:A502](x3/x3-service-04b6d0.md), [01:E103](x3/x3-boss-door.md), [03:AA88](x3/x3-service-04b6d0.md), [03:D7B5](x3/x3-ride-dock.md), [05:C858](x3/x3-service-04b6d0.md), [13:C394](x3/x3-service-04b6d0.md) |
| `04:BCA2` | [x3-service-04bca2](x3/x3-service-04bca2.md) | [03:CA5B](x3/x3-boss-damage.md), [03:D273](x3/x3-crush-crawfish.md), [04:809E](x3/x3-service-04a63c.md), [08:A814](x3/x3-crush-crawfish.md), [13:E5A2](x3/x3-service-04bca2.md), [13:E6C4](x3/x3-service-04bca2.md) |
| `04:BE4F` | [x3-service-04be4f](x3/x3-service-04be4f.md) | [01:A6B6](x3/x3-frost-shield.md), [01:A72E](x3/x3-frost-shield.md), [01:BFD8](x3/x3-tornado-fang.md), [04:A315](x3/x3-service-04c988.md), [04:A323](x3/x3-service-04c988.md), [04:B5B3](x3/x3-service-04b645.md) |
| `04:C241` | [x3-service-04c0f7](x3/x3-service-04c0f7.md) | [04:C27C](x3/x3-service-04c0f7.md), [04:C288](x3/x3-service-04c0f7.md), [04:C3DD](x3/x3-service-04c0f7.md), [04:C3E5](x3/x3-service-04c0f7.md), [04:C547](x3/x3-service-04c0f7.md), [04:C54F](x3/x3-service-04c0f7.md) |
| `00:81A3` | [x3-boot-scheduler](x3/x3-boot-scheduler.md), [x3-event-03](x3/x3-event-03.md), [x3-event-09](x3/x3-event-09.md), [x3-event-1e](x3/x3-event-1e.md), [x3-event-20](x3/x3-event-20.md), [x3-service-00b1dc](x3/x3-service-00b1dc.md) | [00:80AD](x3/x3-boot-scheduler.md), [00:B1F4](x3/x3-service-00b1dc.md), [00:B514](x3/x3-event-11.md), [00:B5C4](x3/x3-event-03.md), [00:B722](x3/x3-boot-scheduler.md) |
| `00:DD5E` | [x3-proximity](x3/x3-proximity.md) | [00:8C6D](x3/x3-proximity.md), [00:9B39](x3/x3-additional-checkpoints-12.md), [00:9F90](x3/x3-additional-checkpoints-12.md), [00:A54F](x3/x3-additional-checkpoints-00.md), [00:B11D](x3/x3-additional-checkpoints-00.md) |
| `00:E5CC` | [x3-additional-checkpoints-00](x3/x3-additional-checkpoints-00.md), [x3-additional-checkpoints-14](x3/x3-additional-checkpoints-14.md), [x3-checkpoint-loader](x3/x3-checkpoint-loader.md), [x3-event-0b](x3/x3-event-0b.md), [x3-service-04b645](x3/x3-service-04b645.md) | [00:9B85](x3/x3-additional-checkpoints-14.md), [00:9E91](x3/x3-additional-checkpoints-00.md), [00:A057](x3/x3-additional-checkpoints-12.md), [00:A10B](x3/x3-additional-checkpoints-00.md), [04:8182](x3/x3-checkpoint-loader.md) |
| `02:D8A7` | [x3-capsule](x3/x3-capsule.md), [x3-event-20](x3/x3-event-20.md), [x3-proximity](x3/x3-proximity.md) | [03:C839](x3/x3-event-0c.md), [05:9E61](x3/x3-event-20.md), [07:F840](x3/x3-event-20.md), [13:C4F6](x3/x3-capsule.md), [39:C1A4](x3/x3-event-20.md) |
| `03:CDE0` | [x3-service-03cde0](x3/x3-service-03cde0.md) | [03:C984](x3/x3-service-03cde0.md), [03:CB56](x3/x3-service-03cde0.md), [03:CC46](x3/x3-blizzard-buffalo.md), [03:CC84](x3/x3-blizzard-buffalo.md), [03:CCB0](x3/x3-blizzard-buffalo.md) |
| `04:A68A` | [x3-z-saber](x3/x3-z-saber.md) | [04:8BE1](x3/x3-vertical-dash.md), [04:8C11](x3/x3-vertical-dash.md), [04:9290](x3/x3-service-04a89d.md), [04:94F9](x3/x3-z-saber.md), [04:9B44](x3/x3-z-saber.md) |
| `04:A89D` | [x3-service-04a89d](x3/x3-service-04a89d.md) | [04:836E](x3/x3-player-states.md), [04:84C3](x3/x3-air-dash.md), [04:85B0](x3/x3-air-dash.md), [04:991A](x3/x3-service-04b723.md), [04:9A6F](x3/x3-service-04b723.md) |
| `04:ADEB` | [x3-z-saber](x3/x3-z-saber.md) | [04:AB0A](x3/x3-hyper-charge.md), [04:ACC6](x3/x3-service-04ad76.md), [04:AD40](x3/x3-service-04ad76.md), [04:AE5F](x3/x3-hyper-charge.md), [04:AEF9](x3/x3-z-saber.md) |
| `04:B723` | [x3-service-04b723](x3/x3-service-04b723.md) | [04:8365](x3/x3-player-states.md), [04:84BA](x3/x3-air-dash.md), [04:85A7](x3/x3-air-dash.md), [04:990B](x3/x3-service-04b723.md), [04:9A60](x3/x3-service-04b723.md) |
| `04:D5A2` | [x3-service-04d5a2](x3/x3-service-04d5a2.md) | [01:B1FA](x3/x3-service-04d5a2.md), [07:BA91](x3/x3-event-0c.md), [13:EF49](x3/x3-service-04d5a2.md), [13:EFC5](x3/x3-service-04d5a2.md), [13:EFEB](x3/x3-service-04d5a2.md) |
| `00:815A` | [x3-event-03](x3/x3-event-03.md) | [00:B28A](x3/x3-service-00b1dc.md), [00:B5A2](x3/x3-event-11.md), [00:B677](x3/x3-event-03.md), [00:B816](x3/x3-service-00b1dc.md) |
| `00:A54F` | [x3-additional-checkpoints-00](x3/x3-additional-checkpoints-00.md), [x3-additional-checkpoints-12](x3/x3-additional-checkpoints-12.md), [x3-checkpoint-loader](x3/x3-checkpoint-loader.md), [x3-stage-route](x3/x3-stage-route.md) | [00:9154](x3/x3-additional-checkpoints-00.md), [00:91EF](x3/x3-additional-checkpoints-00.md), [00:A58B](x3/x3-additional-checkpoints-00.md), [00:A5A3](x3/x3-additional-checkpoints-12.md) |
| `00:B28D` | [x3-service-00b1dc](x3/x3-service-00b1dc.md) | [00:B236](x3/x3-service-00b1dc.md), [00:B27B](x3/x3-service-00b1dc.md), [00:B31C](x3/x3-service-00b1dc.md), [00:B32E](x3/x3-service-00b1dc.md) |
| `00:BC5C` | [x3-service-01e317](x3/x3-service-01e317.md) | [00:BB88](x3/x3-service-01e317.md), [00:BB90](x3/x3-service-01e317.md), [00:BB9F](x3/x3-service-01e317.md), [00:BBA7](x3/x3-service-01e317.md) |
| `00:DB07` | [x3-map-animation](x3/x3-map-animation.md), [x3-service-03cde0](x3/x3-service-03cde0.md), [x3-service-04b497](x3/x3-service-04b497.md), [x3-service-04d757](x3/x3-service-04d757.md) | [00:A080](x3/x3-additional-checkpoints-12.md), [00:BEDD](x3/x3-stage-route.md), [00:C221](x3/x3-stage-route.md), [00:DA20](x3/x3-event-dispatch.md) |
| `00:E601` | [x3-additional-checkpoints-00](x3/x3-additional-checkpoints-00.md), [x3-additional-checkpoints-12](x3/x3-additional-checkpoints-12.md), [x3-additional-checkpoints-14](x3/x3-additional-checkpoints-14.md), [x3-checkpoint-loader](x3/x3-checkpoint-loader.md), [x3-event-0b](x3/x3-event-0b.md), [x3-service-04b645](x3/x3-service-04b645.md) | [00:A1E4](x3/x3-additional-checkpoints-00.md), [00:E557](x3/x3-additional-checkpoints-00.md), [00:E5D1](x3/x3-additional-checkpoints-00.md), [00:E5F1](x3/x3-additional-checkpoints-00.md) |
| `01:D699` | [x3-life-cycle](x3/x3-life-cycle.md), [x3-sub-tanks](x3/x3-sub-tanks.md) | [01:DC0B](x3/x3-sub-tanks.md), [01:E8DB](x3/x3-life-cycle.md), [01:E916](x3/x3-life-cycle.md), [01:E944](x3/x3-life-cycle.md) |
| `02:D9A8` | [x3-frost-shield](x3/x3-frost-shield.md) | [01:A949](x3/x3-frost-shield.md), [01:A94D](x3/x3-frost-shield.md), [01:A951](x3/x3-frost-shield.md), [01:A955](x3/x3-frost-shield.md) |
| `04:9C51` | [x3-service-04ad76](x3/x3-service-04ad76.md) | [04:9A65](x3/x3-service-04b723.md), [04:9A83](x3/x3-service-04c988.md), [04:9AA2](x3/x3-service-04c988.md), [04:9AE7](x3/x3-service-04c988.md) |
| `04:A78D` | [x3-wall-contact](x3/x3-wall-contact.md) | [04:8585](x3/x3-wall-contact.md), [04:86C1](x3/x3-armor-shield.md), [04:9998](x3/x3-service-04c988.md), [04:9AED](x3/x3-service-04c988.md) |
| `04:AE1F` | [x3-z-saber](x3/x3-z-saber.md) | [04:AB2E](x3/x3-hyper-charge.md), [04:ACE9](x3/x3-service-04ad76.md), [04:AD56](x3/x3-service-04ad76.md), [04:AF0A](x3/x3-z-saber.md) |
| `04:B862` | [x3-player-states](x3/x3-player-states.md) | [04:83DB](x3/x3-player-states.md), [04:8447](x3/x3-player-states.md), [04:8AA1](x3/x3-service-04a6fe.md), [04:8B1B](x3/x3-air-dash.md) |
| `04:BF2F` | [x3-event-1b](x3/x3-event-1b.md), [x3-service-01e317](x3/x3-service-01e317.md), [x3-service-04be4f](x3/x3-service-04be4f.md) | [04:BEA5](x3/x3-service-04be4f.md), [04:BECC](x3/x3-service-01e317.md), [04:BEFF](x3/x3-service-04be4f.md), [04:BF1B](x3/x3-event-1b.md) |
| `04:D0E8` | [x3-boss-door](x3/x3-boss-door.md) | [01:D8C2](x3/x3-sub-tanks.md), [01:DC70](x3/x3-sub-tanks.md), [01:E0F1](x3/x3-boss-door.md), [01:E9A6](x3/x3-life-cycle.md) |
| `04:D130` | [x3-boss-door](x3/x3-boss-door.md) | [01:D91C](x3/x3-sub-tanks.md), [01:DCA5](x3/x3-sub-tanks.md), [01:E182](x3/x3-boss-door.md), [01:EA17](x3/x3-life-cycle.md) |
| `13:F0FE` | [x3-volt-catfish](x3/x3-volt-catfish.md) | [13:EF94](x3/x3-volt-catfish.md), [13:EFD0](x3/x3-volt-catfish.md), [13:F001](x3/x3-volt-catfish.md), [13:F027](x3/x3-volt-catfish.md) |
| `39:BFF6` | [x3-event-14](x3/x3-event-14.md) | [39:C025](x3/x3-event-14.md), [39:C03A](x3/x3-event-14.md), [39:C04F](x3/x3-event-14.md), [39:C064](x3/x3-event-14.md) |
| `3F:E1C9` | [x3-boss-victory](x3/x3-boss-victory.md) | [02:E0EE](x3/x3-boss-victory.md), [05:978B](x3/x3-event-20.md), [05:9DFA](x3/x3-event-20.md), [05:A978](x3/x3-doppler-route.md) |
| `3F:EB94` | [x3-service-3feb94](x3/x3-service-3feb94.md) | [3F:E904](x3/x3-service-3feb94.md), [3F:E920](x3/x3-service-3feb94.md), [3F:E9F1](x3/x3-service-3feb94.md), [3F:EA96](x3/x3-service-3feb94.md) |
| `00:80FB` | [x3-boot-scheduler](x3/x3-boot-scheduler.md) | [00:80BE](x3/x3-boot-scheduler.md), [00:812B](x3/x3-boot-scheduler.md), [00:8139](x3/x3-boot-scheduler.md) |
| `00:8579` | [x3-service-01802b](x3/x3-service-01802b.md) | [00:88D1](x3/x3-additional-checkpoints-00.md), [00:9CFA](x3/x3-additional-checkpoints-00.md), [00:9F2F](x3/x3-additional-checkpoints-12.md) |
| `00:A1C9` | [x3-additional-checkpoints-00](x3/x3-additional-checkpoints-00.md), [x3-additional-checkpoints-12](x3/x3-additional-checkpoints-12.md), [x3-additional-checkpoints-14](x3/x3-additional-checkpoints-14.md), [x3-checkpoint-loader](x3/x3-checkpoint-loader.md), [x3-life-cycle](x3/x3-life-cycle.md) | [00:9B3C](x3/x3-additional-checkpoints-12.md), [00:A552](x3/x3-additional-checkpoints-00.md), [00:B120](x3/x3-additional-checkpoints-00.md) |
| `00:A49D` | [x3-additional-checkpoints-00](x3/x3-additional-checkpoints-00.md), [x3-additional-checkpoints-12](x3/x3-additional-checkpoints-12.md), [x3-stage-route](x3/x3-stage-route.md) | [00:9A62](x3/x3-additional-checkpoints-14.md), [00:9DE2](x3/x3-additional-checkpoints-00.md), [00:9DF3](x3/x3-additional-checkpoints-00.md) |
| `00:B711` | [x3-boot-scheduler](x3/x3-boot-scheduler.md), [x3-event-11](x3/x3-event-11.md) | [00:B233](x3/x3-service-00b1dc.md), [00:B498](x3/x3-boot-scheduler.md), [00:B53E](x3/x3-event-11.md) |
| `00:EEEE` | [x3-stage-route](x3/x3-stage-route.md) | [00:9E02](x3/x3-additional-checkpoints-00.md), [00:9EF1](x3/x3-stage-route.md), [00:A1BA](x3/x3-life-cycle.md) |
| `01:9C8B` | [x3-triad-thunder](x3/x3-triad-thunder.md) | [01:9DB1](x3/x3-triad-thunder.md), [01:9E0C](x3/x3-triad-thunder.md), [01:9E2D](x3/x3-triad-thunder.md) |
| `01:9ED1` | [x3-service-018ca4](x3/x3-service-018ca4.md), [x3-triad-thunder](x3/x3-triad-thunder.md) | [01:9DB6](x3/x3-triad-thunder.md), [01:9E11](x3/x3-triad-thunder.md), [01:9E32](x3/x3-triad-thunder.md) |
| `01:A9DE` | [x3-frost-shield](x3/x3-frost-shield.md) | [01:A748](x3/x3-frost-shield.md), [01:A8A7](x3/x3-frost-shield.md), [01:A8CF](x3/x3-frost-shield.md) |
| `01:E95B` | [x3-life-cycle](x3/x3-life-cycle.md) | [01:E8EA](x3/x3-life-cycle.md), [01:E925](x3/x3-life-cycle.md), [01:E953](x3/x3-life-cycle.md) |
| `02:C411` | [x3-event-1b](x3/x3-event-1b.md), [x3-event-21](x3/x3-event-21.md), [x3-fortress-boss](x3/x3-fortress-boss.md), [x3-service-04be4f](x3/x3-service-04be4f.md) | [07:BAF0](x3/x3-event-0c.md), [39:C087](x3/x3-event-1b.md), [3A:FAB8](x3/x3-event-21.md) |
| `02:D7C2` | [x3-service-04b871](x3/x3-service-04b871.md) | [01:8845](x3/x3-service-04b871.md), [01:A7E2](x3/x3-frost-shield.md), [07:FEEA](x3/x3-service-04c0f7.md) |
| `02:D902` | [x3-event-21](x3/x3-event-21.md), [x3-event-dispatch](x3/x3-event-dispatch.md), [x3-fortress-boss](x3/x3-fortress-boss.md), [x3-map-animation](x3/x3-map-animation.md), [x3-proximity](x3/x3-proximity.md) | [02:FE93](x3/x3-map-animation.md), [04:FF3F](x3/x3-proximity.md), [3A:FA5E](x3/x3-event-21.md) |
| `03:C35D` | [x3-event-03](x3/x3-event-03.md) | [03:C2D4](x3/x3-event-03.md), [03:C2E3](x3/x3-event-03.md), [03:C2FD](x3/x3-event-03.md) |
| `03:C392` | [x3-event-03](x3/x3-event-03.md) | [03:C226](x3/x3-event-03.md), [03:C232](x3/x3-event-03.md), [03:C2EF](x3/x3-event-03.md) |
| `03:C4C3` | [x3-event-04](x3/x3-event-04.md) | [03:C491](x3/x3-event-04.md), [03:C4A3](x3/x3-event-04.md), [03:C4B4](x3/x3-event-04.md) |
| `03:C741` | [x3-event-09](x3/x3-event-09.md) | [03:C69A](x3/x3-event-09.md), [03:C6D3](x3/x3-event-09.md), [03:C6E1](x3/x3-event-09.md) |
| `03:C76C` | [x3-event-09](x3/x3-event-09.md) | [03:C639](x3/x3-event-09.md), [03:C645](x3/x3-event-09.md), [03:C6E6](x3/x3-event-09.md) |
| `04:87FA` | [x3-armor-shield](x3/x3-armor-shield.md) | [04:8691](x3/x3-armor-shield.md), [04:86C4](x3/x3-armor-shield.md), [04:8771](x3/x3-armor-shield.md) |
| `04:8E81` | [x3-service-04b6d0](x3/x3-service-04b6d0.md) | [03:AA84](x3/x3-service-04b6d0.md), [03:D7B1](x3/x3-ride-dock.md), [05:C854](x3/x3-service-04b6d0.md) |
| `04:A30F` | [x3-service-04c988](x3/x3-service-04c988.md) | [04:856B](x3/x3-service-04c988.md), [04:9979](x3/x3-service-04c988.md), [04:9ACE](x3/x3-service-04c988.md) |
| `04:A8C1` | [x3-service-04c988](x3/x3-service-04c988.md) | [04:8570](x3/x3-service-04c988.md), [04:9981](x3/x3-service-04c988.md), [04:9AD6](x3/x3-service-04c988.md) |
| `04:ADCA` | [x3-service-04ad76](x3/x3-service-04ad76.md) | [04:AC21](x3/x3-service-04ad76.md), [04:AC57](x3/x3-z-saber.md), [04:ADB8](x3/x3-service-04ad76.md) |
| `04:B0A5` | [x3-hyper-charge](x3/x3-hyper-charge.md), [x3-service-04ad76](x3/x3-service-04ad76.md) | [04:B003](x3/x3-hyper-charge.md), [04:B021](x3/x3-hyper-charge.md), [04:B031](x3/x3-hyper-charge.md) |
| `04:B497` | [x3-service-04b497](x3/x3-service-04b497.md) | [04:8AAE](x3/x3-service-04a6fe.md), [04:8B28](x3/x3-air-dash.md), [04:8C6D](x3/x3-service-04b497.md) |
| `04:B658` | [x3-service-04b645](x3/x3-service-04b645.md) | [04:8A54](x3/x3-service-04b645.md), [04:8AEB](x3/x3-air-dash.md), [04:8C30](x3/x3-service-04b645.md) |
| `04:B867` | [x3-service-04a89d](x3/x3-service-04a89d.md), [x3-vertical-dash](x3/x3-vertical-dash.md) | [04:8C58](x3/x3-vertical-dash.md), [04:9F19](x3/x3-service-04a89d.md), [04:A000](x3/x3-service-04a89d.md) |
| `04:B871` | [x3-boss-victory](x3/x3-boss-victory.md), [x3-service-04b871](x3/x3-service-04b871.md) | [04:8A23](x3/x3-service-04b871.md), [04:922D](x3/x3-checkpoint-loader.md), [04:9E8C](x3/x3-boss-victory.md) |
| `04:BE62` | [x3-service-04be4f](x3/x3-service-04be4f.md) | [04:C24E](x3/x3-service-04c0f7.md), [04:C3B9](x3/x3-service-04c0f7.md), [04:C503](x3/x3-service-04c0f7.md) |
| `04:C24E` | [x3-service-04c0f7](x3/x3-service-04c0f7.md) | [04:C213](x3/x3-service-04c0f7.md), [04:C227](x3/x3-service-04c0f7.md), [04:C23B](x3/x3-service-04c0f7.md) |
| `04:C3B3` | [x3-service-04c0f7](x3/x3-service-04c0f7.md) | [04:C147](x3/x3-service-04c0f7.md), [04:C15E](x3/x3-service-04c0f7.md), [04:C175](x3/x3-service-04c0f7.md) |
| `04:C4F7` | [x3-service-04c0f7](x3/x3-service-04c0f7.md), [x3-terrain-motion](x3/x3-terrain-motion.md) | [04:C1AB](x3/x3-service-04c0f7.md), [04:C1C8](x3/x3-service-04c0f7.md), [04:C1DF](x3/x3-service-04c0f7.md) |
| `04:D0C0` | [x3-blizzard-buffalo](x3/x3-blizzard-buffalo.md) | [03:CA80](x3/x3-boss-damage.md), [03:CC97](x3/x3-blizzard-buffalo.md), [03:CFD4](x3/x3-blizzard-buffalo.md) |
| `04:D308` | [x3-blast-hornet](x3/x3-blast-hornet.md) | [08:A547](x3/x3-blast-hornet.md), [39:9EDD](x3/x3-blast-hornet.md), [39:A009](x3/x3-blast-hornet.md) |
| `04:D580` | [x3-service-04d5a2](x3/x3-service-04d5a2.md) | [03:CB71](x3/x3-service-04d5a2.md), [39:9816](x3/x3-service-04d5a2.md), [3F:E8AC](x3/x3-tunnel-rhino.md) |
| `04:D757` | [x3-service-04d757](x3/x3-service-04d757.md) | [01:8968](x3/x3-buster-hit.md), [01:A869](x3/x3-frost-shield.md), [01:BD19](x3/x3-service-04d757.md) |
| `04:E393` | [x3-event-1e](x3/x3-event-1e.md) | [04:E312](x3/x3-event-1e.md), [04:E323](x3/x3-event-1e.md), [04:E362](x3/x3-event-1e.md) |
| `07:B9C5` | [x3-event-0c](x3/x3-event-0c.md) | [00:FB61](x3/x3-event-0c.md), [00:FB66](x3/x3-event-0c.md), [00:FB89](x3/x3-event-0c.md) |
| `08:AE02` | [x3-tunnel-rhino](x3/x3-tunnel-rhino.md) | [08:AC01](x3/x3-tunnel-rhino.md), [08:ACDB](x3/x3-tunnel-rhino.md), [08:AD63](x3/x3-tunnel-rhino.md) |
| `13:EA21` | [x3-toxic-seahorse](x3/x3-toxic-seahorse.md) | [13:E9E4](x3/x3-toxic-seahorse.md), [13:E9F5](x3/x3-toxic-seahorse.md), [13:EA0C](x3/x3-toxic-seahorse.md) |
| `13:F1BF` | [x3-volt-catfish](x3/x3-volt-catfish.md) | [13:F11F](x3/x3-volt-catfish.md), [13:F130](x3/x3-volt-catfish.md), [13:F147](x3/x3-volt-catfish.md) |
| `39:A26E` | [x3-blast-hornet](x3/x3-blast-hornet.md) | [39:A1A9](x3/x3-blast-hornet.md), [39:A1E2](x3/x3-blast-hornet.md), [39:A219](x3/x3-blast-hornet.md) |
| `39:BE40` | [x3-event-0f](x3/x3-event-0f.md) | [39:BD94](x3/x3-event-0f.md), [39:BDB5](x3/x3-event-0f.md), [39:BDCE](x3/x3-event-0f.md) |
| `39:BFE5` | [x3-event-14](x3/x3-event-14.md) | [39:BFAB](x3/x3-event-14.md), [39:BFBD](x3/x3-event-14.md), [39:BFD2](x3/x3-event-14.md) |
| `3F:EBA1` | [x3-service-3feb94](x3/x3-service-3feb94.md) | [3F:EAA6](x3/x3-service-3feb94.md), [3F:EABB](x3/x3-service-3feb94.md), [3F:EAE1](x3/x3-service-3feb94.md) |
| `3F:EC02` | [x3-tunnel-rhino](x3/x3-tunnel-rhino.md) | [3F:EA2F](x3/x3-tunnel-rhino.md), [3F:EA48](x3/x3-tunnel-rhino.md), [3F:EA4D](x3/x3-tunnel-rhino.md) |
| `00:A38F` | [x3-service-04b6d0](x3/x3-service-04b6d0.md) | [00:8DC1](x3/x3-service-04b6d0.md), [00:9CB4](x3/x3-service-04b6d0.md) |
| `00:A4FD` | [x3-service-04b6d0](x3/x3-service-04b6d0.md) | [00:8DC9](x3/x3-service-04b6d0.md), [00:9CBC](x3/x3-service-04b6d0.md) |
| `00:A578` | [x3-additional-checkpoints-00](x3/x3-additional-checkpoints-00.md), [x3-stage-route](x3/x3-stage-route.md) | [00:9E29](x3/x3-additional-checkpoints-00.md), [00:A0E2](x3/x3-additional-checkpoints-00.md) |
| `00:B3A8` | [x3-service-00b1dc](x3/x3-service-00b1dc.md) | [00:B2F8](x3/x3-service-00b1dc.md), [00:B312](x3/x3-service-00b1dc.md) |
| `00:B4FF` | [x3-event-11](x3/x3-event-11.md), [x3-event-20](x3/x3-event-20.md) | [39:BF31](x3/x3-event-11.md), [39:C19A](x3/x3-event-20.md) |
| `00:BD90` | [x3-stage-variant](x3/x3-stage-variant.md) | [00:BD51](x3/x3-fortress-boss.md), [00:BD8B](x3/x3-stage-variant.md) |
| `00:BE98` | [x3-fortress-boss](x3/x3-fortress-boss.md), [x3-stage-variant](x3/x3-stage-variant.md) | [00:BD12](x3/x3-fortress-boss.md), [00:BD56](x3/x3-fortress-boss.md) |
| `00:C41D` | [x3-stage-route](x3/x3-stage-route.md) | [00:C30A](x3/x3-stage-route.md), [00:C37D](x3/x3-stage-route.md) |
| `00:C5CE` | [x3-pause-open](x3/x3-pause-open.md) | [00:8DDE](x3/x3-pause-open.md), [00:9CDB](x3/x3-pause-open.md) |
| `00:C7E5` | [x3-pause-open](x3/x3-pause-open.md) | [00:C775](x3/x3-pause-open.md), [00:C791](x3/x3-pause-open.md) |
| `00:DF9D` | [x3-event-0b](x3/x3-event-0b.md), [x3-event-dispatch](x3/x3-event-dispatch.md), [x3-proximity](x3/x3-proximity.md) | [00:DEE6](x3/x3-proximity.md), [00:DF08](x3/x3-proximity.md) |
| `01:872C` | [x3-armor-shield](x3/x3-armor-shield.md) | [01:86F1](x3/x3-armor-shield.md), [01:8707](x3/x3-armor-shield.md) |
| `01:9AA1` | [x3-triad-thunder](x3/x3-triad-thunder.md) | [01:9B45](x3/x3-triad-thunder.md), [01:9B89](x3/x3-triad-thunder.md) |
| `01:9E8A` | [x3-triad-thunder](x3/x3-triad-thunder.md) | [01:9E39](x3/x3-triad-thunder.md), [01:9E76](x3/x3-triad-thunder.md) |
| `01:A5AB` | [x3-service-02df64](x3/x3-service-02df64.md) | [01:A50B](x3/x3-service-02df64.md), [01:B9DF](x3/x3-service-02df64.md) |
| `01:A93A` | [x3-frost-shield](x3/x3-frost-shield.md) | [01:A822](x3/x3-frost-shield.md), [01:A911](x3/x3-frost-shield.md) |
| `01:BF62` | [x3-tornado-fang](x3/x3-tornado-fang.md) | [01:BE87](x3/x3-tornado-fang.md), [01:BEE9](x3/x3-tornado-fang.md) |
| `01:BFC4` | [x3-tornado-fang](x3/x3-tornado-fang.md) | [01:BE8A](x3/x3-tornado-fang.md), [01:BEF8](x3/x3-tornado-fang.md) |
| `01:E037` | [x3-boss-door](x3/x3-boss-door.md) | [00:F4EB](x3/x3-boss-door.md), [00:F50E](x3/x3-boss-door.md) |
| `01:E317` | [x3-service-01e317](x3/x3-service-01e317.md) | [01:E13F](x3/x3-boss-door.md), [01:E18A](x3/x3-boss-door.md) |
| `01:E3DD` | [x3-boss-door](x3/x3-boss-door.md) | [01:E11D](x3/x3-boss-door.md), [01:E1A7](x3/x3-boss-door.md) |
| `02:C643` | [x3-event-1b](x3/x3-event-1b.md), [x3-event-21](x3/x3-event-21.md) | [02:C56C](x3/x3-event-1b.md), [02:C57F](x3/x3-event-1b.md) |
| `02:D812` | [x3-service-02df64](x3/x3-service-02df64.md), [x3-service-04a89d](x3/x3-service-04a89d.md), [x3-vertical-dash](x3/x3-vertical-dash.md) | [04:B867](x3/x3-service-04a89d.md), [39:9C1E](x3/x3-service-02df64.md) |
| `02:D88D` | [x3-event-00](x3/x3-event-00.md), [x3-event-03](x3/x3-event-03.md), [x3-event-0b](x3/x3-event-0b.md), [x3-event-1b](x3/x3-event-1b.md), [x3-event-20](x3/x3-event-20.md), [x3-event-dispatch](x3/x3-event-dispatch.md), [x3-proximity](x3/x3-proximity.md) | [05:A2AB](x3/x3-event-20.md), [39:C0A0](x3/x3-event-1b.md) |
| `02:DB3F` | [x3-service-02df64](x3/x3-service-02df64.md) | [13:E4AC](x3/x3-toxic-seahorse.md), [39:9C0A](x3/x3-service-02df64.md) |
| `02:E0BA` | [x3-boss-victory](x3/x3-boss-victory.md) | [03:CD87](x3/x3-boss-victory.md), [13:E9B7](x3/x3-toxic-seahorse.md) |
| `02:E0E6` | [x3-boss-victory](x3/x3-boss-victory.md) | [03:CD8B](x3/x3-boss-victory.md), [13:E9BB](x3/x3-toxic-seahorse.md) |
| `02:FEEF` | [x3-map-animation](x3/x3-map-animation.md) | [02:FED1](x3/x3-map-animation.md), [02:FEE1](x3/x3-map-animation.md) |
| `03:8063` | [x3-stage-route](x3/x3-stage-route.md) | [00:C23E](x3/x3-stage-route.md), [00:C2CC](x3/x3-stage-route.md) |
| `03:80C8` | [x3-stage-route](x3/x3-stage-route.md) | [00:C436](x3/x3-additional-checkpoints-14.md), [00:C510](x3/x3-additional-checkpoints-14.md) |
| `03:810B` | [x3-stage-route](x3/x3-stage-route.md) | [00:C43A](x3/x3-additional-checkpoints-14.md), [00:C514](x3/x3-additional-checkpoints-14.md) |
| `03:815A` | [x3-stage-route](x3/x3-stage-route.md) | [00:C43E](x3/x3-additional-checkpoints-14.md), [00:C518](x3/x3-additional-checkpoints-14.md) |
| `03:CF94` | [x3-blizzard-buffalo](x3/x3-blizzard-buffalo.md) | [03:CC87](x3/x3-blizzard-buffalo.md), [03:CF8C](x3/x3-blizzard-buffalo.md) |
| `03:D890` | [x3-ride-dock](x3/x3-ride-dock.md) | [03:D918](x3/x3-ride-dock.md), [03:D934](x3/x3-ride-dock.md) |
| `03:DB5E` | [x3-ride-dock](x3/x3-ride-dock.md) | [03:D829](x3/x3-ride-dock.md), [03:D92A](x3/x3-ride-dock.md) |
| `04:84DA` | [x3-air-dash](x3/x3-air-dash.md) | [04:84A7](x3/x3-air-dash.md), [04:84B3](x3/x3-air-dash.md) |
| `04:8951` | [x3-wall-contact](x3/x3-wall-contact.md) | [04:889E](x3/x3-wall-contact.md), [04:88C6](x3/x3-wall-contact.md) |
| `04:9CDC` | [x3-z-saber](x3/x3-z-saber.md) | [04:955A](x3/x3-z-saber.md), [04:9C03](x3/x3-z-saber.md) |
| `04:A402` | [x3-service-04a407](x3/x3-service-04a407.md) | [04:A377](x3/x3-hyper-charge.md), [04:A37F](x3/x3-hyper-charge.md) |
| `04:A4C5` | [x3-service-04a407](x3/x3-service-04a407.md) | [04:A438](x3/x3-service-04a407.md), [04:A447](x3/x3-service-04a407.md) |
| `04:A4CA` | [x3-hyper-charge](x3/x3-hyper-charge.md) | [04:A37A](x3/x3-hyper-charge.md), [04:A450](x3/x3-hyper-charge.md) |
| `04:A6F5` | [x3-service-04a6fe](x3/x3-service-04a6fe.md) | [04:8608](x3/x3-service-04a6fe.md), [04:8B72](x3/x3-service-04a6fe.md) |
| `04:A7A1` | [x3-air-dash](x3/x3-air-dash.md) | [04:A932](x3/x3-vertical-dash.md), [04:A9DA](x3/x3-vertical-dash.md) |
| `04:A7BC` | [x3-vertical-dash](x3/x3-vertical-dash.md) | [04:A935](x3/x3-vertical-dash.md), [04:A9DD](x3/x3-vertical-dash.md) |
| `04:A881` | [x3-z-saber](x3/x3-z-saber.md) | [04:9B89](x3/x3-z-saber.md), [04:AF07](x3/x3-z-saber.md) |
| `04:A896` | [x3-z-saber](x3/x3-z-saber.md) | [04:9542](x3/x3-z-saber.md), [04:AF0F](x3/x3-z-saber.md) |
| `04:A95B` | [x3-vertical-dash](x3/x3-vertical-dash.md) | [04:A920](x3/x3-vertical-dash.md), [04:A9CB](x3/x3-vertical-dash.md) |
| `04:AD88` | [x3-service-04ad76](x3/x3-service-04ad76.md) | [04:9C6C](x3/x3-service-04ad76.md), [04:9CC8](x3/x3-service-04ad76.md) |
| `04:AD9C` | [x3-service-04b6d6](x3/x3-service-04b6d6.md), [x3-z-saber](x3/x3-z-saber.md) | [04:9CF2](x3/x3-z-saber.md), [04:AEF6](x3/x3-z-saber.md) |
| `04:ADAC` | [x3-service-04ad76](x3/x3-service-04ad76.md) | [04:ACC1](x3/x3-service-04ad76.md), [04:AD3B](x3/x3-service-04ad76.md) |
| `04:B540` | [x3-air-dash](x3/x3-air-dash.md) | [04:84C9](x3/x3-air-dash.md), [04:859C](x3/x3-air-dash.md) |
| `04:B563` | [x3-air-dash](x3/x3-air-dash.md) | [04:8A99](x3/x3-service-04a6fe.md), [04:8B13](x3/x3-air-dash.md) |
| `04:B829` | [x3-service-04a32f](x3/x3-service-04a32f.md) | [04:A386](x3/x3-service-04a32f.md), [04:A459](x3/x3-service-04a407.md) |
| `04:BC95` | [x3-service-04bca2](x3/x3-service-04bca2.md) | [03:AD58](x3/x3-service-04bca2.md), [03:AD68](x3/x3-service-04bca2.md) |
| `04:BFAE` | [x3-ride-dock](x3/x3-ride-dock.md) | [03:D725](x3/x3-ride-dock.md), [07:F828](x3/x3-event-20.md) |
| `04:C1E5` | [x3-service-04c0f7](x3/x3-service-04c0f7.md), [x3-terrain-motion](x3/x3-terrain-motion.md) | [04:C10E](x3/x3-checkpoint-loader.md), [04:C954](x3/x3-terrain-motion.md) |
| `04:C5EB` | [x3-terrain-motion](x3/x3-terrain-motion.md) | [04:C92A](x3/x3-terrain-motion.md), [04:C938](x3/x3-terrain-motion.md) |
| `04:C9E3` | [x3-player-states](x3/x3-player-states.md) | [04:832D](x3/x3-player-states.md), [04:A98B](x3/x3-vertical-dash.md) |
| `04:CAD9` | [x3-player-states](x3/x3-player-states.md) | [04:CB01](x3/x3-player-states.md), [04:CB19](x3/x3-player-states.md) |
| `04:CAFB` | [x3-player-states](x3/x3-player-states.md) | [04:8008](x3/x3-boss-victory.md), [04:AF8E](x3/x3-player-states.md) |
| `04:CE3C` | [x3-armor-shield](x3/x3-armor-shield.md) | [04:CDE0](x3/x3-armor-shield.md), [04:D08C](x3/x3-armor-shield.md) |
| `04:D19E` | [x3-boss-door](x3/x3-boss-door.md) | [01:E186](x3/x3-boss-door.md), [01:EC82](x3/x3-additional-checkpoints-12.md) |
| `04:D4C9` | [x3-service-04d4c9](x3/x3-service-04d4c9.md) | [01:E12D](x3/x3-boss-door.md), [03:D7A1](x3/x3-ride-dock.md) |
| `04:D599` | [x3-service-04d5a2](x3/x3-service-04d5a2.md) | [05:9113](x3/x3-service-04d5a2.md), [05:9C99](x3/x3-service-04d5a2.md) |
| `04:DBA6` | [x3-life-cycle](x3/x3-life-cycle.md), [x3-service-04b645](x3/x3-service-04b645.md) | [00:9B7C](x3/x3-additional-checkpoints-14.md), [04:80C5](x3/x3-service-04b645.md) |
| `04:E366` | [x3-event-1e](x3/x3-event-1e.md) | [04:E1FD](x3/x3-event-1e.md), [04:E316](x3/x3-event-1e.md) |
| `07:BAC5` | [x3-event-0c](x3/x3-event-0c.md) | [07:BA1B](x3/x3-event-0c.md), [07:BA9F](x3/x3-event-0c.md) |
| `07:F803` | [x3-event-20](x3/x3-event-20.md) | [07:F7D6](x3/x3-event-20.md), [07:F7E0](x3/x3-event-20.md) |
| `07:F821` | [x3-event-20](x3/x3-event-20.md) | [07:F7D3](x3/x3-event-20.md), [07:F7DD](x3/x3-event-20.md) |
| `07:F82E` | [x3-event-20](x3/x3-event-20.md) | [07:F7D9](x3/x3-event-20.md), [07:F7E3](x3/x3-event-20.md) |
| `13:C4F3` | [x3-capsule](x3/x3-capsule.md) | [13:C34A](x3/x3-capsule.md), [13:C3BA](x3/x3-capsule.md) |
| `13:E91A` | [x3-toxic-seahorse](x3/x3-toxic-seahorse.md) | [13:E629](x3/x3-toxic-seahorse.md), [13:E89C](x3/x3-toxic-seahorse.md) |
| `13:F7FC` | [x3-service-02e016](x3/x3-service-02e016.md) | [3F:E9DC](x3/x3-service-3feb94.md), [3F:EAAA](x3/x3-service-3feb94.md) |
| `13:F949` | [x3-gravity-beetle](x3/x3-gravity-beetle.md) | [13:F8B1](x3/x3-gravity-beetle.md), [13:F8EC](x3/x3-gravity-beetle.md) |
| `39:A160` | [x3-blast-hornet](x3/x3-blast-hornet.md) | [39:9EA4](x3/x3-blast-hornet.md), [39:A03A](x3/x3-blast-hornet.md) |
| `39:A299` | [x3-blast-hornet](x3/x3-blast-hornet.md) | [39:9FDE](x3/x3-blast-hornet.md), [39:9FE7](x3/x3-blast-hornet.md) |
| `39:B84F` | [x3-event-07](x3/x3-event-07.md) | [39:B847](x3/x3-event-07.md), [39:BAAE](x3/x3-event-07.md) |
| `39:B89F` | [x3-event-07](x3/x3-event-07.md) | [39:B7E1](x3/x3-event-07.md), [39:B871](x3/x3-event-07.md) |
| `39:BA6D` | [x3-event-07](x3/x3-event-07.md) | [39:B9DF](x3/x3-event-07.md), [39:B9FD](x3/x3-event-07.md) |
| `39:BB9F` | [x3-event-0e](x3/x3-event-0e.md) | [39:BBC1](x3/x3-event-0e.md), [39:BC5C](x3/x3-event-0e.md) |
| `39:BBE0` | [x3-event-0e](x3/x3-event-0e.md) | [39:BBD4](x3/x3-event-0e.md), [39:BBFB](x3/x3-event-0e.md) |
| `3A:FA94` | [x3-event-21](x3/x3-event-21.md), [x3-fortress-boss](x3/x3-fortress-boss.md) | [3A:FA6B](x3/x3-event-21.md), [3A:FA70](x3/x3-event-21.md) |
| `3F:E393` | [x3-boss-victory](x3/x3-boss-victory.md) | [3F:E1DE](x3/x3-boss-victory.md), [3F:E227](x3/x3-boss-victory.md) |
| `3F:E838` | [x3-service-3feb94](x3/x3-service-3feb94.md) | [3F:E7F5](x3/x3-service-3feb94.md), [3F:E7FB](x3/x3-service-3feb94.md) |
| `3F:EB66` | [x3-service-3feb94](x3/x3-service-3feb94.md) | [3F:E923](x3/x3-tunnel-rhino.md), [3F:E9D9](x3/x3-service-3feb94.md) |
| `3F:EC48` | [x3-tunnel-rhino](x3/x3-tunnel-rhino.md) | [3F:EC0A](x3/x3-tunnel-rhino.md), [3F:EC22](x3/x3-tunnel-rhino.md) |
| `7E:2043` | [x3-service-7e2043](x3/x3-service-7e2043.md) | [08:830B](x3/x3-interrupts.md), [08:833F](x3/x3-interrupts.md) |
| `7E:219D` | [x3-service-7e219d](x3/x3-service-7e219d.md) | [08:830E](x3/x3-interrupts.md), [08:8342](x3/x3-interrupts.md) |
| `00:80C1` | [x3-boot-scheduler](x3/x3-boot-scheduler.md) | [00:8012](x3/x3-boot-scheduler.md) |
| `00:857D` | [x3-service-01802b](x3/x3-service-01802b.md) | [00:8572](x3/x3-service-01802b.md) |
| `00:8590` | [x3-boot-scheduler](x3/x3-boot-scheduler.md) | [00:80B0](x3/x3-boot-scheduler.md) |
| `00:873B` | [x3-service-00872f](x3/x3-service-00872f.md) | [00:8736](x3/x3-service-00872f.md) |
| `00:879E` | [x3-service-00872f](x3/x3-service-00872f.md) | [00:874F](x3/x3-service-00872f.md) |
| `00:885C` | [x3-additional-checkpoints-00](x3/x3-additional-checkpoints-00.md) | [00:83B6](x3/x3-additional-checkpoints-00.md) |
| `00:9115` | [x3-additional-checkpoints-00](x3/x3-additional-checkpoints-00.md) | [00:890E](x3/x3-additional-checkpoints-00.md) |
| `00:9A85` | [x3-stage-route](x3/x3-stage-route.md) | [00:A175](x3/x3-additional-checkpoints-00.md) |
| `00:9C99` | [x3-additional-checkpoints-12](x3/x3-additional-checkpoints-12.md), [x3-boss-victory](x3/x3-boss-victory.md) | [00:9C3D](x3/x3-additional-checkpoints-12.md) |
| `00:9E36` | [x3-additional-checkpoints-00](x3/x3-additional-checkpoints-00.md), [x3-stage-route](x3/x3-stage-route.md) | [00:9DDF](x3/x3-additional-checkpoints-00.md) |
| `00:A1D0` | [x3-additional-checkpoints-00](x3/x3-additional-checkpoints-00.md), [x3-additional-checkpoints-12](x3/x3-additional-checkpoints-12.md), [x3-additional-checkpoints-14](x3/x3-additional-checkpoints-14.md), [x3-checkpoint-loader](x3/x3-checkpoint-loader.md) | [00:9F93](x3/x3-additional-checkpoints-12.md) |
| `00:A3EE` | [x3-service-04b6d0](x3/x3-service-04b6d0.md) | [00:A528](x3/x3-service-04b6d0.md) |
| `00:A58E` | [x3-additional-checkpoints-12](x3/x3-additional-checkpoints-12.md), [x3-stage-route](x3/x3-stage-route.md) | [00:9E0F](x3/x3-additional-checkpoints-12.md) |
| `00:AB85` | [x3-additional-checkpoints-00](x3/x3-additional-checkpoints-00.md) | [00:A178](x3/x3-additional-checkpoints-00.md) |
| `00:B11D` | [x3-additional-checkpoints-00](x3/x3-additional-checkpoints-00.md) | [00:ADCC](x3/x3-additional-checkpoints-00.md) |
| `00:B1E0` | [x3-service-00b1dc](x3/x3-service-00b1dc.md) | [00:B1DC](x3/x3-service-00b1dc.md) |
| `00:B2DB` | [x3-service-00b1dc](x3/x3-service-00b1dc.md) | [00:B247](x3/x3-service-00b1dc.md) |
| `00:B315` | [x3-service-00b1dc](x3/x3-service-00b1dc.md) | [00:B395](x3/x3-service-00b1dc.md) |
| `00:B503` | [x3-event-11](x3/x3-event-11.md), [x3-event-20](x3/x3-event-20.md) | [00:B4FF](x3/x3-event-11.md) |
| `00:B5A9` | [x3-event-03](x3/x3-event-03.md), [x3-event-05](x3/x3-event-05.md), [x3-event-09](x3/x3-event-09.md), [x3-event-1e](x3/x3-event-1e.md) | [00:B5A5](x3/x3-event-03.md) |
| `00:B5EE` | [x3-event-03](x3/x3-event-03.md), [x3-event-05](x3/x3-event-05.md), [x3-event-09](x3/x3-event-09.md), [x3-event-1e](x3/x3-event-1e.md) | [00:B66D](x3/x3-event-03.md) |
| `00:BB70` | [x3-service-01e317](x3/x3-service-01e317.md) | [00:BB6C](x3/x3-service-01e317.md) |
| `00:BC60` | [x3-service-01e317](x3/x3-service-01e317.md) | [00:BBAA](x3/x3-service-01e317.md) |
| `00:BC9E` | [x3-service-01e317](x3/x3-service-01e317.md) | [00:BB79](x3/x3-service-01e317.md) |
| `00:BD0C` | [x3-fortress-boss](x3/x3-fortress-boss.md), [x3-stage-variant](x3/x3-stage-variant.md) | [00:A277](x3/x3-checkpoint-loader.md) |
| `00:BE3B` | [x3-stage-variant](x3/x3-stage-variant.md) | [00:BD92](x3/x3-stage-variant.md) |
| `00:BE81` | [x3-stage-variant](x3/x3-stage-variant.md) | [00:BD0F](x3/x3-fortress-boss.md) |
| `00:BECE` | [x3-stage-route](x3/x3-stage-route.md) | [00:9A72](x3/x3-stage-route.md) |
| `00:C203` | [x3-additional-checkpoints-14](x3/x3-additional-checkpoints-14.md), [x3-stage-route](x3/x3-stage-route.md) | [00:9A3D](x3/x3-additional-checkpoints-14.md) |
| `00:C5BC` | [x3-pause-open](x3/x3-pause-open.md) | [00:A36C](x3/x3-pause-open.md) |
| `00:C72B` | [x3-pause-open](x3/x3-pause-open.md) | [00:C6D9](x3/x3-pause-open.md) |
| `00:CEAC` | [x3-pause-open](x3/x3-pause-open.md), [x3-sub-tanks](x3/x3-sub-tanks.md) | [00:C92F](x3/x3-pause-open.md) |
| `00:CEF4` | [x3-pause-open](x3/x3-pause-open.md) | [00:C6F3](x3/x3-pause-open.md) |
| `00:D632` | [x3-pause-open](x3/x3-pause-open.md) | [00:CB64](x3/x3-pause-open.md) |
| `00:D8BF` | [x3-boot-scheduler](x3/x3-boot-scheduler.md) | [00:8016](x3/x3-boot-scheduler.md) |
| `00:DAF0` | [x3-boss-door](x3/x3-boss-door.md), [x3-life-cycle](x3/x3-life-cycle.md) | [00:DAAC](x3/x3-boss-door.md) |
| `00:DAFA` | [x3-boss-door](x3/x3-boss-door.md), [x3-life-cycle](x3/x3-life-cycle.md) | [00:DAD0](x3/x3-boss-door.md) |
| `00:DB2C` | [x3-service-04b497](x3/x3-service-04b497.md), [x3-service-04d757](x3/x3-service-04d757.md) | [00:DA1B](x3/x3-event-dispatch.md) |
| `00:DBEF` | [x3-buster-hit](x3/x3-buster-hit.md), [x3-service-04d757](x3/x3-service-04d757.md), [x3-triad-thunder](x3/x3-triad-thunder.md) | [00:DBAB](x3/x3-buster-hit.md) |
| `00:DC4C` | [x3-armor-shield](x3/x3-armor-shield.md) | [00:DC31](x3/x3-armor-shield.md) |
| `00:DCC0` | [x3-blast-hornet](x3/x3-blast-hornet.md), [x3-event-20](x3/x3-event-20.md), [x3-stage-route](x3/x3-stage-route.md) | [00:BEDA](x3/x3-stage-route.md) |
| `00:DD75` | [x3-additional-checkpoints-14](x3/x3-additional-checkpoints-14.md), [x3-event-20](x3/x3-event-20.md), [x3-event-21](x3/x3-event-21.md), [x3-proximity](x3/x3-proximity.md) | [00:A2EF](x3/x3-additional-checkpoints-14.md) |
| `00:DED3` | [x3-proximity](x3/x3-proximity.md) | [00:DEC0](x3/x3-event-dispatch.md) |
| `00:DFC6` | [x3-camera-scroll](x3/x3-camera-scroll.md), [x3-service-04d5a2](x3/x3-service-04d5a2.md) | [00:A083](x3/x3-additional-checkpoints-12.md) |
| `00:E04A` | [x3-camera-scroll](x3/x3-camera-scroll.md) | [00:E044](x3/x3-camera-scroll.md) |
| `00:E069` | [x3-camera-scroll](x3/x3-camera-scroll.md) | [00:E041](x3/x3-camera-scroll.md) |
| `00:E088` | [x3-camera-scroll](x3/x3-camera-scroll.md) | [00:E03E](x3/x3-camera-scroll.md) |
| `00:E0A7` | [x3-camera-scroll](x3/x3-camera-scroll.md) | [00:E03B](x3/x3-camera-scroll.md) |
| `00:E0C6` | [x3-camera-scroll](x3/x3-camera-scroll.md), [x3-event-04](x3/x3-event-04.md), [x3-event-20](x3/x3-event-20.md) | [00:A086](x3/x3-additional-checkpoints-12.md) |
| `00:E28E` | [x3-event-1f](x3/x3-event-1f.md) | [00:E115](x3/x3-event-1f.md) |
| `00:E298` | [x3-event-1f](x3/x3-event-1f.md) | [00:E112](x3/x3-event-1f.md) |
| `00:E2A2` | [x3-camera-scroll](x3/x3-camera-scroll.md) | [00:E047](x3/x3-camera-scroll.md) |
| `00:E317` | [x3-camera-scroll](x3/x3-camera-scroll.md), [x3-service-04d5a2](x3/x3-service-04d5a2.md) | [00:DFDA](x3/x3-camera-scroll.md) |
| `00:E348` | [x3-camera-scroll](x3/x3-camera-scroll.md), [x3-service-04d5a2](x3/x3-service-04d5a2.md) | [00:DFE4](x3/x3-camera-scroll.md) |
| `00:E379` | [x3-camera-scroll](x3/x3-camera-scroll.md) | [00:DFE7](x3/x3-camera-scroll.md) |
| `00:E552` | [x3-additional-checkpoints-00](x3/x3-additional-checkpoints-00.md), [x3-additional-checkpoints-14](x3/x3-additional-checkpoints-14.md), [x3-checkpoint-loader](x3/x3-checkpoint-loader.md) | [00:A282](x3/x3-additional-checkpoints-00.md) |
| `00:E5EC` | [x3-additional-checkpoints-00](x3/x3-additional-checkpoints-00.md), [x3-checkpoint-loader](x3/x3-checkpoint-loader.md) | [04:9241](x3/x3-additional-checkpoints-00.md) |
| `01:827C` | [x3-checkpoint-loader](x3/x3-checkpoint-loader.md) | [00:E5C6](x3/x3-checkpoint-loader.md) |
| `01:8280` | [x3-checkpoint-loader](x3/x3-checkpoint-loader.md) | [01:827C](x3/x3-checkpoint-loader.md) |
| `01:8671` | [x3-armor-shield](x3/x3-armor-shield.md) | [00:F8C9](x3/x3-armor-shield.md) |
| `01:8721` | [x3-armor-shield](x3/x3-armor-shield.md) | [01:86C2](x3/x3-armor-shield.md) |
| `01:88D2` | [x3-buster-hit](x3/x3-buster-hit.md) | [00:F7F4](x3/x3-buster-hit.md) |
| `01:8B6B` | [x3-buster-hit](x3/x3-buster-hit.md) | [01:88E2](x3/x3-buster-hit.md) |
| `01:8C7C` | [x3-service-018ca4](x3/x3-service-018ca4.md) | [01:B7E3](x3/x3-service-018ca4.md) |
| `01:9C53` | [x3-service-018ca4](x3/x3-service-018ca4.md) | [01:9B77](x3/x3-service-018ca4.md) |
| `01:9CD3` | [x3-triad-thunder](x3/x3-triad-thunder.md) | [80:F87B](x3/x3-triad-thunder.md) |
| `01:9DA4` | [x3-triad-thunder](x3/x3-triad-thunder.md) | [01:9ECE](x3/x3-triad-thunder.md) |
| `01:9E4E` | [x3-triad-thunder](x3/x3-triad-thunder.md) | [01:9DA1](x3/x3-triad-thunder.md) |
| `01:9F08` | [x3-service-018ca4](x3/x3-service-018ca4.md) | [01:9EFA](x3/x3-service-018ca4.md) |
| `01:A0C2` | [x3-service-018ca4](x3/x3-service-018ca4.md) | [01:A06E](x3/x3-service-018ca4.md) |
| `01:A672` | [x3-frost-shield](x3/x3-frost-shield.md), [x3-service-04d757](x3/x3-service-04d757.md) | [00:F835](x3/x3-service-04d757.md) |
| `01:BAC8` | [x3-service-04d757](x3/x3-service-04d757.md) | [00:F862](x3/x3-service-04d757.md) |
| `01:BFFE` | [x3-tornado-fang](x3/x3-tornado-fang.md) | [01:BFE0](x3/x3-tornado-fang.md) |
| `01:C030` | [x3-tornado-fang](x3/x3-tornado-fang.md) | [01:BEFB](x3/x3-tornado-fang.md) |
| `01:D69E` | [x3-life-cycle](x3/x3-life-cycle.md), [x3-sub-tanks](x3/x3-sub-tanks.md) | [01:D80D](x3/x3-sub-tanks.md) |
| `01:D6BD` | [x3-sub-tanks](x3/x3-sub-tanks.md) | [00:F4D7](x3/x3-sub-tanks.md) |
| `01:D933` | [x3-life-cycle](x3/x3-life-cycle.md) | [00:F4DC](x3/x3-life-cycle.md) |
| `01:DAD2` | [x3-sub-tanks](x3/x3-sub-tanks.md) | [00:F4E1](x3/x3-sub-tanks.md) |
| `01:E269` | [x3-service-01e317](x3/x3-service-01e317.md) | [01:E21F](x3/x3-boss-door.md) |
| `01:E83D` | [x3-life-cycle](x3/x3-life-cycle.md) | [00:F4FF](x3/x3-life-cycle.md) |
| `01:EBB8` | [x3-additional-checkpoints-12](x3/x3-additional-checkpoints-12.md) | [00:F504](x3/x3-additional-checkpoints-12.md) |
| `01:EBBC` | [x3-additional-checkpoints-12](x3/x3-additional-checkpoints-12.md), [x3-doppler-route](x3/x3-doppler-route.md) | [01:ECF0](x3/x3-doppler-route.md) |
| `01:F0E6` | [x3-doppler-route](x3/x3-doppler-route.md) | [01:EBD4](x3/x3-doppler-route.md) |
| `01:F4DE` | [x3-service-04d757](x3/x3-service-04d757.md) | [00:F5DC](x3/x3-service-04d757.md) |
| `01:F5BC` | [x3-service-04b497](x3/x3-service-04b497.md) | [80:F5E6](x3/x3-service-04b497.md) |
| `01:FE64` | [x3-event-01](x3/x3-event-01.md) | [80:F71A](x3/x3-event-01.md) |
| `01:FEC9` | [x3-event-01](x3/x3-event-01.md) | [01:FEC5](x3/x3-event-01.md) |
| `02:C400` | [x3-event-1b](x3/x3-event-1b.md), [x3-service-04be4f](x3/x3-service-04be4f.md) | [39:C093](x3/x3-event-1b.md) |
| `02:C467` | [x3-event-1b](x3/x3-event-1b.md), [x3-event-21](x3/x3-event-21.md), [x3-fortress-boss](x3/x3-fortress-boss.md), [x3-service-04be4f](x3/x3-service-04be4f.md) | [02:C4E8](x3/x3-event-1b.md) |
| `02:C4EB` | [x3-event-1b](x3/x3-event-1b.md), [x3-event-21](x3/x3-event-21.md), [x3-fortress-boss](x3/x3-fortress-boss.md), [x3-service-04be4f](x3/x3-service-04be4f.md) | [02:C44B](x3/x3-event-1b.md) |
| `02:C4EF` | [x3-event-1b](x3/x3-event-1b.md), [x3-event-21](x3/x3-event-21.md), [x3-service-04be4f](x3/x3-service-04be4f.md) | [02:C4C8](x3/x3-event-1b.md) |
| `02:C509` | [x3-event-1b](x3/x3-event-1b.md), [x3-event-21](x3/x3-event-21.md), [x3-service-04be4f](x3/x3-service-04be4f.md) | [02:C4EF](x3/x3-event-1b.md) |
| `02:C55A` | [x3-event-1b](x3/x3-event-1b.md), [x3-event-21](x3/x3-event-21.md) | [02:C4E5](x3/x3-event-1b.md) |
| `02:C5E9` | [x3-event-21](x3/x3-event-21.md) | [02:C567](x3/x3-event-1b.md) |
| `02:C6F4` | [x3-event-21](x3/x3-event-21.md) | [02:C6AD](x3/x3-event-21.md) |
| `02:C719` | [x3-event-1b](x3/x3-event-1b.md), [x3-event-21](x3/x3-event-21.md) | [02:C505](x3/x3-event-1b.md) |
| `02:D719` | [x3-service-04b871](x3/x3-service-04b871.md) | [01:892A](x3/x3-buster-hit.md) |
| `02:D832` | [x3-event-00](x3/x3-event-00.md), [x3-event-03](x3/x3-event-03.md), [x3-event-0b](x3/x3-event-0b.md), [x3-event-dispatch](x3/x3-event-dispatch.md), [x3-proximity](x3/x3-proximity.md) | [80:DF3B](x3/x3-event-00.md) |
| `02:D873` | [x3-armor-shield](x3/x3-armor-shield.md) | [04:8820](x3/x3-armor-shield.md) |
| `02:DA99` | [x3-neon-tiger](x3/x3-neon-tiger.md) | [13:E1DC](x3/x3-neon-tiger.md) |
| `02:DAB8` | [x3-neon-tiger](x3/x3-neon-tiger.md) | [13:E1E4](x3/x3-neon-tiger.md) |
| `02:DB97` | [x3-service-02df64](x3/x3-service-02df64.md) | [02:DD19](x3/x3-service-02df64.md) |
| `02:DCCE` | [x3-service-02df64](x3/x3-service-02df64.md) | [02:DD1C](x3/x3-service-02df64.md) |
| `02:DDD3` | [x3-service-02df64](x3/x3-service-02df64.md) | [02:DD14](x3/x3-service-02df64.md) |
| `02:DF8A` | [x3-service-03cde0](x3/x3-service-03cde0.md) | [03:CE03](x3/x3-service-03cde0.md) |
| `02:E01F` | [x3-service-02e016](x3/x3-service-02e016.md) | [02:E0A2](x3/x3-service-02e016.md) |
| `02:E09D` | [x3-service-02e016](x3/x3-service-02e016.md) | [02:E02E](x3/x3-service-02e016.md) |
| `02:E17F` | [x3-event-20](x3/x3-event-20.md), [x3-ride-dock](x3/x3-ride-dock.md) | [03:D715](x3/x3-ride-dock.md) |
| `02:E219` | [x3-service-02e016](x3/x3-service-02e016.md) | [02:E20B](x3/x3-service-02e016.md) |
| `02:E232` | [x3-service-02e016](x3/x3-service-02e016.md) | [02:E215](x3/x3-service-02e016.md) |
| `02:F263` | [x3-service-03cde0](x3/x3-service-03cde0.md) | [00:F5FF](x3/x3-service-03cde0.md) |
| `02:FE6C` | [x3-map-animation](x3/x3-map-animation.md) | [00:F6A4](x3/x3-map-animation.md) |
| `03:8000` | [x3-stage-route](x3/x3-stage-route.md) | [00:C44A](x3/x3-additional-checkpoints-14.md) |
| `03:A822` | [x3-additional-checkpoints-00](x3/x3-additional-checkpoints-00.md) | [80:DA7A](x3/x3-additional-checkpoints-00.md) |
| `03:BB66` | [x3-service-04bca2](x3/x3-service-04bca2.md) | [03:AD39](x3/x3-service-04bca2.md) |
| `03:C17B` | [x3-event-03](x3/x3-event-03.md) | [80:F724](x3/x3-event-03.md) |
| `03:C3BF` | [x3-event-03](x3/x3-event-03.md) | [03:C2D7](x3/x3-event-03.md) |
| `03:C419` | [x3-event-03](x3/x3-event-03.md) | [03:C300](x3/x3-event-03.md) |
| `03:C473` | [x3-event-04](x3/x3-event-04.md) | [80:F729](x3/x3-event-04.md) |
| `03:C4CF` | [x3-event-05](x3/x3-event-05.md) | [80:F72E](x3/x3-event-05.md) |
| `03:C56D` | [x3-event-05](x3/x3-event-05.md) | [03:C568](x3/x3-event-05.md) |
| `03:C5A5` | [x3-event-09](x3/x3-event-09.md) | [80:F73D](x3/x3-event-09.md) |
| `03:C799` | [x3-event-09](x3/x3-event-09.md) | [03:C662](x3/x3-event-09.md) |
| `03:C7B3` | [x3-event-0c](x3/x3-event-0c.md) | [80:F748](x3/x3-event-0c.md) |
| `03:C837` | [x3-event-0c](x3/x3-event-0c.md) | [03:C7DB](x3/x3-event-0c.md) |
| `03:C861` | [x3-boss-damage](x3/x3-boss-damage.md), [x3-boss-victory](x3/x3-boss-victory.md) | [00:FCA1](x3/x3-boss-victory.md) |
| `03:CA5F` | [x3-boss-damage](x3/x3-boss-damage.md) | [03:CA15](x3/x3-blizzard-buffalo.md) |
| `03:CBA6` | [x3-boss-damage](x3/x3-boss-damage.md) | [03:CD36](x3/x3-boss-damage.md) |
| `03:CD8F` | [x3-boss-victory](x3/x3-boss-victory.md), [x3-service-04d8cf](x3/x3-service-04d8cf.md) | [03:C8AC](x3/x3-additional-checkpoints-12.md) |
| `03:CDB1` | [x3-service-03cde0](x3/x3-service-03cde0.md) | [03:C97D](x3/x3-service-03cde0.md) |
| `03:CF4D` | [x3-blizzard-buffalo](x3/x3-blizzard-buffalo.md) | [03:CC63](x3/x3-blizzard-buffalo.md) |
| `03:CFB4` | [x3-blizzard-buffalo](x3/x3-blizzard-buffalo.md) | [03:CC8A](x3/x3-blizzard-buffalo.md) |
| `03:D5AB` | [x3-additional-checkpoints-12](x3/x3-additional-checkpoints-12.md), [x3-service-04d8cf](x3/x3-service-04d8cf.md) | [03:D08D](x3/x3-additional-checkpoints-12.md) |
| `03:D5F4` | [x3-crush-crawfish](x3/x3-crush-crawfish.md) | [03:D464](x3/x3-crush-crawfish.md) |
| `03:D664` | [x3-crush-crawfish](x3/x3-crush-crawfish.md) | [03:D5FC](x3/x3-crush-crawfish.md) |
| `03:D6B3` | [x3-ride-dock](x3/x3-ride-dock.md) | [00:FBF2](x3/x3-ride-dock.md) |
| `03:DAA8` | [x3-ride-dock](x3/x3-ride-dock.md) | [03:D94F](x3/x3-ride-dock.md) |
| `03:DAB2` | [x3-ride-dock](x3/x3-ride-dock.md) | [03:D70D](x3/x3-ride-dock.md) |
| `03:DBC5` | [x3-ride-dock](x3/x3-ride-dock.md) | [03:D78E](x3/x3-ride-dock.md) |
| `03:DD76` | [x3-event-00](x3/x3-event-00.md) | [80:F715](x3/x3-event-00.md) |
| `03:DDF3` | [x3-event-00](x3/x3-event-00.md) | [03:DD80](x3/x3-event-00.md) |
| `03:F95C` | [x3-event-06](x3/x3-event-06.md) | [80:F733](x3/x3-event-06.md) |
| `03:F9AD` | [x3-event-06](x3/x3-event-06.md) | [03:F9A9](x3/x3-event-06.md) |
| `03:FA34` | [x3-event-06](x3/x3-event-06.md) | [03:F984](x3/x3-event-06.md) |
| `04:8000` | [x3-boss-door](x3/x3-boss-door.md), [x3-boss-victory](x3/x3-boss-victory.md), [x3-player-states](x3/x3-player-states.md), [x3-service-04b497](x3/x3-service-04b497.md) | [00:D98B](x3/x3-boss-door.md) |
| `04:83E3` | [x3-player-states](x3/x3-player-states.md) | [04:860B](x3/x3-service-04a6fe.md) |
| `04:845C` | [x3-air-dash](x3/x3-air-dash.md) | [04:841F](x3/x3-player-states.md) |
| `04:85B8` | [x3-service-04a6fe](x3/x3-service-04a6fe.md) | [04:8520](x3/x3-air-dash.md) |
| `04:92E8` | [x3-service-04a89d](x3/x3-service-04a89d.md) | [04:9335](x3/x3-service-04a89d.md) |
| `04:9CA6` | [x3-service-04ad76](x3/x3-service-04ad76.md) | [04:9AFA](x3/x3-service-04ad76.md) |
| `04:9F51` | [x3-service-04a407](x3/x3-service-04a407.md), [x3-service-04a89d](x3/x3-service-04a89d.md) | [04:9F49](x3/x3-service-04a89d.md) |
| `04:A55A` | [x3-hyper-charge](x3/x3-hyper-charge.md) | [04:A52F](x3/x3-hyper-charge.md) |
| `04:A600` | [x3-z-saber](x3/x3-z-saber.md) | [04:8248](x3/x3-boss-door.md) |
| `04:A6D4` | [x3-boss-door](x3/x3-boss-door.md), [x3-player-states](x3/x3-player-states.md) | [04:8217](x3/x3-boss-door.md) |
| `04:A767` | [x3-service-04a6fe](x3/x3-service-04a6fe.md) | [04:851D](x3/x3-air-dash.md) |
| `04:A7A8` | [x3-vertical-dash](x3/x3-vertical-dash.md) | [04:8A9E](x3/x3-service-04a6fe.md) |
| `04:A7AF` | [x3-air-dash](x3/x3-air-dash.md) | [04:8B18](x3/x3-air-dash.md) |
| `04:A7C3` | [x3-vertical-dash](x3/x3-vertical-dash.md) | [04:8C48](x3/x3-vertical-dash.md) |
| `04:A855` | [x3-boss-victory](x3/x3-boss-victory.md) | [04:9E9A](x3/x3-boss-victory.md) |
| `04:A86C` | [x3-boss-victory](x3/x3-boss-victory.md) | [04:81E1](x3/x3-boss-door.md) |
| `04:A8AC` | [x3-service-04a89d](x3/x3-service-04a89d.md) | [04:9FDA](x3/x3-service-04a89d.md) |
| `04:A8B3` | [x3-service-04a89d](x3/x3-service-04a89d.md) | [04:835C](x3/x3-player-states.md) |
| `04:A8BA` | [x3-service-04a89d](x3/x3-service-04a89d.md) | [04:9F46](x3/x3-service-04a89d.md) |
| `04:A8C8` | [x3-vertical-dash](x3/x3-vertical-dash.md) | [04:820A](x3/x3-player-states.md) |
| `04:A994` | [x3-service-04ca52](x3/x3-service-04ca52.md) | [04:820D](x3/x3-player-states.md) |
| `04:AA46` | [x3-hyper-charge](x3/x3-hyper-charge.md) | [04:8204](x3/x3-hyper-charge.md) |
| `04:AA92` | [x3-hyper-charge](x3/x3-hyper-charge.md) | [04:AB5D](x3/x3-hyper-charge.md) |
| `04:AB61` | [x3-z-saber](x3/x3-z-saber.md) | [04:8207](x3/x3-hyper-charge.md) |
| `04:AEBD` | [x3-z-saber](x3/x3-z-saber.md) | [04:AB64](x3/x3-z-saber.md) |
| `04:AF13` | [x3-service-04b6d6](x3/x3-service-04b6d6.md) | [04:AB67](x3/x3-service-04b6d6.md) |
| `04:AF8E` | [x3-player-states](x3/x3-player-states.md) | [04:8444](x3/x3-player-states.md) |
| `04:B127` | [x3-boss-victory](x3/x3-boss-victory.md) | [04:9E62](x3/x3-boss-victory.md) |
| `04:B513` | [x3-service-04b645](x3/x3-service-04b645.md), [x3-service-04d06f](x3/x3-service-04d06f.md) | [04:89FA](x3/x3-service-04b645.md) |
| `04:B55A` | [x3-vertical-dash](x3/x3-vertical-dash.md) | [04:8C43](x3/x3-vertical-dash.md) |
| `04:B58A` | [x3-checkpoint-loader](x3/x3-checkpoint-loader.md) | [00:DA01](x3/x3-checkpoint-loader.md) |
| `04:B5BB` | [x3-service-04b645](x3/x3-service-04b645.md) | [04:81CD](x3/x3-service-04b645.md) |
| `04:B5FB` | [x3-service-04ca52](x3/x3-service-04ca52.md) | [04:8873](x3/x3-wall-contact.md) |
| `04:B876` | [x3-terrain-motion](x3/x3-terrain-motion.md) | [04:806E](x3/x3-terrain-motion.md) |
| `04:B892` | [x3-terrain-motion](x3/x3-terrain-motion.md) | [04:8071](x3/x3-terrain-motion.md) |
| `04:B8AC` | [x3-terrain-motion](x3/x3-terrain-motion.md) | [04:8074](x3/x3-terrain-motion.md) |
| `04:B8DE` | [x3-terrain-motion](x3/x3-terrain-motion.md) | [04:8077](x3/x3-terrain-motion.md) |
| `04:B90F` | [x3-service-04a63c](x3/x3-service-04a63c.md) | [04:93D6](x3/x3-service-04a63c.md) |
| `04:BC02` | [x3-map-animation](x3/x3-map-animation.md) | [02:FEE6](x3/x3-map-animation.md) |
| `04:BC2D` | [x3-map-animation](x3/x3-map-animation.md) | [02:FEDD](x3/x3-map-animation.md) |
| `04:BEC4` | [x3-service-01e317](x3/x3-service-01e317.md), [x3-service-04be4f](x3/x3-service-04be4f.md) | [04:BEC0](x3/x3-service-01e317.md) |
| `04:BEF7` | [x3-service-04be4f](x3/x3-service-04be4f.md) | [04:BEF3](x3/x3-service-04be4f.md) |
| `04:BF1B` | [x3-event-1b](x3/x3-event-1b.md), [x3-service-04be4f](x3/x3-service-04be4f.md) | [02:C4B3](x3/x3-event-1b.md) |
| `04:BF1F` | [x3-event-1b](x3/x3-event-1b.md), [x3-service-04be4f](x3/x3-service-04be4f.md) | [02:C4B9](x3/x3-event-1b.md) |
| `04:BF23` | [x3-event-1b](x3/x3-event-1b.md), [x3-service-04be4f](x3/x3-service-04be4f.md) | [04:BF1F](x3/x3-event-1b.md) |
| `04:BF72` | [x3-ride-dock](x3/x3-ride-dock.md) | [03:D733](x3/x3-ride-dock.md) |
| `04:BFCF` | [x3-ride-dock](x3/x3-ride-dock.md) | [04:BF9C](x3/x3-ride-dock.md) |
| `04:C0E6` | [x3-service-04c0f7](x3/x3-service-04c0f7.md) | [07:FF12](x3/x3-service-04c0f7.md) |
| `04:C126` | [x3-checkpoint-loader](x3/x3-checkpoint-loader.md), [x3-service-04c0f7](x3/x3-service-04c0f7.md) | [04:C111](x3/x3-checkpoint-loader.md) |
| `04:C97C` | [x3-service-04c0f7](x3/x3-service-04c0f7.md) | [04:C544](x3/x3-service-04c0f7.md) |
| `04:CA64` | [x3-service-04ca52](x3/x3-service-04ca52.md) | [04:CA52](x3/x3-service-04ca52.md) |
| `04:CA71` | [x3-service-04ca52](x3/x3-service-04ca52.md) | [04:CA58](x3/x3-service-04ca52.md) |
| `04:CBBF` | [x3-buster-hit](x3/x3-buster-hit.md), [x3-service-04d8cf](x3/x3-service-04d8cf.md) | [04:CB37](x3/x3-blizzard-buffalo.md) |
| `04:CD6A` | [x3-armor-shield](x3/x3-armor-shield.md), [x3-blizzard-buffalo](x3/x3-blizzard-buffalo.md) | [04:CB56](x3/x3-blizzard-buffalo.md) |
| `04:CEDC` | [x3-buster-hit](x3/x3-buster-hit.md) | [04:CBB0](x3/x3-buster-hit.md) |
| `04:CFA3` | [x3-buster-hit](x3/x3-buster-hit.md) | [04:CF1F](x3/x3-buster-hit.md) |
| `04:D034` | [x3-blizzard-buffalo](x3/x3-blizzard-buffalo.md) | [03:CC5F](x3/x3-blizzard-buffalo.md) |
| `04:D065` | [x3-service-04d06f](x3/x3-service-04d06f.md) | [05:BD2C](x3/x3-service-04d06f.md) |
| `04:D06A` | [x3-service-04d06f](x3/x3-service-04d06f.md) | [00:E30A](x3/x3-camera-scroll.md) |
| `04:D1B9` | [x3-boss-door](x3/x3-boss-door.md) | [01:E1E8](x3/x3-boss-door.md) |
| `04:D24B` | [x3-service-04d4c9](x3/x3-service-04d4c9.md) | [03:D79D](x3/x3-ride-dock.md) |
| `04:D323` | [x3-blast-hornet](x3/x3-blast-hornet.md) | [39:9F6A](x3/x3-blast-hornet.md) |
| `04:D394` | [x3-service-04d4c9](x3/x3-service-04d4c9.md) | [01:E125](x3/x3-boss-door.md) |
| `04:D3B3` | [x3-event-0c](x3/x3-event-0c.md) | [03:C7EE](x3/x3-event-0c.md) |
| `04:D4A3` | [x3-service-04d4c9](x3/x3-service-04d4c9.md) | [01:E129](x3/x3-boss-door.md) |
| `04:D4BF` | [x3-service-04d4c9](x3/x3-service-04d4c9.md) | [13:C208](x3/x3-service-04d4c9.md) |
| `04:D781` | [x3-service-04d757](x3/x3-service-04d757.md) | [04:CFC8](x3/x3-buster-hit.md) |
| `04:DB6F` | [x3-event-0e](x3/x3-event-0e.md) | [39:BBD9](x3/x3-event-0e.md) |
| `04:DC23` | [x3-event-0e](x3/x3-event-0e.md) | [04:DB77](x3/x3-event-0e.md) |
| `04:E1E5` | [x3-event-1e](x3/x3-event-1e.md) | [80:F793](x3/x3-event-1e.md) |
| `05:939E` | [x3-event-20](x3/x3-event-20.md) | [80:FCDD](x3/x3-event-20.md) |
| `05:977F` | [x3-event-20](x3/x3-event-20.md) | [05:974D](x3/x3-event-20.md) |
| `05:9904` | [x3-event-20](x3/x3-event-20.md) | [80:FCE2](x3/x3-event-20.md) |
| `05:9F77` | [x3-event-20](x3/x3-event-20.md) | [80:FCE7](x3/x3-event-20.md) |
| `05:A2A9` | [x3-event-20](x3/x3-event-20.md) | [05:A0C9](x3/x3-event-20.md) |
| `05:A96C` | [x3-doppler-route](x3/x3-doppler-route.md) | [05:A8D8](x3/x3-doppler-route.md) |
| `05:AA06` | [x3-doppler-route](x3/x3-doppler-route.md) | [05:A9AF](x3/x3-doppler-route.md) |
| `05:C7C0` | [x3-capsule](x3/x3-capsule.md) | [05:C79E](x3/x3-capsule.md) |
| `05:C837` | [x3-service-04b6d0](x3/x3-service-04b6d0.md) | [00:FCD3](x3/x3-service-04b6d0.md) |
| `07:979F` | [x3-additional-checkpoints-00](x3/x3-additional-checkpoints-00.md), [x3-stage-route](x3/x3-stage-route.md) | [80:FB1B](x3/x3-additional-checkpoints-00.md) |
| `07:F71E` | [x3-event-20](x3/x3-event-20.md) | [80:FBED](x3/x3-event-20.md) |
| `07:F7B5` | [x3-event-20](x3/x3-event-20.md) | [07:F724](x3/x3-event-20.md) |
| `07:F83D` | [x3-event-20](x3/x3-event-20.md) | [07:F74F](x3/x3-event-20.md) |
| `08:A0D7` | [x3-blast-hornet](x3/x3-blast-hornet.md) | [80:F9DE](x3/x3-blast-hornet.md) |
| `08:A385` | [x3-blast-hornet](x3/x3-blast-hornet.md) | [08:A2F0](x3/x3-blast-hornet.md) |
| `08:A4F1` | [x3-blast-hornet](x3/x3-blast-hornet.md) | [08:A1E7](x3/x3-blast-hornet.md) |
| `08:A539` | [x3-blast-hornet](x3/x3-blast-hornet.md) | [08:A320](x3/x3-blast-hornet.md) |
| `08:A5BE` | [x3-gravity-beetle](x3/x3-gravity-beetle.md) | [80:F9E3](x3/x3-gravity-beetle.md) |
| `08:A762` | [x3-gravity-beetle](x3/x3-gravity-beetle.md) | [08:A6B7](x3/x3-gravity-beetle.md) |
| `08:AA52` | [x3-crush-crawfish](x3/x3-crush-crawfish.md) | [08:A7F3](x3/x3-crush-crawfish.md) |
| `08:AB9B` | [x3-tunnel-rhino](x3/x3-tunnel-rhino.md) | [00:F9F7](x3/x3-tunnel-rhino.md) |
| `08:AE15` | [x3-tunnel-rhino](x3/x3-tunnel-rhino.md) | [08:ABDC](x3/x3-tunnel-rhino.md) |
| `08:AE2A` | [x3-tunnel-rhino](x3/x3-tunnel-rhino.md) | [08:ADE1](x3/x3-tunnel-rhino.md) |
| `13:C000` | [x3-capsule](x3/x3-capsule.md) | [00:FC88](x3/x3-capsule.md) |
| `13:C261` | [x3-capsule](x3/x3-capsule.md) | [13:C22C](x3/x3-capsule.md) |
| `13:E3A2` | [x3-additional-checkpoints-12](x3/x3-additional-checkpoints-12.md), [x3-event-13](x3/x3-event-13.md), [x3-service-04d8cf](x3/x3-service-04d8cf.md) | [13:DCEB](x3/x3-additional-checkpoints-12.md) |
| `13:E401` | [x3-neon-tiger](x3/x3-neon-tiger.md) | [13:E207](x3/x3-neon-tiger.md) |
| `13:E461` | [x3-neon-tiger](x3/x3-neon-tiger.md) | [13:E409](x3/x3-neon-tiger.md) |
| `13:E641` | [x3-service-02df64](x3/x3-service-02df64.md), [x3-service-04d8cf](x3/x3-service-04d8cf.md), [x3-toxic-seahorse](x3/x3-toxic-seahorse.md) | [13:E4C3](x3/x3-toxic-seahorse.md) |
| `13:E699` | [x3-toxic-seahorse](x3/x3-toxic-seahorse.md) | [13:E4C0](x3/x3-toxic-seahorse.md) |
| `13:E9BF` | [x3-additional-checkpoints-12](x3/x3-additional-checkpoints-12.md), [x3-service-04d8cf](x3/x3-service-04d8cf.md), [x3-toxic-seahorse](x3/x3-toxic-seahorse.md) | [13:E4DC](x3/x3-additional-checkpoints-12.md) |
| `13:E9DC` | [x3-toxic-seahorse](x3/x3-toxic-seahorse.md) | [13:E948](x3/x3-toxic-seahorse.md) |
| `13:EA04` | [x3-toxic-seahorse](x3/x3-toxic-seahorse.md) | [13:E8B9](x3/x3-toxic-seahorse.md) |
| `13:F0B6` | [x3-additional-checkpoints-12](x3/x3-additional-checkpoints-12.md), [x3-service-04d8cf](x3/x3-service-04d8cf.md) | [13:EAB0](x3/x3-additional-checkpoints-12.md) |
| `13:F117` | [x3-volt-catfish](x3/x3-volt-catfish.md) | [13:EFA5](x3/x3-volt-catfish.md) |
| `13:F13F` | [x3-volt-catfish](x3/x3-volt-catfish.md) | [13:EFF8](x3/x3-volt-catfish.md) |
| `13:F1F9` | [x3-volt-catfish](x3/x3-volt-catfish.md) | [13:EF62](x3/x3-volt-catfish.md) |
| `13:F20A` | [x3-volt-catfish](x3/x3-volt-catfish.md) | [13:F201](x3/x3-volt-catfish.md) |
| `13:F7B4` | [x3-service-04d8cf](x3/x3-service-04d8cf.md) | [13:F284](x3/x3-additional-checkpoints-12.md) |
| `13:F800` | [x3-service-02e016](x3/x3-service-02e016.md) | [13:F7FC](x3/x3-service-02e016.md) |
| `32:F1E0` | [x3-event-02](x3/x3-event-02.md) | [80:F71F](x3/x3-event-02.md) |
| `39:9BA9` | [x3-blast-hornet](x3/x3-blast-hornet.md), [x3-service-02df64](x3/x3-service-02df64.md) | [80:FCA6](x3/x3-blast-hornet.md) |
| `39:9DF6` | [x3-blast-hornet](x3/x3-blast-hornet.md), [x3-service-02df64](x3/x3-service-02df64.md), [x3-service-04d8cf](x3/x3-service-04d8cf.md) | [39:9C61](x3/x3-service-02df64.md) |
| `39:9E5F` | [x3-blast-hornet](x3/x3-blast-hornet.md) | [39:9C56](x3/x3-service-02df64.md) |
| `39:A143` | [x3-additional-checkpoints-12](x3/x3-additional-checkpoints-12.md), [x3-service-04d8cf](x3/x3-service-04d8cf.md) | [39:9C8A](x3/x3-additional-checkpoints-12.md) |
| `39:A1A1` | [x3-blast-hornet](x3/x3-blast-hornet.md) | [39:A0A1](x3/x3-blast-hornet.md) |
| `39:A1DA` | [x3-blast-hornet](x3/x3-blast-hornet.md) | [39:A017](x3/x3-blast-hornet.md) |
| `39:A211` | [x3-blast-hornet](x3/x3-blast-hornet.md) | [39:A056](x3/x3-blast-hornet.md) |
| `39:B6C4` | [x3-event-07](x3/x3-event-07.md) | [80:F738](x3/x3-event-07.md) |
| `39:B821` | [x3-event-07](x3/x3-event-07.md) | [39:B6E2](x3/x3-event-07.md) |
| `39:B885` | [x3-event-07](x3/x3-event-07.md) | [39:B909](x3/x3-event-07.md) |
| `39:B9D4` | [x3-event-07](x3/x3-event-07.md) | [39:B6C8](x3/x3-event-07.md) |
| `39:BA15` | [x3-event-07](x3/x3-event-07.md) | [39:B811](x3/x3-event-07.md) |
| `39:BA3F` | [x3-event-07](x3/x3-event-07.md) | [39:B80C](x3/x3-event-07.md) |
| `39:BA4D` | [x3-event-07](x3/x3-event-07.md) | [39:B70F](x3/x3-event-07.md) |
| `39:BA84` | [x3-event-07](x3/x3-event-07.md) | [39:B6CB](x3/x3-event-07.md) |
| `39:BACE` | [x3-event-0d](x3/x3-event-0d.md) | [80:F74D](x3/x3-event-0d.md) |
| `39:BB61` | [x3-event-0e](x3/x3-event-0e.md) | [80:F752](x3/x3-event-0e.md) |
| `39:BBBF` | [x3-event-0e](x3/x3-event-0e.md) | [39:BB98](x3/x3-event-0e.md) |
| `39:BBF2` | [x3-event-0e](x3/x3-event-0e.md) | [39:BB9B](x3/x3-event-0e.md) |
| `39:BC7B` | [x3-event-0f](x3/x3-event-0f.md) | [80:F757](x3/x3-event-0f.md) |
| `39:BDE2` | [x3-event-0f](x3/x3-event-0f.md) | [39:BD19](x3/x3-event-0f.md) |
| `39:BDFF` | [x3-event-0f](x3/x3-event-0f.md) | [39:BDDA](x3/x3-event-0f.md) |
| `39:BE17` | [x3-event-0f](x3/x3-event-0f.md) | [39:BD80](x3/x3-event-0f.md) |
| `39:BE25` | [x3-event-0f](x3/x3-event-0f.md) | [39:BE20](x3/x3-event-0f.md) |
| `39:BEFD` | [x3-event-11](x3/x3-event-11.md) | [80:F75C](x3/x3-event-11.md) |
| `39:BF4B` | [x3-event-13](x3/x3-event-13.md) | [80:F761](x3/x3-event-13.md) |
| `39:C073` | [x3-event-1b](x3/x3-event-1b.md) | [80:F784](x3/x3-event-1b.md) |
| `39:C0CB` | [x3-event-20](x3/x3-event-20.md) | [80:F79D](x3/x3-event-20.md) |
| `39:C18D` | [x3-event-20](x3/x3-event-20.md) | [39:C0E7](x3/x3-event-20.md) |
| `39:C1A1` | [x3-event-20](x3/x3-event-20.md) | [39:C0EA](x3/x3-event-20.md) |
| `3A:FA48` | [x3-event-21](x3/x3-event-21.md), [x3-fortress-boss](x3/x3-fortress-boss.md) | [80:F7A2](x3/x3-event-21.md) |
| `3C:A884` | [x3-service-04d5a2](x3/x3-service-04d5a2.md) | [3C:A210](x3/x3-service-04d5a2.md) |
| `3D:F800` | [x3-event-1f](x3/x3-event-1f.md) | [80:F798](x3/x3-event-1f.md) |
| `3D:FF1D` | [x3-additional-checkpoints-14](x3/x3-additional-checkpoints-14.md), [x3-event-0b](x3/x3-event-0b.md) | [80:F743](x3/x3-additional-checkpoints-14.md) |
| `3F:E7EF` | [x3-service-3feb94](x3/x3-service-3feb94.md) | [3F:E7AF](x3/x3-service-3feb94.md) |
| `3F:EB0A` | [x3-additional-checkpoints-12](x3/x3-additional-checkpoints-12.md), [x3-service-04d8cf](x3/x3-service-04d8cf.md) | [3F:E62E](x3/x3-additional-checkpoints-12.md) |
| `3F:EB27` | [x3-tunnel-rhino](x3/x3-tunnel-rhino.md) | [3F:E86C](x3/x3-tunnel-rhino.md) |
| `3F:EB88` | [x3-service-3feb94](x3/x3-service-3feb94.md) | [3F:E7A4](x3/x3-service-04d8cf.md) |
| `3F:EC1A` | [x3-tunnel-rhino](x3/x3-tunnel-rhino.md) | [3F:EA80](x3/x3-tunnel-rhino.md) |
| `7E:2000` | [x3-interrupts](x3/x3-interrupts.md) | [06:8075](x3/x3-boot-scheduler.md) |
| `7E:2236` | [x3-service-7e219d](x3/x3-service-7e219d.md) | [08:81A1](x3/x3-service-7e219d.md) |
| `7E:22E0` | [x3-interrupts](x3/x3-interrupts.md) | [08:8024](x3/x3-interrupts.md) |
| `7E:23C0` | [x3-interrupts](x3/x3-interrupts.md) | [06:8079](x3/x3-boot-scheduler.md) |
| `7E:2409` | [x3-service-01802b](x3/x3-service-01802b.md) | [08:802F](x3/x3-interrupts.md) |
| `7E:244E` | [x3-service-7e219d](x3/x3-service-7e219d.md) | [08:82CC](x3/x3-service-7e219d.md) |
| `7E:25D6` | [x3-service-7e219d](x3/x3-service-7e219d.md) | [08:8236](x3/x3-service-7e219d.md) |
| `7E:25DC` | [x3-interrupts](x3/x3-interrupts.md) | [08:803A](x3/x3-interrupts.md) |
| `80:DAA0` | [x3-boss-door](x3/x3-boss-door.md), [x3-life-cycle](x3/x3-life-cycle.md) | [80:D9C8](x3/x3-blast-hornet.md) |
| `80:DAC2` | [x3-boss-door](x3/x3-boss-door.md), [x3-life-cycle](x3/x3-life-cycle.md) | [80:D9C3](x3/x3-blast-hornet.md) |
| `80:DB5D` | [x3-additional-checkpoints-14](x3/x3-additional-checkpoints-14.md), [x3-event-00](x3/x3-event-00.md), [x3-event-03](x3/x3-event-03.md), [x3-event-04](x3/x3-event-04.md), [x3-event-07](x3/x3-event-07.md), [x3-event-0b](x3/x3-event-0b.md), [x3-event-20](x3/x3-event-20.md), [x3-event-dispatch](x3/x3-event-dispatch.md), [x3-fortress-boss](x3/x3-fortress-boss.md) | [80:DA2D](x3/x3-event-00.md) |
| `80:DB7E` | [x3-additional-checkpoints-14](x3/x3-additional-checkpoints-14.md), [x3-event-00](x3/x3-event-00.md), [x3-event-03](x3/x3-event-03.md), [x3-event-04](x3/x3-event-04.md), [x3-event-0b](x3/x3-event-0b.md), [x3-event-20](x3/x3-event-20.md), [x3-event-dispatch](x3/x3-event-dispatch.md) | [80:DA28](x3/x3-event-00.md) |
| `80:DC59` | [x3-blast-hornet](x3/x3-blast-hornet.md), [x3-gravity-beetle](x3/x3-gravity-beetle.md) | [80:D9BB](x3/x3-blast-hornet.md) |
| `80:DCA9` | [x3-blast-hornet](x3/x3-blast-hornet.md), [x3-gravity-beetle](x3/x3-gravity-beetle.md) | [80:DC65](x3/x3-blast-hornet.md) |
| `80:DCC0` | [x3-blast-hornet](x3/x3-blast-hornet.md), [x3-event-20](x3/x3-event-20.md), [x3-stage-route](x3/x3-stage-route.md) | [80:D9D5](x3/x3-blast-hornet.md) |
| `80:DD10` | [x3-blast-hornet](x3/x3-blast-hornet.md), [x3-capsule](x3/x3-capsule.md), [x3-event-20](x3/x3-event-20.md), [x3-stage-route](x3/x3-stage-route.md) | [80:DCCC](x3/x3-blast-hornet.md) |
| `80:DED3` | [x3-proximity](x3/x3-proximity.md) | [80:DE87](x3/x3-event-0b.md) |
| `80:DF1E` | [x3-event-00](x3/x3-event-00.md), [x3-event-03](x3/x3-event-03.md), [x3-event-0b](x3/x3-event-0b.md), [x3-event-21](x3/x3-event-21.md), [x3-event-dispatch](x3/x3-event-dispatch.md), [x3-proximity](x3/x3-proximity.md) | [80:DF9A](x3/x3-event-00.md) |
| `80:DFC6` | [x3-camera-scroll](x3/x3-camera-scroll.md), [x3-service-04d5a2](x3/x3-service-04d5a2.md) | [80:DA0D](x3/x3-event-04.md) |
| `80:E0C6` | [x3-camera-scroll](x3/x3-camera-scroll.md), [x3-event-04](x3/x3-event-04.md), [x3-event-20](x3/x3-event-20.md) | [80:DA13](x3/x3-event-04.md) |

## Targets without a listing (149)

| Target | Reviews | Sites |
| --- | --- | --- |
| `00:87D7` | — | [00:88FA](x3/x3-additional-checkpoints-00.md), [00:88FF](x3/x3-additional-checkpoints-00.md), [00:9A92](x3/x3-stage-route.md), [00:9A97](x3/x3-stage-route.md), [00:9AB1](x3/x3-stage-route.md), [00:9B02](x3/x3-additional-checkpoints-14.md), [00:9B07](x3/x3-additional-checkpoints-14.md), [00:9D42](x3/x3-life-cycle.md), [00:9D47](x3/x3-life-cycle.md), [00:9F39](x3/x3-additional-checkpoints-12.md), [00:9F3E](x3/x3-additional-checkpoints-12.md), [00:A1A6](x3/x3-life-cycle.md), [00:A1AB](x3/x3-life-cycle.md), [00:A27C](x3/x3-checkpoint-loader.md) |
| `00:8641` | — | [00:9D07](x3/x3-additional-checkpoints-00.md), [00:9D2C](x3/x3-additional-checkpoints-12.md), [00:9DBF](x3/x3-additional-checkpoints-00.md), [00:9EE8](x3/x3-stage-route.md), [00:9F2A](x3/x3-additional-checkpoints-12.md), [00:A163](x3/x3-additional-checkpoints-00.md), [00:A17C](x3/x3-life-cycle.md), [00:AD9D](x3/x3-additional-checkpoints-00.md), [00:C1E3](x3/x3-stage-route.md), [00:CAE2](x3/x3-pause-open.md), [00:EFB1](x3/x3-stage-route.md) |
| `00:A52B` | — | [00:9146](x3/x3-additional-checkpoints-00.md), [00:91E1](x3/x3-additional-checkpoints-00.md), [00:9DC5](x3/x3-additional-checkpoints-00.md), [00:9DD5](x3/x3-additional-checkpoints-00.md), [00:9EEE](x3/x3-stage-route.md), [00:A580](x3/x3-additional-checkpoints-00.md), [00:A598](x3/x3-additional-checkpoints-12.md), [00:AB9B](x3/x3-additional-checkpoints-00.md), [00:ADB9](x3/x3-additional-checkpoints-00.md), [00:EFC5](x3/x3-stage-route.md) |
| `00:8561` | — | [00:9CF5](x3/x3-additional-checkpoints-00.md), [00:9DAB](x3/x3-additional-checkpoints-00.md), [00:9EE5](x3/x3-stage-route.md), [00:A0C6](x3/x3-additional-checkpoints-00.md), [00:A160](x3/x3-additional-checkpoints-00.md), [00:AD89](x3/x3-additional-checkpoints-00.md), [00:C1DC](x3/x3-stage-route.md), [00:C586](x3/x3-additional-checkpoints-14.md), [00:EFA9](x3/x3-stage-route.md) |
| `00:CF2E` | — | [00:C65E](x3/x3-pause-open.md), [00:C7E5](x3/x3-pause-open.md), [00:C835](x3/x3-pause-open.md), [00:C975](x3/x3-pause-open.md), [00:C9C3](x3/x3-pause-open.md), [00:C9EC](x3/x3-pause-open.md), [00:CA2B](x3/x3-pause-open.md), [00:CA5E](x3/x3-pause-open.md), [00:CA7E](x3/x3-pause-open.md) |
| `00:84BC` | — | [00:C2D4](x3/x3-stage-route.md), [00:C2E0](x3/x3-stage-route.md), [04:9E13](x3/x3-boss-victory.md), [04:D8E4](x3/x3-additional-checkpoints-12.md), [05:AA2B](x3/x3-doppler-route.md), [13:E50E](x3/x3-toxic-seahorse.md), [13:E63C](x3/x3-toxic-seahorse.md) |
| `00:85C5` | — | [00:8902](x3/x3-additional-checkpoints-00.md), [00:9A10](x3/x3-stage-route.md), [00:9A9A](x3/x3-stage-route.md), [00:9D4A](x3/x3-life-cycle.md), [00:9F6B](x3/x3-additional-checkpoints-12.md), [00:A18D](x3/x3-life-cycle.md), [00:A1AE](x3/x3-life-cycle.md) |
| `00:86F5` | — | [00:890B](x3/x3-additional-checkpoints-00.md), [00:9A19](x3/x3-stage-route.md), [00:9AA3](x3/x3-stage-route.md), [00:9B0F](x3/x3-additional-checkpoints-14.md), [00:9D53](x3/x3-life-cycle.md), [00:9F79](x3/x3-additional-checkpoints-12.md), [00:A1B7](x3/x3-life-cycle.md) |
| `00:8824` | — | [00:8908](x3/x3-additional-checkpoints-00.md), [00:9A16](x3/x3-stage-route.md), [00:9AA0](x3/x3-stage-route.md), [00:9D50](x3/x3-life-cycle.md), [00:9F71](x3/x3-additional-checkpoints-12.md), [00:A190](x3/x3-life-cycle.md), [00:A1B4](x3/x3-life-cycle.md) |
| `00:84CA` | — | [00:9159](x3/x3-additional-checkpoints-00.md), [00:9B9E](x3/x3-life-cycle.md), [00:9E0C](x3/x3-additional-checkpoints-12.md), [00:9E26](x3/x3-additional-checkpoints-00.md), [00:A0DF](x3/x3-additional-checkpoints-00.md) |
| `00:8669` | — | [00:9183](x3/x3-additional-checkpoints-00.md), [00:9C06](x3/x3-camera-scroll.md), [00:9EAD](x3/x3-additional-checkpoints-00.md), [00:A07B](x3/x3-additional-checkpoints-12.md), [00:A127](x3/x3-additional-checkpoints-00.md) |
| `00:CD6E` | — | [00:C6A5](x3/x3-pause-open.md), [00:C6C2](x3/x3-pause-open.md), [00:C6D3](x3/x3-pause-open.md), [00:C6D6](x3/x3-pause-open.md) |
| `01:D614` | — | [01:DA46](x3/x3-life-cycle.md), [01:E8D7](x3/x3-life-cycle.md), [01:E912](x3/x3-life-cycle.md), [01:E92D](x3/x3-life-cycle.md) |
| `04:9C31` | — | [04:9910](x3/x3-service-04b723.md), [04:992E](x3/x3-service-04c988.md), [04:994D](x3/x3-service-04c988.md), [04:9992](x3/x3-service-04c988.md) |
| `04:A873` | — | [04:98E3](x3/x3-service-04c988.md), [04:AB29](x3/x3-hyper-charge.md), [04:ACE4](x3/x3-service-04ad76.md), [04:AD51](x3/x3-service-04ad76.md) |
| `00:81C0` | — | [00:9CFF](x3/x3-additional-checkpoints-00.md), [00:9F34](x3/x3-additional-checkpoints-12.md), [00:C57D](x3/x3-additional-checkpoints-14.md) |
| `00:C80C` | — | [00:C7A9](x3/x3-pause-open.md), [00:C85F](x3/x3-pause-open.md), [00:C94A](x3/x3-pause-open.md) |
| `00:C8E9` | — | [00:C7C2](x3/x3-pause-open.md), [00:C895](x3/x3-pause-open.md), [00:C95E](x3/x3-pause-open.md) |
| `00:D415` | — | [00:C7BB](x3/x3-pause-open.md), [00:C881](x3/x3-pause-open.md), [00:C963](x3/x3-pause-open.md) |
| `00:E49E` | — | [00:9C45](x3/x3-additional-checkpoints-12.md), [00:9ECD](x3/x3-stage-route.md), [00:A147](x3/x3-additional-checkpoints-00.md) |
| `00:E97B` | — | [00:9194](x3/x3-additional-checkpoints-00.md), [00:CA0E](x3/x3-pause-open.md), [00:CA39](x3/x3-pause-open.md) |
| `03:807D` | — | [00:C311](x3/x3-stage-route.md), [00:C32A](x3/x3-stage-route.md), [00:C3FF](x3/x3-stage-route.md) |
| `04:A888` | — | [04:AB35](x3/x3-hyper-charge.md), [04:ACEE](x3/x3-service-04ad76.md), [04:AD5B](x3/x3-service-04ad76.md) |
| `13:E3BF` | — | [13:E26A](x3/x3-neon-tiger.md), [13:E26F](x3/x3-neon-tiger.md), [13:E369](x3/x3-service-02df64.md) |
| `00:9619` | — | [00:919D](x3/x3-additional-checkpoints-00.md), [00:91AE](x3/x3-additional-checkpoints-00.md) |
| `00:C7E8` | — | [00:C7A6](x3/x3-pause-open.md), [00:C7DC](x3/x3-pause-open.md) |
| `00:C8D1` | — | [00:C87C](x3/x3-pause-open.md), [00:C892](x3/x3-pause-open.md) |
| `00:C987` | — | [00:C7D3](x3/x3-pause-open.md), [00:C873](x3/x3-pause-open.md) |
| `02:D611` | — | [00:DAD9](x3/x3-life-cycle.md), [03:DAA4](x3/x3-ride-dock.md) |
| `02:FCB1` | — | [05:9E48](x3/x3-event-20.md), [05:A932](x3/x3-doppler-route.md) |
| `03:822D` | — | [00:C442](x3/x3-additional-checkpoints-14.md), [00:C51C](x3/x3-additional-checkpoints-14.md) |
| `05:A216` | — | [05:A066](x3/x3-event-20.md), [05:A07A](x3/x3-event-20.md) |
| `08:D53F` | — | [00:91A0](x3/x3-additional-checkpoints-00.md), [00:91B1](x3/x3-additional-checkpoints-00.md) |
| `13:F7D6` | — | [3F:E935](x3/x3-service-3feb94.md), [3F:E9BA](x3/x3-service-3feb94.md) |
| `39:9E4D` | — | [39:9C07](x3/x3-service-02df64.md), [39:9C34](x3/x3-service-02df64.md) |
| `3F:EC7D` | — | [3F:E88D](x3/x3-tunnel-rhino.md), [3F:E8E0](x3/x3-tunnel-rhino.md) |
| `7E:26A6` | — | [00:9137](x3/x3-additional-checkpoints-00.md), [00:9AF5](x3/x3-additional-checkpoints-14.md) |
| `00:80F5` | — | [06:807D](x3/x3-boot-scheduler.md) |
| `00:816E` | — | [00:C707](x3/x3-pause-open.md) |
| `00:81AF` | — | [3F:E21B](x3/x3-boss-victory.md) |
| `00:81B9` | — | [00:A0A1](x3/x3-additional-checkpoints-12.md) |
| `00:850F` | — | [13:E502](x3/x3-toxic-seahorse.md) |
| `00:861F` | — | [00:EF8B](x3/x3-stage-route.md) |
| `00:8625` | — | [00:C6B1](x3/x3-pause-open.md) |
| `00:8647` | — | [00:CAF1](x3/x3-pause-open.md) |
| `00:867B` | — | [00:91BB](x3/x3-additional-checkpoints-00.md) |
| `00:9571` | — | [00:915C](x3/x3-additional-checkpoints-00.md) |
| `00:95BD` | — | [00:915F](x3/x3-additional-checkpoints-00.md) |
| `00:A2FA` | — | [00:9C57](x3/x3-additional-checkpoints-12.md) |
| `00:A3AE` | — | [00:99D3](x3/x3-life-cycle.md) |
| `00:A3BC` | — | [00:9A82](x3/x3-additional-checkpoints-00.md) |
| `00:A493` | — | [00:C31A](x3/x3-stage-route.md) |
| `00:A5C5` | — | [00:9DD2](x3/x3-additional-checkpoints-00.md) |
| `00:AE4D` | — | [00:ADB6](x3/x3-additional-checkpoints-00.md) |
| `00:B67A` | — | [39:C05D](x3/x3-event-14.md) |
| `00:B819` | — | [00:A285](x3/x3-additional-checkpoints-00.md) |
| `00:B822` | — | [00:A288](x3/x3-additional-checkpoints-00.md) |
| `00:B87B` | — | [00:DFEE](x3/x3-camera-scroll.md) |
| `00:B889` | — | [00:E0E3](x3/x3-camera-scroll.md) |
| `00:C978` | — | [00:C96C](x3/x3-pause-open.md) |
| `00:CA81` | — | [00:C9DF](x3/x3-pause-open.md) |
| `00:CAA9` | — | [00:C99C](x3/x3-pause-open.md) |
| `00:CB7B` | — | [00:C64B](x3/x3-pause-open.md) |
| `00:CF1D` | — | [00:C65B](x3/x3-pause-open.md) |
| `00:CF92` | — | [00:C633](x3/x3-pause-open.md) |
| `00:CFCB` | — | [00:CB42](x3/x3-pause-open.md) |
| `00:CFEA` | — | [00:C636](x3/x3-pause-open.md) |
| `00:D0A5` | — | [00:CB45](x3/x3-pause-open.md) |
| `00:D485` | — | [00:C93B](x3/x3-pause-open.md) |
| `00:D521` | — | [00:C938](x3/x3-pause-open.md) |
| `00:D6D6` | — | [00:D67B](x3/x3-pause-open.md) |
| `00:DA7F` | — | [00:DA30](x3/x3-event-dispatch.md) |
| `00:E480` | — | [3F:E39D](x3/x3-boss-victory.md) |
| `00:EFC9` | — | [00:EF3E](x3/x3-stage-route.md) |
| `00:F322` | — | [00:EF03](x3/x3-stage-route.md) |
| `00:F3E4` | — | [00:EF07](x3/x3-stage-route.md) |
| `01:8B99` | — | [01:A063](x3/x3-service-018ca4.md) |
| `01:A962` | — | [01:A7BC](x3/x3-frost-shield.md) |
| `01:AF4A` | — | [01:BEB4](x3/x3-tornado-fang.md) |
| `01:C046` | — | [01:BFF4](x3/x3-tornado-fang.md) |
| `01:D67B` | — | [01:D6C2](x3/x3-sub-tanks.md) |
| `01:DABD` | — | [01:D938](x3/x3-life-cycle.md) |
| `01:DCB2` | — | [01:DAD7](x3/x3-sub-tanks.md) |
| `01:EA43` | — | [01:E897](x3/x3-life-cycle.md) |
| `01:F0C5` | — | [01:EBEF](x3/x3-doppler-route.md) |
| `02:C584` | — | [02:C560](x3/x3-event-1b.md) |
| `02:DDFE` | — | [13:E4B6](x3/x3-toxic-seahorse.md) |
| `02:E24B` | — | [05:A94D](x3/x3-doppler-route.md) |
| `03:84B1` | — | [00:C446](x3/x3-additional-checkpoints-14.md) |
| `03:86E9` | — | [00:C3E6](x3/x3-stage-route.md) |
| `03:8DA0` | — | [00:DD59](x3/x3-boss-victory.md) |
| `03:9194` | — | [03:906A](x3/x3-life-cycle.md) |
| `03:B984` | — | [03:B953](x3/x3-additional-checkpoints-00.md) |
| `03:CE08` | — | [03:CD05](x3/x3-boss-damage.md) |
| `03:DAE7` | — | [03:D82C](x3/x3-ride-dock.md) |
| `03:DB3D` | — | [03:D82F](x3/x3-ride-dock.md) |
| `03:DB75` | — | [03:DA65](x3/x3-ride-dock.md) |
| `04:8C7F` | — | [03:D825](x3/x3-ride-dock.md) |
| `04:8CD4` | — | [03:D926](x3/x3-ride-dock.md) |
| `04:9871` | — | [04:953F](x3/x3-z-saber.md) |
| `04:A556` | — | [01:BEC4](x3/x3-tornado-fang.md) |
| `04:A79A` | — | [04:A91D](x3/x3-vertical-dash.md) |
| `04:A7D0` | — | [04:8222](x3/x3-boss-door.md) |
| `04:A81C` | — | [04:9245](x3/x3-additional-checkpoints-00.md) |
| `04:A87A` | — | [04:9A38](x3/x3-service-04c988.md) |
| `04:A93F` | — | [04:A90B](x3/x3-vertical-dash.md) |
| `04:A9E0` | — | [04:823C](x3/x3-boss-door.md) |
| `04:AE38` | — | [04:AB61](x3/x3-z-saber.md) |
| `04:AFBF` | — | [04:804B](x3/x3-boss-victory.md) |
| `04:B097` | — | [00:D657](x3/x3-pause-open.md) |
| `04:B104` | — | [04:8210](x3/x3-player-states.md) |
| `04:B162` | — | [04:801D](x3/x3-player-states.md) |
| `04:B1A8` | — | [04:8020](x3/x3-player-states.md) |
| `04:B209` | — | [04:8023](x3/x3-player-states.md) |
| `04:B264` | — | [04:8026](x3/x3-player-states.md) |
| `04:B332` | — | [04:8029](x3/x3-player-states.md) |
| `04:B380` | — | [04:8088](x3/x3-service-04a63c.md) |
| `04:B3C4` | — | [04:8A26](x3/x3-service-04b871.md) |
| `04:B4BC` | — | [03:B978](x3/x3-additional-checkpoints-00.md) |
| `04:B4C0` | — | [04:9323](x3/x3-service-04a89d.md) |
| `04:B691` | — | [04:AC0C](x3/x3-service-04ad76.md) |
| `04:B6A2` | — | [04:AA9C](x3/x3-hyper-charge.md) |
| `04:B6C3` | — | [00:C7A0](x3/x3-pause-open.md) |
| `04:B753` | — | [04:804E](x3/x3-boss-victory.md) |
| `04:B7C5` | — | [04:8051](x3/x3-boss-victory.md) |
| `04:C07F` | — | [07:F837](x3/x3-event-20.md) |
| `04:CA30` | — | [03:D729](x3/x3-ride-dock.md) |
| `04:D169` | — | [03:D937](x3/x3-ride-dock.md) |
| `04:DCC5` | — | [00:D64B](x3/x3-pause-open.md) |
| `04:DCD4` | — | [00:D66A](x3/x3-pause-open.md) |
| `04:DCE1` | — | [00:D664](x3/x3-pause-open.md) |
| `05:9F10` | — | [05:9B5A](x3/x3-event-20.md) |
| `05:A1E5` | — | [05:A077](x3/x3-event-20.md) |
| `05:A27C` | — | [05:A07D](x3/x3-event-20.md) |
| `05:AAD1` | — | [05:AA06](x3/x3-doppler-route.md) |
| `05:C6C7` | — | [00:FC8D](x3/x3-capsule.md) |
| `07:BAAA` | — | [07:BA95](x3/x3-event-0c.md) |
| `07:BAF7` | — | [07:BAA2](x3/x3-event-0c.md) |
| `08:9D9C` | — | [08:9E39](x3/x3-service-04d5a2.md) |
| `08:A55F` | — | [08:A3EA](x3/x3-blast-hornet.md) |
| `13:C520` | — | [13:C34F](x3/x3-capsule.md) |
| `13:C591` | — | [13:C20C](x3/x3-service-04d4c9.md) |
| `3F:E28E` | — | [3F:E1E5](x3/x3-boss-victory.md) |
| `3F:E2BA` | — | [3F:E1FE](x3/x3-boss-victory.md) |
| `3F:E2FC` | — | [3F:E252](x3/x3-boss-victory.md) |
| `3F:E34A` | — | [3F:E255](x3/x3-boss-victory.md) |
| `7E:2388` | — | [08:8311](x3/x3-interrupts.md) |
| `80:DCE2` | — | [80:D9D0](x3/x3-blast-hornet.md) |
| `80:DD27` | — | [80:DA10](x3/x3-event-04.md) |
