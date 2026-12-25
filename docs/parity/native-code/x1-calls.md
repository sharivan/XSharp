# X1 direct calls and jumps

9,324 distinct instruction addresses covering 20,336 bytes, 789 pointer locations and 807 field descriptions. Descriptions can refer to the same field in different contexts.

The first column gives the runtime destination. The middle column links to the review that contains the destination, when available. The final column links to the source instruction in one of its reviews. Addresses in RAM are mapped to their ROM source only for the interrupt copy established by the reset code.

The counts fold LoROM mirrors and overlapping reviews. An instruction reached with different register widths counts once when its bytes agree. The table covers direct JSR, JSL, JMP and JML instructions. Relative branches are checked for landing inside a known operand but omitted from this index. See each routine's pointer table for reviewed indirect calls. A destination outside this index can still be covered in a separate study.

## Targets with a listing (222)

| Target | Reviews | Sites |
| --- | --- | --- |
| `84:8F07` | [x1-boss-door](x1/x1-boss-door.md), [x1-bosspider](x1/x1-bosspider.md) | [81:83B1](x1/x1-player-states.md), [81:8421](x1/x1-player-states.md), [81:849E](x1/x1-airborne-movement.md), [81:854E](x1/x1-airborne-movement.md), [81:861B](x1/x1-player-states.md), [81:8866](x1/x1-wall-contact.md), [81:8924](x1/x1-dash-command.md), [81:89BD](x1/x1-dash-command.md), [81:B6B2](x1/x1-chill-penguin.md), [81:B773](x1/x1-chill-penguin.md), [81:B86F](x1/x1-chill-penguin.md), [81:B916](x1/x1-chill-penguin.md), [81:B9DD](x1/x1-chill-penguin.md), [81:BA3B](x1/x1-chill-penguin.md), [81:BAA0](x1/x1-chill-penguin.md), [81:BADC](x1/x1-chill-penguin.md), [81:BB41](x1/x1-chill-penguin.md), [81:C8C7](x1/x1-launch-octopus.md), [81:CA40](x1/x1-launch-octopus.md), [81:E362](x1/x1-drop-motion.md), [81:E6F8](x1/x1-boss-door.md), [81:E7C6](x1/x1-boss-door.md), [82:8419](x1/x1-boomerang-cutter.md), [82:DE99](x1/x1-bosspider.md), [83:813A](x1/x1-ride-armor.md), [83:819D](x1/x1-ride-armor.md), [83:84EA](x1/x1-ride-armor.md), [83:8557](x1/x1-ride-armor.md), [83:93B6](x1/x1-rolling-shield.md), [83:9D0C](x1/x1-rolling-shield.md), [83:A45E](x1/x1-shotgun-ice.md), [83:A496](x1/x1-shotgun-ice.md), [83:A4BA](x1/x1-shotgun-ice.md), [83:A4DC](x1/x1-shotgun-ice.md), [87:8EF6](x1/x1-boomer-kuwanger.md), [87:9242](x1/x1-flame-mammoth.md), [87:9290](x1/x1-flame-mammoth.md), [87:933D](x1/x1-flame-mammoth.md), [87:93B7](x1/x1-flame-mammoth.md), [87:9406](x1/x1-flame-mammoth.md), [87:9427](x1/x1-flame-mammoth.md), [87:9458](x1/x1-flame-mammoth.md), [87:948A](x1/x1-flame-mammoth.md), [87:94DE](x1/x1-flame-mammoth.md), [87:9514](x1/x1-flame-mammoth.md), [87:9595](x1/x1-flame-mammoth.md), [87:95C7](x1/x1-flame-mammoth.md), [87:9607](x1/x1-flame-mammoth.md), [87:DB50](x1/x1-storm-eagle.md), [87:DBD7](x1/x1-storm-eagle.md), [87:DC2D](x1/x1-storm-eagle.md), [88:81C2](x1/x1-bosspider.md), [88:81E6](x1/x1-bosspider.md), [88:824D](x1/x1-bosspider.md), [88:828C](x1/x1-bosspider.md), [88:85C6](x1/x1-sting-chameleon.md), [88:8664](x1/x1-sting-chameleon.md), [88:8756](x1/x1-sting-chameleon.md), [88:8954](x1/x1-sting-chameleon.md), [88:9DB7](x1/x1-spark-mandrill.md), [88:A231](x1/x1-spark-mandrill.md), [88:A831](x1/x1-capsule.md), [88:A846](x1/x1-capsule.md), [88:B482](x1/x1-rangda-bangda.md) |
| `84:8EEA` | [x1-boss-door](x1/x1-boss-door.md), [x1-bosspider](x1/x1-bosspider.md) | [81:B77C](x1/x1-chill-penguin.md), [81:B861](x1/x1-chill-penguin.md), [81:B878](x1/x1-chill-penguin.md), [81:B925](x1/x1-chill-penguin.md), [81:B9CF](x1/x1-chill-penguin.md), [81:B9E6](x1/x1-chill-penguin.md), [81:BA8B](x1/x1-chill-penguin.md), [81:BAA9](x1/x1-chill-penguin.md), [81:BB04](x1/x1-chill-penguin.md), [81:BB2E](x1/x1-chill-penguin.md), [81:C623](x1/x1-launch-octopus.md), [81:C645](x1/x1-launch-octopus.md), [81:C688](x1/x1-launch-octopus.md), [81:C8D0](x1/x1-launch-octopus.md), [81:C922](x1/x1-launch-octopus.md), [81:C947](x1/x1-launch-octopus.md), [81:C96A](x1/x1-launch-octopus.md), [81:E3DA](x1/x1-drop-motion.md), [81:E434](x1/x1-drop-motion.md), [81:E485](x1/x1-drop-motion.md), [81:E767](x1/x1-boss-door.md), [81:E7F4](x1/x1-boss-door.md), [82:DE12](x1/x1-bosspider.md), [83:8577](x1/x1-ride-armor.md), [83:93EB](x1/x1-rolling-shield.md), [83:9417](x1/x1-rolling-shield.md), [83:A450](x1/x1-shotgun-ice.md), [83:A4AA](x1/x1-shotgun-ice.md), [83:B41E](x1/x1-armored-armadillo.md), [83:B7A8](x1/x1-armored-armadillo.md), [87:8EA0](x1/x1-boomer-kuwanger.md), [87:8F09](x1/x1-boomer-kuwanger.md), [87:929B](x1/x1-flame-mammoth.md), [87:93D7](x1/x1-flame-mammoth.md), [87:93F4](x1/x1-flame-mammoth.md), [87:9413](x1/x1-flame-mammoth.md), [87:9442](x1/x1-flame-mammoth.md), [87:9465](x1/x1-flame-mammoth.md), [87:9497](x1/x1-flame-mammoth.md), [87:94F7](x1/x1-flame-mammoth.md), [87:9540](x1/x1-flame-mammoth.md), [87:95A4](x1/x1-flame-mammoth.md), [87:95D8](x1/x1-flame-mammoth.md), [87:DB7D](x1/x1-storm-eagle.md), [87:DBEC](x1/x1-storm-eagle.md), [87:DC4A](x1/x1-storm-eagle.md), [87:DC6C](x1/x1-storm-eagle.md), [88:81F7](x1/x1-bosspider.md), [88:8254](x1/x1-bosspider.md), [88:82B6](x1/x1-bosspider.md), [88:82BF](x1/x1-bosspider.md), [88:9F18](x1/x1-spark-mandrill.md), [88:A04D](x1/x1-spark-mandrill.md), [88:A162](x1/x1-spark-mandrill.md), [88:A1FF](x1/x1-spark-mandrill.md), [88:A235](x1/x1-spark-mandrill.md), [88:A836](x1/x1-capsule.md) |
| `84:AC9B` | [x1-flame-mammoth](x1/x1-flame-mammoth.md), [x1-storm-eagle](x1/x1-storm-eagle.md) | [81:B765](x1/x1-chill-penguin.md), [81:B780](x1/x1-chill-penguin.md), [81:BA01](x1/x1-chill-penguin.md), [81:BB45](x1/x1-chill-penguin.md), [81:C61F](x1/x1-launch-octopus.md), [81:C639](x1/x1-launch-octopus.md), [81:C664](x1/x1-launch-octopus.md), [81:C684](x1/x1-launch-octopus.md), [81:C8CC](x1/x1-launch-octopus.md), [81:C939](x1/x1-launch-octopus.md), [83:B416](x1/x1-armored-armadillo.md), [83:B60E](x1/x1-armored-armadillo.md), [83:B733](x1/x1-armored-armadillo.md), [83:B75C](x1/x1-armored-armadillo.md), [87:8EEC](x1/x1-boomer-kuwanger.md), [87:8F05](x1/x1-boomer-kuwanger.md), [87:9345](x1/x1-flame-mammoth.md), [87:93B1](x1/x1-flame-mammoth.md), [87:9461](x1/x1-flame-mammoth.md), [87:9484](x1/x1-flame-mammoth.md), [87:94EF](x1/x1-flame-mammoth.md), [87:953C](x1/x1-flame-mammoth.md), [87:95A0](x1/x1-flame-mammoth.md), [87:95D3](x1/x1-flame-mammoth.md), [87:961C](x1/x1-flame-mammoth.md), [87:DBE7](x1/x1-storm-eagle.md), [87:DC4E](x1/x1-storm-eagle.md), [87:DC70](x1/x1-storm-eagle.md), [88:8773](x1/x1-sting-chameleon.md), [88:9DC5](x1/x1-spark-mandrill.md), [88:9F14](x1/x1-spark-mandrill.md), [88:A049](x1/x1-spark-mandrill.md), [88:A15E](x1/x1-spark-mandrill.md), [88:A1FB](x1/x1-spark-mandrill.md) |
| `84:91BE` | [x1-armored-armadillo](x1/x1-armored-armadillo.md), [x1-rolling-shield](x1/x1-rolling-shield.md), [x1-water-surface](x1/x1-water-surface.md) | [81:9D6A](x1/x1-water-surface.md), [81:B8EB](x1/x1-chill-penguin.md), [81:BB08](x1/x1-chill-penguin.md), [81:BB32](x1/x1-chill-penguin.md), [81:C641](x1/x1-launch-octopus.md), [81:C66C](x1/x1-launch-octopus.md), [81:E102](x1/x1-drop-motion.md), [83:80E9](x1/x1-ride-armor.md), [83:9360](x1/x1-rolling-shield.md), [83:A477](x1/x1-shotgun-ice.md), [83:A54A](x1/x1-shotgun-ice.md), [83:B422](x1/x1-armored-armadillo.md), [83:BAC5](x1/x1-armored-armadillo.md), [87:8EB9](x1/x1-boomer-kuwanger.md), [87:9270](x1/x1-flame-mammoth.md), [87:93DB](x1/x1-flame-mammoth.md), [87:93F8](x1/x1-flame-mammoth.md), [87:9417](x1/x1-flame-mammoth.md), [87:9446](x1/x1-flame-mammoth.md), [87:9469](x1/x1-flame-mammoth.md), [87:9492](x1/x1-flame-mammoth.md), [87:949B](x1/x1-flame-mammoth.md), [87:94F3](x1/x1-flame-mammoth.md), [87:9537](x1/x1-flame-mammoth.md), [87:9544](x1/x1-flame-mammoth.md), [87:95A8](x1/x1-flame-mammoth.md), [87:95CF](x1/x1-flame-mammoth.md), [87:95DC](x1/x1-flame-mammoth.md), [87:95F3](x1/x1-flame-mammoth.md), [87:9618](x1/x1-flame-mammoth.md), [88:81CB](x1/x1-bosspider.md), [88:A252](x1/x1-spark-mandrill.md) |
| `84:9086` | [x1-boomer-kuwanger](x1/x1-boomer-kuwanger.md), [x1-chill-penguin](x1/x1-chill-penguin.md), [x1-flame-mammoth](x1/x1-flame-mammoth.md), [x1-spark-mandrill](x1/x1-spark-mandrill.md) | [81:9B48](x1/x1-water-surface.md), [81:9B58](x1/x1-water-surface.md), [81:9BEA](x1/x1-wall-contact.md), [81:C017](x1/x1-chill-penguin.md), [81:C5F6](x1/x1-launch-octopus.md), [81:CA23](x1/x1-launch-octopus.md), [82:DE3B](x1/x1-bosspider.md), [83:BA9B](x1/x1-armored-armadillo.md), [84:9FB6](x1/x1-boss-door.md), [84:A384](x1/x1-drop-motion.md), [87:8F1A](x1/x1-boomer-kuwanger.md), [87:9025](x1/x1-boomer-kuwanger.md), [87:902F](x1/x1-boomer-kuwanger.md), [87:90C1](x1/x1-boomer-kuwanger.md), [87:9524](x1/x1-flame-mammoth.md), [87:96B4](x1/x1-flame-mammoth.md), [87:DB65](x1/x1-storm-eagle.md), [87:DB6F](x1/x1-storm-eagle.md), [87:DB9D](x1/x1-storm-eagle.md), [87:DE28](x1/x1-storm-eagle.md), [88:9D4A](x1/x1-spark-mandrill.md), [88:A36B](x1/x1-spark-mandrill.md) |
| `82:8387` | [x1-boss-door](x1/x1-boss-door.md), [x1-map-animation](x1/x1-map-animation.md), [x1-proximity](x1/x1-proximity.md) | [81:E371](x1/x1-drop-motion.md), [81:E6C0](x1/x1-boss-door.md), [81:F75D](x1/x1-camera-lock.md), [81:FF23](x1/x1-checkpoint-loader.md), [81:FF51](x1/x1-checkpoint-loader.md), [81:FF5B](x1/x1-checkpoint-loader.md), [82:DA21](x1/x1-proximity.md), [82:DA69](x1/x1-proximity.md), [82:F9F8](x1/x1-map-animation.md), [82:FA66](x1/x1-map-animation.md), [83:FD8B](x1/x1-camera-lock.md) |
| `84:9C0E` | [x1-drop-motion](x1/x1-drop-motion.md), [x1-rangda-bangda](x1/x1-rangda-bangda.md), [x1-ride-armor](x1/x1-ride-armor.md), [x1-shotgun-ice](x1/x1-shotgun-ice.md) | [81:E3CF](x1/x1-drop-motion.md), [81:E429](x1/x1-drop-motion.md), [81:E47B](x1/x1-drop-motion.md), [81:E70C](x1/x1-boss-door.md), [82:84C0](x1/x1-boomerang-cutter.md), [83:8157](x1/x1-ride-armor.md), [84:9B64](x1/x1-armored-armadillo.md), [84:9BDA](x1/x1-rolling-shield.md), [84:ABB2](x1/x1-shotgun-ice.md), [88:B5B6](x1/x1-rangda-bangda.md) |
| `82:8174` | [x1-airborne-movement](x1/x1-airborne-movement.md), [x1-drop-motion](x1/x1-drop-motion.md), [x1-shotgun-ice](x1/x1-shotgun-ice.md), [x1-water-surface](x1/x1-water-surface.md) | [81:8508](x1/x1-airborne-movement.md), [81:85D6](x1/x1-airborne-movement.md), [81:B8E7](x1/x1-chill-penguin.md), [81:E3AA](x1/x1-drop-motion.md), [81:E3F5](x1/x1-drop-motion.md), [83:8573](x1/x1-ride-armor.md), [83:93DA](x1/x1-rolling-shield.md), [83:A50E](x1/x1-shotgun-ice.md), [88:A23F](x1/x1-spark-mandrill.md) |
| `82:81E8` | [x1-bosspider](x1/x1-bosspider.md), [x1-flame-mammoth](x1/x1-flame-mammoth.md), [x1-shotgun-ice](x1/x1-shotgun-ice.md) | [81:BB00](x1/x1-chill-penguin.md), [81:C63D](x1/x1-launch-octopus.md), [81:C668](x1/x1-launch-octopus.md), [83:A463](x1/x1-shotgun-ice.md), [83:B41A](x1/x1-armored-armadillo.md), [87:93EB](x1/x1-flame-mammoth.md), [87:93F0](x1/x1-flame-mammoth.md), [87:940F](x1/x1-flame-mammoth.md), [88:81C7](x1/x1-bosspider.md) |
| `82:823E` | [x1-boss-door](x1/x1-boss-door.md), [x1-bosspider](x1/x1-bosspider.md), [x1-dash-command](x1/x1-dash-command.md) | [81:8987](x1/x1-dash-command.md), [81:BB2A](x1/x1-chill-penguin.md), [81:E7B3](x1/x1-boss-door.md), [82:DE0E](x1/x1-bosspider.md), [83:9413](x1/x1-rolling-shield.md), [87:8EB5](x1/x1-boomer-kuwanger.md), [88:8259](x1/x1-bosspider.md), [88:B54A](x1/x1-rangda-bangda.md), [88:B593](x1/x1-rangda-bangda.md) |
| `81:9658` | [x1-airborne-movement](x1/x1-airborne-movement.md), [x1-player-states](x1/x1-player-states.md), [x1-wall-contact](x1/x1-wall-contact.md) | [81:8324](x1/x1-player-states.md), [81:83E4](x1/x1-player-states.md), [81:8459](x1/x1-player-states.md), [81:84D6](x1/x1-airborne-movement.md), [81:84E6](x1/x1-airborne-movement.md), [81:84F2](x1/x1-airborne-movement.md), [81:88D3](x1/x1-wall-contact.md), [81:8970](x1/x1-dash-command.md) |
| `81:992A` | [x1-airborne-movement](x1/x1-airborne-movement.md), [x1-dash-command](x1/x1-dash-command.md), [x1-wall-contact](x1/x1-wall-contact.md) | [81:83A5](x1/x1-player-states.md), [81:8419](x1/x1-player-states.md), [81:8546](x1/x1-airborne-movement.md), [81:8847](x1/x1-wall-contact.md), [81:8913](x1/x1-dash-command.md), [81:95F8](x1/x1-airborne-movement.md), [81:9632](x1/x1-airborne-movement.md), [81:9655](x1/x1-airborne-movement.md) |
| `84:9B43` | [x1-armored-armadillo](x1/x1-armored-armadillo.md), [x1-sting-chameleon](x1/x1-sting-chameleon.md) | [81:B658](x1/x1-chill-penguin.md), [82:D9F5](x1/x1-proximity.md), [82:DC78](x1/x1-bosspider.md), [83:B32A](x1/x1-armored-armadillo.md), [87:9316](x1/x1-flame-mammoth.md), [88:8176](x1/x1-bosspider.md), [88:8744](x1/x1-sting-chameleon.md), [88:9DA5](x1/x1-spark-mandrill.md) |
| `81:95CC` | [x1-player-states](x1/x1-player-states.md), [x1-wall-contact](x1/x1-wall-contact.md) | [81:83DB](x1/x1-player-states.md), [81:83EC](x1/x1-player-states.md), [81:8450](x1/x1-player-states.md), [81:8465](x1/x1-player-states.md), [81:8634](x1/x1-player-states.md), [81:88C2](x1/x1-wall-contact.md), [81:89D6](x1/x1-dash-command.md) |
| `82:806E` | [x1-boss-door](x1/x1-boss-door.md), [x1-bosspider](x1/x1-bosspider.md), [x1-proximity](x1/x1-proximity.md) | [81:E367](x1/x1-drop-motion.md), [81:E6BA](x1/x1-boss-door.md), [81:FF55](x1/x1-checkpoint-loader.md), [82:DA17](x1/x1-proximity.md), [83:A432](x1/x1-shotgun-ice.md), [83:FD85](x1/x1-camera-lock.md), [88:818E](x1/x1-bosspider.md) |
| `81:93A8` | [x1-buster-charge](x1/x1-buster-charge.md) | [81:8431](x1/x1-buster-charge.md), [81:84B9](x1/x1-airborne-movement.md), [81:855E](x1/x1-airborne-movement.md), [81:862B](x1/x1-player-states.md), [81:8876](x1/x1-wall-contact.md), [81:8952](x1/x1-dash-command.md) |
| `81:C00F` | [x1-chill-penguin](x1/x1-chill-penguin.md) | [81:B788](x1/x1-chill-penguin.md), [81:B880](x1/x1-chill-penguin.md), [81:B92D](x1/x1-chill-penguin.md), [81:B9EE](x1/x1-chill-penguin.md), [81:BAB1](x1/x1-chill-penguin.md), [81:BB3C](x1/x1-chill-penguin.md) |
| `82:820A` | [x1-boomerang-cutter](x1/x1-boomerang-cutter.md), [x1-storm-eagle](x1/x1-storm-eagle.md), [x1-wall-contact](x1/x1-wall-contact.md) | [81:88FD](x1/x1-wall-contact.md), [82:8456](x1/x1-boomerang-cutter.md), [82:84AC](x1/x1-boomerang-cutter.md), [83:A359](x1/x1-boomerang-cutter.md), [83:A382](x1/x1-boomerang-cutter.md), [87:DBF0](x1/x1-storm-eagle.md) |
| `82:8398` | [x1-boss-door](x1/x1-boss-door.md), [x1-drop-motion](x1/x1-drop-motion.md), [x1-map-animation](x1/x1-map-animation.md), [x1-proximity](x1/x1-proximity.md) | [81:E48A](x1/x1-drop-motion.md), [82:DA0B](x1/x1-proximity.md), [83:8071](x1/x1-ride-armor.md), [87:91C4](x1/x1-flame-mammoth.md), [87:9654](x1/x1-flame-mammoth.md), [88:B5A5](x1/x1-rangda-bangda.md) |
| `82:83A3` | [x1-bosspider](x1/x1-bosspider.md) | [81:A403](x1/x1-buster-charge.md), [83:8D2F](x1/x1-buster-charge.md), [83:9425](x1/x1-rolling-shield.md), [83:A442](x1/x1-shotgun-ice.md), [83:A504](x1/x1-shotgun-ice.md), [88:8186](x1/x1-bosspider.md) |
| `83:FD7B` | [x1-camera-lock](x1/x1-camera-lock.md) | [80:F65F](x1/x1-camera-lock.md), [80:F664](x1/x1-camera-lock.md), [80:F669](x1/x1-camera-lock.md), [80:F66E](x1/x1-camera-lock.md), [80:F673](x1/x1-camera-lock.md), [80:F678](x1/x1-camera-lock.md) |
| `84:92AC` | [x1-armored-armadillo](x1/x1-armored-armadillo.md), [x1-terrain-motion](x1/x1-terrain-motion.md) | [84:91D5](x1/x1-armored-armadillo.md), [84:972B](x1/x1-terrain-slopes.md), [84:9772](x1/x1-terrain-slopes.md), [84:97C5](x1/x1-terrain-slopes.md), [84:980E](x1/x1-terrain-slopes.md), [84:9924](x1/x1-terrain-motion.md) |
| `84:9FFE` | [x1-boss-door](x1/x1-boss-door.md) | [81:B61A](x1/x1-chill-penguin.md), [81:E804](x1/x1-boss-door.md), [83:B2D8](x1/x1-armored-armadillo.md), [87:92E6](x1/x1-flame-mammoth.md), [87:D996](x1/x1-storm-eagle.md), [88:9D40](x1/x1-spark-mandrill.md) |
| `88:8D2F` | [x1-sting-chameleon](x1/x1-sting-chameleon.md) | [88:85D1](x1/x1-sting-chameleon.md), [88:85F0](x1/x1-sting-chameleon.md), [88:88FF](x1/x1-sting-chameleon.md), [88:8A44](x1/x1-sting-chameleon.md), [88:8A57](x1/x1-sting-chameleon.md), [88:8AC0](x1/x1-sting-chameleon.md) |
| `88:A362` | [x1-spark-mandrill](x1/x1-spark-mandrill.md) | [88:9F20](x1/x1-spark-mandrill.md), [88:A055](x1/x1-spark-mandrill.md), [88:A16A](x1/x1-spark-mandrill.md), [88:A207](x1/x1-spark-mandrill.md), [88:A25A](x1/x1-spark-mandrill.md), [88:A330](x1/x1-spark-mandrill.md) |
| `80:8100` | [x1-interrupts](x1/x1-interrupts.md) | [80:9942](x1/x1-checkpoint-loader.md), [80:994F](x1/x1-checkpoint-loader.md), [80:9C63](x1/x1-checkpoint-loader.md), [80:9E14](x1/x1-checkpoint-loader.md), [80:9E33](x1/x1-checkpoint-loader.md) |
| `81:9576` | [x1-airborne-movement](x1/x1-airborne-movement.md), [x1-dash-command](x1/x1-dash-command.md), [x1-player-states](x1/x1-player-states.md) | [81:834E](x1/x1-player-states.md), [81:83E7](x1/x1-player-states.md), [81:845C](x1/x1-player-states.md), [81:975C](x1/x1-dash-command.md), [81:997B](x1/x1-airborne-movement.md) |
| `81:9D70` | [x1-wall-contact](x1/x1-wall-contact.md), [x1-water-surface](x1/x1-water-surface.md) | [81:9ACA](x1/x1-water-surface.md), [81:9CF8](x1/x1-wall-contact.md), [81:9FB5](x1/x1-airborne-movement.md), [81:9FC0](x1/x1-airborne-movement.md), [81:9FCB](x1/x1-airborne-movement.md) |
| `81:CA35` | [x1-launch-octopus](x1/x1-launch-octopus.md) | [81:C61B](x1/x1-launch-octopus.md), [81:C660](x1/x1-launch-octopus.md), [81:C67C](x1/x1-launch-octopus.md), [81:C943](x1/x1-launch-octopus.md), [81:C962](x1/x1-launch-octopus.md) |
| `82:82D3` | [x1-capsule](x1/x1-capsule.md), [x1-proximity](x1/x1-proximity.md), [x1-wall-contact](x1/x1-wall-contact.md), [x1-water-surface](x1/x1-water-surface.md) | [81:9ADF](x1/x1-water-surface.md), [81:9B33](x1/x1-water-surface.md), [81:9B81](x1/x1-water-surface.md), [81:9BC6](x1/x1-wall-contact.md), [83:F74A](x1/x1-capsule.md) |
| `83:86F1` | [x1-ride-armor](x1/x1-ride-armor.md) | [83:80D8](x1/x1-ride-armor.md), [83:8147](x1/x1-ride-armor.md), [83:81A8](x1/x1-ride-armor.md), [83:8552](x1/x1-ride-armor.md), [83:85AB](x1/x1-ride-armor.md) |
| `87:9663` | [x1-flame-mammoth](x1/x1-flame-mammoth.md) | [87:9471](x1/x1-flame-mammoth.md), [87:94FF](x1/x1-flame-mammoth.md), [87:95B0](x1/x1-flame-mammoth.md), [87:9635](x1/x1-flame-mammoth.md), [87:96E5](x1/x1-flame-mammoth.md) |
| `80:8099` | [x1-interrupts](x1/x1-interrupts.md) | [80:8094](x1/x1-boot-scheduler.md), [80:80C9](x1/x1-interrupts.md), [80:80D7](x1/x1-interrupts.md), [80:8138](x1/x1-interrupts.md) |
| `81:95E2` | [x1-airborne-movement](x1/x1-airborne-movement.md) | [81:8440](x1/x1-airborne-movement.md), [81:863D](x1/x1-player-states.md), [81:8964](x1/x1-dash-command.md), [81:89DF](x1/x1-dash-command.md) |
| `82:825D` | [x1-bosspider](x1/x1-bosspider.md), [x1-storm-eagle](x1/x1-storm-eagle.md) | [82:DE26](x1/x1-bosspider.md), [87:DB81](x1/x1-storm-eagle.md), [87:DC46](x1/x1-storm-eagle.md), [88:82BB](x1/x1-bosspider.md) |
| `82:8358` | [x1-bosspider](x1/x1-bosspider.md), [x1-flame-mammoth](x1/x1-flame-mammoth.md), [x1-launch-octopus](x1/x1-launch-octopus.md) | [81:CA5C](x1/x1-launch-octopus.md), [82:DEC5](x1/x1-bosspider.md), [87:94A5](x1/x1-flame-mammoth.md), [87:954E](x1/x1-flame-mammoth.md) |
| `84:90B3` | [x1-terrain-slopes](x1/x1-terrain-slopes.md) | [84:9315](x1/x1-terrain-motion.md), [84:9479](x1/x1-water-surface.md), [84:95D0](x1/x1-terrain-slopes.md), [84:9832](x1/x1-terrain-motion.md) |
| `84:9308` | [x1-terrain-motion](x1/x1-terrain-motion.md), [x1-terrain-slopes](x1/x1-terrain-slopes.md) | [84:9343](x1/x1-terrain-motion.md), [84:934F](x1/x1-terrain-motion.md), [84:9610](x1/x1-terrain-slopes.md), [84:9618](x1/x1-terrain-slopes.md) |
| `84:977A` | [x1-terrain-slopes](x1/x1-terrain-slopes.md) | [84:96D7](x1/x1-terrain-slopes.md), [84:96E8](x1/x1-terrain-slopes.md), [84:96EF](x1/x1-terrain-slopes.md), [84:9703](x1/x1-terrain-slopes.md) |
| `80:9DB4` | [x1-checkpoint-loader](x1/x1-checkpoint-loader.md) | [80:90C0](x1/x1-proximity.md), [80:99B7](x1/x1-checkpoint-loader.md), [80:9C69](x1/x1-checkpoint-loader.md) |
| `80:DB70` | [x1-proximity](x1/x1-proximity.md) | [80:90BD](x1/x1-proximity.md), [80:99B4](x1/x1-checkpoint-loader.md), [80:9C66](x1/x1-checkpoint-loader.md) |
| `80:E6A4` | [x1-checkpoint-loader](x1/x1-checkpoint-loader.md) | [80:9DB9](x1/x1-checkpoint-loader.md), [80:E617](x1/x1-checkpoint-loader.md), [80:E68E](x1/x1-checkpoint-loader.md) |
| `81:9978` | [x1-airborne-movement](x1/x1-airborne-movement.md) | [81:8490](x1/x1-airborne-movement.md), [81:84DF](x1/x1-airborne-movement.md), [81:85CB](x1/x1-airborne-movement.md) |
| `81:C9F7` | [x1-launch-octopus](x1/x1-launch-octopus.md) | [81:C690](x1/x1-launch-octopus.md), [81:C92A](x1/x1-launch-octopus.md), [81:C972](x1/x1-launch-octopus.md) |
| `81:CA45` | [x1-launch-octopus](x1/x1-launch-octopus.md) | [81:C62B](x1/x1-launch-octopus.md), [81:C657](x1/x1-launch-octopus.md), [81:C959](x1/x1-launch-octopus.md) |
| `81:E0F9` | [x1-drop-motion](x1/x1-drop-motion.md) | [81:E3BF](x1/x1-drop-motion.md), [81:E419](x1/x1-drop-motion.md), [81:E439](x1/x1-drop-motion.md) |
| `82:827D` | [x1-bosspider](x1/x1-bosspider.md), [x1-flame-mammoth](x1/x1-flame-mammoth.md) | [82:DBAB](x1/x1-bosspider.md), [87:9207](x1/x1-flame-mammoth.md), [88:B45D](x1/x1-rangda-bangda.md) |
| `82:833E` | [x1-buster-charge](x1/x1-buster-charge.md) | [81:93C0](x1/x1-buster-charge.md), [81:9D49](x1/x1-buster-charge.md), [83:A27F](x1/x1-boomerang-cutter.md) |
| `83:86EA` | [x1-ride-armor](x1/x1-ride-armor.md) | [83:8181](x1/x1-ride-armor.md), [83:8198](x1/x1-ride-armor.md), [83:84E5](x1/x1-ride-armor.md) |
| `83:BAAA` | [x1-armored-armadillo](x1/x1-armored-armadillo.md) | [83:B682](x1/x1-armored-armadillo.md), [83:B760](x1/x1-armored-armadillo.md), [83:B7A5](x1/x1-armored-armadillo.md) |
| `83:FDD3` | [x1-camera-lock](x1/x1-camera-lock.md) | [83:FD99](x1/x1-camera-lock.md), [83:FDAB](x1/x1-camera-lock.md), [83:FDC0](x1/x1-camera-lock.md) |
| `83:FDE4` | [x1-camera-lock](x1/x1-camera-lock.md) | [83:FE07](x1/x1-camera-lock.md), [83:FE1C](x1/x1-camera-lock.md), [83:FE31](x1/x1-camera-lock.md) |
| `84:9315` | [x1-terrain-motion](x1/x1-terrain-motion.md) | [84:92DA](x1/x1-armored-armadillo.md), [84:92EE](x1/x1-terrain-motion.md), [84:9302](x1/x1-terrain-motion.md) |
| `84:95C4` | [x1-terrain-slopes](x1/x1-terrain-slopes.md), [x1-water-surface](x1/x1-water-surface.md) | [84:9272](x1/x1-terrain-slopes.md), [84:928F](x1/x1-terrain-slopes.md), [84:92A6](x1/x1-terrain-slopes.md) |
| `84:96B5` | [x1-terrain-motion](x1/x1-terrain-motion.md) | [84:9871](x1/x1-terrain-motion.md), [84:98FA](x1/x1-terrain-motion.md), [84:9908](x1/x1-terrain-motion.md) |
| `84:AB77` | [x1-shotgun-ice](x1/x1-shotgun-ice.md) | [83:A4A2](x1/x1-shotgun-ice.md), [83:A4C8](x1/x1-shotgun-ice.md), [83:A4EC](x1/x1-shotgun-ice.md) |
| `88:823B` | [x1-bosspider](x1/x1-bosspider.md) | [88:8219](x1/x1-bosspider.md), [88:8223](x1/x1-bosspider.md), [88:8231](x1/x1-bosspider.md) |
| `88:8DAB` | [x1-sting-chameleon](x1/x1-sting-chameleon.md) | [88:8643](x1/x1-sting-chameleon.md), [88:8A47](x1/x1-sting-chameleon.md), [88:8AC3](x1/x1-sting-chameleon.md) |
| `80:813B` | [x1-boot-scheduler](x1/x1-boot-scheduler.md) | [80:8082](x1/x1-boot-scheduler.md), [80:EA15](x1/x1-capsule.md) |
| `80:81E3` | [x1-map-animation](x1/x1-map-animation.md) | [80:8404](x1/x1-interrupts.md), [80:8458](x1/x1-interrupts.md) |
| `80:DCF1` | [x1-proximity](x1/x1-proximity.md) | [80:DCA5](x1/x1-proximity.md), [80:DCDE](x1/x1-proximity.md) |
| `80:DDC8` | [x1-proximity](x1/x1-proximity.md) | [80:DD04](x1/x1-proximity.md), [80:DD26](x1/x1-proximity.md) |
| `81:851D` | [x1-airborne-movement](x1/x1-airborne-movement.md), [x1-player-states](x1/x1-player-states.md) | [81:84E9](x1/x1-airborne-movement.md), [81:84F5](x1/x1-airborne-movement.md) |
| `81:95D7` | [x1-dash-command](x1/x1-dash-command.md), [x1-player-states](x1/x1-player-states.md) | [81:8646](x1/x1-player-states.md), [81:89E8](x1/x1-dash-command.md) |
| `81:96B9` | [x1-dash-command](x1/x1-dash-command.md) | [81:9763](x1/x1-dash-command.md), [81:97C5](x1/x1-dash-command.md) |
| `81:96E5` | [x1-airborne-movement](x1/x1-airborne-movement.md) | [81:8505](x1/x1-airborne-movement.md), [81:85EE](x1/x1-airborne-movement.md) |
| `81:9709` | [x1-dash-command](x1/x1-dash-command.md) | [81:8984](x1/x1-dash-command.md), [81:898F](x1/x1-dash-command.md) |
| `81:976D` | [x1-dash-command](x1/x1-dash-command.md) | [81:9757](x1/x1-dash-command.md), [81:97BC](x1/x1-dash-command.md) |
| `81:9CD3` | [x1-wall-contact](x1/x1-wall-contact.md), [x1-water-surface](x1/x1-water-surface.md) | [81:889E](x1/x1-wall-contact.md), [81:88DA](x1/x1-wall-contact.md) |
| `81:9D00` | [x1-airborne-movement](x1/x1-airborne-movement.md) | [81:850C](x1/x1-airborne-movement.md), [81:85DA](x1/x1-airborne-movement.md) |
| `81:9E85` | [x1-buster-charge](x1/x1-buster-charge.md) | [81:9857](x1/x1-buster-charge.md), [81:98A6](x1/x1-buster-charge.md) |
| `81:9FB1` | [x1-airborne-movement](x1/x1-airborne-movement.md) | [81:84FC](x1/x1-airborne-movement.md), [81:85E5](x1/x1-airborne-movement.md) |
| `81:E48F` | [x1-drop-motion](x1/x1-drop-motion.md) | [81:E3D7](x1/x1-drop-motion.md), [81:E431](x1/x1-drop-motion.md) |
| `81:E8CB` | [x1-boss-door](x1/x1-boss-door.md) | [81:E75F](x1/x1-boss-door.md), [81:E790](x1/x1-boss-door.md) |
| `82:8195` | [x1-shotgun-ice](x1/x1-shotgun-ice.md) | [83:A526](x1/x1-shotgun-ice.md), [88:A245](x1/x1-spark-mandrill.md) |
| `82:8321` | [x1-flame-mammoth](x1/x1-flame-mammoth.md), [x1-launch-octopus](x1/x1-launch-octopus.md), [x1-proximity](x1/x1-proximity.md) | [81:C8E6](x1/x1-launch-octopus.md), [87:91DA](x1/x1-flame-mammoth.md) |
| `82:84F2` | [x1-boomerang-cutter](x1/x1-boomerang-cutter.md) | [82:8474](x1/x1-boomerang-cutter.md), [82:849A](x1/x1-boomerang-cutter.md) |
| `82:DF2F` | [x1-bosspider](x1/x1-bosspider.md) | [82:DE9D](x1/x1-bosspider.md), [82:DEA6](x1/x1-bosspider.md) |
| `82:E0B2` | [x1-bosspider](x1/x1-bosspider.md) | [82:DDFA](x1/x1-bosspider.md), [82:DE19](x1/x1-bosspider.md) |
| `82:E17D` | [x1-bosspider](x1/x1-bosspider.md) | [82:DEB8](x1/x1-bosspider.md), [82:E0B6](x1/x1-bosspider.md) |
| `83:8673` | [x1-ride-armor](x1/x1-ride-armor.md) | [83:8547](x1/x1-ride-armor.md), [83:886D](x1/x1-ride-armor.md) |
| `83:86DF` | [x1-ride-armor](x1/x1-ride-armor.md) | [83:81A1](x1/x1-ride-armor.md), [83:85A4](x1/x1-ride-armor.md) |
| `83:8747` | [x1-ride-armor](x1/x1-ride-armor.md) | [83:80F1](x1/x1-ride-armor.md), [83:8670](x1/x1-ride-armor.md) |
| `83:942A` | [x1-rolling-shield](x1/x1-rolling-shield.md) | [83:93D7](x1/x1-rolling-shield.md), [83:9410](x1/x1-rolling-shield.md) |
| `83:A508` | [x1-shotgun-ice](x1/x1-shotgun-ice.md) | [83:A4A7](x1/x1-shotgun-ice.md), [83:A4CD](x1/x1-shotgun-ice.md) |
| `83:BA20` | [x1-armored-armadillo](x1/x1-armored-armadillo.md) | [83:B612](x1/x1-armored-armadillo.md), [83:B741](x1/x1-armored-armadillo.md) |
| `84:9BC8` | [x1-rolling-shield](x1/x1-rolling-shield.md) | [83:9354](x1/x1-rolling-shield.md), [83:9CCF](x1/x1-rolling-shield.md) |
| `84:9FE6` | [x1-boss-door](x1/x1-boss-door.md) | [81:E7DE](x1/x1-boss-door.md), [87:91F3](x1/x1-flame-mammoth.md) |
| `87:973C` | [x1-flame-mammoth](x1/x1-flame-mammoth.md) | [87:959D](x1/x1-flame-mammoth.md), [87:9717](x1/x1-flame-mammoth.md) |
| `80:8007` | [x1-boot-scheduler](x1/x1-boot-scheduler.md) | [00:8003](x1/x1-boot-scheduler.md) |
| `80:8097` | [x1-boot-scheduler](x1/x1-boot-scheduler.md) | [00:FFAC](x1/x1-boot-scheduler.md) |
| `80:8168` | [x1-interrupts](x1/x1-interrupts.md), [x1-map-animation](x1/x1-map-animation.md) | [00:FFA4](x1/x1-boot-scheduler.md) |
| `80:83D9` | [x1-interrupts](x1/x1-interrupts.md), [x1-map-animation](x1/x1-map-animation.md), [x1-sting-chameleon](x1/x1-sting-chameleon.md) | [80:8185](x1/x1-interrupts.md) |
| `80:84A1` | [x1-interrupts](x1/x1-interrupts.md) | [00:FFA8](x1/x1-boot-scheduler.md) |
| `80:88EC` | [x1-boot-scheduler](x1/x1-boot-scheduler.md) | [80:8085](x1/x1-boot-scheduler.md) |
| `80:9C8F` | [x1-checkpoint-loader](x1/x1-checkpoint-loader.md) | [80:9C1A](x1/x1-checkpoint-loader.md) |
| `80:BB6A` | [x1-stage-variant](x1/x1-stage-variant.md) | [80:BB22](x1/x1-stage-variant.md) |
| `80:BC15` | [x1-stage-variant](x1/x1-stage-variant.md) | [80:BB6C](x1/x1-stage-variant.md) |
| `80:BC5B` | [x1-stage-variant](x1/x1-stage-variant.md) | [80:BADA](x1/x1-stage-variant.md) |
| `80:BC72` | [x1-stage-variant](x1/x1-stage-variant.md) | [80:BB25](x1/x1-stage-variant.md) |
| `80:D2B3` | [x1-ride-armor](x1/x1-ride-armor.md) | [80:D229](x1/x1-ride-armor.md) |
| `80:D344` | [x1-boss-door](x1/x1-boss-door.md), [x1-drop-motion](x1/x1-drop-motion.md) | [80:D300](x1/x1-boss-door.md) |
| `80:D34E` | [x1-boss-door](x1/x1-boss-door.md), [x1-drop-motion](x1/x1-drop-motion.md) | [80:D324](x1/x1-boss-door.md) |
| `80:D35B` | [x1-capsule](x1/x1-capsule.md), [x1-map-animation](x1/x1-map-animation.md) | [80:D29D](x1/x1-capsule.md) |
| `80:D380` | [x1-capsule](x1/x1-capsule.md) | [80:D298](x1/x1-capsule.md) |
| `80:D439` | [x1-rolling-shield](x1/x1-rolling-shield.md), [x1-shotgun-ice](x1/x1-shotgun-ice.md) | [80:D3FF](x1/x1-rolling-shield.md) |
| `80:D443` | [x1-rolling-shield](x1/x1-rolling-shield.md), [x1-shotgun-ice](x1/x1-shotgun-ice.md) | [80:D41E](x1/x1-shotgun-ice.md) |
| `80:D4E9` | [x1-bosspider](x1/x1-bosspider.md) | [80:D4AF](x1/x1-bosspider.md) |
| `80:D500` | [x1-armored-armadillo](x1/x1-armored-armadillo.md), [x1-boomer-kuwanger](x1/x1-boomer-kuwanger.md), [x1-chill-penguin](x1/x1-chill-penguin.md), [x1-flame-mammoth](x1/x1-flame-mammoth.md), [x1-proximity](x1/x1-proximity.md), [x1-spark-mandrill](x1/x1-spark-mandrill.md) | [80:D271](x1/x1-chill-penguin.md) |
| `80:D51D` | [x1-chill-penguin](x1/x1-chill-penguin.md) | [80:D26C](x1/x1-chill-penguin.md) |
| `80:D546` | [x1-armored-armadillo](x1/x1-armored-armadillo.md), [x1-boomer-kuwanger](x1/x1-boomer-kuwanger.md), [x1-chill-penguin](x1/x1-chill-penguin.md), [x1-flame-mammoth](x1/x1-flame-mammoth.md), [x1-proximity](x1/x1-proximity.md), [x1-spark-mandrill](x1/x1-spark-mandrill.md) | [80:D50C](x1/x1-armored-armadillo.md) |
| `80:D550` | [x1-armored-armadillo](x1/x1-armored-armadillo.md), [x1-boomer-kuwanger](x1/x1-boomer-kuwanger.md), [x1-checkpoint-loader](x1/x1-checkpoint-loader.md), [x1-chill-penguin](x1/x1-chill-penguin.md), [x1-flame-mammoth](x1/x1-flame-mammoth.md), [x1-launch-octopus](x1/x1-launch-octopus.md), [x1-proximity](x1/x1-proximity.md), [x1-rangda-bangda](x1/x1-rangda-bangda.md), [x1-spark-mandrill](x1/x1-spark-mandrill.md) | [80:D52B](x1/x1-chill-penguin.md) |
| `80:DB87` | [x1-proximity](x1/x1-proximity.md) | [80:9E7B](x1/x1-proximity.md) |
| `80:DC4C` | [x1-proximity](x1/x1-proximity.md) | [80:99EA](x1/x1-checkpoint-loader.md) |
| `80:DD3C` | [x1-proximity](x1/x1-proximity.md) | [80:DDC5](x1/x1-proximity.md) |
| `80:DE75` | [x1-camera-scroll](x1/x1-camera-scroll.md) | [80:DE6F](x1/x1-camera-scroll.md) |
| `80:DE94` | [x1-camera-scroll](x1/x1-camera-scroll.md) | [80:DE6C](x1/x1-camera-scroll.md) |
| `80:DEB3` | [x1-camera-scroll](x1/x1-camera-scroll.md) | [80:DE69](x1/x1-camera-scroll.md) |
| `80:DED2` | [x1-camera-scroll](x1/x1-camera-scroll.md) | [80:DE66](x1/x1-camera-scroll.md) |
| `80:E0F4` | [x1-camera-scroll](x1/x1-camera-scroll.md) | [80:DE72](x1/x1-camera-scroll.md) |
| `80:E169` | [x1-camera-scroll](x1/x1-camera-scroll.md) | [80:DE05](x1/x1-camera-scroll.md) |
| `80:E19A` | [x1-camera-scroll](x1/x1-camera-scroll.md) | [80:DE0F](x1/x1-camera-scroll.md) |
| `80:E1CB` | [x1-camera-scroll](x1/x1-camera-scroll.md) | [80:DE12](x1/x1-camera-scroll.md) |
| `80:E559` | [x1-interrupts](x1/x1-interrupts.md) | [80:9A72](x1/x1-interrupts.md) |
| `80:E60D` | [x1-checkpoint-loader](x1/x1-checkpoint-loader.md) | [80:9E0B](x1/x1-checkpoint-loader.md) |
| `80:E689` | [x1-checkpoint-loader](x1/x1-checkpoint-loader.md) | [80:99FC](x1/x1-checkpoint-loader.md) |
| `80:E9EE` | [x1-capsule](x1/x1-capsule.md) | [83:F5E5](x1/x1-capsule.md) |
| `81:80E3` | [x1-checkpoint-loader](x1/x1-checkpoint-loader.md) | [80:E683](x1/x1-checkpoint-loader.md) |
| `81:80E7` | [x1-checkpoint-loader](x1/x1-checkpoint-loader.md) | [81:80E3](x1/x1-checkpoint-loader.md) |
| `81:812E` | [x1-buster-charge](x1/x1-buster-charge.md), [x1-wall-contact](x1/x1-wall-contact.md), [x1-water-surface](x1/x1-water-surface.md) | [80:D22C](x1/x1-buster-charge.md) |
| `81:8403` | [x1-buster-charge](x1/x1-buster-charge.md), [x1-player-states](x1/x1-player-states.md) | [81:8649](x1/x1-player-states.md) |
| `81:8481` | [x1-airborne-movement](x1/x1-airborne-movement.md) | [81:8443](x1/x1-airborne-movement.md) |
| `81:85F6` | [x1-player-states](x1/x1-player-states.md) | [81:856A](x1/x1-airborne-movement.md) |
| `81:94A5` | [x1-buster-charge](x1/x1-buster-charge.md) | [81:93C6](x1/x1-buster-charge.md) |
| `81:9665` | [x1-player-states](x1/x1-player-states.md) | [81:8567](x1/x1-airborne-movement.md) |
| `81:967C` | [x1-wall-contact](x1/x1-wall-contact.md) | [81:88E1](x1/x1-wall-contact.md) |
| `81:9687` | [x1-wall-contact](x1/x1-wall-contact.md) | [81:88B9](x1/x1-wall-contact.md) |
| `81:9699` | [x1-wall-contact](x1/x1-wall-contact.md) | [81:85C2](x1/x1-airborne-movement.md) |
| `81:96CB` | [x1-wall-contact](x1/x1-wall-contact.md) | [81:88E8](x1/x1-wall-contact.md) |
| `81:9712` | [x1-dash-command](x1/x1-dash-command.md) | [81:8293](x1/x1-buster-charge.md) |
| `81:9789` | [x1-dash-command](x1/x1-dash-command.md) | [81:8296](x1/x1-buster-charge.md) |
| `81:97C8` | [x1-buster-charge](x1/x1-buster-charge.md) | [81:8290](x1/x1-buster-charge.md) |
| `81:98D5` | [x1-buster-charge](x1/x1-buster-charge.md) | [81:9890](x1/x1-buster-charge.md) |
| `81:9A66` | [x1-player-states](x1/x1-player-states.md) | [81:8299](x1/x1-buster-charge.md) |
| `81:9AC2` | [x1-water-surface](x1/x1-water-surface.md) | [81:814B](x1/x1-player-states.md) |
| `81:9B23` | [x1-water-surface](x1/x1-water-surface.md) | [81:814E](x1/x1-player-states.md) |
| `81:9B71` | [x1-water-surface](x1/x1-water-surface.md) | [81:8182](x1/x1-water-surface.md) |
| `81:9BB5` | [x1-wall-contact](x1/x1-wall-contact.md), [x1-water-surface](x1/x1-water-surface.md) | [81:8901](x1/x1-wall-contact.md) |
| `81:9D1A` | [x1-dash-command](x1/x1-dash-command.md) | [81:897F](x1/x1-dash-command.md) |
| `81:9D3D` | [x1-buster-charge](x1/x1-buster-charge.md) | [81:93EE](x1/x1-buster-charge.md) |
| `81:9D5D` | [x1-water-surface](x1/x1-water-surface.md) | [80:D27E](x1/x1-water-surface.md) |
| `81:B50C` | [x1-chill-penguin](x1/x1-chill-penguin.md) | [80:F9D1](x1/x1-chill-penguin.md) |
| `81:C429` | [x1-launch-octopus](x1/x1-launch-octopus.md) | [80:F9EA](x1/x1-launch-octopus.md) |
| `81:E32A` | [x1-drop-motion](x1/x1-drop-motion.md) | [80:F374](x1/x1-drop-motion.md) |
| `81:E6B5` | [x1-boss-door](x1/x1-boss-door.md) | [80:F37F](x1/x1-boss-door.md) |
| `81:E82C` | [x1-boss-door](x1/x1-boss-door.md) | [81:E801](x1/x1-boss-door.md) |
| `81:F69B` | [x1-camera-lock](x1/x1-camera-lock.md) | [80:F5F6](x1/x1-camera-lock.md) |
| `81:F712` | [x1-camera-lock](x1/x1-camera-lock.md) | [81:F6A0](x1/x1-camera-lock.md) |
| `81:FF12` | [x1-checkpoint-loader](x1/x1-checkpoint-loader.md) | [80:F62D](x1/x1-checkpoint-loader.md) |
| `82:82AC` | [x1-proximity](x1/x1-proximity.md) | [80:DD66](x1/x1-proximity.md) |
| `82:82B9` | [x1-drop-motion](x1/x1-drop-motion.md), [x1-proximity](x1/x1-proximity.md) | [84:A3F7](x1/x1-drop-motion.md) |
| `82:D9E8` | [x1-proximity](x1/x1-proximity.md) | [80:FA94](x1/x1-proximity.md) |
| `82:E0E0` | [x1-bosspider](x1/x1-bosspider.md) | [82:E0DD](x1/x1-bosspider.md) |
| `82:F9DA` | [x1-map-animation](x1/x1-map-animation.md) | [80:F54A](x1/x1-map-animation.md) |
| `82:FB2F` | [x1-checkpoint-loader](x1/x1-checkpoint-loader.md) | [80:F63C](x1/x1-checkpoint-loader.md) |
| `83:8000` | [x1-ride-armor](x1/x1-ride-armor.md) | [80:D2BC](x1/x1-ride-armor.md) |
| `83:8605` | [x1-ride-armor](x1/x1-ride-armor.md) | [83:8184](x1/x1-ride-armor.md) |
| `83:8824` | [x1-ride-armor](x1/x1-ride-armor.md) | [83:80F7](x1/x1-ride-armor.md) |
| `83:884C` | [x1-ride-armor](x1/x1-ride-armor.md) | [83:8109](x1/x1-ride-armor.md) |
| `83:92EC` | [x1-rolling-shield](x1/x1-rolling-shield.md) | [80:F70E](x1/x1-rolling-shield.md) |
| `83:9C53` | [x1-rolling-shield](x1/x1-rolling-shield.md) | [80:F73B](x1/x1-rolling-shield.md) |
| `83:A391` | [x1-shotgun-ice](x1/x1-shotgun-ice.md) | [80:F754](x1/x1-shotgun-ice.md) |
| `83:B144` | [x1-armored-armadillo](x1/x1-armored-armadillo.md) | [80:FA2B](x1/x1-armored-armadillo.md) |
| `83:F51A` | [x1-capsule](x1/x1-capsule.md) | [80:F51D](x1/x1-capsule.md) |
| `83:F5B8` | [x1-capsule](x1/x1-capsule.md) | [83:F51E](x1/x1-capsule.md) |
| `83:F74A` | [x1-capsule](x1/x1-capsule.md) | [88:A867](x1/x1-capsule.md) |
| `84:8F52` | [x1-map-animation](x1/x1-map-animation.md) | [82:FA61](x1/x1-map-animation.md) |
| `84:8F7D` | [x1-map-animation](x1/x1-map-animation.md) | [82:FA40](x1/x1-map-animation.md) |
| `84:916A` | [x1-terrain-slopes](x1/x1-terrain-slopes.md) | [84:90F6](x1/x1-terrain-slopes.md) |
| `84:91ED` | [x1-terrain-slopes](x1/x1-terrain-slopes.md), [x1-water-surface](x1/x1-water-surface.md) | [84:91D8](x1/x1-armored-armadillo.md) |
| `84:9473` | [x1-water-surface](x1/x1-water-surface.md) | [84:920E](x1/x1-water-surface.md) |
| `84:95E6` | [x1-terrain-slopes](x1/x1-terrain-slopes.md), [x1-water-surface](x1/x1-water-surface.md) | [84:9878](x1/x1-terrain-slopes.md) |
| `84:98FA` | [x1-terrain-motion](x1/x1-terrain-motion.md) | [84:986B](x1/x1-terrain-motion.md) |
| `84:9908` | [x1-terrain-motion](x1/x1-terrain-motion.md) | [84:986E](x1/x1-terrain-motion.md) |
| `84:994C` | [x1-terrain-slopes](x1/x1-terrain-slopes.md) | [84:960D](x1/x1-terrain-slopes.md) |
| `84:9E10` | [x1-armored-armadillo](x1/x1-armored-armadillo.md) | [84:9B6A](x1/x1-armored-armadillo.md) |
| `84:9F85` | [x1-boss-door](x1/x1-boss-door.md) | [81:E715](x1/x1-boss-door.md) |
| `84:9FAD` | [x1-boss-door](x1/x1-boss-door.md) | [81:E788](x1/x1-boss-door.md) |
| `84:9FC9` | [x1-boss-door](x1/x1-boss-door.md) | [81:E78C](x1/x1-boss-door.md) |
| `84:9FDC` | [x1-boss-door](x1/x1-boss-door.md) | [81:E7DA](x1/x1-boss-door.md) |
| `84:A37F` | [x1-drop-motion](x1/x1-drop-motion.md) | [82:DA07](x1/x1-proximity.md) |
| `84:A3F7` | [x1-drop-motion](x1/x1-drop-motion.md) | [84:A3B9](x1/x1-drop-motion.md) |
| `87:8A7E` | [x1-boomer-kuwanger](x1/x1-boomer-kuwanger.md) | [80:F9E0](x1/x1-boomer-kuwanger.md) |
| `87:90C1` | [x1-boomer-kuwanger](x1/x1-boomer-kuwanger.md) | [87:8E6D](x1/x1-boomer-kuwanger.md) |
| `87:9113` | [x1-boomer-kuwanger](x1/x1-boomer-kuwanger.md) | [87:8F42](x1/x1-boomer-kuwanger.md) |
| `87:9131` | [x1-boomer-kuwanger](x1/x1-boomer-kuwanger.md) | [87:911B](x1/x1-boomer-kuwanger.md) |
| `87:91A7` | [x1-flame-mammoth](x1/x1-flame-mammoth.md) | [80:FA03](x1/x1-flame-mammoth.md) |
| `87:9687` | [x1-flame-mammoth](x1/x1-flame-mammoth.md) | [87:9711](x1/x1-flame-mammoth.md) |
| `87:971B` | [x1-flame-mammoth](x1/x1-flame-mammoth.md) | [87:938D](x1/x1-flame-mammoth.md) |
| `87:9ED4` | [x1-bosspider](x1/x1-bosspider.md) | [88:8204](x1/x1-bosspider.md) |
| `87:9EF1` | [x1-bosspider](x1/x1-bosspider.md) | [87:9EE6](x1/x1-bosspider.md) |
| `87:C07A` | [x1-checkpoint-loader](x1/x1-checkpoint-loader.md) | [80:FB2F](x1/x1-checkpoint-loader.md) |
| `87:DE1F` | [x1-storm-eagle](x1/x1-storm-eagle.md) | [87:DC78](x1/x1-storm-eagle.md) |
| `88:8162` | [x1-bosspider](x1/x1-bosspider.md) | [80:F8CB](x1/x1-bosspider.md) |
| `88:81F7` | [x1-bosspider](x1/x1-bosspider.md) | [88:81E1](x1/x1-bosspider.md) |
| `88:81FB` | [x1-bosspider](x1/x1-bosspider.md) | [88:81EE](x1/x1-bosspider.md) |
| `88:824D` | [x1-bosspider](x1/x1-bosspider.md) | [88:8248](x1/x1-bosspider.md) |
| `88:8258` | [x1-bosspider](x1/x1-bosspider.md) | [88:8251](x1/x1-bosspider.md) |
| `88:826E` | [x1-bosspider](x1/x1-bosspider.md) | [88:8267](x1/x1-bosspider.md) |
| `88:828C` | [x1-bosspider](x1/x1-bosspider.md) | [88:8287](x1/x1-bosspider.md) |
| `88:82A9` | [x1-bosspider](x1/x1-bosspider.md) | [88:829D](x1/x1-bosspider.md) |
| `88:82B4` | [x1-bosspider](x1/x1-bosspider.md) | [88:8278](x1/x1-bosspider.md) |
| `88:879A` | [x1-sting-chameleon](x1/x1-sting-chameleon.md) | [88:8717](x1/x1-sting-chameleon.md) |
| `88:8D79` | [x1-sting-chameleon](x1/x1-sting-chameleon.md) | [88:85CE](x1/x1-sting-chameleon.md) |
| `88:8E0F` | [x1-sting-chameleon](x1/x1-sting-chameleon.md) | [88:8938](x1/x1-sting-chameleon.md) |
| `88:9BE1` | [x1-spark-mandrill](x1/x1-spark-mandrill.md) | [80:FABC](x1/x1-spark-mandrill.md) |
| `88:9E11` | [x1-spark-mandrill](x1/x1-spark-mandrill.md) | [88:9D82](x1/x1-spark-mandrill.md) |
| `88:B452` | [x1-rangda-bangda](x1/x1-rangda-bangda.md) | [80:FBA7](x1/x1-rangda-bangda.md) |
| `88:B5A9` | [x1-rangda-bangda](x1/x1-rangda-bangda.md) | [88:B48F](x1/x1-rangda-bangda.md) |
| `88:B5D6` | [x1-rangda-bangda](x1/x1-rangda-bangda.md) | [88:B55F](x1/x1-rangda-bangda.md) |
| `88:B610` | [x1-rangda-bangda](x1/x1-rangda-bangda.md) | [88:B48C](x1/x1-rangda-bangda.md) |
| `88:B668` | [x1-rangda-bangda](x1/x1-rangda-bangda.md) | [88:B590](x1/x1-rangda-bangda.md) |

