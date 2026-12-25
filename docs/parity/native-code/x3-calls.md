# X3 direct calls and jumps

10,345 distinct instruction addresses covering 22,659 bytes, 816 pointer locations and 844 field descriptions. Descriptions can refer to the same field in different contexts.

The first column gives the runtime destination. The middle column links to the review that contains the destination, when available. The final column links to the source instruction in one of its reviews. Addresses in RAM are mapped to their ROM source only for the interrupt copy established by the reset code.

The counts fold LoROM mirrors and overlapping reviews. An instruction reached with different register widths counts once when its bytes agree. The table covers direct JSR, JSL, JMP and JML instructions. Relative branches are checked for landing inside a known operand but omitted from this index. See each routine's pointer table for reviewed indirect calls. A destination outside this index can still be covered in a separate study.

## Targets with a listing (246)

| Target | Reviews | Sites |
| --- | --- | --- |
| `04:B967` | [x3-gravity-beetle](x3/x3-gravity-beetle.md), [x3-wall-contact](x3/x3-wall-contact.md), [x3-z-saber](x3/x3-z-saber.md) | [01:869D](x3/x3-armor-shield.md), [01:86E1](x3/x3-armor-shield.md), [01:86ED](x3/x3-armor-shield.md), [01:890E](x3/x3-buster-hit.md), [01:9D42](x3/x3-triad-thunder.md), [01:9D70](x3/x3-triad-thunder.md), [01:9E06](x3/x3-triad-thunder.md), [01:A768](x3/x3-frost-shield.md), [01:A79D](x3/x3-frost-shield.md), [01:A833](x3/x3-frost-shield.md), [01:A8BA](x3/x3-frost-shield.md), [01:E0A9](x3/x3-boss-door.md), [01:E1D4](x3/x3-boss-door.md), [03:CA40](x3/x3-boss-damage.md), [03:CA86](x3/x3-boss-damage.md), [03:CB0B](x3/x3-blizzard-buffalo.md), [03:CB17](x3/x3-blizzard-buffalo.md), [03:CBAC](x3/x3-boss-damage.md), [03:CC3D](x3/x3-blizzard-buffalo.md), [03:CC7B](x3/x3-blizzard-buffalo.md), [03:CCCF](x3/x3-blizzard-buffalo.md), [03:CCDF](x3/x3-blizzard-buffalo.md), [03:CD11](x3/x3-boss-damage.md), [03:CD20](x3/x3-boss-damage.md), [03:CD4E](x3/x3-boss-damage.md), [03:CED5](x3/x3-blizzard-buffalo.md), [03:D258](x3/x3-crush-crawfish.md), [03:D459](x3/x3-crush-crawfish.md), [03:D477](x3/x3-crush-crawfish.md), [03:D495](x3/x3-crush-crawfish.md), [03:D6EA](x3/x3-ride-dock.md), [04:B8F6](x3/x3-wall-contact.md), [05:A8DF](x3/x3-doppler-route.md), [08:A33C](x3/x3-blast-hornet.md), [08:A360](x3/x3-blast-hornet.md), [08:A645](x3/x3-gravity-beetle.md), [08:A6E2](x3/x3-gravity-beetle.md), [08:A87A](x3/x3-crush-crawfish.md), [08:A8AA](x3/x3-crush-crawfish.md), [08:AC5C](x3/x3-tunnel-rhino.md), [08:AC87](x3/x3-tunnel-rhino.md), [08:ADD0](x3/x3-tunnel-rhino.md), [13:C228](x3/x3-capsule.md), [13:E1B4](x3/x3-neon-tiger.md), [13:E1D1](x3/x3-neon-tiger.md), [13:E1F4](x3/x3-neon-tiger.md), [13:E20C](x3/x3-neon-tiger.md), [13:E247](x3/x3-neon-tiger.md), [13:E259](x3/x3-neon-tiger.md), [13:E274](x3/x3-neon-tiger.md), [13:E5B2](x3/x3-toxic-seahorse.md), [13:E5E1](x3/x3-toxic-seahorse.md), [13:E5EF](x3/x3-toxic-seahorse.md), [13:E681](x3/x3-toxic-seahorse.md), [13:E6A9](x3/x3-toxic-seahorse.md), [13:E702](x3/x3-toxic-seahorse.md), [13:E73A](x3/x3-toxic-seahorse.md), [13:E74D](x3/x3-toxic-seahorse.md), [13:E77E](x3/x3-toxic-seahorse.md), [13:E7EC](x3/x3-toxic-seahorse.md), [13:E802](x3/x3-toxic-seahorse.md), [13:E834](x3/x3-toxic-seahorse.md), [13:E84A](x3/x3-toxic-seahorse.md), [13:E871](x3/x3-toxic-seahorse.md), [13:E8BE](x3/x3-toxic-seahorse.md), [13:E8CD](x3/x3-toxic-seahorse.md), [13:E8DC](x3/x3-toxic-seahorse.md), [13:E8F5](x3/x3-toxic-seahorse.md), [13:E915](x3/x3-toxic-seahorse.md), [13:E93D](x3/x3-toxic-seahorse.md), [13:EF0B](x3/x3-volt-catfish.md), [13:EF1D](x3/x3-volt-catfish.md), [13:EF31](x3/x3-volt-catfish.md), [13:EF55](x3/x3-volt-catfish.md), [13:EF71](x3/x3-volt-catfish.md), [13:EF8F](x3/x3-volt-catfish.md), [13:EFCB](x3/x3-volt-catfish.md), [13:F022](x3/x3-volt-catfish.md), [13:F051](x3/x3-volt-catfish.md), [39:9EC3](x3/x3-blast-hornet.md), [39:9F17](x3/x3-blast-hornet.md), [39:9F24](x3/x3-blast-hornet.md), [39:9FFE](x3/x3-blast-hornet.md), [39:A031](x3/x3-blast-hornet.md), [39:A06E](x3/x3-blast-hornet.md), [39:A07D](x3/x3-blast-hornet.md), [39:A0AB](x3/x3-blast-hornet.md), [39:A0C7](x3/x3-blast-hornet.md), [3F:E875](x3/x3-tunnel-rhino.md), [3F:E884](x3/x3-tunnel-rhino.md), [3F:E8CD](x3/x3-tunnel-rhino.md), [3F:EA15](x3/x3-tunnel-rhino.md), [3F:EA24](x3/x3-tunnel-rhino.md) |
| `02:D636` | [x3-gravity-beetle](x3/x3-gravity-beetle.md) | [00:DC3A](x3/x3-armor-shield.md), [01:86F4](x3/x3-armor-shield.md), [01:8713](x3/x3-armor-shield.md), [01:8904](x3/x3-buster-hit.md), [01:893B](x3/x3-buster-hit.md), [01:895B](x3/x3-buster-hit.md), [01:9DE4](x3/x3-triad-thunder.md), [01:9E6E](x3/x3-triad-thunder.md), [01:9E81](x3/x3-triad-thunder.md), [01:A9CD](x3/x3-frost-shield.md), [01:BEAA](x3/x3-tornado-fang.md), [01:E14A](x3/x3-boss-door.md), [01:E17D](x3/x3-boss-door.md), [01:E212](x3/x3-boss-door.md), [03:CA53](x3/x3-boss-damage.md), [03:D26B](x3/x3-crush-crawfish.md), [05:A96C](x3/x3-doppler-route.md), [05:A9C7](x3/x3-doppler-route.md), [05:AA02](x3/x3-doppler-route.md), [08:A6E6](x3/x3-gravity-beetle.md), [08:A87E](x3/x3-crush-crawfish.md), [08:A8B2](x3/x3-crush-crawfish.md), [08:A8D8](x3/x3-crush-crawfish.md), [08:ABF9](x3/x3-tunnel-rhino.md), [08:AD5B](x3/x3-tunnel-rhino.md), [13:E59A](x3/x3-toxic-seahorse.md), [13:E6BC](x3/x3-toxic-seahorse.md), [39:9E6E](x3/x3-blast-hornet.md) |
| `04:B94A` | [x3-wall-contact](x3/x3-wall-contact.md), [x3-z-saber](x3/x3-z-saber.md) | [01:8738](x3/x3-armor-shield.md), [01:8943](x3/x3-buster-hit.md), [01:9DC3](x3/x3-triad-thunder.md), [01:9E1A](x3/x3-triad-thunder.md), [01:9E35](x3/x3-triad-thunder.md), [01:9E72](x3/x3-triad-thunder.md), [01:A744](x3/x3-frost-shield.md), [01:A7DE](x3/x3-frost-shield.md), [01:A8A3](x3/x3-frost-shield.md), [01:A8CB](x3/x3-frost-shield.md), [01:A92C](x3/x3-frost-shield.md), [01:E16D](x3/x3-boss-door.md), [01:E202](x3/x3-boss-door.md), [03:CA57](x3/x3-boss-damage.md), [03:D26F](x3/x3-crush-crawfish.md), [04:9369](x3/x3-boss-door.md), [04:B8FB](x3/x3-wall-contact.md), [08:A6EA](x3/x3-gravity-beetle.md), [08:A810](x3/x3-crush-crawfish.md), [08:ABFD](x3/x3-tunnel-rhino.md), [08:AD5F](x3/x3-tunnel-rhino.md), [13:C466](x3/x3-capsule.md), [13:E59E](x3/x3-toxic-seahorse.md), [13:E6C0](x3/x3-toxic-seahorse.md), [39:9E72](x3/x3-blast-hornet.md) |
| `04:C0F7` | [x3-checkpoint-loader](x3/x3-checkpoint-loader.md) | [01:A73A](x3/x3-frost-shield.md), [01:A801](x3/x3-frost-shield.md), [01:A888](x3/x3-frost-shield.md), [01:A899](x3/x3-frost-shield.md), [01:A8C1](x3/x3-frost-shield.md), [01:A900](x3/x3-frost-shield.md), [03:CC67](x3/x3-blizzard-buffalo.md), [03:CC8D](x3/x3-blizzard-buffalo.md), [03:CCB3](x3/x3-blizzard-buffalo.md), [03:CD75](x3/x3-boss-damage.md), [04:B597](x3/x3-checkpoint-loader.md), [05:A8CE](x3/x3-doppler-route.md), [08:A6AF](x3/x3-gravity-beetle.md), [08:A889](x3/x3-crush-crawfish.md), [08:ACB2](x3/x3-tunnel-rhino.md), [08:ADD9](x3/x3-tunnel-rhino.md), [13:E231](x3/x3-neon-tiger.md), [13:E5CD](x3/x3-toxic-seahorse.md), [13:E718](x3/x3-toxic-seahorse.md), [13:E97B](x3/x3-toxic-seahorse.md), [13:EF39](x3/x3-volt-catfish.md), [13:F02E](x3/x3-volt-catfish.md), [39:9F03](x3/x3-blast-hornet.md), [3F:E898](x3/x3-tunnel-rhino.md) |
| `04:B8F4` | [x3-wall-contact](x3/x3-wall-contact.md), [x3-z-saber](x3/x3-z-saber.md) | [04:82F4](x3/x3-player-states.md), [04:8395](x3/x3-player-states.md), [04:83FE](x3/x3-player-states.md), [04:847C](x3/x3-air-dash.md), [04:84FB](x3/x3-air-dash.md), [04:8505](x3/x3-air-dash.md), [04:887B](x3/x3-wall-contact.md), [04:8939](x3/x3-wall-contact.md), [04:898F](x3/x3-wall-contact.md), [04:8AD0](x3/x3-air-dash.md), [04:8B9D](x3/x3-air-dash.md), [04:8BE9](x3/x3-vertical-dash.md), [04:8C19](x3/x3-vertical-dash.md), [04:9213](x3/x3-checkpoint-loader.md), [04:922A](x3/x3-checkpoint-loader.md), [04:923C](x3/x3-checkpoint-loader.md), [04:9504](x3/x3-z-saber.md), [04:9B65](x3/x3-z-saber.md), [04:A5F5](x3/x3-wall-contact.md), [04:A61F](x3/x3-wall-contact.md) |
| `02:D8DE` | [x3-blast-hornet](x3/x3-blast-hornet.md), [x3-crush-crawfish](x3/x3-crush-crawfish.md), [x3-gravity-beetle](x3/x3-gravity-beetle.md), [x3-volt-catfish](x3/x3-volt-catfish.md) | [03:D5F6](x3/x3-crush-crawfish.md), [13:E403](x3/x3-neon-tiger.md), [13:E9DE](x3/x3-toxic-seahorse.md), [13:E9EF](x3/x3-toxic-seahorse.md), [13:EA06](x3/x3-toxic-seahorse.md), [13:F119](x3/x3-volt-catfish.md), [13:F12A](x3/x3-volt-catfish.md), [13:F141](x3/x3-volt-catfish.md), [13:F8AB](x3/x3-gravity-beetle.md), [13:F8E6](x3/x3-gravity-beetle.md), [39:A1A3](x3/x3-blast-hornet.md), [39:A1DC](x3/x3-blast-hornet.md), [39:A213](x3/x3-blast-hornet.md), [3F:EC04](x3/x3-tunnel-rhino.md), [3F:EC1C](x3/x3-tunnel-rhino.md) |
| `02:E13F` | [x3-volt-catfish](x3/x3-volt-catfish.md) | [03:CB29](x3/x3-blizzard-buffalo.md), [03:D103](x3/x3-crush-crawfish.md), [03:D448](x3/x3-crush-crawfish.md), [05:A8F6](x3/x3-doppler-route.md), [13:E54D](x3/x3-toxic-seahorse.md), [13:E6E1](x3/x3-toxic-seahorse.md), [13:E758](x3/x3-toxic-seahorse.md), [13:F004](x3/x3-volt-catfish.md), [39:9EA0](x3/x3-blast-hornet.md), [39:9ED9](x3/x3-blast-hornet.md), [39:9FDA](x3/x3-blast-hornet.md), [39:A036](x3/x3-blast-hornet.md), [3F:EA05](x3/x3-tunnel-rhino.md), [3F:EA6D](x3/x3-tunnel-rhino.md), [3F:EB3C](x3/x3-tunnel-rhino.md) |
| `02:D78E` | [x3-gravity-beetle](x3/x3-gravity-beetle.md), [x3-tunnel-rhino](x3/x3-tunnel-rhino.md) | [01:9E7D](x3/x3-triad-thunder.md), [03:CC42](x3/x3-blizzard-buffalo.md), [03:CC80](x3/x3-blizzard-buffalo.md), [03:CCAC](x3/x3-blizzard-buffalo.md), [08:A312](x3/x3-blast-hornet.md), [08:A69D](x3/x3-gravity-beetle.md), [08:A885](x3/x3-crush-crawfish.md), [08:A8BB](x3/x3-crush-crawfish.md), [08:AC67](x3/x3-tunnel-rhino.md), [08:ADD5](x3/x3-tunnel-rhino.md), [08:ADEB](x3/x3-tunnel-rhino.md), [13:E5BB](x3/x3-toxic-seahorse.md), [39:9EFF](x3/x3-blast-hornet.md), [39:9F9A](x3/x3-blast-hornet.md) |
| `04:A75B` | [x3-player-states](x3/x3-player-states.md) | [04:82FE](x3/x3-player-states.md), [04:83C7](x3/x3-player-states.md), [04:8435](x3/x3-player-states.md), [04:8494](x3/x3-air-dash.md), [04:84A4](x3/x3-air-dash.md), [04:84B0](x3/x3-air-dash.md), [04:88DE](x3/x3-wall-contact.md), [04:893D](x3/x3-wall-contact.md), [04:89F3](x3/x3-wall-contact.md), [04:8BB9](x3/x3-air-dash.md), [04:8BF6](x3/x3-vertical-dash.md), [04:952B](x3/x3-z-saber.md), [04:9BF6](x3/x3-z-saber.md), [04:9C18](x3/x3-z-saber.md) |
| `04:B900` | [x3-boss-door](x3/x3-boss-door.md), [x3-player-states](x3/x3-player-states.md), [x3-vertical-dash](x3/x3-vertical-dash.md), [x3-z-saber](x3/x3-z-saber.md) | [04:822B](x3/x3-boss-door.md), [04:8335](x3/x3-player-states.md), [04:833E](x3/x3-player-states.md), [04:83D8](x3/x3-player-states.md), [04:A75F](x3/x3-player-states.md), [04:A78A](x3/x3-wall-contact.md), [04:A797](x3/x3-wall-contact.md), [04:A7A5](x3/x3-air-dash.md), [04:A7AC](x3/x3-vertical-dash.md), [04:A7B9](x3/x3-air-dash.md), [04:A7C0](x3/x3-vertical-dash.md), [04:A7CD](x3/x3-vertical-dash.md), [04:A885](x3/x3-z-saber.md), [04:A89A](x3/x3-z-saber.md) |
| `01:A9CB` | [x3-frost-shield](x3/x3-frost-shield.md) | [01:A74F](x3/x3-frost-shield.md), [01:A78D](x3/x3-frost-shield.md), [01:A7AE](x3/x3-frost-shield.md), [01:A80B](x3/x3-frost-shield.md), [01:A866](x3/x3-frost-shield.md), [01:A896](x3/x3-frost-shield.md), [01:A8BE](x3/x3-frost-shield.md), [01:A8D6](x3/x3-frost-shield.md), [01:A8F7](x3/x3-frost-shield.md), [01:A90A](x3/x3-frost-shield.md), [01:A930](x3/x3-frost-shield.md) |
| `02:D6F8` | [x3-air-dash](x3/x3-air-dash.md), [x3-neon-tiger](x3/x3-neon-tiger.md) | [01:8917](x3/x3-buster-hit.md), [01:A878](x3/x3-frost-shield.md), [04:B86C](x3/x3-air-dash.md), [05:A8CA](x3/x3-doppler-route.md), [13:E1D6](x3/x3-neon-tiger.md), [13:E211](x3/x3-neon-tiger.md), [13:E220](x3/x3-neon-tiger.md), [13:E22D](x3/x3-neon-tiger.md), [13:E714](x3/x3-toxic-seahorse.md), [13:E977](x3/x3-toxic-seahorse.md), [13:EF35](x3/x3-volt-catfish.md) |
| `02:D928` | [x3-armor-shield](x3/x3-armor-shield.md), [x3-boss-door](x3/x3-boss-door.md), [x3-capsule](x3/x3-capsule.md), [x3-fortress-boss](x3/x3-fortress-boss.md), [x3-map-animation](x3/x3-map-animation.md), [x3-proximity](x3/x3-proximity.md) | [01:8728](x3/x3-armor-shield.md), [01:E053](x3/x3-boss-door.md), [01:EBE6](x3/x3-doppler-route.md), [03:C201](x3/x3-proximity.md), [05:A99D](x3/x3-doppler-route.md), [05:AA33](x3/x3-doppler-route.md), [13:C06D](x3/x3-capsule.md), [13:C46B](x3/x3-capsule.md), [13:E4E6](x3/x3-toxic-seahorse.md), [13:E9D8](x3/x3-toxic-seahorse.md), [3A:FA78](x3/x3-fortress-boss.md) |
| `02:D7F3` | [x3-boss-door](x3/x3-boss-door.md), [x3-player-states](x3/x3-player-states.md), [x3-tunnel-rhino](x3/x3-tunnel-rhino.md) | [01:A736](x3/x3-frost-shield.md), [01:A928](x3/x3-frost-shield.md), [01:E1C1](x3/x3-boss-door.md), [04:B862](x3/x3-player-states.md), [08:ACAC](x3/x3-tunnel-rhino.md), [08:ACD3](x3/x3-tunnel-rhino.md), [13:F02A](x3/x3-volt-catfish.md), [3F:E889](x3/x3-tunnel-rhino.md), [3F:E8DC](x3/x3-tunnel-rhino.md) |
| `02:D933` | [x3-crush-crawfish](x3/x3-crush-crawfish.md), [x3-gravity-beetle](x3/x3-gravity-beetle.md) | [01:896F](x3/x3-buster-hit.md), [01:9F9C](x3/x3-triad-thunder.md), [01:A936](x3/x3-frost-shield.md), [08:A523](x3/x3-blast-hornet.md), [08:A535](x3/x3-blast-hornet.md), [08:A603](x3/x3-gravity-beetle.md), [08:AA6C](x3/x3-crush-crawfish.md), [08:AA74](x3/x3-crush-crawfish.md), [08:AE26](x3/x3-tunnel-rhino.md) |
| `03:DAA4` | [x3-ride-dock](x3/x3-ride-dock.md) | [03:D787](x3/x3-ride-dock.md), [03:D7CB](x3/x3-ride-dock.md), [03:D81E](x3/x3-ride-dock.md), [03:D889](x3/x3-ride-dock.md), [03:D8AE](x3/x3-ride-dock.md), [03:D91B](x3/x3-ride-dock.md), [03:D92D](x3/x3-ride-dock.md), [03:D952](x3/x3-ride-dock.md), [03:D976](x3/x3-ride-dock.md) |
| `04:A6EA` | [x3-player-states](x3/x3-player-states.md) | [04:83BE](x3/x3-player-states.md), [04:83CF](x3/x3-player-states.md), [04:842C](x3/x3-player-states.md), [04:8441](x3/x3-player-states.md), [04:89E2](x3/x3-wall-contact.md), [04:94E3](x3/x3-z-saber.md), [04:9510](x3/x3-z-saber.md), [04:954D](x3/x3-z-saber.md), [04:9B86](x3/x3-z-saber.md) |
| `04:B8FB` | [x3-wall-contact](x3/x3-wall-contact.md), [x3-z-saber](x3/x3-z-saber.md) | [04:86B3](x3/x3-armor-shield.md), [04:8C02](x3/x3-vertical-dash.md), [04:8C70](x3/x3-vertical-dash.md), [04:9248](x3/x3-checkpoint-loader.md), [04:94E6](x3/x3-z-saber.md), [04:9567](x3/x3-z-saber.md), [04:9C1B](x3/x3-z-saber.md), [04:A5FD](x3/x3-wall-contact.md), [04:A627](x3/x3-wall-contact.md) |
| `04:CC5C` | [x3-buster-hit](x3/x3-buster-hit.md) | [01:C014](x3/x3-tornado-fang.md), [01:E0E8](x3/x3-boss-door.md), [03:CC53](x3/x3-blizzard-buffalo.md), [04:BF96](x3/x3-ride-dock.md), [04:BFC7](x3/x3-ride-dock.md), [04:CB50](x3/x3-blizzard-buffalo.md), [04:CBAA](x3/x3-buster-hit.md), [08:A328](x3/x3-blast-hornet.md) |
| `04:A62A` | [x3-player-states](x3/x3-player-states.md) | [04:8328](x3/x3-player-states.md), [04:83CA](x3/x3-player-states.md), [04:8438](x3/x3-player-states.md), [04:86BE](x3/x3-armor-shield.md), [04:A916](x3/x3-vertical-dash.md), [04:A925](x3/x3-vertical-dash.md), [04:AFA9](x3/x3-air-dash.md) |
| `04:BE35` | [x3-blast-hornet](x3/x3-blast-hornet.md) | [13:E760](x3/x3-toxic-seahorse.md), [13:E81A](x3/x3-toxic-seahorse.md), [13:E906](x3/x3-toxic-seahorse.md), [13:E91A](x3/x3-toxic-seahorse.md), [39:9EB1](x3/x3-blast-hornet.md), [39:9F28](x3/x3-blast-hornet.md), [3F:EB5A](x3/x3-tunnel-rhino.md) |
| `04:CB74` | [x3-buster-hit](x3/x3-buster-hit.md) | [03:CA0D](x3/x3-blizzard-buffalo.md), [05:A52D](x3/x3-doppler-route.md), [08:A808](x3/x3-crush-crawfish.md), [08:ABEF](x3/x3-tunnel-rhino.md), [08:AD51](x3/x3-tunnel-rhino.md), [13:E64E](x3/x3-toxic-seahorse.md), [39:9E03](x3/x3-blast-hornet.md) |
| `04:A5D9` | [x3-wall-contact](x3/x3-wall-contact.md) | [04:8458](x3/x3-player-states.md), [04:84CE](x3/x3-air-dash.md), [04:85B5](x3/x3-air-dash.md), [04:8945](x3/x3-wall-contact.md), [04:89A3](x3/x3-wall-contact.md), [04:8B2D](x3/x3-air-dash.md) |
| `04:AF67` | [x3-player-states](x3/x3-player-states.md) | [04:82E1](x3/x3-player-states.md), [04:8386](x3/x3-player-states.md), [04:83F3](x3/x3-player-states.md), [04:84F0](x3/x3-air-dash.md), [04:88A1](x3/x3-wall-contact.md), [04:896F](x3/x3-wall-contact.md) |
| `04:CB31` | [x3-blizzard-buffalo](x3/x3-blizzard-buffalo.md) | [03:CA2E](x3/x3-blizzard-buffalo.md), [08:A6EE](x3/x3-gravity-beetle.md), [08:A80C](x3/x3-crush-crawfish.md), [08:ABF5](x3/x3-tunnel-rhino.md), [08:AD57](x3/x3-tunnel-rhino.md), [13:E65A](x3/x3-toxic-seahorse.md) |
| `02:D8C4` | [x3-hyper-charge](x3/x3-hyper-charge.md), [x3-z-saber](x3/x3-z-saber.md) | [01:9AA9](x3/x3-triad-thunder.md), [04:9554](x3/x3-z-saber.md), [04:9BFD](x3/x3-z-saber.md), [04:A371](x3/x3-hyper-charge.md), [04:A44A](x3/x3-hyper-charge.md) |
| `04:B86C` | [x3-air-dash](x3/x3-air-dash.md) | [04:84C6](x3/x3-air-dash.md), [04:8599](x3/x3-air-dash.md), [04:8940](x3/x3-wall-contact.md), [04:8BC2](x3/x3-air-dash.md), [04:8BFF](x3/x3-vertical-dash.md) |
| `04:D6E0` | [x3-crush-crawfish](x3/x3-crush-crawfish.md) | [08:A5FF](x3/x3-gravity-beetle.md), [08:AA70](x3/x3-crush-crawfish.md), [08:AC04](x3/x3-tunnel-rhino.md), [08:AD66](x3/x3-tunnel-rhino.md), [08:AE22](x3/x3-tunnel-rhino.md) |
| `00:E601` | [x3-checkpoint-loader](x3/x3-checkpoint-loader.md) | [00:A1E4](x3/x3-checkpoint-loader.md), [00:E557](x3/x3-checkpoint-loader.md), [00:E5D1](x3/x3-checkpoint-loader.md), [00:E5F1](x3/x3-checkpoint-loader.md) |
| `02:D859` | [x3-frost-shield](x3/x3-frost-shield.md), [x3-proximity](x3/x3-proximity.md) | [02:D9B5](x3/x3-frost-shield.md), [03:DAC6](x3/x3-ride-dock.md), [04:D6B3](x3/x3-crush-crawfish.md), [13:F1FB](x3/x3-volt-catfish.md) |
| `02:D9A8` | [x3-frost-shield](x3/x3-frost-shield.md) | [01:A949](x3/x3-frost-shield.md), [01:A94D](x3/x3-frost-shield.md), [01:A951](x3/x3-frost-shield.md), [01:A955](x3/x3-frost-shield.md) |
| `02:DF64` | [x3-boss-damage](x3/x3-boss-damage.md) | [03:C9FB](x3/x3-boss-damage.md), [13:DE44](x3/x3-neon-tiger.md), [13:E645](x3/x3-toxic-seahorse.md), [39:9DFA](x3/x3-blast-hornet.md) |
| `02:E15C` | [x3-ride-dock](x3/x3-ride-dock.md) | [03:C8F5](x3/x3-boss-damage.md), [03:D6C4](x3/x3-ride-dock.md), [13:C071](x3/x3-capsule.md), [13:E52E](x3/x3-toxic-seahorse.md) |
| `04:A617` | [x3-wall-contact](x3/x3-wall-contact.md) | [04:8376](x3/x3-player-states.md), [04:83E0](x3/x3-player-states.md), [04:8893](x3/x3-wall-contact.md), [04:8BC7](x3/x3-air-dash.md) |
| `04:A68A` | [x3-z-saber](x3/x3-z-saber.md) | [04:8BE1](x3/x3-vertical-dash.md), [04:8C11](x3/x3-vertical-dash.md), [04:94F9](x3/x3-z-saber.md), [04:9B44](x3/x3-z-saber.md) |
| `04:D1EF` | [x3-boss-door](x3/x3-boss-door.md) | [01:E22E](x3/x3-boss-door.md), [05:AA2F](x3/x3-doppler-route.md), [13:E630](x3/x3-toxic-seahorse.md), [3F:E91A](x3/x3-tunnel-rhino.md) |
| `04:D8D5` | [x3-boss-damage](x3/x3-boss-damage.md) | [03:C9F7](x3/x3-boss-damage.md), [13:DE40](x3/x3-neon-tiger.md), [13:E641](x3/x3-toxic-seahorse.md), [39:9DF6](x3/x3-blast-hornet.md) |
| `13:F0FE` | [x3-volt-catfish](x3/x3-volt-catfish.md) | [13:EF94](x3/x3-volt-catfish.md), [13:EFD0](x3/x3-volt-catfish.md), [13:F001](x3/x3-volt-catfish.md), [13:F027](x3/x3-volt-catfish.md) |
| `00:80FB` | [x3-boot-scheduler](x3/x3-boot-scheduler.md) | [00:80BE](x3/x3-boot-scheduler.md), [00:812B](x3/x3-boot-scheduler.md), [00:8139](x3/x3-boot-scheduler.md) |
| `00:8162` | [x3-boot-scheduler](x3/x3-boot-scheduler.md) | [00:81DF](x3/x3-boot-scheduler.md), [00:A27F](x3/x3-checkpoint-loader.md), [00:B49B](x3/x3-boot-scheduler.md) |
| `00:DD5E` | [x3-proximity](x3/x3-proximity.md) | [00:8C6D](x3/x3-proximity.md), [00:9F90](x3/x3-checkpoint-loader.md), [00:A54F](x3/x3-checkpoint-loader.md) |
| `01:9C8B` | [x3-triad-thunder](x3/x3-triad-thunder.md) | [01:9DB1](x3/x3-triad-thunder.md), [01:9E0C](x3/x3-triad-thunder.md), [01:9E2D](x3/x3-triad-thunder.md) |
| `01:9ED1` | [x3-triad-thunder](x3/x3-triad-thunder.md) | [01:9DB6](x3/x3-triad-thunder.md), [01:9E11](x3/x3-triad-thunder.md), [01:9E32](x3/x3-triad-thunder.md) |
| `01:A9DE` | [x3-frost-shield](x3/x3-frost-shield.md) | [01:A748](x3/x3-frost-shield.md), [01:A8A7](x3/x3-frost-shield.md), [01:A8CF](x3/x3-frost-shield.md) |
| `02:D902` | [x3-fortress-boss](x3/x3-fortress-boss.md), [x3-map-animation](x3/x3-map-animation.md), [x3-proximity](x3/x3-proximity.md) | [02:FE93](x3/x3-map-animation.md), [04:FF3F](x3/x3-proximity.md), [3A:FA5E](x3/x3-fortress-boss.md) |
| `02:D917` | [x3-boss-door](x3/x3-boss-door.md), [x3-map-animation](x3/x3-map-animation.md), [x3-proximity](x3/x3-proximity.md) | [01:E04E](x3/x3-boss-door.md), [02:FEB7](x3/x3-map-animation.md), [03:C1FD](x3/x3-proximity.md) |
| `04:87FA` | [x3-armor-shield](x3/x3-armor-shield.md) | [04:8691](x3/x3-armor-shield.md), [04:86C4](x3/x3-armor-shield.md), [04:8771](x3/x3-armor-shield.md) |
| `04:A77D` | [x3-wall-contact](x3/x3-wall-contact.md) | [04:88F2](x3/x3-wall-contact.md), [04:890B](x3/x3-wall-contact.md), [04:89D9](x3/x3-wall-contact.md) |
| `04:ADEB` | [x3-z-saber](x3/x3-z-saber.md) | [04:AB0A](x3/x3-hyper-charge.md), [04:AE5F](x3/x3-hyper-charge.md), [04:AEF9](x3/x3-z-saber.md) |
| `04:AFA6` | [x3-air-dash](x3/x3-air-dash.md) | [04:846B](x3/x3-air-dash.md), [04:849D](x3/x3-air-dash.md), [04:858E](x3/x3-air-dash.md) |
| `04:B0A5` | [x3-hyper-charge](x3/x3-hyper-charge.md) | [04:B003](x3/x3-hyper-charge.md), [04:B021](x3/x3-hyper-charge.md), [04:B031](x3/x3-hyper-charge.md) |
| `04:B862` | [x3-player-states](x3/x3-player-states.md) | [04:83DB](x3/x3-player-states.md), [04:8447](x3/x3-player-states.md), [04:8B1B](x3/x3-air-dash.md) |
| `04:B905` | [x3-player-states](x3/x3-player-states.md) | [04:82E6](x3/x3-player-states.md), [04:83F0](x3/x3-player-states.md), [04:897A](x3/x3-wall-contact.md) |
| `04:D0C0` | [x3-blizzard-buffalo](x3/x3-blizzard-buffalo.md) | [03:CA80](x3/x3-boss-damage.md), [03:CC97](x3/x3-blizzard-buffalo.md), [03:CFD4](x3/x3-blizzard-buffalo.md) |
| `04:D1CA` | [x3-boss-door](x3/x3-boss-door.md) | [01:E1EC](x3/x3-boss-door.md), [05:A58C](x3/x3-doppler-route.md), [13:E4EF](x3/x3-toxic-seahorse.md) |
| `04:D308` | [x3-blast-hornet](x3/x3-blast-hornet.md) | [08:A547](x3/x3-blast-hornet.md), [39:9EDD](x3/x3-blast-hornet.md), [39:A009](x3/x3-blast-hornet.md) |
| `08:AE02` | [x3-tunnel-rhino](x3/x3-tunnel-rhino.md) | [08:AC01](x3/x3-tunnel-rhino.md), [08:ACDB](x3/x3-tunnel-rhino.md), [08:AD63](x3/x3-tunnel-rhino.md) |
| `13:EA21` | [x3-toxic-seahorse](x3/x3-toxic-seahorse.md) | [13:E9E4](x3/x3-toxic-seahorse.md), [13:E9F5](x3/x3-toxic-seahorse.md), [13:EA0C](x3/x3-toxic-seahorse.md) |
| `13:F1BF` | [x3-volt-catfish](x3/x3-volt-catfish.md) | [13:F11F](x3/x3-volt-catfish.md), [13:F130](x3/x3-volt-catfish.md), [13:F147](x3/x3-volt-catfish.md) |
| `39:A26E` | [x3-blast-hornet](x3/x3-blast-hornet.md) | [39:A1A9](x3/x3-blast-hornet.md), [39:A1E2](x3/x3-blast-hornet.md), [39:A219](x3/x3-blast-hornet.md) |
| `3F:EC02` | [x3-tunnel-rhino](x3/x3-tunnel-rhino.md) | [3F:EA2F](x3/x3-tunnel-rhino.md), [3F:EA48](x3/x3-tunnel-rhino.md), [3F:EA4D](x3/x3-tunnel-rhino.md) |
| `00:81A3` | [x3-boot-scheduler](x3/x3-boot-scheduler.md) | [00:80AD](x3/x3-boot-scheduler.md), [00:B722](x3/x3-boot-scheduler.md) |
| `00:BD90` | [x3-stage-variant](x3/x3-stage-variant.md) | [00:BD51](x3/x3-fortress-boss.md), [00:BD8B](x3/x3-stage-variant.md) |
| `00:BE98` | [x3-fortress-boss](x3/x3-fortress-boss.md), [x3-stage-variant](x3/x3-stage-variant.md) | [00:BD12](x3/x3-fortress-boss.md), [00:BD56](x3/x3-fortress-boss.md) |
| `00:DED3` | [x3-proximity](x3/x3-proximity.md) | [00:DE87](x3/x3-proximity.md), [00:DEC0](x3/x3-proximity.md) |
| `00:DF9D` | [x3-proximity](x3/x3-proximity.md) | [00:DEE6](x3/x3-proximity.md), [00:DF08](x3/x3-proximity.md) |
| `00:E5CC` | [x3-checkpoint-loader](x3/x3-checkpoint-loader.md) | [00:A10B](x3/x3-checkpoint-loader.md), [04:8182](x3/x3-checkpoint-loader.md) |
| `01:872C` | [x3-armor-shield](x3/x3-armor-shield.md) | [01:86F1](x3/x3-armor-shield.md), [01:8707](x3/x3-armor-shield.md) |
| `01:9AA1` | [x3-triad-thunder](x3/x3-triad-thunder.md) | [01:9B45](x3/x3-triad-thunder.md), [01:9B89](x3/x3-triad-thunder.md) |
| `01:9E8A` | [x3-triad-thunder](x3/x3-triad-thunder.md) | [01:9E39](x3/x3-triad-thunder.md), [01:9E76](x3/x3-triad-thunder.md) |
| `01:A93A` | [x3-frost-shield](x3/x3-frost-shield.md) | [01:A822](x3/x3-frost-shield.md), [01:A911](x3/x3-frost-shield.md) |
| `01:BF62` | [x3-tornado-fang](x3/x3-tornado-fang.md) | [01:BE87](x3/x3-tornado-fang.md), [01:BEE9](x3/x3-tornado-fang.md) |
| `01:BFC4` | [x3-tornado-fang](x3/x3-tornado-fang.md) | [01:BE8A](x3/x3-tornado-fang.md), [01:BEF8](x3/x3-tornado-fang.md) |
| `01:E037` | [x3-boss-door](x3/x3-boss-door.md) | [00:F4EB](x3/x3-boss-door.md), [00:F50E](x3/x3-boss-door.md) |
| `01:E3DD` | [x3-boss-door](x3/x3-boss-door.md) | [01:E11D](x3/x3-boss-door.md), [01:E1A7](x3/x3-boss-door.md) |
| `02:D58A` | [x3-boss-door](x3/x3-boss-door.md) | [01:E048](x3/x3-boss-door.md), [13:C45C](x3/x3-capsule.md) |
| `02:FEEF` | [x3-map-animation](x3/x3-map-animation.md) | [02:FED1](x3/x3-map-animation.md), [02:FEE1](x3/x3-map-animation.md) |
| `03:CF94` | [x3-blizzard-buffalo](x3/x3-blizzard-buffalo.md) | [03:CC87](x3/x3-blizzard-buffalo.md), [03:CF8C](x3/x3-blizzard-buffalo.md) |
| `03:D890` | [x3-ride-dock](x3/x3-ride-dock.md) | [03:D918](x3/x3-ride-dock.md), [03:D934](x3/x3-ride-dock.md) |
| `03:DB5E` | [x3-ride-dock](x3/x3-ride-dock.md) | [03:D829](x3/x3-ride-dock.md), [03:D92A](x3/x3-ride-dock.md) |
| `04:84DA` | [x3-air-dash](x3/x3-air-dash.md) | [04:84A7](x3/x3-air-dash.md), [04:84B3](x3/x3-air-dash.md) |
| `04:8951` | [x3-wall-contact](x3/x3-wall-contact.md) | [04:889E](x3/x3-wall-contact.md), [04:88C6](x3/x3-wall-contact.md) |
| `04:9CDC` | [x3-z-saber](x3/x3-z-saber.md) | [04:955A](x3/x3-z-saber.md), [04:9C03](x3/x3-z-saber.md) |
| `04:A4CA` | [x3-hyper-charge](x3/x3-hyper-charge.md) | [04:A37A](x3/x3-hyper-charge.md), [04:A450](x3/x3-hyper-charge.md) |
| `04:A78D` | [x3-wall-contact](x3/x3-wall-contact.md) | [04:8585](x3/x3-wall-contact.md), [04:86C1](x3/x3-armor-shield.md) |
| `04:A7A1` | [x3-air-dash](x3/x3-air-dash.md) | [04:A932](x3/x3-vertical-dash.md), [04:A9DA](x3/x3-vertical-dash.md) |
| `04:A7BC` | [x3-vertical-dash](x3/x3-vertical-dash.md) | [04:A935](x3/x3-vertical-dash.md), [04:A9DD](x3/x3-vertical-dash.md) |
| `04:A881` | [x3-z-saber](x3/x3-z-saber.md) | [04:9B89](x3/x3-z-saber.md), [04:AF07](x3/x3-z-saber.md) |
| `04:A896` | [x3-z-saber](x3/x3-z-saber.md) | [04:9542](x3/x3-z-saber.md), [04:AF0F](x3/x3-z-saber.md) |
| `04:A95B` | [x3-vertical-dash](x3/x3-vertical-dash.md) | [04:A920](x3/x3-vertical-dash.md), [04:A9CB](x3/x3-vertical-dash.md) |
| `04:AD9C` | [x3-z-saber](x3/x3-z-saber.md) | [04:9CF2](x3/x3-z-saber.md), [04:AEF6](x3/x3-z-saber.md) |
| `04:AE1F` | [x3-z-saber](x3/x3-z-saber.md) | [04:AB2E](x3/x3-hyper-charge.md), [04:AF0A](x3/x3-z-saber.md) |
| `04:B540` | [x3-air-dash](x3/x3-air-dash.md) | [04:84C9](x3/x3-air-dash.md), [04:859C](x3/x3-air-dash.md) |
| `04:C1E5` | [x3-terrain-motion](x3/x3-terrain-motion.md) | [04:C10E](x3/x3-checkpoint-loader.md), [04:C954](x3/x3-terrain-motion.md) |
| `04:C5EB` | [x3-terrain-motion](x3/x3-terrain-motion.md) | [04:C92A](x3/x3-terrain-motion.md), [04:C938](x3/x3-terrain-motion.md) |
| `04:C9E3` | [x3-player-states](x3/x3-player-states.md) | [04:832D](x3/x3-player-states.md), [04:A98B](x3/x3-vertical-dash.md) |
| `04:CAD9` | [x3-player-states](x3/x3-player-states.md) | [04:CB01](x3/x3-player-states.md), [04:CB19](x3/x3-player-states.md) |
| `04:CAFB` | [x3-player-states](x3/x3-player-states.md) | [04:8008](x3/x3-player-states.md), [04:AF8E](x3/x3-player-states.md) |
| `04:CE3C` | [x3-armor-shield](x3/x3-armor-shield.md) | [04:CDE0](x3/x3-armor-shield.md), [04:D08C](x3/x3-armor-shield.md) |
| `13:C4F3` | [x3-capsule](x3/x3-capsule.md) | [13:C34A](x3/x3-capsule.md), [13:C3BA](x3/x3-capsule.md) |
| `13:E91A` | [x3-toxic-seahorse](x3/x3-toxic-seahorse.md) | [13:E629](x3/x3-toxic-seahorse.md), [13:E89C](x3/x3-toxic-seahorse.md) |
| `13:F949` | [x3-gravity-beetle](x3/x3-gravity-beetle.md) | [13:F8B1](x3/x3-gravity-beetle.md), [13:F8EC](x3/x3-gravity-beetle.md) |
| `39:A160` | [x3-blast-hornet](x3/x3-blast-hornet.md) | [39:9EA4](x3/x3-blast-hornet.md), [39:A03A](x3/x3-blast-hornet.md) |
| `39:A299` | [x3-blast-hornet](x3/x3-blast-hornet.md) | [39:9FDE](x3/x3-blast-hornet.md), [39:9FE7](x3/x3-blast-hornet.md) |
| `3A:FA94` | [x3-fortress-boss](x3/x3-fortress-boss.md) | [3A:FA6B](x3/x3-fortress-boss.md), [3A:FA70](x3/x3-fortress-boss.md) |
| `3F:EC48` | [x3-tunnel-rhino](x3/x3-tunnel-rhino.md) | [3F:EC0A](x3/x3-tunnel-rhino.md), [3F:EC22](x3/x3-tunnel-rhino.md) |
| `00:80C1` | [x3-boot-scheduler](x3/x3-boot-scheduler.md) | [00:8012](x3/x3-boot-scheduler.md) |
| `00:8590` | [x3-boot-scheduler](x3/x3-boot-scheduler.md) | [00:80B0](x3/x3-boot-scheduler.md) |
| `00:A1C9` | [x3-checkpoint-loader](x3/x3-checkpoint-loader.md) | [00:A552](x3/x3-checkpoint-loader.md) |
| `00:A1D0` | [x3-checkpoint-loader](x3/x3-checkpoint-loader.md) | [00:9F93](x3/x3-checkpoint-loader.md) |
| `00:B47A` | [x3-boot-scheduler](x3/x3-boot-scheduler.md) | [00:81DC](x3/x3-boot-scheduler.md) |
| `00:B711` | [x3-boot-scheduler](x3/x3-boot-scheduler.md) | [00:B498](x3/x3-boot-scheduler.md) |
| `00:BD0C` | [x3-fortress-boss](x3/x3-fortress-boss.md), [x3-stage-variant](x3/x3-stage-variant.md) | [00:A277](x3/x3-checkpoint-loader.md) |
| `00:BE3B` | [x3-stage-variant](x3/x3-stage-variant.md) | [00:BD92](x3/x3-stage-variant.md) |
| `00:BE81` | [x3-stage-variant](x3/x3-stage-variant.md) | [00:BD0F](x3/x3-fortress-boss.md) |
| `00:D8BF` | [x3-boot-scheduler](x3/x3-boot-scheduler.md) | [00:8016](x3/x3-boot-scheduler.md) |
| `00:DAF0` | [x3-boss-door](x3/x3-boss-door.md) | [00:DAAC](x3/x3-boss-door.md) |
| `00:DAFA` | [x3-boss-door](x3/x3-boss-door.md) | [00:DAD0](x3/x3-boss-door.md) |
| `00:DBEF` | [x3-buster-hit](x3/x3-buster-hit.md), [x3-triad-thunder](x3/x3-triad-thunder.md) | [00:DBAB](x3/x3-buster-hit.md) |
| `00:DC4C` | [x3-armor-shield](x3/x3-armor-shield.md) | [00:DC31](x3/x3-armor-shield.md) |
| `00:DF1E` | [x3-proximity](x3/x3-proximity.md) | [00:DF9A](x3/x3-proximity.md) |
| `00:E04A` | [x3-camera-scroll](x3/x3-camera-scroll.md) | [00:E044](x3/x3-camera-scroll.md) |
| `00:E069` | [x3-camera-scroll](x3/x3-camera-scroll.md) | [00:E041](x3/x3-camera-scroll.md) |
| `00:E088` | [x3-camera-scroll](x3/x3-camera-scroll.md) | [00:E03E](x3/x3-camera-scroll.md) |
| `00:E0A7` | [x3-camera-scroll](x3/x3-camera-scroll.md) | [00:E03B](x3/x3-camera-scroll.md) |
| `00:E2A2` | [x3-camera-scroll](x3/x3-camera-scroll.md) | [00:E047](x3/x3-camera-scroll.md) |
| `00:E317` | [x3-camera-scroll](x3/x3-camera-scroll.md) | [00:DFDA](x3/x3-camera-scroll.md) |
| `00:E348` | [x3-camera-scroll](x3/x3-camera-scroll.md) | [00:DFE4](x3/x3-camera-scroll.md) |
| `00:E379` | [x3-camera-scroll](x3/x3-camera-scroll.md) | [00:DFE7](x3/x3-camera-scroll.md) |
| `00:E552` | [x3-checkpoint-loader](x3/x3-checkpoint-loader.md) | [00:A282](x3/x3-checkpoint-loader.md) |
| `00:E5EC` | [x3-checkpoint-loader](x3/x3-checkpoint-loader.md) | [04:9241](x3/x3-checkpoint-loader.md) |
| `01:827C` | [x3-checkpoint-loader](x3/x3-checkpoint-loader.md) | [00:E5C6](x3/x3-checkpoint-loader.md) |
| `01:8280` | [x3-checkpoint-loader](x3/x3-checkpoint-loader.md) | [01:827C](x3/x3-checkpoint-loader.md) |
| `01:8671` | [x3-armor-shield](x3/x3-armor-shield.md) | [00:F8C9](x3/x3-armor-shield.md) |
| `01:8721` | [x3-armor-shield](x3/x3-armor-shield.md) | [01:86C2](x3/x3-armor-shield.md) |
| `01:88D2` | [x3-buster-hit](x3/x3-buster-hit.md) | [00:F7F4](x3/x3-buster-hit.md) |
| `01:8B6B` | [x3-buster-hit](x3/x3-buster-hit.md) | [01:88E2](x3/x3-buster-hit.md) |
| `01:9CD3` | [x3-triad-thunder](x3/x3-triad-thunder.md) | [80:F87B](x3/x3-triad-thunder.md) |
| `01:9DA4` | [x3-triad-thunder](x3/x3-triad-thunder.md) | [01:9ECE](x3/x3-triad-thunder.md) |
| `01:9E4E` | [x3-triad-thunder](x3/x3-triad-thunder.md) | [01:9DA1](x3/x3-triad-thunder.md) |
| `01:BFFE` | [x3-tornado-fang](x3/x3-tornado-fang.md) | [01:BFE0](x3/x3-tornado-fang.md) |
| `01:C030` | [x3-tornado-fang](x3/x3-tornado-fang.md) | [01:BEFB](x3/x3-tornado-fang.md) |
| `01:EBBC` | [x3-doppler-route](x3/x3-doppler-route.md) | [01:ECF0](x3/x3-doppler-route.md) |
| `01:F0E6` | [x3-doppler-route](x3/x3-doppler-route.md) | [01:EBD4](x3/x3-doppler-route.md) |
| `02:C411` | [x3-fortress-boss](x3/x3-fortress-boss.md) | [3A:FAB8](x3/x3-fortress-boss.md) |
| `02:C467` | [x3-fortress-boss](x3/x3-fortress-boss.md) | [02:C4E8](x3/x3-fortress-boss.md) |
| `02:C4EB` | [x3-fortress-boss](x3/x3-fortress-boss.md) | [02:C44B](x3/x3-fortress-boss.md) |
| `02:D812` | [x3-vertical-dash](x3/x3-vertical-dash.md) | [04:B867](x3/x3-vertical-dash.md) |
| `02:D832` | [x3-proximity](x3/x3-proximity.md) | [00:DF3B](x3/x3-proximity.md) |
| `02:D873` | [x3-armor-shield](x3/x3-armor-shield.md) | [04:8820](x3/x3-armor-shield.md) |
| `02:D8A7` | [x3-capsule](x3/x3-capsule.md), [x3-proximity](x3/x3-proximity.md) | [13:C4F6](x3/x3-capsule.md) |
| `02:DA99` | [x3-neon-tiger](x3/x3-neon-tiger.md) | [13:E1DC](x3/x3-neon-tiger.md) |
| `02:DAB8` | [x3-neon-tiger](x3/x3-neon-tiger.md) | [13:E1E4](x3/x3-neon-tiger.md) |
| `02:E17F` | [x3-ride-dock](x3/x3-ride-dock.md) | [03:D715](x3/x3-ride-dock.md) |
| `02:FE6C` | [x3-map-animation](x3/x3-map-animation.md) | [00:F6A4](x3/x3-map-animation.md) |
| `03:CA5F` | [x3-boss-damage](x3/x3-boss-damage.md) | [03:CA15](x3/x3-blizzard-buffalo.md) |
| `03:CBA6` | [x3-boss-damage](x3/x3-boss-damage.md) | [03:CD36](x3/x3-boss-damage.md) |
| `03:CF4D` | [x3-blizzard-buffalo](x3/x3-blizzard-buffalo.md) | [03:CC63](x3/x3-blizzard-buffalo.md) |
| `03:CFB4` | [x3-blizzard-buffalo](x3/x3-blizzard-buffalo.md) | [03:CC8A](x3/x3-blizzard-buffalo.md) |
| `03:D5F4` | [x3-crush-crawfish](x3/x3-crush-crawfish.md) | [03:D464](x3/x3-crush-crawfish.md) |
| `03:D664` | [x3-crush-crawfish](x3/x3-crush-crawfish.md) | [03:D5FC](x3/x3-crush-crawfish.md) |
| `03:D6B3` | [x3-ride-dock](x3/x3-ride-dock.md) | [00:FBF2](x3/x3-ride-dock.md) |
| `03:DAA8` | [x3-ride-dock](x3/x3-ride-dock.md) | [03:D94F](x3/x3-ride-dock.md) |
| `03:DAB2` | [x3-ride-dock](x3/x3-ride-dock.md) | [03:D70D](x3/x3-ride-dock.md) |
| `03:DBC5` | [x3-ride-dock](x3/x3-ride-dock.md) | [03:D78E](x3/x3-ride-dock.md) |
| `04:8000` | [x3-boss-door](x3/x3-boss-door.md), [x3-player-states](x3/x3-player-states.md) | [00:D98B](x3/x3-boss-door.md) |
| `04:845C` | [x3-air-dash](x3/x3-air-dash.md) | [04:841F](x3/x3-player-states.md) |
| `04:A55A` | [x3-hyper-charge](x3/x3-hyper-charge.md) | [04:A52F](x3/x3-hyper-charge.md) |
| `04:A600` | [x3-z-saber](x3/x3-z-saber.md) | [04:8248](x3/x3-boss-door.md) |
| `04:A6D4` | [x3-boss-door](x3/x3-boss-door.md), [x3-player-states](x3/x3-player-states.md) | [04:8217](x3/x3-boss-door.md) |
| `04:A7AF` | [x3-air-dash](x3/x3-air-dash.md) | [04:8B18](x3/x3-air-dash.md) |
| `04:A7C3` | [x3-vertical-dash](x3/x3-vertical-dash.md) | [04:8C48](x3/x3-vertical-dash.md) |
| `04:A8C8` | [x3-vertical-dash](x3/x3-vertical-dash.md) | [04:820A](x3/x3-player-states.md) |
| `04:AA46` | [x3-hyper-charge](x3/x3-hyper-charge.md) | [04:8204](x3/x3-hyper-charge.md) |
| `04:AA92` | [x3-hyper-charge](x3/x3-hyper-charge.md) | [04:AB5D](x3/x3-hyper-charge.md) |
| `04:AB61` | [x3-z-saber](x3/x3-z-saber.md) | [04:8207](x3/x3-hyper-charge.md) |
| `04:AEBD` | [x3-z-saber](x3/x3-z-saber.md) | [04:AB64](x3/x3-z-saber.md) |
| `04:AF8E` | [x3-player-states](x3/x3-player-states.md) | [04:8444](x3/x3-player-states.md) |
| `04:B55A` | [x3-vertical-dash](x3/x3-vertical-dash.md) | [04:8C43](x3/x3-vertical-dash.md) |
| `04:B563` | [x3-air-dash](x3/x3-air-dash.md) | [04:8B13](x3/x3-air-dash.md) |
| `04:B58A` | [x3-checkpoint-loader](x3/x3-checkpoint-loader.md) | [00:DA01](x3/x3-checkpoint-loader.md) |
| `04:B867` | [x3-vertical-dash](x3/x3-vertical-dash.md) | [04:8C58](x3/x3-vertical-dash.md) |
| `04:B876` | [x3-terrain-motion](x3/x3-terrain-motion.md) | [04:806E](x3/x3-terrain-motion.md) |
| `04:B892` | [x3-terrain-motion](x3/x3-terrain-motion.md) | [04:8071](x3/x3-terrain-motion.md) |
| `04:B8AC` | [x3-terrain-motion](x3/x3-terrain-motion.md) | [04:8074](x3/x3-terrain-motion.md) |
| `04:B8DE` | [x3-terrain-motion](x3/x3-terrain-motion.md) | [04:8077](x3/x3-terrain-motion.md) |
| `04:BC02` | [x3-map-animation](x3/x3-map-animation.md) | [02:FEE6](x3/x3-map-animation.md) |
| `04:BC2D` | [x3-map-animation](x3/x3-map-animation.md) | [02:FEDD](x3/x3-map-animation.md) |
| `04:BF72` | [x3-ride-dock](x3/x3-ride-dock.md) | [03:D733](x3/x3-ride-dock.md) |
| `04:BFAE` | [x3-ride-dock](x3/x3-ride-dock.md) | [03:D725](x3/x3-ride-dock.md) |
| `04:BFCF` | [x3-ride-dock](x3/x3-ride-dock.md) | [04:BF9C](x3/x3-ride-dock.md) |
| `04:C126` | [x3-checkpoint-loader](x3/x3-checkpoint-loader.md) | [04:C111](x3/x3-checkpoint-loader.md) |
| `04:CBBF` | [x3-buster-hit](x3/x3-buster-hit.md) | [04:CB37](x3/x3-blizzard-buffalo.md) |
| `04:CD6A` | [x3-armor-shield](x3/x3-armor-shield.md), [x3-blizzard-buffalo](x3/x3-blizzard-buffalo.md) | [04:CB56](x3/x3-blizzard-buffalo.md) |
| `04:CEDC` | [x3-buster-hit](x3/x3-buster-hit.md) | [04:CBB0](x3/x3-buster-hit.md) |
| `04:CFA3` | [x3-buster-hit](x3/x3-buster-hit.md) | [04:CF1F](x3/x3-buster-hit.md) |
| `04:D034` | [x3-blizzard-buffalo](x3/x3-blizzard-buffalo.md) | [03:CC5F](x3/x3-blizzard-buffalo.md) |
| `04:D0E8` | [x3-boss-door](x3/x3-boss-door.md) | [01:E0F1](x3/x3-boss-door.md) |
| `04:D130` | [x3-boss-door](x3/x3-boss-door.md) | [01:E182](x3/x3-boss-door.md) |
| `04:D19E` | [x3-boss-door](x3/x3-boss-door.md) | [01:E186](x3/x3-boss-door.md) |
| `04:D1B9` | [x3-boss-door](x3/x3-boss-door.md) | [01:E1E8](x3/x3-boss-door.md) |
| `04:D323` | [x3-blast-hornet](x3/x3-blast-hornet.md) | [39:9F6A](x3/x3-blast-hornet.md) |
| `04:D3E8` | [x3-fortress-boss](x3/x3-fortress-boss.md) | [3A:FA62](x3/x3-fortress-boss.md) |
| `05:A96C` | [x3-doppler-route](x3/x3-doppler-route.md) | [05:A8D8](x3/x3-doppler-route.md) |
| `05:AA06` | [x3-doppler-route](x3/x3-doppler-route.md) | [05:A9AF](x3/x3-doppler-route.md) |
| `05:C7C0` | [x3-capsule](x3/x3-capsule.md) | [05:C79E](x3/x3-capsule.md) |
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
| `13:E401` | [x3-neon-tiger](x3/x3-neon-tiger.md) | [13:E207](x3/x3-neon-tiger.md) |
| `13:E461` | [x3-neon-tiger](x3/x3-neon-tiger.md) | [13:E409](x3/x3-neon-tiger.md) |
| `13:E641` | [x3-toxic-seahorse](x3/x3-toxic-seahorse.md) | [13:E4C3](x3/x3-toxic-seahorse.md) |
| `13:E699` | [x3-toxic-seahorse](x3/x3-toxic-seahorse.md) | [13:E4C0](x3/x3-toxic-seahorse.md) |
| `13:E9BF` | [x3-toxic-seahorse](x3/x3-toxic-seahorse.md) | [13:E4DC](x3/x3-toxic-seahorse.md) |
| `13:E9DC` | [x3-toxic-seahorse](x3/x3-toxic-seahorse.md) | [13:E948](x3/x3-toxic-seahorse.md) |
| `13:EA04` | [x3-toxic-seahorse](x3/x3-toxic-seahorse.md) | [13:E8B9](x3/x3-toxic-seahorse.md) |
| `13:F117` | [x3-volt-catfish](x3/x3-volt-catfish.md) | [13:EFA5](x3/x3-volt-catfish.md) |
| `13:F13F` | [x3-volt-catfish](x3/x3-volt-catfish.md) | [13:EFF8](x3/x3-volt-catfish.md) |
| `13:F1F9` | [x3-volt-catfish](x3/x3-volt-catfish.md) | [13:EF62](x3/x3-volt-catfish.md) |
| `13:F20A` | [x3-volt-catfish](x3/x3-volt-catfish.md) | [13:F201](x3/x3-volt-catfish.md) |
| `39:9BA9` | [x3-blast-hornet](x3/x3-blast-hornet.md) | [80:FCA6](x3/x3-blast-hornet.md) |
| `39:A1A1` | [x3-blast-hornet](x3/x3-blast-hornet.md) | [39:A0A1](x3/x3-blast-hornet.md) |
| `39:A1DA` | [x3-blast-hornet](x3/x3-blast-hornet.md) | [39:A017](x3/x3-blast-hornet.md) |
| `39:A211` | [x3-blast-hornet](x3/x3-blast-hornet.md) | [39:A056](x3/x3-blast-hornet.md) |
| `3A:FA48` | [x3-fortress-boss](x3/x3-fortress-boss.md) | [00:F7A2](x3/x3-fortress-boss.md) |
| `3F:EB27` | [x3-tunnel-rhino](x3/x3-tunnel-rhino.md) | [3F:E86C](x3/x3-tunnel-rhino.md) |
| `3F:EC1A` | [x3-tunnel-rhino](x3/x3-tunnel-rhino.md) | [3F:EA80](x3/x3-tunnel-rhino.md) |
| `7E:2000` | [x3-interrupts](x3/x3-interrupts.md) | [06:8075](x3/x3-boot-scheduler.md) |
| `7E:22E0` | [x3-interrupts](x3/x3-interrupts.md) | [08:8024](x3/x3-interrupts.md) |
| `7E:23C0` | [x3-interrupts](x3/x3-interrupts.md) | [06:8079](x3/x3-boot-scheduler.md) |
| `7E:25DC` | [x3-interrupts](x3/x3-interrupts.md) | [08:803A](x3/x3-interrupts.md) |
| `80:DAA0` | [x3-boss-door](x3/x3-boss-door.md) | [80:D9C8](x3/x3-blast-hornet.md) |
| `80:DAC2` | [x3-boss-door](x3/x3-boss-door.md) | [80:D9C3](x3/x3-blast-hornet.md) |
| `80:DC59` | [x3-blast-hornet](x3/x3-blast-hornet.md), [x3-gravity-beetle](x3/x3-gravity-beetle.md) | [80:D9BB](x3/x3-blast-hornet.md) |
| `80:DCA9` | [x3-blast-hornet](x3/x3-blast-hornet.md), [x3-gravity-beetle](x3/x3-gravity-beetle.md) | [80:DC65](x3/x3-blast-hornet.md) |
| `80:DCC0` | [x3-blast-hornet](x3/x3-blast-hornet.md) | [80:D9D5](x3/x3-blast-hornet.md) |
| `80:DD10` | [x3-blast-hornet](x3/x3-blast-hornet.md), [x3-capsule](x3/x3-capsule.md) | [80:DCCC](x3/x3-blast-hornet.md) |