## Targets without a listing (87)

| Target | Reviews | Sites |
| --- | --- | --- |
| `82:80B4` | — | [80:D32D](x1/x1-boss-door.md), [80:D39F](x1/x1-capsule.md), [81:B57C](x1/x1-chill-penguin.md), [81:B6B6](x1/x1-chill-penguin.md), [81:B6E5](x1/x1-chill-penguin.md), [81:E358](x1/x1-drop-motion.md), [81:E3AE](x1/x1-drop-motion.md), [81:E415](x1/x1-drop-motion.md), [81:E46B](x1/x1-drop-motion.md), [81:E762](x1/x1-boss-door.md), [81:E783](x1/x1-boss-door.md), [81:E7FC](x1/x1-boss-door.md), [82:841D](x1/x1-boomerang-cutter.md), [82:DA1D](x1/x1-proximity.md), [83:9368](x1/x1-rolling-shield.md), [83:9CF5](x1/x1-rolling-shield.md), [83:A438](x1/x1-shotgun-ice.md), [87:8CEE](x1/x1-boomer-kuwanger.md), [87:922E](x1/x1-flame-mammoth.md), [87:9390](x1/x1-flame-mammoth.md), [87:965E](x1/x1-flame-mammoth.md), [88:818A](x1/x1-bosspider.md), [88:85EC](x1/x1-sting-chameleon.md), [88:85F8](x1/x1-sting-chameleon.md), [88:8777](x1/x1-sting-chameleon.md), [88:87B9](x1/x1-sting-chameleon.md), [88:9D38](x1/x1-spark-mandrill.md), [88:9D6A](x1/x1-spark-mandrill.md), [88:9DC9](x1/x1-spark-mandrill.md), [88:9E28](x1/x1-spark-mandrill.md), [88:B492](x1/x1-rangda-bangda.md) |
| `80:88A2` | — | [81:B68E](x1/x1-chill-penguin.md), [81:B696](x1/x1-chill-penguin.md), [81:C8E2](x1/x1-launch-octopus.md), [81:CAA2](x1/x1-launch-octopus.md), [82:DC8D](x1/x1-bosspider.md), [83:A4F7](x1/x1-shotgun-ice.md), [83:B7A0](x1/x1-armored-armadillo.md), [83:B811](x1/x1-armored-armadillo.md), [84:9F06](x1/x1-armored-armadillo.md), [87:8E8A](x1/x1-boomer-kuwanger.md), [87:8EE1](x1/x1-boomer-kuwanger.md), [87:934B](x1/x1-flame-mammoth.md), [87:935A](x1/x1-flame-mammoth.md), [87:9433](x1/x1-flame-mammoth.md), [87:DBE1](x1/x1-storm-eagle.md), [88:876F](x1/x1-sting-chameleon.md), [88:8920](x1/x1-sting-chameleon.md), [88:9DBD](x1/x1-spark-mandrill.md), [88:9DD3](x1/x1-spark-mandrill.md) |
| `80:88CD` | — | [81:8495](x1/x1-airborne-movement.md), [81:8612](x1/x1-player-states.md), [81:8843](x1/x1-wall-contact.md), [81:8918](x1/x1-dash-command.md), [81:93DC](x1/x1-buster-charge.md), [81:97EE](x1/x1-buster-charge.md), [81:9871](x1/x1-buster-charge.md), [81:988C](x1/x1-buster-charge.md), [81:9AE7](x1/x1-water-surface.md), [81:E49F](x1/x1-drop-motion.md), [81:E77B](x1/x1-boss-door.md), [81:E7E8](x1/x1-boss-door.md), [81:E7EF](x1/x1-boss-door.md), [83:8629](x1/x1-ride-armor.md), [87:92B1](x1/x1-flame-mammoth.md), [87:95EE](x1/x1-flame-mammoth.md), [88:9D1D](x1/x1-spark-mandrill.md) |
| `83:B9C8` | — | [83:B430](x1/x1-armored-armadillo.md), [83:B625](x1/x1-armored-armadillo.md), [83:B699](x1/x1-armored-armadillo.md), [83:B754](x1/x1-armored-armadillo.md), [83:B777](x1/x1-armored-armadillo.md), [83:B780](x1/x1-armored-armadillo.md), [83:B795](x1/x1-armored-armadillo.md) |
| `84:9B03` | — | [81:B6D6](x1/x1-chill-penguin.md), [82:D9F1](x1/x1-proximity.md), [87:8CD1](x1/x1-boomer-kuwanger.md), [87:937E](x1/x1-flame-mammoth.md), [88:8172](x1/x1-bosspider.md), [88:87B1](x1/x1-sting-chameleon.md), [88:9E24](x1/x1-spark-mandrill.md) |
| `82:8011` | — | [80:993E](x1/x1-checkpoint-loader.md), [81:9825](x1/x1-buster-charge.md), [81:9E90](x1/x1-buster-charge.md), [81:E72A](x1/x1-boss-door.md), [83:865A](x1/x1-ride-armor.md), [83:F53F](x1/x1-capsule.md) |
| `80:87A2` | — | [83:B2E3](x1/x1-armored-armadillo.md), [87:91FE](x1/x1-flame-mammoth.md), [87:92FE](x1/x1-flame-mammoth.md), [87:9648](x1/x1-flame-mammoth.md), [88:9D66](x1/x1-spark-mandrill.md) |
| `81:9536` | — | [81:8511](x1/x1-airborne-movement.md), [81:85F3](x1/x1-airborne-movement.md), [81:864E](x1/x1-player-states.md), [81:887B](x1/x1-wall-contact.md), [81:899D](x1/x1-dash-command.md) |
| `84:8000` | — | [87:9337](x1/x1-flame-mammoth.md), [87:9601](x1/x1-flame-mammoth.md), [88:B558](x1/x1-rangda-bangda.md), [88:B678](x1/x1-rangda-bangda.md) |
| `84:8FCA` | — | [83:92F1](x1/x1-rolling-shield.md), [83:9C58](x1/x1-rolling-shield.md), [83:A42E](x1/x1-shotgun-ice.md), [87:DBDB](x1/x1-storm-eagle.md) |
| `80:8B90` | — | [80:9928](x1/x1-checkpoint-loader.md), [80:992D](x1/x1-checkpoint-loader.md), [80:9947](x1/x1-checkpoint-loader.md) |
| `84:9A24` | — | [81:88A6](x1/x1-wall-contact.md), [81:974C](x1/x1-dash-command.md), [81:97B1](x1/x1-dash-command.md) |
| `84:A4AB` | — | [82:DA01](x1/x1-proximity.md), [83:941C](x1/x1-rolling-shield.md), [88:8182](x1/x1-bosspider.md) |
| `80:82C8` | — | [80:8407](x1/x1-interrupts.md), [80:845B](x1/x1-interrupts.md) |
| `80:B301` | — | [80:994C](x1/x1-checkpoint-loader.md), [80:995A](x1/x1-checkpoint-loader.md) |
| `80:B58D` | — | [80:9E11](x1/x1-checkpoint-loader.md), [80:9E30](x1/x1-checkpoint-loader.md) |
| `81:9E04` | — | [81:8961](x1/x1-dash-command.md), [81:896D](x1/x1-dash-command.md) |
| `82:E0EF` | — | [82:DDF7](x1/x1-bosspider.md), [82:DE16](x1/x1-bosspider.md) |
| `83:F67E` | — | [83:F5B4](x1/x1-capsule.md), [83:F5ED](x1/x1-capsule.md) |
| `84:90A0` | — | [81:9D76](x1/x1-wall-contact.md), [88:8270](x1/x1-bosspider.md) |
| `84:99AF` | — | [81:8353](x1/x1-player-states.md), [81:9780](x1/x1-dash-command.md) |
| `84:A333` | — | [81:84D1](x1/x1-airborne-movement.md), [87:943D](x1/x1-flame-mammoth.md) |
| `80:8822` | — | [80:8190](x1/x1-interrupts.md) |
| `80:887F` | — | [87:9650](x1/x1-flame-mammoth.md) |
| `80:891B` | — | [80:9930](x1/x1-checkpoint-loader.md) |
| `80:8A45` | — | [80:9939](x1/x1-checkpoint-loader.md) |
| `80:8BCB` | — | [80:9936](x1/x1-checkpoint-loader.md) |
| `80:9F0F` | — | [80:996A](x1/x1-checkpoint-loader.md) |
| `80:A03E` | — | [80:9C8F](x1/x1-checkpoint-loader.md) |
| `80:B087` | — | [83:FE15](x1/x1-camera-lock.md) |
| `80:B42C` | — | [83:FE2A](x1/x1-camera-lock.md) |
| `80:B4F3` | — | [83:FE3F](x1/x1-camera-lock.md) |
| `80:B584` | — | [80:9E0E](x1/x1-checkpoint-loader.md) |
| `80:B5E6` | — | [80:DE19](x1/x1-camera-scroll.md) |
| `80:D2C1` | — | [80:D224](x1/x1-ride-armor.md) |
| `80:DB55` | — | [80:9933](x1/x1-checkpoint-loader.md) |
| `80:E596` | — | [80:E582](x1/x1-interrupts.md) |
| `81:942B` | — | [81:89CD](x1/x1-dash-command.md) |
| `81:9560` | — | [81:89ED](x1/x1-dash-command.md) |
| `81:9588` | — | [81:891C](x1/x1-dash-command.md) |
| `81:96DC` | — | [81:8269](x1/x1-player-states.md) |
| `81:98F2` | — | [81:88A3](x1/x1-wall-contact.md) |
| `81:9C0B` | — | [81:8943](x1/x1-dash-command.md) |
| `81:9C66` | — | [81:8998](x1/x1-dash-command.md) |
| `81:9E34` | — | [81:987D](x1/x1-buster-charge.md) |
| `81:9E45` | — | [81:831B](x1/x1-player-states.md) |
| `81:9E97` | — | [81:84C2](x1/x1-airborne-movement.md) |
| `81:9FD7` | — | [81:8151](x1/x1-player-states.md) |
| `81:9FFA` | — | [81:93CF](x1/x1-buster-charge.md) |
| `81:A058` | — | [81:828D](x1/x1-dash-command.md) |
| `81:A54C` | — | [81:A2DC](x1/x1-buster-charge.md) |
| `81:BF0C` | — | [81:BA8F](x1/x1-chill-penguin.md) |
| `82:8000` | — | [81:9815](x1/x1-buster-charge.md) |
| `82:808F` | — | [83:8105](x1/x1-ride-armor.md) |
| `82:8538` | — | [82:842E](x1/x1-boomerang-cutter.md) |
| `82:D7D0` | — | [87:C0B0](x1/x1-checkpoint-loader.md) |
| `82:DE86` | — | [82:DE2A](x1/x1-bosspider.md) |
| `82:DE8C` | — | [82:DE5E](x1/x1-bosspider.md) |
| `83:875B` | — | [83:80DB](x1/x1-ride-armor.md) |
| `83:879E` | — | [83:80DE](x1/x1-ride-armor.md) |
| `83:87BB` | — | [83:810C](x1/x1-ride-armor.md) |
| `83:8810` | — | [83:80F4](x1/x1-ride-armor.md) |
| `83:88C4` | — | [83:80E6](x1/x1-ride-armor.md) |
| `83:8948` | — | [83:806C](x1/x1-ride-armor.md) |
| `83:9518` | — | [83:931E](x1/x1-rolling-shield.md) |
| `83:9DC5` | — | [83:9CF9](x1/x1-rolling-shield.md) |
| `83:A55B` | — | [83:A4FB](x1/x1-shotgun-ice.md) |
| `83:B3C7` | — | [83:B340](x1/x1-armored-armadillo.md) |
| `83:CC52` | — | [83:887C](x1/x1-ride-armor.md) |
| `83:CCBD` | — | [83:887F](x1/x1-ride-armor.md) |
| `84:8011` | — | [88:B609](x1/x1-rangda-bangda.md) |
| `84:9958` | — | [81:895B](x1/x1-dash-command.md) |
| `84:9ACD` | — | [81:8136](x1/x1-airborne-movement.md) |
| `84:9F2A` | — | [80:E15C](x1/x1-camera-scroll.md) |
| `84:A008` | — | [87:9732](x1/x1-flame-mammoth.md) |
| `84:A07C` | — | [82:8481](x1/x1-boomerang-cutter.md) |
| `84:A187` | — | [81:E747](x1/x1-boss-door.md) |
| `84:A26F` | — | [81:E74F](x1/x1-boss-door.md) |
| `84:A28B` | — | [81:E74B](x1/x1-boss-door.md) |
| `84:A2A7` | — | [81:E753](x1/x1-boss-door.md) |
| `84:A544` | — | [84:9EC9](x1/x1-armored-armadillo.md) |
| `84:A66D` | — | [87:9639](x1/x1-flame-mammoth.md) |
| `84:AAD3` | — | [87:91BE](x1/x1-flame-mammoth.md) |
| `87:90B1` | — | [87:8E85](x1/x1-boomer-kuwanger.md) |
| `87:9170` | — | [87:8CE0](x1/x1-boomer-kuwanger.md) |
| `87:DE3F` | — | [87:D9AA](x1/x1-storm-eagle.md) |
| `88:8E4F` | — | [88:8ACA](x1/x1-sting-chameleon.md) |