## Targets without a listing (127)

| Target | Reviews | Sites |
| --- | --- | --- |
| `01:802B` | — | [00:C4CA](x3/x3-doppler-route.md), [00:C504](x3/x3-doppler-route.md), [01:9D21](x3/x3-triad-thunder.md), [01:9D4C](x3/x3-triad-thunder.md), [01:A95C](x3/x3-frost-shield.md), [01:A9F1](x3/x3-frost-shield.md), [01:BE9E](x3/x3-tornado-fang.md), [01:E162](x3/x3-boss-door.md), [01:E1F6](x3/x3-boss-door.md), [01:E1FD](x3/x3-boss-door.md), [03:D46D](x3/x3-crush-crawfish.md), [03:D8F0](x3/x3-ride-dock.md), [03:D8FC](x3/x3-ride-dock.md), [04:8470](x3/x3-air-dash.md), [04:8852](x3/x3-wall-contact.md), [04:896B](x3/x3-wall-contact.md), [04:8AC4](x3/x3-air-dash.md), [04:8C67](x3/x3-vertical-dash.md), [04:920D](x3/x3-checkpoint-loader.md), [04:AABA](x3/x3-hyper-charge.md), [04:AB21](x3/x3-hyper-charge.md), [04:CDC8](x3/x3-armor-shield.md), [04:CDF7](x3/x3-armor-shield.md), [04:D0BA](x3/x3-armor-shield.md), [08:A336](x3/x3-blast-hornet.md), [08:A6C0](x3/x3-gravity-beetle.md), [08:ACE6](x3/x3-tunnel-rhino.md), [08:ADFB](x3/x3-tunnel-rhino.md), [13:E1FF](x3/x3-neon-tiger.md), [13:E241](x3/x3-neon-tiger.md), [13:E61C](x3/x3-toxic-seahorse.md), [13:E734](x3/x3-toxic-seahorse.md), [13:E94D](x3/x3-toxic-seahorse.md), [13:EF6B](x3/x3-volt-catfish.md), [13:EF7C](x3/x3-volt-catfish.md), [13:EFAF](x3/x3-volt-catfish.md), [13:EFD9](x3/x3-volt-catfish.md), [3F:E8B2](x3/x3-tunnel-rhino.md), [3F:EA89](x3/x3-tunnel-rhino.md) |
| `04:A63C` | — | [04:82E9](x3/x3-player-states.md), [04:838D](x3/x3-player-states.md), [04:83F6](x3/x3-player-states.md), [04:8474](x3/x3-air-dash.md), [04:84E3](x3/x3-air-dash.md), [04:8868](x3/x3-wall-contact.md), [04:8987](x3/x3-wall-contact.md), [04:8AC8](x3/x3-air-dash.md), [04:8B95](x3/x3-air-dash.md), [04:91F5](x3/x3-checkpoint-loader.md) |
| `01:8000` | — | [03:CA61](x3/x3-boss-damage.md), [04:CF34](x3/x3-buster-hit.md), [04:CF48](x3/x3-buster-hit.md), [04:D6E3](x3/x3-crush-crawfish.md), [13:E68F](x3/x3-toxic-seahorse.md), [13:E7E6](x3/x3-toxic-seahorse.md), [13:E82C](x3/x3-toxic-seahorse.md), [3F:E8D3](x3/x3-tunnel-rhino.md) |
| `04:A32F` | — | [04:840D](x3/x3-player-states.md), [04:848B](x3/x3-air-dash.md), [04:8514](x3/x3-air-dash.md), [04:88D5](x3/x3-wall-contact.md), [04:899E](x3/x3-wall-contact.md), [04:8B04](x3/x3-air-dash.md), [04:AE94](x3/x3-hyper-charge.md) |
| `04:B645` | — | [04:82DE](x3/x3-player-states.md), [04:8B86](x3/x3-air-dash.md), [04:8BD6](x3/x3-vertical-dash.md), [04:91F8](x3/x3-checkpoint-loader.md), [04:94FC](x3/x3-z-saber.md), [04:9B47](x3/x3-z-saber.md) |
| `04:A407` | — | [04:8310](x3/x3-player-states.md), [04:83A4](x3/x3-player-states.md), [04:888E](x3/x3-wall-contact.md), [04:8BAC](x3/x3-air-dash.md), [04:AE89](x3/x3-hyper-charge.md) |
| `04:BCA2` | — | [03:CA5B](x3/x3-boss-damage.md), [03:D273](x3/x3-crush-crawfish.md), [08:A814](x3/x3-crush-crawfish.md), [13:E5A2](x3/x3-toxic-seahorse.md), [13:E6C4](x3/x3-toxic-seahorse.md) |
| `01:8CA4` | — | [01:A75E](x3/x3-frost-shield.md), [01:A77B](x3/x3-frost-shield.md), [01:A7A6](x3/x3-frost-shield.md), [01:BFCE](x3/x3-tornado-fang.md) |
| `04:A6FE` | — | [04:831F](x3/x3-player-states.md), [04:83B3](x3/x3-player-states.md), [04:841C](x3/x3-player-states.md), [04:9536](x3/x3-z-saber.md) |
| `04:C988` | — | [04:8319](x3/x3-player-states.md), [04:83AD](x3/x3-player-states.md), [04:8416](x3/x3-player-states.md), [04:88F5](x3/x3-wall-contact.md) |
| `00:84BC` | — | [05:AA2B](x3/x3-doppler-route.md), [13:E50E](x3/x3-toxic-seahorse.md), [13:E63C](x3/x3-toxic-seahorse.md) |
| `00:856D` | — | [01:E156](x3/x3-boss-door.md), [01:E15C](x3/x3-boss-door.md), [05:A588](x3/x3-doppler-route.md) |
| `00:872F` | — | [01:86A7](x3/x3-armor-shield.md), [01:8751](x3/x3-armor-shield.md), [01:A70B](x3/x3-frost-shield.md) |
| `01:8CB3` | — | [01:9D9B](x3/x3-triad-thunder.md), [01:9DDA](x3/x3-triad-thunder.md), [01:9E64](x3/x3-triad-thunder.md) |
| `03:CDE0` | — | [03:CC46](x3/x3-blizzard-buffalo.md), [03:CC84](x3/x3-blizzard-buffalo.md), [03:CCB0](x3/x3-blizzard-buffalo.md) |
| `04:A89D` | — | [04:836E](x3/x3-player-states.md), [04:84C3](x3/x3-air-dash.md), [04:85B0](x3/x3-air-dash.md) |
| `04:B723` | — | [04:8365](x3/x3-player-states.md), [04:84BA](x3/x3-air-dash.md), [04:85A7](x3/x3-air-dash.md) |
| `04:BE4F` | — | [01:A6B6](x3/x3-frost-shield.md), [01:A72E](x3/x3-frost-shield.md), [01:BFD8](x3/x3-tornado-fang.md) |
| `04:CA52` | — | [04:88FB](x3/x3-wall-contact.md), [04:89C6](x3/x3-wall-contact.md), [04:A901](x3/x3-vertical-dash.md) |
| `04:D5A2` | — | [13:EF49](x3/x3-volt-catfish.md), [13:EFC5](x3/x3-volt-catfish.md), [13:EFEB](x3/x3-volt-catfish.md) |
| `04:D8CF` | — | [13:E4D1](x3/x3-toxic-seahorse.md), [13:E512](x3/x3-toxic-seahorse.md), [13:E9BF](x3/x3-toxic-seahorse.md) |
| `3F:EB94` | — | [3F:E904](x3/x3-tunnel-rhino.md), [3F:E920](x3/x3-tunnel-rhino.md), [3F:EA96](x3/x3-tunnel-rhino.md) |
| `00:B1DC` | — | [05:AA1F](x3/x3-doppler-route.md), [13:E51D](x3/x3-toxic-seahorse.md) |
| `01:E317` | — | [01:E13F](x3/x3-boss-door.md), [01:E18A](x3/x3-boss-door.md) |
| `02:E016` | — | [13:E7D8](x3/x3-toxic-seahorse.md), [13:E889](x3/x3-toxic-seahorse.md) |
| `04:A402` | — | [04:A377](x3/x3-hyper-charge.md), [04:A37F](x3/x3-hyper-charge.md) |
| `04:A85D` | — | [04:891F](x3/x3-wall-contact.md), [04:8A0E](x3/x3-wall-contact.md) |
| `04:AD76` | — | [04:AC4C](x3/x3-z-saber.md), [04:B0BF](x3/x3-hyper-charge.md) |
| `04:B497` | — | [04:8B28](x3/x3-air-dash.md), [04:8C6D](x3/x3-vertical-dash.md) |
| `04:B658` | — | [04:8AEB](x3/x3-air-dash.md), [04:8C30](x3/x3-vertical-dash.md) |
| `04:B6D0` | — | [01:E103](x3/x3-boss-door.md), [03:D7B5](x3/x3-ride-dock.md) |
| `04:B6D6` | — | [04:AA8B](x3/x3-hyper-charge.md), [04:ADA6](x3/x3-z-saber.md) |
| `04:B871` | — | [04:8A23](x3/x3-wall-contact.md), [04:922D](x3/x3-checkpoint-loader.md) |
| `04:BE53` | — | [04:CA04](x3/x3-player-states.md), [04:CA20](x3/x3-player-states.md) |
| `04:D06F` | — | [04:8916](x3/x3-wall-contact.md), [04:8A05](x3/x3-wall-contact.md) |
| `04:D4C9` | — | [01:E12D](x3/x3-boss-door.md), [03:D7A1](x3/x3-ride-dock.md) |
| `04:D757` | — | [01:8968](x3/x3-buster-hit.md), [01:A869](x3/x3-frost-shield.md) |
| `13:E3BF` | — | [13:E26A](x3/x3-neon-tiger.md), [13:E26F](x3/x3-neon-tiger.md) |
| `3F:EC7D` | — | [3F:E88D](x3/x3-tunnel-rhino.md), [3F:E8E0](x3/x3-tunnel-rhino.md) |
| `7E:2043` | — | [08:830B](x3/x3-interrupts.md), [08:833F](x3/x3-interrupts.md) |
| `7E:219D` | — | [08:830E](x3/x3-interrupts.md), [08:8342](x3/x3-interrupts.md) |
| `00:80F5` | — | [06:807D](x3/x3-boot-scheduler.md) |
| `00:850F` | — | [13:E502](x3/x3-toxic-seahorse.md) |
| `00:8669` | — | [00:9C06](x3/x3-camera-scroll.md) |
| `00:87D7` | — | [00:A27C](x3/x3-checkpoint-loader.md) |
| `00:B87B` | — | [00:DFEE](x3/x3-camera-scroll.md) |
| `00:B889` | — | [00:E0E3](x3/x3-camera-scroll.md) |
| `01:804A` | — | [05:A9A9](x3/x3-doppler-route.md) |
| `01:805B` | — | [05:C79A](x3/x3-capsule.md) |
| `01:9F08` | — | [01:9EFA](x3/x3-triad-thunder.md) |
| `01:A962` | — | [01:A7BC](x3/x3-frost-shield.md) |
| `01:AF4A` | — | [01:BEB4](x3/x3-tornado-fang.md) |
| `01:C046` | — | [01:BFF4](x3/x3-tornado-fang.md) |
| `01:E269` | — | [01:E21F](x3/x3-boss-door.md) |
| `01:F0C5` | — | [01:EBEF](x3/x3-doppler-route.md) |
| `02:C4EF` | — | [02:C4C8](x3/x3-fortress-boss.md) |
| `02:C55A` | — | [02:C4E5](x3/x3-fortress-boss.md) |
| `02:D611` | — | [03:DAA4](x3/x3-ride-dock.md) |
| `02:D719` | — | [01:892A](x3/x3-buster-hit.md) |
| `02:D7C2` | — | [01:A7E2](x3/x3-frost-shield.md) |
| `02:DB3F` | — | [13:E4AC](x3/x3-toxic-seahorse.md) |
| `02:DDFE` | — | [13:E4B6](x3/x3-toxic-seahorse.md) |
| `02:E0BA` | — | [13:E9B7](x3/x3-toxic-seahorse.md) |
| `02:E0E6` | — | [13:E9BB](x3/x3-toxic-seahorse.md) |
| `02:E24B` | — | [05:A94D](x3/x3-doppler-route.md) |
| `02:FCB1` | — | [05:A932](x3/x3-doppler-route.md) |
| `03:CE08` | — | [03:CD05](x3/x3-boss-damage.md) |
| `03:DAE7` | — | [03:D82C](x3/x3-ride-dock.md) |
| `03:DB3D` | — | [03:D82F](x3/x3-ride-dock.md) |
| `03:DB75` | — | [03:DA65](x3/x3-ride-dock.md) |
| `04:85B8` | — | [04:8520](x3/x3-air-dash.md) |
| `04:8C7F` | — | [03:D825](x3/x3-ride-dock.md) |
| `04:8CD4` | — | [03:D926](x3/x3-ride-dock.md) |
| `04:8E81` | — | [03:D7B1](x3/x3-ride-dock.md) |
| `04:9871` | — | [04:953F](x3/x3-z-saber.md) |
| `04:9CF7` | — | [04:94E0](x3/x3-z-saber.md) |
| `04:A4C5` | — | [04:A447](x3/x3-z-saber.md) |
| `04:A556` | — | [01:BEC4](x3/x3-tornado-fang.md) |
| `04:A767` | — | [04:851D](x3/x3-air-dash.md) |
| `04:A79A` | — | [04:A91D](x3/x3-vertical-dash.md) |
| `04:A7D0` | — | [04:8222](x3/x3-boss-door.md) |
| `04:A81C` | — | [04:9245](x3/x3-checkpoint-loader.md) |
| `04:A86C` | — | [04:81E1](x3/x3-boss-door.md) |
| `04:A873` | — | [04:AB29](x3/x3-hyper-charge.md) |
| `04:A888` | — | [04:AB35](x3/x3-hyper-charge.md) |
| `04:A8B3` | — | [04:835C](x3/x3-player-states.md) |
| `04:A93F` | — | [04:A90B](x3/x3-vertical-dash.md) |
| `04:A994` | — | [04:820D](x3/x3-player-states.md) |
| `04:A9E0` | — | [04:823C](x3/x3-boss-door.md) |
| `04:ADCA` | — | [04:AC57](x3/x3-z-saber.md) |
| `04:AE38` | — | [04:AB61](x3/x3-z-saber.md) |
| `04:AF13` | — | [04:AB67](x3/x3-z-saber.md) |
| `04:AFBF` | — | [04:804B](x3/x3-player-states.md) |
| `04:B104` | — | [04:8210](x3/x3-player-states.md) |
| `04:B162` | — | [04:801D](x3/x3-player-states.md) |
| `04:B1A8` | — | [04:8020](x3/x3-player-states.md) |
| `04:B209` | — | [04:8023](x3/x3-player-states.md) |
| `04:B264` | — | [04:8026](x3/x3-player-states.md) |
| `04:B332` | — | [04:8029](x3/x3-player-states.md) |
| `04:B3C4` | — | [04:8A26](x3/x3-wall-contact.md) |
| `04:B513` | — | [04:89FA](x3/x3-wall-contact.md) |
| `04:B5AD` | — | [04:8355](x3/x3-player-states.md) |
| `04:B5FB` | — | [04:8873](x3/x3-wall-contact.md) |
| `04:B6A2` | — | [04:AA9C](x3/x3-hyper-charge.md) |
| `04:B753` | — | [04:804E](x3/x3-player-states.md) |
| `04:B7C5` | — | [04:8051](x3/x3-player-states.md) |
| `04:BE62` | — | [04:C503](x3/x3-terrain-motion.md) |
| `04:BF1B` | — | [02:C4B3](x3/x3-fortress-boss.md) |
| `04:BF1F` | — | [02:C4B9](x3/x3-fortress-boss.md) |
| `04:CA30` | — | [03:D729](x3/x3-ride-dock.md) |
| `04:D06A` | — | [00:E30A](x3/x3-camera-scroll.md) |
| `04:D169` | — | [03:D937](x3/x3-ride-dock.md) |
| `04:D24B` | — | [03:D79D](x3/x3-ride-dock.md) |
| `04:D394` | — | [01:E125](x3/x3-boss-door.md) |
| `04:D4A3` | — | [01:E129](x3/x3-boss-door.md) |
| `04:D580` | — | [3F:E8AC](x3/x3-tunnel-rhino.md) |
| `04:D781` | — | [04:CFC8](x3/x3-buster-hit.md) |
| `04:D8E1` | — | [13:E9CF](x3/x3-toxic-seahorse.md) |
| `05:AAD1` | — | [05:AA06](x3/x3-doppler-route.md) |
| `05:C6C7` | — | [00:FC8D](x3/x3-capsule.md) |
| `08:A55F` | — | [08:A3EA](x3/x3-blast-hornet.md) |
| `13:C520` | — | [13:C34F](x3/x3-capsule.md) |
| `3F:E1C9` | — | [05:A978](x3/x3-doppler-route.md) |
| `3F:EB66` | — | [3F:E923](x3/x3-tunnel-rhino.md) |
| `7E:2388` | — | [08:8311](x3/x3-interrupts.md) |
| `7E:2409` | — | [08:802F](x3/x3-interrupts.md) |
| `80:DCE2` | — | [80:D9D0](x3/x3-blast-hornet.md) |
