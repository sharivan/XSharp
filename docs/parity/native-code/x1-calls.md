# X1 direct calls and jumps

21,590 distinct instruction addresses covering 47,682 bytes, 2,098 pointer locations and 2,359 field descriptions. Descriptions can refer to the same field in different contexts.

The first column gives the runtime destination. The middle column links to the review that contains the destination, when available. The final column links to the source instruction in one of its reviews. Addresses in RAM are mapped to their ROM source only for the interrupt copy established by the reset code.

The counts fold LoROM mirrors and overlapping reviews. An instruction reached with different register widths counts once when its bytes agree. The table covers direct JSR, JSL, JMP and JML instructions. Relative branches are checked for landing inside a known operand but omitted from this index. See each routine's pointer table for reviewed indirect calls. A destination outside this index can still be covered in a separate study.

## Calls into operand or pointer bytes

These instructions encode destinations inside other reviewed instructions or table entries. The table keeps the containing item and the literal call site separate. It makes no assumption that the calls can run or return normally.

| Site | Encoded destination | Containing item |
| --- | --- | --- |
| [81:FED9](x1/x1-event-0a.md) | `81:9F85` | [81:9F83](x1/x1-event-0a.md) (instruction) |
| [81:FEDF](x1/x1-event-0a.md) | `81:A26F` | [81:A26E](x1/x1-event-0a.md) (instruction) |
| [81:FEFA](x1/x1-event-0a.md) | `81:9FAD` | [81:9FAB](x1/x1-event-0a.md) (instruction) |

## Targets with a listing (556)

| Target | Reviews | Sites |
| --- | --- | --- |
| `84:8F07` | [x1-boss-door](x1/x1-boss-door.md), [x1-bosspider](x1/x1-bosspider.md), [x1-service-819536](x1/x1-service-819536.md), [x1-service-819e45](x1/x1-service-819e45.md), [x1-service-83b9c8](x1/x1-service-83b9c8.md), [x1-service-848fca](x1/x1-service-848fca.md) | [81:8251](x1/x1-service-819588.md), [81:8317](x1/x1-service-819e45.md), [81:83B1](x1/x1-player-states.md), [81:8421](x1/x1-player-states.md), [81:849E](x1/x1-airborne-movement.md), [81:854E](x1/x1-airborne-movement.md), [81:861B](x1/x1-player-states.md), [81:8866](x1/x1-wall-contact.md), [81:8924](x1/x1-dash-command.md), [81:89BD](x1/x1-dash-command.md), [81:8A83](x1/x1-life-cycle.md), [81:8BEC](x1/x1-service-8196dc.md), [81:8C20](x1/x1-service-819588.md), [81:8C7D](x1/x1-service-8196dc.md), [81:8CCC](x1/x1-service-8196dc.md), [81:8CDB](x1/x1-service-8196dc.md), [81:8D0E](x1/x1-service-8196dc.md), [81:8EB8](x1/x1-service-819588.md), [81:8EE8](x1/x1-service-819588.md), [81:8F3C](x1/x1-service-819588.md), [81:8F73](x1/x1-service-819588.md), [81:8FD9](x1/x1-service-819588.md), [81:9410](x1/x1-service-81942b.md), [81:949C](x1/x1-service-81942b.md), [81:9552](x1/x1-service-819536.md), [81:9568](x1/x1-service-819536.md), [81:A1CB](x1/x1-service-819e34.md), [81:AE45](x1/x1-service-849b03.md), [81:AF2B](x1/x1-service-849b03.md), [81:B6B2](x1/x1-chill-penguin.md), [81:B773](x1/x1-chill-penguin.md), [81:B86F](x1/x1-chill-penguin.md), [81:B916](x1/x1-chill-penguin.md), [81:B9DD](x1/x1-chill-penguin.md), [81:BA3B](x1/x1-chill-penguin.md), [81:BAA0](x1/x1-chill-penguin.md), [81:BADC](x1/x1-chill-penguin.md), [81:BB41](x1/x1-chill-penguin.md), [81:C8C7](x1/x1-launch-octopus.md), [81:CA40](x1/x1-launch-octopus.md), [81:D352](x1/x1-event-05.md), [81:D462](x1/x1-event-05.md), [81:E362](x1/x1-drop-motion.md), [81:E6F8](x1/x1-boss-door.md), [81:E7C6](x1/x1-boss-door.md), [81:EE9A](x1/x1-service-84a4ab.md), [81:EED1](x1/x1-event-09.md), [82:8419](x1/x1-boomerang-cutter.md), [82:BB06](x1/x1-event-1b.md), [82:BECE](x1/x1-event-12.md), [82:BF80](x1/x1-event-12.md), [82:BFE7](x1/x1-event-14.md), [82:C3B3](x1/x1-event-14.md), [82:C707](x1/x1-event-14.md), [82:C760](x1/x1-event-14.md), [82:DDE1](x1/x1-service-82e0ef.md), [82:DE6F](x1/x1-service-82e0ef.md), [82:DE99](x1/x1-bosspider.md), [82:E2AE](x1/x1-service-82e0ef.md), [82:E302](x1/x1-service-82e0ef.md), [82:E61F](x1/x1-event-1b.md), [82:EE81](x1/x1-event-0f.md), [82:F52B](x1/x1-event-12.md), [82:F92A](x1/x1-service-819c0b.md), [83:813A](x1/x1-ride-armor.md), [83:819D](x1/x1-ride-armor.md), [83:84EA](x1/x1-ride-armor.md), [83:8557](x1/x1-ride-armor.md), [83:93B6](x1/x1-rolling-shield.md), [83:9D0C](x1/x1-rolling-shield.md), [83:A417](x1/x1-service-848fca.md), [83:A45E](x1/x1-shotgun-ice.md), [83:A496](x1/x1-shotgun-ice.md), [83:A4BA](x1/x1-shotgun-ice.md), [83:A4DC](x1/x1-shotgun-ice.md), [83:B24F](x1/x1-service-83b9c8.md), [83:B28F](x1/x1-service-83b9c8.md), [83:B980](x1/x1-service-83b9c8.md), [83:B9A9](x1/x1-service-83b9c8.md), [83:B9DE](x1/x1-service-83b9c8.md), [83:B9F0](x1/x1-service-83b9c8.md), [87:874F](x1/x1-service-879663.md), [87:8777](x1/x1-service-879663.md), [87:87B2](x1/x1-service-879663.md), [87:87FE](x1/x1-service-879663.md), [87:884E](x1/x1-service-879663.md), [87:8EF6](x1/x1-boomer-kuwanger.md), [87:9242](x1/x1-flame-mammoth.md), [87:9290](x1/x1-flame-mammoth.md), [87:933D](x1/x1-flame-mammoth.md), [87:93B7](x1/x1-flame-mammoth.md), [87:9406](x1/x1-flame-mammoth.md), [87:9427](x1/x1-flame-mammoth.md), [87:9458](x1/x1-flame-mammoth.md), [87:948A](x1/x1-flame-mammoth.md), [87:94DE](x1/x1-flame-mammoth.md), [87:9514](x1/x1-flame-mammoth.md), [87:9595](x1/x1-flame-mammoth.md), [87:95C7](x1/x1-flame-mammoth.md), [87:9607](x1/x1-flame-mammoth.md), [87:9C62](x1/x1-event-1c.md), [87:B2F8](x1/x1-event-1e.md), [87:BC5F](x1/x1-event-1f.md), [87:DB50](x1/x1-storm-eagle.md), [87:DBD7](x1/x1-service-848fca.md), [87:DC2D](x1/x1-storm-eagle.md), [87:EF31](x1/x1-event-1d.md), [87:F4BA](x1/x1-event-1e.md), [88:81C2](x1/x1-bosspider.md), [88:81E6](x1/x1-bosspider.md), [88:824D](x1/x1-bosspider.md), [88:828C](x1/x1-bosspider.md), [88:85C6](x1/x1-sting-chameleon.md), [88:8664](x1/x1-sting-chameleon.md), [88:8756](x1/x1-sting-chameleon.md), [88:8954](x1/x1-sting-chameleon.md), [88:9DB7](x1/x1-spark-mandrill.md), [88:A231](x1/x1-spark-mandrill.md), [88:A831](x1/x1-capsule.md), [88:A846](x1/x1-capsule.md), [88:B482](x1/x1-rangda-bangda.md) |
| `84:8EEA` | [x1-boss-door](x1/x1-boss-door.md), [x1-bosspider](x1/x1-bosspider.md), [x1-service-819536](x1/x1-service-819536.md), [x1-service-819e45](x1/x1-service-819e45.md), [x1-service-848fca](x1/x1-service-848fca.md) | [81:8C86](x1/x1-service-8196dc.md), [81:8CEC](x1/x1-service-8196dc.md), [81:8D12](x1/x1-service-8196dc.md), [81:8EED](x1/x1-service-819588.md), [81:9126](x1/x1-service-819c0b.md), [81:955B](x1/x1-service-819536.md), [81:9571](x1/x1-service-819536.md), [81:A216](x1/x1-service-819e34.md), [81:A28F](x1/x1-event-0a.md), [81:AF5A](x1/x1-service-849b03.md), [81:B77C](x1/x1-chill-penguin.md), [81:B861](x1/x1-chill-penguin.md), [81:B878](x1/x1-chill-penguin.md), [81:B925](x1/x1-chill-penguin.md), [81:B9CF](x1/x1-chill-penguin.md), [81:B9E6](x1/x1-chill-penguin.md), [81:BA8B](x1/x1-chill-penguin.md), [81:BAA9](x1/x1-chill-penguin.md), [81:BB04](x1/x1-chill-penguin.md), [81:BB2E](x1/x1-chill-penguin.md), [81:C623](x1/x1-launch-octopus.md), [81:C645](x1/x1-launch-octopus.md), [81:C688](x1/x1-launch-octopus.md), [81:C8D0](x1/x1-launch-octopus.md), [81:C922](x1/x1-launch-octopus.md), [81:C947](x1/x1-launch-octopus.md), [81:C96A](x1/x1-launch-octopus.md), [81:CDD4](x1/x1-service-849b03.md), [81:D37A](x1/x1-event-05.md), [81:D46A](x1/x1-event-05.md), [81:E3DA](x1/x1-drop-motion.md), [81:E434](x1/x1-drop-motion.md), [81:E485](x1/x1-drop-motion.md), [81:E623](x1/x1-sub-tanks.md), [81:E767](x1/x1-boss-door.md), [81:E7F4](x1/x1-boss-door.md), [81:EEAA](x1/x1-service-84a4ab.md), [81:EEF1](x1/x1-event-09.md), [82:DDCC](x1/x1-service-82e0ef.md), [82:DE12](x1/x1-bosspider.md), [82:E2BF](x1/x1-service-82e0ef.md), [82:E32B](x1/x1-service-82e0ef.md), [82:EEC8](x1/x1-event-0f.md), [82:F545](x1/x1-event-12.md), [82:F936](x1/x1-service-819c0b.md), [83:8577](x1/x1-ride-armor.md), [83:93EB](x1/x1-rolling-shield.md), [83:9417](x1/x1-rolling-shield.md), [83:A450](x1/x1-service-848fca.md), [83:A4AA](x1/x1-shotgun-ice.md), [83:B20F](x1/x1-service-83b9c8.md), [83:B241](x1/x1-service-83b9c8.md), [83:B277](x1/x1-service-83b9c8.md), [83:B298](x1/x1-service-83b9c8.md), [83:B41E](x1/x1-armored-armadillo.md), [83:B5B6](x1/x1-service-83b9c8.md), [83:B5E6](x1/x1-service-83b9c8.md), [83:B6BE](x1/x1-service-83b9c8.md), [83:B7A8](x1/x1-armored-armadillo.md), [83:B89B](x1/x1-service-83b9c8.md), [83:B8C4](x1/x1-service-83b9c8.md), [83:B9AD](x1/x1-service-83b9c8.md), [87:877F](x1/x1-service-879663.md), [87:87D7](x1/x1-service-879663.md), [87:8817](x1/x1-service-879663.md), [87:885A](x1/x1-service-879663.md), [87:8EA0](x1/x1-boomer-kuwanger.md), [87:8F09](x1/x1-boomer-kuwanger.md), [87:929B](x1/x1-flame-mammoth.md), [87:93D7](x1/x1-flame-mammoth.md), [87:93F4](x1/x1-flame-mammoth.md), [87:9413](x1/x1-flame-mammoth.md), [87:9442](x1/x1-flame-mammoth.md), [87:9465](x1/x1-flame-mammoth.md), [87:9497](x1/x1-flame-mammoth.md), [87:94F7](x1/x1-flame-mammoth.md), [87:9540](x1/x1-flame-mammoth.md), [87:95A4](x1/x1-flame-mammoth.md), [87:95D8](x1/x1-flame-mammoth.md), [87:BC70](x1/x1-event-1f.md), [87:BC86](x1/x1-event-1f.md), [87:DB7D](x1/x1-storm-eagle.md), [87:DBEC](x1/x1-storm-eagle.md), [87:DC4A](x1/x1-storm-eagle.md), [87:DC6C](x1/x1-storm-eagle.md), [87:F4F8](x1/x1-event-1e.md), [88:81F7](x1/x1-bosspider.md), [88:8254](x1/x1-bosspider.md), [88:82B6](x1/x1-bosspider.md), [88:82BF](x1/x1-bosspider.md), [88:9F18](x1/x1-spark-mandrill.md), [88:A04D](x1/x1-spark-mandrill.md), [88:A162](x1/x1-spark-mandrill.md), [88:A1FF](x1/x1-spark-mandrill.md), [88:A235](x1/x1-spark-mandrill.md), [88:A836](x1/x1-capsule.md) |
| `82:80B4` | [x1-service-8280b4](x1/x1-service-8280b4.md) | [80:D2CE](x1/x1-service-80d2c1.md), [80:D32D](x1/x1-boss-door.md), [80:D39F](x1/x1-capsule.md), [80:D427](x1/x1-service-80d2c1.md), [80:D484](x1/x1-service-80d2c1.md), [80:D4D7](x1/x1-service-80d2c1.md), [81:A21A](x1/x1-service-819e34.md), [81:AE74](x1/x1-service-849b03.md), [81:B57C](x1/x1-chill-penguin.md), [81:B6B6](x1/x1-chill-penguin.md), [81:B6E5](x1/x1-chill-penguin.md), [81:E358](x1/x1-drop-motion.md), [81:E3AE](x1/x1-drop-motion.md), [81:E415](x1/x1-drop-motion.md), [81:E46B](x1/x1-drop-motion.md), [81:E762](x1/x1-boss-door.md), [81:E783](x1/x1-boss-door.md), [81:E7FC](x1/x1-boss-door.md), [81:EA9D](x1/x1-life-cycle.md), [81:EE9E](x1/x1-service-84a4ab.md), [81:EEA2](x1/x1-service-84a4ab.md), [81:EF05](x1/x1-event-09.md), [82:841D](x1/x1-boomerang-cutter.md), [82:BE9B](x1/x1-event-14.md), [82:C3FE](x1/x1-event-14.md), [82:C411](x1/x1-event-14.md), [82:C7C6](x1/x1-event-14.md), [82:DA1D](x1/x1-proximity.md), [82:E2B6](x1/x1-service-82e0ef.md), [82:E2EB](x1/x1-service-82e0ef.md), [82:E320](x1/x1-service-82e0ef.md), [82:E32F](x1/x1-service-82e0ef.md), [82:EE8D](x1/x1-event-0f.md), [82:EE9E](x1/x1-event-0f.md), [82:EECC](x1/x1-event-0f.md), [82:F541](x1/x1-event-12.md), [82:F93E](x1/x1-service-819c0b.md), [83:9368](x1/x1-rolling-shield.md), [83:9CF5](x1/x1-rolling-shield.md), [83:A41F](x1/x1-service-848fca.md), [83:A438](x1/x1-service-8280b4.md), [83:B201](x1/x1-service-83b9c8.md), [83:B9BB](x1/x1-service-83b9c8.md), [87:8757](x1/x1-service-879663.md), [87:877B](x1/x1-service-879663.md), [87:87BC](x1/x1-service-879663.md), [87:87CF](x1/x1-service-879663.md), [87:8813](x1/x1-service-879663.md), [87:8856](x1/x1-service-879663.md), [87:887D](x1/x1-service-879663.md), [87:8CEE](x1/x1-boomer-kuwanger.md), [87:922E](x1/x1-flame-mammoth.md), [87:9390](x1/x1-flame-mammoth.md), [87:965E](x1/x1-flame-mammoth.md), [87:B25C](x1/x1-event-1e.md), [87:EF8E](x1/x1-event-1d.md), [87:F4FC](x1/x1-event-1e.md), [88:818A](x1/x1-bosspider.md), [88:85EC](x1/x1-sting-chameleon.md), [88:85F8](x1/x1-sting-chameleon.md), [88:8777](x1/x1-sting-chameleon.md), [88:87B9](x1/x1-sting-chameleon.md), [88:9D38](x1/x1-spark-mandrill.md), [88:9D6A](x1/x1-spark-mandrill.md), [88:9DC9](x1/x1-spark-mandrill.md), [88:9E28](x1/x1-spark-mandrill.md), [88:B492](x1/x1-rangda-bangda.md), [88:DBD4](x1/x1-event-0c.md), [88:DBE9](x1/x1-event-0c.md) |
| `82:8398` | [x1-boss-door](x1/x1-boss-door.md), [x1-drop-motion](x1/x1-drop-motion.md), [x1-event-00](x1/x1-event-00.md), [x1-event-04](x1/x1-event-04.md), [x1-event-06](x1/x1-event-06.md), [x1-event-07](x1/x1-event-07.md), [x1-event-09](x1/x1-event-09.md), [x1-event-0b](x1/x1-event-0b.md), [x1-event-0c](x1/x1-event-0c.md), [x1-event-0d](x1/x1-event-0d.md), [x1-event-0e](x1/x1-event-0e.md), [x1-event-0f](x1/x1-event-0f.md), [x1-event-10](x1/x1-event-10.md), [x1-event-11](x1/x1-event-11.md), [x1-event-12](x1/x1-event-12.md), [x1-event-13](x1/x1-event-13.md), [x1-event-14](x1/x1-event-14.md), [x1-event-15](x1/x1-event-15.md), [x1-event-1b](x1/x1-event-1b.md), [x1-event-1c](x1/x1-event-1c.md), [x1-event-1d](x1/x1-event-1d.md), [x1-event-1e](x1/x1-event-1e.md), [x1-event-1f](x1/x1-event-1f.md), [x1-event-20](x1/x1-event-20.md), [x1-event-21](x1/x1-event-21.md), [x1-event-22](x1/x1-event-22.md), [x1-event-dispatch](x1/x1-event-dispatch.md), [x1-map-animation](x1/x1-map-animation.md), [x1-proximity](x1/x1-proximity.md), [x1-service-819c0b](x1/x1-service-819c0b.md), [x1-service-819e34](x1/x1-service-819e34.md), [x1-service-819e45](x1/x1-service-819e45.md), [x1-service-84a4ab](x1/x1-service-84a4ab.md), [x1-sub-tanks](x1/x1-sub-tanks.md) | [81:A1D4](x1/x1-service-819e34.md), [81:B523](x1/x1-event-07.md), [81:C440](x1/x1-event-06.md), [81:CEF4](x1/x1-event-1d.md), [81:D323](x1/x1-event-05.md), [81:E48A](x1/x1-drop-motion.md), [81:E4BE](x1/x1-sub-tanks.md), [81:E6B0](x1/x1-sub-tanks.md), [81:E994](x1/x1-life-cycle.md), [81:EB85](x1/x1-life-cycle.md), [81:EEB3](x1/x1-service-84a4ab.md), [81:EEF9](x1/x1-event-09.md), [81:FE04](x1/x1-event-09.md), [81:FE75](x1/x1-event-09.md), [82:BAEF](x1/x1-event-1b.md), [82:C250](x1/x1-event-14.md), [82:C4E0](x1/x1-event-14.md), [82:DA0B](x1/x1-proximity.md), [82:E29D](x1/x1-service-82e0ef.md), [82:E336](x1/x1-service-82e0ef.md), [82:E5CA](x1/x1-sub-tanks.md), [82:EED5](x1/x1-event-0f.md), [82:F047](x1/x1-event-10.md), [82:F0CE](x1/x1-event-10.md), [82:F10B](x1/x1-event-11.md), [82:F549](x1/x1-event-12.md), [82:F932](x1/x1-service-819c0b.md), [82:FB69](x1/x1-event-0e.md), [82:FDD5](x1/x1-event-12.md), [82:FE14](x1/x1-event-13.md), [82:FE38](x1/x1-event-13.md), [82:FE70](x1/x1-event-14.md), [82:FF9F](x1/x1-event-22.md), [83:8071](x1/x1-ride-armor.md), [83:E80B](x1/x1-event-0c.md), [83:F67A](x1/x1-service-80b4f3.md), [83:FE60](x1/x1-event-1b.md), [83:FE6E](x1/x1-event-1b.md), [87:91C4](x1/x1-boss-victory.md), [87:9654](x1/x1-boss-victory.md), [87:B272](x1/x1-event-1e.md), [87:BC06](x1/x1-event-1f.md), [87:CAC4](x1/x1-event-1d.md), [87:EF82](x1/x1-event-1d.md), [87:F512](x1/x1-event-1e.md), [87:F89B](x1/x1-event-02.md), [87:FCE2](x1/x1-event-1d.md), [87:FCF1](x1/x1-event-1f.md), [87:FD68](x1/x1-event-20.md), [87:FDC2](x1/x1-event-20.md), [87:FDD5](x1/x1-event-21.md), [88:B5A5](x1/x1-rangda-bangda.md), [88:EBCA](x1/x1-event-0c.md), [88:EBFF](x1/x1-event-0d.md) |
| `84:91BE` | [x1-armored-armadillo](x1/x1-armored-armadillo.md), [x1-rolling-shield](x1/x1-rolling-shield.md), [x1-water-surface](x1/x1-water-surface.md) | [81:9D6A](x1/x1-water-surface.md), [81:AF1F](x1/x1-service-849b03.md), [81:B8EB](x1/x1-chill-penguin.md), [81:BB08](x1/x1-chill-penguin.md), [81:BB32](x1/x1-chill-penguin.md), [81:C641](x1/x1-launch-octopus.md), [81:C66C](x1/x1-launch-octopus.md), [81:E102](x1/x1-drop-motion.md), [82:86DD](x1/x1-service-8490a0.md), [82:8792](x1/x1-service-8490a0.md), [82:BD41](x1/x1-event-1b.md), [82:BE1C](x1/x1-event-12.md), [82:C4C3](x1/x1-event-14.md), [82:E67E](x1/x1-event-1b.md), [83:80E9](x1/x1-ride-armor.md), [83:9360](x1/x1-rolling-shield.md), [83:A477](x1/x1-shotgun-ice.md), [83:A54A](x1/x1-shotgun-ice.md), [83:B217](x1/x1-service-83b9c8.md), [83:B259](x1/x1-service-83b9c8.md), [83:B422](x1/x1-armored-armadillo.md), [83:B5BA](x1/x1-service-83b9c8.md), [83:B5E2](x1/x1-service-83b9c8.md), [83:B89F](x1/x1-service-83b9c8.md), [83:B8C8](x1/x1-service-83b9c8.md), [83:BAC5](x1/x1-armored-armadillo.md), [87:875F](x1/x1-service-879663.md), [87:8783](x1/x1-service-879663.md), [87:87D3](x1/x1-service-879663.md), [87:881B](x1/x1-service-879663.md), [87:885E](x1/x1-service-879663.md), [87:8EB9](x1/x1-boomer-kuwanger.md), [87:9270](x1/x1-flame-mammoth.md), [87:93DB](x1/x1-flame-mammoth.md), [87:93F8](x1/x1-flame-mammoth.md), [87:9417](x1/x1-flame-mammoth.md), [87:9446](x1/x1-flame-mammoth.md), [87:9469](x1/x1-flame-mammoth.md), [87:9492](x1/x1-flame-mammoth.md), [87:949B](x1/x1-flame-mammoth.md), [87:94F3](x1/x1-flame-mammoth.md), [87:9537](x1/x1-flame-mammoth.md), [87:9544](x1/x1-flame-mammoth.md), [87:95A8](x1/x1-flame-mammoth.md), [87:95CF](x1/x1-flame-mammoth.md), [87:95DC](x1/x1-flame-mammoth.md), [87:95F3](x1/x1-flame-mammoth.md), [87:9618](x1/x1-flame-mammoth.md), [87:EF4A](x1/x1-event-1d.md), [88:81CB](x1/x1-bosspider.md), [88:A252](x1/x1-spark-mandrill.md) |
| `84:9086` | [x1-boomer-kuwanger](x1/x1-boomer-kuwanger.md), [x1-chill-penguin](x1/x1-chill-penguin.md), [x1-event-06](x1/x1-event-06.md), [x1-event-07](x1/x1-event-07.md), [x1-event-09](x1/x1-event-09.md), [x1-event-12](x1/x1-event-12.md), [x1-flame-mammoth](x1/x1-flame-mammoth.md), [x1-service-8198f2](x1/x1-service-8198f2.md), [x1-service-879663](x1/x1-service-879663.md), [x1-spark-mandrill](x1/x1-spark-mandrill.md) | [80:9112](x1/x1-event-dispatch.md), [80:9A81](x1/x1-boss-victory.md), [80:9A96](x1/x1-boss-victory.md), [81:9B48](x1/x1-water-surface.md), [81:9B58](x1/x1-water-surface.md), [81:9BEA](x1/x1-wall-contact.md), [81:9F28](x1/x1-service-8198f2.md), [81:9F89](x1/x1-service-8198f2.md), [81:9F97](x1/x1-service-8198f2.md), [81:C017](x1/x1-chill-penguin.md), [81:C5F6](x1/x1-launch-octopus.md), [81:CA23](x1/x1-launch-octopus.md), [81:CF5C](x1/x1-service-849b03.md), [81:FCFD](x1/x1-event-06.md), [81:FD8C](x1/x1-event-07.md), [81:FE20](x1/x1-event-09.md), [81:FE2C](x1/x1-event-09.md), [81:FE38](x1/x1-event-09.md), [81:FE51](x1/x1-event-09.md), [82:DD06](x1/x1-service-82e0ef.md), [82:DD4B](x1/x1-service-82e0ef.md), [82:DE3B](x1/x1-bosspider.md), [82:F4FF](x1/x1-event-12.md), [82:F50C](x1/x1-event-12.md), [82:FBCB](x1/x1-event-0f.md), [82:FDF5](x1/x1-event-12.md), [83:B6AC](x1/x1-service-83b9c8.md), [83:BA9B](x1/x1-armored-armadillo.md), [83:FF25](x1/x1-event-1c.md), [84:9FB6](x1/x1-boss-door.md), [84:A384](x1/x1-drop-motion.md), [84:A4D1](x1/x1-service-84a4ab.md), [84:A4E0](x1/x1-service-84a4ab.md), [84:A4F7](x1/x1-service-84a4ab.md), [87:872C](x1/x1-service-879663.md), [87:8F1A](x1/x1-boomer-kuwanger.md), [87:9025](x1/x1-boomer-kuwanger.md), [87:902F](x1/x1-boomer-kuwanger.md), [87:90C1](x1/x1-boomer-kuwanger.md), [87:9524](x1/x1-flame-mammoth.md), [87:96B4](x1/x1-flame-mammoth.md), [87:DB65](x1/x1-storm-eagle.md), [87:DB6F](x1/x1-storm-eagle.md), [87:DB9D](x1/x1-storm-eagle.md), [87:DE28](x1/x1-storm-eagle.md), [87:FCA2](x1/x1-event-1d.md), [88:9D4A](x1/x1-spark-mandrill.md), [88:A36B](x1/x1-spark-mandrill.md) |
| `80:88CD` | [x1-service-8088cd](x1/x1-service-8088cd.md) | [80:BE8D](x1/x1-stage-route.md), [80:BFC4](x1/x1-stage-route.md), [80:C02E](x1/x1-stage-route.md), [80:C084](x1/x1-stage-route.md), [80:C0B4](x1/x1-stage-route.md), [80:C6D5](x1/x1-pause-open.md), [80:C725](x1/x1-pause-open.md), [80:C743](x1/x1-pause-open.md), [80:C967](x1/x1-pause-open.md), [81:8495](x1/x1-airborne-movement.md), [81:8612](x1/x1-player-states.md), [81:8843](x1/x1-wall-contact.md), [81:8918](x1/x1-dash-command.md), [81:8A9C](x1/x1-life-cycle.md), [81:8CE5](x1/x1-service-8196dc.md), [81:8CFD](x1/x1-service-8196dc.md), [81:8ECB](x1/x1-service-819588.md), [81:93DC](x1/x1-buster-charge.md), [81:946E](x1/x1-service-81942b.md), [81:97EE](x1/x1-buster-charge.md), [81:9871](x1/x1-buster-charge.md), [81:988C](x1/x1-buster-charge.md), [81:9925](x1/x1-service-8198f2.md), [81:9AE7](x1/x1-water-surface.md), [81:9EFE](x1/x1-service-819e97.md), [81:E49F](x1/x1-drop-motion.md), [81:E680](x1/x1-sub-tanks.md), [81:E77B](x1/x1-boss-door.md), [81:E7E8](x1/x1-boss-door.md), [81:E7EF](x1/x1-boss-door.md), [81:EB18](x1/x1-life-cycle.md), [81:EB54](x1/x1-life-cycle.md), [81:FE71](x1/x1-event-09.md), [82:BACC](x1/x1-event-1b.md), [82:DDBE](x1/x1-service-82e0ef.md), [82:DE04](x1/x1-service-82e0ef.md), [82:E4FA](x1/x1-sub-tanks.md), [82:E529](x1/x1-sub-tanks.md), [82:E58E](x1/x1-sub-tanks.md), [82:E5C3](x1/x1-sub-tanks.md), [83:8629](x1/x1-ride-armor.md), [87:92B1](x1/x1-flame-mammoth.md), [87:95EE](x1/x1-flame-mammoth.md), [87:EF5C](x1/x1-event-1d.md), [88:9D1D](x1/x1-service-8088cd.md) |
| `84:AC9B` | [x1-flame-mammoth](x1/x1-flame-mammoth.md), [x1-storm-eagle](x1/x1-storm-eagle.md) | [81:B765](x1/x1-chill-penguin.md), [81:B780](x1/x1-chill-penguin.md), [81:BA01](x1/x1-chill-penguin.md), [81:BB45](x1/x1-chill-penguin.md), [81:C61F](x1/x1-launch-octopus.md), [81:C639](x1/x1-launch-octopus.md), [81:C664](x1/x1-launch-octopus.md), [81:C684](x1/x1-launch-octopus.md), [81:C8CC](x1/x1-launch-octopus.md), [81:C939](x1/x1-launch-octopus.md), [83:B402](x1/x1-service-83b9c8.md), [83:B416](x1/x1-armored-armadillo.md), [83:B60E](x1/x1-armored-armadillo.md), [83:B733](x1/x1-armored-armadillo.md), [83:B75C](x1/x1-armored-armadillo.md), [87:8EEC](x1/x1-boomer-kuwanger.md), [87:8F05](x1/x1-boomer-kuwanger.md), [87:9345](x1/x1-flame-mammoth.md), [87:93B1](x1/x1-flame-mammoth.md), [87:9461](x1/x1-flame-mammoth.md), [87:9484](x1/x1-flame-mammoth.md), [87:94EF](x1/x1-flame-mammoth.md), [87:953C](x1/x1-flame-mammoth.md), [87:95A0](x1/x1-flame-mammoth.md), [87:95D3](x1/x1-flame-mammoth.md), [87:961C](x1/x1-flame-mammoth.md), [87:DBE7](x1/x1-storm-eagle.md), [87:DC4E](x1/x1-storm-eagle.md), [87:DC70](x1/x1-storm-eagle.md), [88:8773](x1/x1-sting-chameleon.md), [88:9DC5](x1/x1-spark-mandrill.md), [88:9F14](x1/x1-spark-mandrill.md), [88:A049](x1/x1-spark-mandrill.md), [88:A15E](x1/x1-spark-mandrill.md), [88:A1FB](x1/x1-spark-mandrill.md) |
| `82:8387` | [x1-boss-door](x1/x1-boss-door.md), [x1-event-00](x1/x1-event-00.md), [x1-event-04](x1/x1-event-04.md), [x1-event-06](x1/x1-event-06.md), [x1-event-07](x1/x1-event-07.md), [x1-event-0b](x1/x1-event-0b.md), [x1-event-0d](x1/x1-event-0d.md), [x1-event-0f](x1/x1-event-0f.md), [x1-event-13](x1/x1-event-13.md), [x1-event-15](x1/x1-event-15.md), [x1-event-1c](x1/x1-event-1c.md), [x1-event-1d](x1/x1-event-1d.md), [x1-event-1e](x1/x1-event-1e.md), [x1-event-1f](x1/x1-event-1f.md), [x1-event-21](x1/x1-event-21.md), [x1-event-dispatch](x1/x1-event-dispatch.md), [x1-map-animation](x1/x1-map-animation.md), [x1-proximity](x1/x1-proximity.md) | [81:E371](x1/x1-drop-motion.md), [81:E6C0](x1/x1-boss-door.md), [81:E9D7](x1/x1-life-cycle.md), [81:F75D](x1/x1-camera-lock.md), [81:F76D](x1/x1-event-01.md), [81:F880](x1/x1-event-03.md), [81:F92A](x1/x1-event-04.md), [81:FCD8](x1/x1-event-05.md), [81:FD67](x1/x1-event-06.md), [81:FDF4](x1/x1-event-07.md), [81:FF23](x1/x1-checkpoint-loader.md), [81:FF51](x1/x1-checkpoint-loader.md), [81:FF5B](x1/x1-checkpoint-loader.md), [82:DA21](x1/x1-proximity.md), [82:DA69](x1/x1-proximity.md), [82:F9F8](x1/x1-map-animation.md), [82:FA66](x1/x1-map-animation.md), [82:FC79](x1/x1-event-0f.md), [82:FE44](x1/x1-event-13.md), [82:FE84](x1/x1-event-1e.md), [83:FD8B](x1/x1-camera-lock.md), [83:FF6A](x1/x1-event-1c.md), [87:F7BC](x1/x1-event-02.md), [87:F8E7](x1/x1-event-08.md), [87:F8EC](x1/x1-event-08.md), [87:FB6A](x1/x1-event-1d.md), [87:FD4A](x1/x1-event-1f.md), [88:EC08](x1/x1-event-0d.md) |
| `80:8100` | [x1-interrupts](x1/x1-interrupts.md), [x1-service-80b42c](x1/x1-service-80b42c.md) | [80:89BA](x1/x1-boss-victory.md), [80:94DE](x1/x1-life-cycle.md), [80:9942](x1/x1-checkpoint-loader.md), [80:994F](x1/x1-checkpoint-loader.md), [80:99A1](x1/x1-life-cycle.md), [80:9C50](x1/x1-boss-victory.md), [80:9C63](x1/x1-boss-victory.md), [80:9C74](x1/x1-boss-victory.md), [80:9D8C](x1/x1-life-cycle.md), [80:9E14](x1/x1-checkpoint-loader.md), [80:9E33](x1/x1-checkpoint-loader.md), [80:B0DD](x1/x1-service-80b087.md), [80:B11C](x1/x1-event-0c.md), [80:B1A8](x1/x1-service-80b087.md), [80:B1BA](x1/x1-service-80b087.md), [80:B482](x1/x1-service-80b42c.md), [80:B4D5](x1/x1-service-80b42c.md), [80:B5A2](x1/x1-service-80b58d.md), [80:C01D](x1/x1-stage-route.md), [80:C06E](x1/x1-stage-route.md), [80:C0A9](x1/x1-stage-route.md), [80:EBE9](x1/x1-service-80e596.md), [80:EFF4](x1/x1-life-cycle.md), [80:F000](x1/x1-life-cycle.md) |
| `82:806E` | [x1-boss-door](x1/x1-boss-door.md), [x1-bosspider](x1/x1-bosspider.md), [x1-event-04](x1/x1-event-04.md), [x1-event-06](x1/x1-event-06.md), [x1-event-07](x1/x1-event-07.md), [x1-event-0b](x1/x1-event-0b.md), [x1-event-0f](x1/x1-event-0f.md), [x1-event-13](x1/x1-event-13.md), [x1-event-15](x1/x1-event-15.md), [x1-event-1c](x1/x1-event-1c.md), [x1-event-1d](x1/x1-event-1d.md), [x1-event-1e](x1/x1-event-1e.md), [x1-event-1f](x1/x1-event-1f.md), [x1-proximity](x1/x1-proximity.md), [x1-service-8196dc](x1/x1-service-8196dc.md) | [81:8D1B](x1/x1-boss-victory.md), [81:E367](x1/x1-drop-motion.md), [81:E6BA](x1/x1-boss-door.md), [81:E9D1](x1/x1-life-cycle.md), [81:F924](x1/x1-event-04.md), [81:FCD2](x1/x1-event-05.md), [81:FD61](x1/x1-event-06.md), [81:FDEE](x1/x1-event-07.md), [81:FF55](x1/x1-checkpoint-loader.md), [82:B893](x1/x1-event-1b.md), [82:DA17](x1/x1-proximity.md), [82:FC73](x1/x1-event-0f.md), [82:FE3E](x1/x1-event-13.md), [82:FE7E](x1/x1-event-1e.md), [83:A432](x1/x1-service-8280b4.md), [83:FD85](x1/x1-camera-lock.md), [83:FF64](x1/x1-event-1c.md), [87:F8B1](x1/x1-event-08.md), [87:FB64](x1/x1-event-1d.md), [87:FD44](x1/x1-event-1f.md), [88:818E](x1/x1-bosspider.md) |
| `82:82D3` | [x1-capsule](x1/x1-capsule.md), [x1-event-09](x1/x1-event-09.md), [x1-event-0f](x1/x1-event-0f.md), [x1-event-12](x1/x1-event-12.md), [x1-event-1d](x1/x1-event-1d.md), [x1-event-1e](x1/x1-event-1e.md), [x1-event-21](x1/x1-event-21.md), [x1-proximity](x1/x1-proximity.md), [x1-service-8196dc](x1/x1-service-8196dc.md), [x1-service-8198f2](x1/x1-service-8198f2.md), [x1-service-819e45](x1/x1-service-819e45.md), [x1-service-84a4ab](x1/x1-service-84a4ab.md), [x1-wall-contact](x1/x1-wall-contact.md), [x1-water-surface](x1/x1-water-surface.md) | [81:8AD8](x1/x1-life-cycle.md), [81:9A8F](x1/x1-service-8196dc.md), [81:9ADF](x1/x1-water-surface.md), [81:9B33](x1/x1-water-surface.md), [81:9B81](x1/x1-water-surface.md), [81:9BC6](x1/x1-wall-contact.md), [81:9C23](x1/x1-service-819c0b.md), [81:9C69](x1/x1-service-819c0b.md), [81:9DBE](x1/x1-service-849a24.md), [81:9E50](x1/x1-service-819e45.md), [81:9F17](x1/x1-service-8198f2.md), [81:FE12](x1/x1-event-09.md), [82:E1B4](x1/x1-service-82e0ef.md), [82:FC80](x1/x1-event-0f.md), [82:FDE0](x1/x1-event-12.md), [82:FF1D](x1/x1-event-1e.md), [83:F74A](x1/x1-capsule.md), [84:A467](x1/x1-service-84a4ab.md), [87:FC94](x1/x1-event-1d.md), [87:FE85](x1/x1-event-21.md), [87:FEAE](x1/x1-event-21.md) |
| `84:90A0` | [x1-service-8490a0](x1/x1-service-8490a0.md) | [81:9C53](x1/x1-service-819c0b.md), [81:9C5F](x1/x1-service-819c0b.md), [81:9D76](x1/x1-wall-contact.md), [81:9EAA](x1/x1-service-819e97.md), [81:9EC9](x1/x1-service-819e97.md), [82:86F5](x1/x1-service-8490a0.md), [82:8707](x1/x1-service-8490a0.md), [82:89BE](x1/x1-service-8490a0.md), [82:8A34](x1/x1-service-8490a0.md), [82:8AE0](x1/x1-service-8490a0.md), [82:8B00](x1/x1-service-8490a0.md), [82:8B27](x1/x1-service-8490a0.md), [82:8B47](x1/x1-service-8490a0.md), [82:8B6C](x1/x1-service-8490a0.md), [82:8B7F](x1/x1-service-8490a0.md), [82:8B99](x1/x1-service-8490a0.md), [82:BF85](x1/x1-event-12.md), [82:C1FF](x1/x1-event-14.md), [82:E111](x1/x1-service-82e0ef.md), [87:B21F](x1/x1-event-1e.md), [88:8270](x1/x1-bosspider.md) |
| `82:8011` | [x1-event-22](x1/x1-event-22.md), [x1-service-80b4f3](x1/x1-service-80b4f3.md), [x1-service-828011](x1/x1-service-828011.md) | [80:993E](x1/x1-checkpoint-loader.md), [80:9C3B](x1/x1-boss-victory.md), [80:9D88](x1/x1-life-cycle.md), [80:B4E2](x1/x1-service-80b42c.md), [80:C028](x1/x1-stage-route.md), [80:C07C](x1/x1-stage-route.md), [80:C6CD](x1/x1-pause-open.md), [80:CE90](x1/x1-pause-open.md), [81:9825](x1/x1-buster-charge.md), [81:9A5F](x1/x1-service-828011.md), [81:9E90](x1/x1-buster-charge.md), [81:E72A](x1/x1-boss-door.md), [82:FF8E](x1/x1-event-22.md), [83:865A](x1/x1-ride-armor.md), [83:F53F](x1/x1-capsule.md), [83:F672](x1/x1-service-80b4f3.md), [84:A9FC](x1/x1-boss-victory.md), [87:CD0C](x1/x1-service-828011.md), [87:CD81](x1/x1-service-828011.md), [87:CD8F](x1/x1-service-828011.md) |
| `84:9C0E` | [x1-drop-motion](x1/x1-drop-motion.md), [x1-rangda-bangda](x1/x1-rangda-bangda.md), [x1-ride-armor](x1/x1-ride-armor.md), [x1-service-849b03](x1/x1-service-849b03.md), [x1-shotgun-ice](x1/x1-shotgun-ice.md) | [81:E3CF](x1/x1-drop-motion.md), [81:E429](x1/x1-drop-motion.md), [81:E47B](x1/x1-drop-motion.md), [81:E612](x1/x1-sub-tanks.md), [81:E70C](x1/x1-boss-door.md), [81:EAAD](x1/x1-life-cycle.md), [82:84C0](x1/x1-boomerang-cutter.md), [82:C3DC](x1/x1-event-14.md), [82:E3EE](x1/x1-sub-tanks.md), [82:E455](x1/x1-sub-tanks.md), [82:E4B9](x1/x1-sub-tanks.md), [83:8157](x1/x1-ride-armor.md), [84:9B1F](x1/x1-service-849b03.md), [84:9B35](x1/x1-service-849b03.md), [84:9B64](x1/x1-armored-armadillo.md), [84:9BDA](x1/x1-rolling-shield.md), [84:ABB2](x1/x1-shotgun-ice.md), [87:87A4](x1/x1-service-879663.md), [87:888B](x1/x1-service-879663.md), [88:B5B6](x1/x1-rangda-bangda.md) |
| `83:B9C8` | [x1-service-83b9c8](x1/x1-service-83b9c8.md) | [83:B227](x1/x1-service-83b9c8.md), [83:B26B](x1/x1-service-83b9c8.md), [83:B2C2](x1/x1-service-83b9c8.md), [83:B3FB](x1/x1-service-83b9c8.md), [83:B430](x1/x1-armored-armadillo.md), [83:B5DE](x1/x1-service-83b9c8.md), [83:B60A](x1/x1-service-83b9c8.md), [83:B625](x1/x1-armored-armadillo.md), [83:B699](x1/x1-armored-armadillo.md), [83:B6BA](x1/x1-service-83b9c8.md), [83:B754](x1/x1-armored-armadillo.md), [83:B777](x1/x1-armored-armadillo.md), [83:B780](x1/x1-armored-armadillo.md), [83:B795](x1/x1-armored-armadillo.md), [83:B83B](x1/x1-service-83b9c8.md), [83:B84A](x1/x1-service-83b9c8.md), [83:B8B3](x1/x1-service-83b9c8.md), [83:B8DD](x1/x1-service-83b9c8.md), [83:BA1D](x1/x1-service-83b9c8.md) |
| `82:8321` | [x1-event-06](x1/x1-event-06.md), [x1-event-07](x1/x1-event-07.md), [x1-event-0e](x1/x1-event-0e.md), [x1-event-0f](x1/x1-event-0f.md), [x1-event-14](x1/x1-event-14.md), [x1-event-1c](x1/x1-event-1c.md), [x1-event-1d](x1/x1-event-1d.md), [x1-event-1e](x1/x1-event-1e.md), [x1-event-1f](x1/x1-event-1f.md), [x1-event-20](x1/x1-event-20.md), [x1-flame-mammoth](x1/x1-flame-mammoth.md), [x1-launch-octopus](x1/x1-launch-octopus.md), [x1-proximity](x1/x1-proximity.md) | [81:C8E6](x1/x1-launch-octopus.md), [81:FC65](x1/x1-event-05.md), [81:FCF5](x1/x1-event-06.md), [81:FD84](x1/x1-event-07.md), [82:C2BB](x1/x1-event-14.md), [82:C2E4](x1/x1-event-14.md), [82:FB5B](x1/x1-event-0e.md), [82:FBF6](x1/x1-event-0f.md), [82:FE53](x1/x1-event-14.md), [82:FE97](x1/x1-event-1e.md), [83:FF08](x1/x1-event-1c.md), [87:91DA](x1/x1-flame-mammoth.md), [87:FBDB](x1/x1-event-1d.md), [87:FC22](x1/x1-event-1d.md), [87:FD09](x1/x1-event-1f.md), [87:FDB1](x1/x1-event-20.md), [88:D808](x1/x1-event-0c.md) |
| `82:8174` | [x1-airborne-movement](x1/x1-airborne-movement.md), [x1-drop-motion](x1/x1-drop-motion.md), [x1-shotgun-ice](x1/x1-shotgun-ice.md), [x1-water-surface](x1/x1-water-surface.md) | [81:8508](x1/x1-airborne-movement.md), [81:85D6](x1/x1-airborne-movement.md), [81:8C30](x1/x1-service-8196dc.md), [81:8EFD](x1/x1-service-819588.md), [81:A263](x1/x1-event-0a.md), [81:AF15](x1/x1-service-849b03.md), [81:B8E7](x1/x1-chill-penguin.md), [81:E3AA](x1/x1-drop-motion.md), [81:E3F5](x1/x1-drop-motion.md), [82:86D9](x1/x1-service-8490a0.md), [82:C4A7](x1/x1-event-14.md), [82:F537](x1/x1-event-12.md), [83:8573](x1/x1-ride-armor.md), [83:93DA](x1/x1-rolling-shield.md), [83:A50E](x1/x1-shotgun-ice.md), [88:A23F](x1/x1-spark-mandrill.md) |
| `82:81E8` | [x1-bosspider](x1/x1-bosspider.md), [x1-event-09](x1/x1-event-09.md), [x1-flame-mammoth](x1/x1-flame-mammoth.md), [x1-shotgun-ice](x1/x1-shotgun-ice.md) | [81:BB00](x1/x1-chill-penguin.md), [81:C63D](x1/x1-launch-octopus.md), [81:C668](x1/x1-launch-octopus.md), [81:EEED](x1/x1-event-09.md), [82:E664](x1/x1-event-1b.md), [83:A463](x1/x1-shotgun-ice.md), [83:B213](x1/x1-service-83b9c8.md), [83:B255](x1/x1-service-83b9c8.md), [83:B41A](x1/x1-armored-armadillo.md), [83:B5B2](x1/x1-service-83b9c8.md), [87:875B](x1/x1-service-879663.md), [87:93EB](x1/x1-flame-mammoth.md), [87:93F0](x1/x1-flame-mammoth.md), [87:940F](x1/x1-flame-mammoth.md), [87:EF46](x1/x1-event-1d.md), [88:81C7](x1/x1-bosspider.md) |
| `82:823E` | [x1-boss-door](x1/x1-boss-door.md), [x1-bosspider](x1/x1-bosspider.md), [x1-dash-command](x1/x1-dash-command.md) | [81:83FA](x1/x1-service-819536.md), [81:846B](x1/x1-service-819536.md), [81:8987](x1/x1-dash-command.md), [81:8C82](x1/x1-service-8196dc.md), [81:9119](x1/x1-service-819c0b.md), [81:BB2A](x1/x1-chill-penguin.md), [81:E7B3](x1/x1-boss-door.md), [82:DE0E](x1/x1-bosspider.md), [83:9413](x1/x1-rolling-shield.md), [83:B897](x1/x1-service-83b9c8.md), [83:B8C0](x1/x1-service-83b9c8.md), [87:8EB5](x1/x1-boomer-kuwanger.md), [87:BC7B](x1/x1-event-1f.md), [88:8259](x1/x1-bosspider.md), [88:B54A](x1/x1-rangda-bangda.md), [88:B593](x1/x1-rangda-bangda.md) |
| `84:9B03` | [x1-service-849b03](x1/x1-service-849b03.md) | [81:AE2D](x1/x1-service-849b03.md), [81:B6D6](x1/x1-chill-penguin.md), [82:BE8F](x1/x1-event-14.md), [82:C7C2](x1/x1-event-14.md), [82:D9F1](x1/x1-proximity.md), [83:B9B5](x1/x1-service-83b9c8.md), [87:8837](x1/x1-service-879663.md), [87:886F](x1/x1-service-879663.md), [87:8CD1](x1/x1-boomer-kuwanger.md), [87:937E](x1/x1-flame-mammoth.md), [87:B258](x1/x1-event-1e.md), [87:BBC8](x1/x1-event-1f.md), [88:8172](x1/x1-bosspider.md), [88:87B1](x1/x1-sting-chameleon.md), [88:9E24](x1/x1-spark-mandrill.md) |
| `82:83A3` | [x1-bosspider](x1/x1-bosspider.md), [x1-service-879663](x1/x1-service-879663.md) | [81:A403](x1/x1-buster-charge.md), [83:8D2F](x1/x1-buster-charge.md), [83:9425](x1/x1-rolling-shield.md), [83:A442](x1/x1-shotgun-ice.md), [83:A504](x1/x1-shotgun-ice.md), [83:B9C4](x1/x1-service-83b9c8.md), [87:86EA](x1/x1-service-879663.md), [87:878F](x1/x1-service-879663.md), [87:87E0](x1/x1-service-879663.md), [87:8824](x1/x1-service-879663.md), [87:886B](x1/x1-service-879663.md), [88:8186](x1/x1-bosspider.md) |
| `84:9B43` | [x1-armored-armadillo](x1/x1-armored-armadillo.md), [x1-sting-chameleon](x1/x1-sting-chameleon.md) | [81:AE29](x1/x1-service-849b03.md), [81:B658](x1/x1-chill-penguin.md), [82:BE61](x1/x1-event-14.md), [82:C3FA](x1/x1-event-14.md), [82:C7A2](x1/x1-event-14.md), [82:D9F5](x1/x1-proximity.md), [82:DC78](x1/x1-bosspider.md), [83:B32A](x1/x1-armored-armadillo.md), [87:9316](x1/x1-flame-mammoth.md), [88:8176](x1/x1-bosspider.md), [88:8744](x1/x1-sting-chameleon.md), [88:9DA5](x1/x1-spark-mandrill.md) |
| `80:D585` | [x1-life-cycle](x1/x1-life-cycle.md), [x1-service-819588](x1/x1-service-819588.md), [x1-service-8280b4](x1/x1-service-8280b4.md) | [80:9AA3](x1/x1-boss-victory.md), [80:9B42](x1/x1-life-cycle.md), [80:9B89](x1/x1-boss-victory.md), [80:9D29](x1/x1-boss-victory.md), [80:9E9E](x1/x1-pause-open.md), [80:BCEB](x1/x1-stage-route.md), [80:C449](x1/x1-pause-open.md), [80:C554](x1/x1-pause-open.md), [80:D1F6](x1/x1-service-8280b4.md), [80:EFF1](x1/x1-life-cycle.md), [80:EFFD](x1/x1-life-cycle.md) |
| `81:992A` | [x1-airborne-movement](x1/x1-airborne-movement.md), [x1-dash-command](x1/x1-dash-command.md), [x1-service-8196dc](x1/x1-service-8196dc.md), [x1-wall-contact](x1/x1-wall-contact.md) | [81:8307](x1/x1-service-819e45.md), [81:83A5](x1/x1-player-states.md), [81:8419](x1/x1-player-states.md), [81:8546](x1/x1-airborne-movement.md), [81:8847](x1/x1-wall-contact.md), [81:8913](x1/x1-dash-command.md), [81:8BE5](x1/x1-service-8196dc.md), [81:8EBC](x1/x1-service-819588.md), [81:95F8](x1/x1-airborne-movement.md), [81:9632](x1/x1-airborne-movement.md), [81:9655](x1/x1-airborne-movement.md) |
| `82:820A` | [x1-boomerang-cutter](x1/x1-boomerang-cutter.md), [x1-storm-eagle](x1/x1-storm-eagle.md), [x1-wall-contact](x1/x1-wall-contact.md) | [81:88FD](x1/x1-wall-contact.md), [81:8D17](x1/x1-boss-victory.md), [81:D37E](x1/x1-event-05.md), [81:D466](x1/x1-event-05.md), [82:8456](x1/x1-boomerang-cutter.md), [82:84AC](x1/x1-boomerang-cutter.md), [82:C213](x1/x1-event-14.md), [83:A359](x1/x1-boomerang-cutter.md), [83:A382](x1/x1-boomerang-cutter.md), [83:B9B1](x1/x1-service-83b9c8.md), [87:DBF0](x1/x1-storm-eagle.md) |
| `84:A4AB` | [x1-service-84a4ab](x1/x1-service-84a4ab.md) | [82:86E7](x1/x1-service-8490a0.md), [82:BADF](x1/x1-event-1b.md), [82:C1F0](x1/x1-event-14.md), [82:C4CD](x1/x1-event-14.md), [82:DA01](x1/x1-proximity.md), [83:941C](x1/x1-rolling-shield.md), [87:F7F5](x1/x1-event-02.md), [87:F82D](x1/x1-event-02.md), [87:F865](x1/x1-event-02.md), [87:FC6E](x1/x1-event-1d.md), [88:8182](x1/x1-bosspider.md) |
| `80:D6BD` | [x1-service-819588](x1/x1-service-819588.md), [x1-service-8280b4](x1/x1-service-8280b4.md) | [80:D605](x1/x1-service-8280b4.md), [80:D61C](x1/x1-service-8280b4.md), [80:D633](x1/x1-service-8280b4.md), [80:D64B](x1/x1-service-8280b4.md), [80:D662](x1/x1-service-8280b4.md), [80:D679](x1/x1-service-8280b4.md), [80:D68E](x1/x1-service-819588.md), [80:D69E](x1/x1-service-819588.md), [80:D6AE](x1/x1-service-819588.md), [80:D6B9](x1/x1-service-819588.md) |
| `82:827D` | [x1-bosspider](x1/x1-bosspider.md), [x1-event-06](x1/x1-event-06.md), [x1-event-14](x1/x1-event-14.md), [x1-event-1f](x1/x1-event-1f.md), [x1-flame-mammoth](x1/x1-flame-mammoth.md) | [81:C45E](x1/x1-event-06.md), [81:D328](x1/x1-event-05.md), [82:BD6F](x1/x1-event-12.md), [82:DBAB](x1/x1-bosspider.md), [87:9207](x1/x1-flame-mammoth.md), [87:9BF7](x1/x1-event-1c.md), [87:B283](x1/x1-event-1e.md), [87:BC13](x1/x1-event-1f.md), [87:CAC8](x1/x1-event-1d.md), [88:B45D](x1/x1-rangda-bangda.md) |
| `84:90A4` | [x1-service-8490a0](x1/x1-service-8490a0.md) | [84:90A0](x1/x1-service-8490a0.md), [84:996D](x1/x1-service-819e04.md), [84:9981](x1/x1-service-819e04.md), [84:9995](x1/x1-service-819e04.md), [84:99D0](x1/x1-service-8499af.md), [84:99E8](x1/x1-service-8499af.md), [84:9A66](x1/x1-service-849a24.md), [84:9A7C](x1/x1-service-849a24.md), [84:9A92](x1/x1-service-849a24.md) |
| `80:B8D7` | [x1-event-02](x1/x1-event-02.md), [x1-service-819e97](x1/x1-service-819e97.md) | [81:991A](x1/x1-service-8198f2.md), [81:9EF6](x1/x1-service-819e97.md), [82:8A24](x1/x1-service-8490a0.md), [82:8A9C](x1/x1-service-8490a0.md), [82:8BEA](x1/x1-service-8490a0.md), [87:F81C](x1/x1-event-02.md), [87:F854](x1/x1-event-02.md), [87:F88D](x1/x1-event-02.md) |
| `81:9658` | [x1-airborne-movement](x1/x1-airborne-movement.md), [x1-player-states](x1/x1-player-states.md), [x1-service-819e04](x1/x1-service-819e04.md), [x1-wall-contact](x1/x1-wall-contact.md) | [81:8324](x1/x1-player-states.md), [81:83E4](x1/x1-player-states.md), [81:8459](x1/x1-player-states.md), [81:84D6](x1/x1-airborne-movement.md), [81:84E6](x1/x1-airborne-movement.md), [81:84F2](x1/x1-airborne-movement.md), [81:88D3](x1/x1-wall-contact.md), [81:8970](x1/x1-dash-command.md) |
| `82:825D` | [x1-bosspider](x1/x1-bosspider.md), [x1-storm-eagle](x1/x1-storm-eagle.md) | [82:BFA2](x1/x1-event-12.md), [82:DDC8](x1/x1-service-82e0ef.md), [82:DE26](x1/x1-bosspider.md), [82:EEB9](x1/x1-event-0f.md), [87:BC82](x1/x1-event-1f.md), [87:DB81](x1/x1-storm-eagle.md), [87:DC46](x1/x1-storm-eagle.md), [88:82BB](x1/x1-bosspider.md) |
| `84:9111` | [x1-event-02](x1/x1-event-02.md), [x1-service-8490a0](x1/x1-service-8490a0.md) | [82:89F7](x1/x1-service-8490a0.md), [82:8A20](x1/x1-service-8490a0.md), [82:8A6F](x1/x1-service-8490a0.md), [82:8A98](x1/x1-service-8490a0.md), [82:8BE6](x1/x1-service-8490a0.md), [87:F818](x1/x1-event-02.md), [87:F850](x1/x1-event-02.md), [87:F889](x1/x1-event-02.md) |
| `84:9FFE` | [x1-boss-door](x1/x1-boss-door.md), [x1-event-1d](x1/x1-event-1d.md) | [81:B61A](x1/x1-chill-penguin.md), [81:E804](x1/x1-boss-door.md), [83:B2D8](x1/x1-armored-armadillo.md), [84:AA45](x1/x1-boss-victory.md), [87:92E6](x1/x1-flame-mammoth.md), [87:D996](x1/x1-storm-eagle.md), [87:FBD7](x1/x1-event-1d.md), [88:9D40](x1/x1-spark-mandrill.md) |
| `80:DB55` | [x1-life-cycle](x1/x1-life-cycle.md) | [80:9559](x1/x1-stage-route.md), [80:9933](x1/x1-checkpoint-loader.md), [80:9B74](x1/x1-life-cycle.md), [80:9BE2](x1/x1-boss-victory.md), [80:9BF6](x1/x1-boss-victory.md), [80:9C47](x1/x1-boss-victory.md), [80:9D9C](x1/x1-life-cycle.md) |
| `81:9588` | [x1-service-819588](x1/x1-service-819588.md) | [81:830C](x1/x1-service-819e45.md), [81:891C](x1/x1-dash-command.md), [81:8A7E](x1/x1-life-cycle.md), [81:8C1B](x1/x1-service-819588.md), [81:8EB3](x1/x1-service-819588.md), [81:8F6E](x1/x1-service-819588.md), [81:8FD4](x1/x1-service-819588.md) |
| `81:95CC` | [x1-player-states](x1/x1-player-states.md), [x1-wall-contact](x1/x1-wall-contact.md) | [81:83DB](x1/x1-player-states.md), [81:83EC](x1/x1-player-states.md), [81:8450](x1/x1-player-states.md), [81:8465](x1/x1-player-states.md), [81:8634](x1/x1-player-states.md), [81:88C2](x1/x1-wall-contact.md), [81:89D6](x1/x1-dash-command.md) |
| `82:82B9` | [x1-drop-motion](x1/x1-drop-motion.md), [x1-event-04](x1/x1-event-04.md), [x1-event-1b](x1/x1-event-1b.md), [x1-event-1d](x1/x1-event-1d.md), [x1-proximity](x1/x1-proximity.md) | [81:FADB](x1/x1-event-04.md), [81:FB1D](x1/x1-event-04.md), [81:FB80](x1/x1-event-04.md), [81:FBE5](x1/x1-event-04.md), [82:BB0A](x1/x1-event-1b.md), [84:A3F7](x1/x1-drop-motion.md), [87:FBB2](x1/x1-event-1d.md) |
| `84:A333` | [x1-service-84a333](x1/x1-service-84a333.md) | [81:84D1](x1/x1-airborne-movement.md), [82:87A2](x1/x1-service-8490a0.md), [82:C4D3](x1/x1-event-14.md), [83:B265](x1/x1-service-83b9c8.md), [87:9193](x1/x1-service-849b03.md), [87:943D](x1/x1-flame-mammoth.md), [87:EF56](x1/x1-event-1d.md) |
| `81:93A8` | [x1-buster-charge](x1/x1-buster-charge.md), [x1-service-819536](x1/x1-service-819536.md) | [81:8431](x1/x1-buster-charge.md), [81:84B9](x1/x1-airborne-movement.md), [81:855E](x1/x1-airborne-movement.md), [81:862B](x1/x1-player-states.md), [81:8876](x1/x1-wall-contact.md), [81:8952](x1/x1-dash-command.md) |
| `81:9536` | [x1-service-819536](x1/x1-service-819536.md) | [81:847D](x1/x1-service-819536.md), [81:8511](x1/x1-airborne-movement.md), [81:85F3](x1/x1-airborne-movement.md), [81:864E](x1/x1-player-states.md), [81:887B](x1/x1-service-819536.md), [81:899D](x1/x1-dash-command.md) |
| `81:9D70` | [x1-wall-contact](x1/x1-wall-contact.md), [x1-water-surface](x1/x1-water-surface.md) | [81:8374](x1/x1-service-8499af.md), [81:9ACA](x1/x1-water-surface.md), [81:9CF8](x1/x1-service-8198f2.md), [81:9FB5](x1/x1-airborne-movement.md), [81:9FC0](x1/x1-airborne-movement.md), [81:9FCB](x1/x1-airborne-movement.md) |
| `81:C00F` | [x1-chill-penguin](x1/x1-chill-penguin.md) | [81:B788](x1/x1-chill-penguin.md), [81:B880](x1/x1-chill-penguin.md), [81:B92D](x1/x1-chill-penguin.md), [81:B9EE](x1/x1-chill-penguin.md), [81:BAB1](x1/x1-chill-penguin.md), [81:BB3C](x1/x1-chill-penguin.md) |
| `82:8000` | [x1-service-828011](x1/x1-service-828011.md) | [80:9D82](x1/x1-life-cycle.md), [80:B103](x1/x1-service-80b087.md), [80:CE68](x1/x1-pause-open.md), [81:9815](x1/x1-buster-charge.md), [81:9A50](x1/x1-service-828011.md), [87:CD03](x1/x1-service-828011.md) |
| `82:808F` | [x1-service-80d2c1](x1/x1-service-80d2c1.md) | [80:D534](x1/x1-event-07.md), [82:E65F](x1/x1-event-1b.md), [82:E6C9](x1/x1-event-1b.md), [83:8105](x1/x1-ride-armor.md), [83:C0AD](x1/x1-service-84a4ab.md), [87:BBD3](x1/x1-event-1f.md) |
| `83:F737` | [x1-service-83f67e](x1/x1-service-83f67e.md) | [83:F68E](x1/x1-service-83f67e.md), [83:F6A7](x1/x1-service-83f67e.md), [83:F6C8](x1/x1-service-83f67e.md), [83:F6F0](x1/x1-service-83f67e.md), [83:F707](x1/x1-service-83f67e.md), [83:F726](x1/x1-service-83f67e.md) |
| `83:FD7B` | [x1-camera-lock](x1/x1-camera-lock.md), [x1-event-15](x1/x1-event-15.md) | [80:F65F](x1/x1-camera-lock.md), [80:F664](x1/x1-camera-lock.md), [80:F669](x1/x1-camera-lock.md), [80:F66E](x1/x1-camera-lock.md), [80:F673](x1/x1-camera-lock.md), [80:F678](x1/x1-camera-lock.md) |
| `84:8000` | [x1-event-1b](x1/x1-event-1b.md), [x1-event-1d](x1/x1-event-1d.md), [x1-service-848000](x1/x1-service-848000.md) | [83:FE66](x1/x1-event-1b.md), [87:9337](x1/x1-flame-mammoth.md), [87:9601](x1/x1-flame-mammoth.md), [87:FC6A](x1/x1-event-1d.md), [88:B558](x1/x1-rangda-bangda.md), [88:B678](x1/x1-rangda-bangda.md) |
| `84:8011` | [x1-event-1b](x1/x1-event-1b.md), [x1-event-1d](x1/x1-event-1d.md), [x1-service-848000](x1/x1-service-848000.md) | [82:E2E4](x1/x1-service-82e0ef.md), [82:E31C](x1/x1-service-82e0ef.md), [82:E643](x1/x1-event-1b.md), [83:FE58](x1/x1-event-1b.md), [87:EF7E](x1/x1-event-1d.md), [88:B609](x1/x1-rangda-bangda.md) |
| `84:92AC` | [x1-armored-armadillo](x1/x1-armored-armadillo.md), [x1-terrain-motion](x1/x1-terrain-motion.md) | [84:91D5](x1/x1-armored-armadillo.md), [84:972B](x1/x1-terrain-slopes.md), [84:9772](x1/x1-terrain-slopes.md), [84:97C5](x1/x1-terrain-slopes.md), [84:980E](x1/x1-terrain-slopes.md), [84:9924](x1/x1-terrain-motion.md) |
| `84:9FE6` | [x1-boss-door](x1/x1-boss-door.md), [x1-event-06](x1/x1-event-06.md), [x1-event-07](x1/x1-event-07.md), [x1-event-1d](x1/x1-event-1d.md), [x1-event-20](x1/x1-event-20.md) | [81:B527](x1/x1-event-07.md), [81:C44A](x1/x1-event-06.md), [81:E7DE](x1/x1-boss-door.md), [87:91F3](x1/x1-flame-mammoth.md), [87:FB76](x1/x1-event-1d.md), [87:FD9C](x1/x1-event-20.md) |
| `88:8D2F` | [x1-sting-chameleon](x1/x1-sting-chameleon.md) | [88:85D1](x1/x1-sting-chameleon.md), [88:85F0](x1/x1-sting-chameleon.md), [88:88FF](x1/x1-sting-chameleon.md), [88:8A44](x1/x1-sting-chameleon.md), [88:8A57](x1/x1-sting-chameleon.md), [88:8AC0](x1/x1-sting-chameleon.md) |
| `88:A362` | [x1-spark-mandrill](x1/x1-spark-mandrill.md) | [88:9F20](x1/x1-spark-mandrill.md), [88:A055](x1/x1-spark-mandrill.md), [88:A16A](x1/x1-spark-mandrill.md), [88:A207](x1/x1-spark-mandrill.md), [88:A25A](x1/x1-spark-mandrill.md), [88:A330](x1/x1-spark-mandrill.md) |
| `80:813B` | [x1-boot-scheduler](x1/x1-boot-scheduler.md), [x1-event-0c](x1/x1-event-0c.md), [x1-service-80b42c](x1/x1-service-80b42c.md) | [80:8082](x1/x1-boot-scheduler.md), [80:B09F](x1/x1-event-0c.md), [80:B263](x1/x1-service-80b087.md), [80:B444](x1/x1-service-80b42c.md), [80:EA15](x1/x1-capsule.md) |
| `80:8995` | [x1-boss-victory](x1/x1-boss-victory.md) | [80:9B64](x1/x1-life-cycle.md), [80:9BCF](x1/x1-boss-victory.md), [80:9D36](x1/x1-boss-victory.md), [80:9D6A](x1/x1-life-cycle.md), [80:C514](x1/x1-pause-open.md) |
| `80:D203` | [x1-event-dispatch](x1/x1-event-dispatch.md), [x1-service-80d2c1](x1/x1-service-80d2c1.md) | [80:9116](x1/x1-event-dispatch.md), [80:9A9A](x1/x1-boss-victory.md), [80:9B3C](x1/x1-life-cycle.md), [80:9B86](x1/x1-boss-victory.md), [80:9D26](x1/x1-boss-victory.md) |
| `80:DC4C` | [x1-event-dispatch](x1/x1-event-dispatch.md), [x1-proximity](x1/x1-proximity.md) | [80:9119](x1/x1-event-dispatch.md), [80:99EA](x1/x1-checkpoint-loader.md), [80:9A9D](x1/x1-boss-victory.md), [80:9B3F](x1/x1-life-cycle.md), [80:9CEB](x1/x1-boss-victory.md) |
| `81:9576` | [x1-airborne-movement](x1/x1-airborne-movement.md), [x1-dash-command](x1/x1-dash-command.md), [x1-player-states](x1/x1-player-states.md) | [81:834E](x1/x1-player-states.md), [81:83E7](x1/x1-player-states.md), [81:845C](x1/x1-player-states.md), [81:975C](x1/x1-dash-command.md), [81:997B](x1/x1-airborne-movement.md) |
| `81:95E2` | [x1-airborne-movement](x1/x1-airborne-movement.md), [x1-service-819e04](x1/x1-service-819e04.md) | [81:8345](x1/x1-service-8499af.md), [81:8440](x1/x1-airborne-movement.md), [81:863D](x1/x1-player-states.md), [81:8964](x1/x1-dash-command.md), [81:89DF](x1/x1-dash-command.md) |
| `81:9687` | [x1-service-849a24](x1/x1-service-849a24.md), [x1-wall-contact](x1/x1-wall-contact.md) | [81:857E](x1/x1-service-849a24.md), [81:859C](x1/x1-service-849a24.md), [81:87CD](x1/x1-service-849a24.md), [81:87EB](x1/x1-service-849a24.md), [81:88B9](x1/x1-service-8198f2.md) |
| `81:9E85` | [x1-buster-charge](x1/x1-buster-charge.md) | [81:8A6E](x1/x1-life-cycle.md), [81:8BD4](x1/x1-service-8196dc.md), [81:8EA8](x1/x1-service-819588.md), [81:9857](x1/x1-buster-charge.md), [81:98A6](x1/x1-buster-charge.md) |
| `81:CA35` | [x1-launch-octopus](x1/x1-launch-octopus.md) | [81:C61B](x1/x1-launch-octopus.md), [81:C660](x1/x1-launch-octopus.md), [81:C67C](x1/x1-launch-octopus.md), [81:C943](x1/x1-launch-octopus.md), [81:C962](x1/x1-launch-octopus.md) |
| `82:8358` | [x1-bosspider](x1/x1-bosspider.md), [x1-flame-mammoth](x1/x1-flame-mammoth.md), [x1-launch-octopus](x1/x1-launch-octopus.md) | [81:CA5C](x1/x1-launch-octopus.md), [81:CDE4](x1/x1-service-849b03.md), [82:DEC5](x1/x1-bosspider.md), [87:94A5](x1/x1-flame-mammoth.md), [87:954E](x1/x1-flame-mammoth.md) |
| `82:DD9B` | [x1-service-82e0ef](x1/x1-service-82e0ef.md) | [82:DD62](x1/x1-service-82e0ef.md), [82:DD73](x1/x1-service-82e0ef.md), [82:DD7C](x1/x1-service-82e0ef.md), [82:DD8B](x1/x1-service-82e0ef.md), [82:DD94](x1/x1-service-82e0ef.md) |
| `83:86F1` | [x1-ride-armor](x1/x1-ride-armor.md) | [83:80D8](x1/x1-ride-armor.md), [83:8147](x1/x1-ride-armor.md), [83:81A8](x1/x1-ride-armor.md), [83:8552](x1/x1-ride-armor.md), [83:85AB](x1/x1-ride-armor.md) |
| `84:8FCA` | [x1-service-848fca](x1/x1-service-848fca.md) | [83:92F1](x1/x1-rolling-shield.md), [83:9C58](x1/x1-rolling-shield.md), [83:A41B](x1/x1-service-848fca.md), [83:A42E](x1/x1-service-848fca.md), [87:DBDB](x1/x1-service-848fca.md) |
| `84:9A24` | [x1-service-849a24](x1/x1-service-849a24.md) | [81:8587](x1/x1-service-819e97.md), [81:87D6](x1/x1-service-849a24.md), [81:88A6](x1/x1-service-8198f2.md), [81:974C](x1/x1-dash-command.md), [81:97B1](x1/x1-dash-command.md) |
| `84:AB77` | [x1-shotgun-ice](x1/x1-shotgun-ice.md) | [82:BD45](x1/x1-event-1b.md), [82:E67A](x1/x1-event-1b.md), [83:A4A2](x1/x1-shotgun-ice.md), [83:A4C8](x1/x1-shotgun-ice.md), [83:A4EC](x1/x1-shotgun-ice.md) |
| `87:9663` | [x1-flame-mammoth](x1/x1-flame-mammoth.md), [x1-service-879663](x1/x1-service-879663.md) | [87:9471](x1/x1-flame-mammoth.md), [87:94FF](x1/x1-flame-mammoth.md), [87:95B0](x1/x1-flame-mammoth.md), [87:9635](x1/x1-flame-mammoth.md), [87:96E5](x1/x1-flame-mammoth.md) |
| `80:8099` | [x1-interrupts](x1/x1-interrupts.md), [x1-service-80b42c](x1/x1-service-80b42c.md) | [80:8094](x1/x1-boot-scheduler.md), [80:80C9](x1/x1-interrupts.md), [80:80D7](x1/x1-interrupts.md), [80:8138](x1/x1-interrupts.md) |
| `80:B9C7` | [x1-event-02](x1/x1-event-02.md), [x1-service-819e97](x1/x1-service-819e97.md) | [80:B8F3](x1/x1-event-02.md), [80:B8FB](x1/x1-event-02.md), [80:B90A](x1/x1-event-02.md), [80:B912](x1/x1-event-02.md) |
| `80:E02E` | [x1-event-03](x1/x1-event-03.md), [x1-event-0d](x1/x1-event-0d.md) | [81:F8C0](x1/x1-event-03.md), [81:F8D8](x1/x1-event-03.md), [88:EC55](x1/x1-event-0d.md), [88:EC6D](x1/x1-event-0d.md) |
| `82:8307` | [x1-event-00](x1/x1-event-00.md), [x1-event-0a](x1/x1-event-0a.md), [x1-event-0c](x1/x1-event-0c.md), [x1-event-0d](x1/x1-event-0d.md), [x1-event-10](x1/x1-event-10.md), [x1-event-11](x1/x1-event-11.md), [x1-event-12](x1/x1-event-12.md), [x1-event-13](x1/x1-event-13.md), [x1-event-14](x1/x1-event-14.md), [x1-event-15](x1/x1-event-15.md), [x1-event-1b](x1/x1-event-1b.md), [x1-event-1f](x1/x1-event-1f.md), [x1-event-21](x1/x1-event-21.md), [x1-event-dispatch](x1/x1-event-dispatch.md), [x1-proximity](x1/x1-proximity.md) | [82:C35C](x1/x1-event-12.md), [82:F0B6](x1/x1-event-10.md), [82:F0F7](x1/x1-event-11.md), [83:FE75](x1/x1-event-1b.md) |
| `82:833E` | [x1-buster-charge](x1/x1-buster-charge.md) | [81:93C0](x1/x1-buster-charge.md), [81:9452](x1/x1-service-81942b.md), [81:9D49](x1/x1-buster-charge.md), [83:A27F](x1/x1-boomerang-cutter.md) |
| `82:8B5B` | [x1-service-8490a0](x1/x1-service-8490a0.md) | [82:8AF0](x1/x1-service-8490a0.md), [82:8B10](x1/x1-service-8490a0.md), [82:8B37](x1/x1-service-8490a0.md), [82:8B57](x1/x1-service-8490a0.md) |
| `83:FF06` | [x1-event-1c](x1/x1-event-1c.md) | [83:FEE1](x1/x1-event-1c.md), [83:FEF3](x1/x1-event-1c.md), [83:FEFB](x1/x1-event-1c.md), [83:FF03](x1/x1-event-1c.md) |
| `84:90B3` | [x1-terrain-slopes](x1/x1-terrain-slopes.md) | [84:9315](x1/x1-terrain-motion.md), [84:9479](x1/x1-water-surface.md), [84:95D0](x1/x1-terrain-slopes.md), [84:9832](x1/x1-terrain-motion.md) |
| `84:916A` | [x1-event-02](x1/x1-event-02.md), [x1-service-819e97](x1/x1-service-819e97.md), [x1-service-848000](x1/x1-service-848000.md), [x1-terrain-slopes](x1/x1-terrain-slopes.md) | [84:80B3](x1/x1-service-848000.md), [84:90F6](x1/x1-service-8490a0.md), [84:911D](x1/x1-event-02.md), [84:9135](x1/x1-service-819e97.md) |
| `84:9308` | [x1-terrain-motion](x1/x1-terrain-motion.md), [x1-terrain-slopes](x1/x1-terrain-slopes.md) | [84:9343](x1/x1-terrain-motion.md), [84:934F](x1/x1-terrain-motion.md), [84:9610](x1/x1-terrain-slopes.md), [84:9618](x1/x1-terrain-slopes.md) |
| `84:977A` | [x1-terrain-slopes](x1/x1-terrain-slopes.md) | [84:96D7](x1/x1-terrain-slopes.md), [84:96E8](x1/x1-terrain-slopes.md), [84:96EF](x1/x1-terrain-slopes.md), [84:9703](x1/x1-terrain-slopes.md) |
| `84:9958` | [x1-service-819e04](x1/x1-service-819e04.md), [x1-service-819e97](x1/x1-service-819e97.md), [x1-service-849a24](x1/x1-service-849a24.md) | [81:833F](x1/x1-service-8499af.md), [81:8581](x1/x1-service-819e97.md), [81:87D0](x1/x1-service-849a24.md), [81:895B](x1/x1-dash-command.md) |
| `84:9F85` | [x1-boss-door](x1/x1-boss-door.md), [x1-life-cycle](x1/x1-life-cycle.md) | [81:E676](x1/x1-sub-tanks.md), [81:E715](x1/x1-boss-door.md), [81:EB0E](x1/x1-life-cycle.md), [82:E561](x1/x1-sub-tanks.md) |
| `84:9FAD` | [x1-boss-door](x1/x1-boss-door.md), [x1-life-cycle](x1/x1-life-cycle.md) | [81:E6A8](x1/x1-sub-tanks.md), [81:E788](x1/x1-boss-door.md), [81:EB7C](x1/x1-life-cycle.md), [82:E5B8](x1/x1-sub-tanks.md) |
| `84:A205` | [x1-event-03](x1/x1-event-03.md), [x1-event-10](x1/x1-event-10.md), [x1-event-11](x1/x1-event-11.md), [x1-event-21](x1/x1-event-21.md) | [81:F879](x1/x1-event-03.md), [82:F03F](x1/x1-event-10.md), [82:F0D6](x1/x1-event-11.md), [87:FDCD](x1/x1-event-21.md) |
| `87:8881` | [x1-service-879663](x1/x1-service-879663.md) | [87:878A](x1/x1-service-879663.md), [87:87DB](x1/x1-service-879663.md), [87:881F](x1/x1-service-879663.md), [87:8862](x1/x1-service-879663.md) |
| `80:80F8` | [x1-interrupts](x1/x1-interrupts.md), [x1-service-80b42c](x1/x1-service-80b42c.md) | [80:B12A](x1/x1-event-0c.md), [80:B2FE](x1/x1-service-80b087.md), [80:B4F0](x1/x1-service-80b42c.md) |
| `80:810C` | [x1-interrupts](x1/x1-interrupts.md) | [80:898F](x1/x1-pause-open.md), [80:89B1](x1/x1-boss-victory.md), [80:C730](x1/x1-pause-open.md) |
| `80:9DB4` | [x1-checkpoint-loader](x1/x1-checkpoint-loader.md), [x1-life-cycle](x1/x1-life-cycle.md) | [80:90C0](x1/x1-event-dispatch.md), [80:99B7](x1/x1-checkpoint-loader.md), [80:9C69](x1/x1-boss-victory.md) |
| `80:B087` | [x1-event-0c](x1/x1-event-0c.md), [x1-service-80b087](x1/x1-service-80b087.md) | [83:FE15](x1/x1-camera-lock.md), [87:FC19](x1/x1-event-1d.md), [88:EBE2](x1/x1-event-0c.md) |
| `80:B67E` | [x1-service-80b58d](x1/x1-service-80b58d.md) | [80:B5B7](x1/x1-service-80b58d.md), [80:B662](x1/x1-service-80b5e6.md), [80:B673](x1/x1-service-80b5e6.md) |
| `80:B9CB` | [x1-event-02](x1/x1-event-02.md), [x1-service-80b5e6](x1/x1-service-80b5e6.md), [x1-service-819e97](x1/x1-service-819e97.md) | [80:B686](x1/x1-service-80b5e6.md), [80:B79D](x1/x1-service-80b58d.md), [80:B915](x1/x1-event-02.md) |
| `80:BA69` | [x1-event-02](x1/x1-event-02.md), [x1-service-80b58d](x1/x1-service-80b58d.md), [x1-service-819e97](x1/x1-service-819e97.md) | [80:B588](x1/x1-service-80b58d.md), [80:B5EF](x1/x1-service-80b5e6.md), [80:B8E4](x1/x1-event-02.md) |
| `80:C24A` | [x1-stage-route](x1/x1-stage-route.md) | [80:C01A](x1/x1-stage-route.md), [80:C06B](x1/x1-stage-route.md), [80:C0A6](x1/x1-stage-route.md) |
| `80:DB70` | [x1-event-dispatch](x1/x1-event-dispatch.md), [x1-proximity](x1/x1-proximity.md) | [80:90BD](x1/x1-event-dispatch.md), [80:99B4](x1/x1-checkpoint-loader.md), [80:9C66](x1/x1-boss-victory.md) |
| `80:E6A4` | [x1-checkpoint-loader](x1/x1-checkpoint-loader.md), [x1-event-0e](x1/x1-event-0e.md), [x1-life-cycle](x1/x1-life-cycle.md) | [80:9DB9](x1/x1-checkpoint-loader.md), [80:E617](x1/x1-checkpoint-loader.md), [80:E68E](x1/x1-checkpoint-loader.md) |
| `81:9560` | [x1-service-819536](x1/x1-service-819536.md) | [81:8395](x1/x1-service-819e45.md), [81:8400](x1/x1-service-819536.md), [81:89ED](x1/x1-dash-command.md) |
| `81:967C` | [x1-wall-contact](x1/x1-wall-contact.md) | [81:85A3](x1/x1-service-849a24.md), [81:87F2](x1/x1-service-849a24.md), [81:88E1](x1/x1-wall-contact.md) |
| `81:96CB` | [x1-wall-contact](x1/x1-wall-contact.md) | [81:85AA](x1/x1-service-849a24.md), [81:87F9](x1/x1-service-849a24.md), [81:88E8](x1/x1-wall-contact.md) |
| `81:96E5` | [x1-airborne-movement](x1/x1-airborne-movement.md), [x1-service-8499af](x1/x1-service-8499af.md) | [81:838D](x1/x1-service-8499af.md), [81:8505](x1/x1-airborne-movement.md), [81:85EE](x1/x1-airborne-movement.md) |
| `81:98F2` | [x1-service-8198f2](x1/x1-service-8198f2.md) | [81:8598](x1/x1-service-849a24.md), [81:87E7](x1/x1-service-849a24.md), [81:88A3](x1/x1-service-8198f2.md) |
| `81:9978` | [x1-airborne-movement](x1/x1-airborne-movement.md) | [81:8490](x1/x1-airborne-movement.md), [81:84DF](x1/x1-airborne-movement.md), [81:85CB](x1/x1-airborne-movement.md) |
| `81:9C66` | [x1-service-819c0b](x1/x1-service-819c0b.md) | [81:8998](x1/x1-dash-command.md), [81:8F25](x1/x1-service-819588.md), [81:9123](x1/x1-service-819c0b.md) |
| `81:9FB1` | [x1-airborne-movement](x1/x1-airborne-movement.md) | [81:8384](x1/x1-service-8499af.md), [81:84FC](x1/x1-airborne-movement.md), [81:85E5](x1/x1-airborne-movement.md) |
| `81:C9F7` | [x1-launch-octopus](x1/x1-launch-octopus.md) | [81:C690](x1/x1-launch-octopus.md), [81:C92A](x1/x1-launch-octopus.md), [81:C972](x1/x1-launch-octopus.md) |
| `81:CA45` | [x1-launch-octopus](x1/x1-launch-octopus.md) | [81:C62B](x1/x1-launch-octopus.md), [81:C657](x1/x1-launch-octopus.md), [81:C959](x1/x1-launch-octopus.md) |
| `81:E0F9` | [x1-drop-motion](x1/x1-drop-motion.md) | [81:E3BF](x1/x1-drop-motion.md), [81:E419](x1/x1-drop-motion.md), [81:E439](x1/x1-drop-motion.md) |
| `81:F96A` | [x1-event-04](x1/x1-event-04.md) | [81:F938](x1/x1-event-04.md), [81:F94A](x1/x1-event-04.md), [81:F95B](x1/x1-event-04.md) |
| `82:8195` | [x1-shotgun-ice](x1/x1-shotgun-ice.md) | [81:AF1B](x1/x1-service-849b03.md), [83:A526](x1/x1-shotgun-ice.md), [88:A245](x1/x1-spark-mandrill.md) |
| `82:BD3B` | [x1-event-1b](x1/x1-event-1b.md) | [82:BAC5](x1/x1-event-1b.md), [82:BB26](x1/x1-event-1b.md), [82:BB4C](x1/x1-event-1b.md) |
| `82:E17A` | [x1-service-82e0ef](x1/x1-service-82e0ef.md) | [82:E13D](x1/x1-service-82e0ef.md), [82:E15B](x1/x1-service-82e0ef.md), [82:E173](x1/x1-service-82e0ef.md) |
| `82:FED5` | [x1-event-1e](x1/x1-event-1e.md) | [82:FEB3](x1/x1-event-1e.md), [82:FEBC](x1/x1-event-1e.md), [82:FECC](x1/x1-event-1e.md) |
| `83:86EA` | [x1-ride-armor](x1/x1-ride-armor.md) | [83:8181](x1/x1-ride-armor.md), [83:8198](x1/x1-ride-armor.md), [83:84E5](x1/x1-ride-armor.md) |
| `83:BAAA` | [x1-armored-armadillo](x1/x1-armored-armadillo.md) | [83:B682](x1/x1-armored-armadillo.md), [83:B760](x1/x1-armored-armadillo.md), [83:B7A5](x1/x1-armored-armadillo.md) |
| `83:F67E` | [x1-service-83f67e](x1/x1-service-83f67e.md) | [83:F5B4](x1/x1-capsule.md), [83:F5ED](x1/x1-capsule.md), [83:F666](x1/x1-service-83f67e.md) |
| `83:FDD3` | [x1-camera-lock](x1/x1-camera-lock.md), [x1-event-15](x1/x1-event-15.md) | [83:FD99](x1/x1-camera-lock.md), [83:FDAB](x1/x1-camera-lock.md), [83:FDC0](x1/x1-camera-lock.md) |
| `83:FDE4` | [x1-camera-lock](x1/x1-camera-lock.md), [x1-event-15](x1/x1-event-15.md), [x1-service-80b4f3](x1/x1-service-80b4f3.md) | [83:FE07](x1/x1-camera-lock.md), [83:FE1C](x1/x1-camera-lock.md), [83:FE31](x1/x1-camera-lock.md) |
| `84:9315` | [x1-terrain-motion](x1/x1-terrain-motion.md) | [84:92DA](x1/x1-armored-armadillo.md), [84:92EE](x1/x1-terrain-motion.md), [84:9302](x1/x1-terrain-motion.md) |
| `84:95C4` | [x1-terrain-slopes](x1/x1-terrain-slopes.md), [x1-water-surface](x1/x1-water-surface.md) | [84:9272](x1/x1-terrain-slopes.md), [84:928F](x1/x1-terrain-slopes.md), [84:92A6](x1/x1-terrain-slopes.md) |
| `84:96B5` | [x1-terrain-motion](x1/x1-terrain-motion.md) | [84:9871](x1/x1-terrain-motion.md), [84:98FA](x1/x1-terrain-motion.md), [84:9908](x1/x1-terrain-motion.md) |
| `84:A1D0` | [x1-event-05](x1/x1-event-05.md), [x1-event-14](x1/x1-event-14.md), [x1-event-1c](x1/x1-event-1c.md) | [81:D31B](x1/x1-event-05.md), [82:C227](x1/x1-event-14.md), [83:FEC2](x1/x1-event-1c.md) |
| `84:A33C` | [x1-service-84a333](x1/x1-service-84a333.md) | [82:BAD6](x1/x1-event-1b.md), [82:D6DB](x1/x1-service-84a333.md), [82:E68C](x1/x1-event-1b.md) |
| `84:AAD3` | [x1-boss-victory](x1/x1-boss-victory.md), [x1-event-06](x1/x1-event-06.md), [x1-event-07](x1/x1-event-07.md) | [81:B51D](x1/x1-event-07.md), [81:C43A](x1/x1-event-06.md), [87:91BE](x1/x1-boss-victory.md) |
| `87:BC5B` | [x1-event-1f](x1/x1-event-1f.md) | [87:BC43](x1/x1-event-1f.md), [87:BC4B](x1/x1-event-1f.md), [87:BC53](x1/x1-event-1f.md) |
| `88:823B` | [x1-bosspider](x1/x1-bosspider.md) | [88:8219](x1/x1-bosspider.md), [88:8223](x1/x1-bosspider.md), [88:8231](x1/x1-bosspider.md) |
| `88:8DAB` | [x1-sting-chameleon](x1/x1-sting-chameleon.md) | [88:8643](x1/x1-sting-chameleon.md), [88:8A47](x1/x1-sting-chameleon.md), [88:8AC3](x1/x1-sting-chameleon.md) |
| `80:81E3` | [x1-event-10](x1/x1-event-10.md), [x1-map-animation](x1/x1-map-animation.md) | [80:8404](x1/x1-event-10.md), [80:8458](x1/x1-interrupts.md) |
| `80:82C8` | [x1-service-8082c8](x1/x1-service-8082c8.md) | [80:8407](x1/x1-interrupts.md), [80:845B](x1/x1-interrupts.md) |
| `80:899B` | [x1-boss-victory](x1/x1-boss-victory.md) | [80:9EAA](x1/x1-pause-open.md), [80:C523](x1/x1-pause-open.md) |
| `80:9E7E` | [x1-pause-open](x1/x1-pause-open.md) | [80:911C](x1/x1-pause-open.md), [80:9AA0](x1/x1-boss-victory.md) |
| `80:A001` | [x1-boss-victory](x1/x1-boss-victory.md) | [80:95BF](x1/x1-stage-route.md), [80:9C09](x1/x1-boss-victory.md) |
| `80:B4F3` | [x1-service-80b4f3](x1/x1-service-80b4f3.md) | [83:F676](x1/x1-service-80b4f3.md), [83:FE3F](x1/x1-camera-lock.md) |
| `80:B58D` | [x1-service-80b58d](x1/x1-service-80b58d.md) | [80:9E11](x1/x1-checkpoint-loader.md), [80:9E30](x1/x1-checkpoint-loader.md) |
| `80:B5AB` | [x1-service-80b58d](x1/x1-service-80b58d.md) | [80:B597](x1/x1-service-80b58d.md), [80:B59C](x1/x1-service-80b58d.md) |
| `80:B676` | [x1-service-80b5e6](x1/x1-service-80b5e6.md) | [80:B642](x1/x1-service-80b5e6.md), [80:B653](x1/x1-service-80b5e6.md) |
| `80:BAA0` | [x1-service-80b58d](x1/x1-service-80b58d.md) | [80:B591](x1/x1-service-80b58d.md), [80:B5FD](x1/x1-service-80b5e6.md) |
| `80:C43A` | [x1-pause-open](x1/x1-pause-open.md), [x1-sub-tanks](x1/x1-sub-tanks.md) | [80:9179](x1/x1-pause-open.md), [80:9B36](x1/x1-pause-open.md) |
| `80:C786` | [x1-pause-open](x1/x1-pause-open.md) | [80:C4AD](x1/x1-pause-open.md), [80:C6D9](x1/x1-pause-open.md) |
| `80:CD3D` | [x1-sub-tanks](x1/x1-sub-tanks.md) | [80:C76D](x1/x1-pause-open.md), [80:CD33](x1/x1-sub-tanks.md) |
| `80:D496` | [x1-service-80d2c1](x1/x1-service-80d2c1.md), [x1-service-819e34](x1/x1-service-819e34.md) | [80:D45C](x1/x1-service-819e34.md), [80:D47B](x1/x1-service-80d2c1.md) |
| `80:DCF1` | [x1-event-dispatch](x1/x1-event-dispatch.md), [x1-proximity](x1/x1-proximity.md) | [80:DCA5](x1/x1-event-13.md), [80:DCDE](x1/x1-event-dispatch.md) |
| `80:DDC8` | [x1-event-dispatch](x1/x1-event-dispatch.md), [x1-proximity](x1/x1-proximity.md) | [80:DD04](x1/x1-event-dispatch.md), [80:DD26](x1/x1-event-dispatch.md) |
| `80:E01E` | [x1-event-03](x1/x1-event-03.md), [x1-event-0d](x1/x1-event-0d.md) | [81:F8E6](x1/x1-event-03.md), [88:EC80](x1/x1-event-0d.md) |
| `80:E0E0` | [x1-event-03](x1/x1-event-03.md), [x1-event-0d](x1/x1-event-0d.md) | [80:DF3C](x1/x1-event-0d.md), [80:DFDD](x1/x1-event-03.md) |
| `80:E559` | [x1-interrupts](x1/x1-interrupts.md), [x1-service-80e596](x1/x1-service-80e596.md) | [80:9A72](x1/x1-boss-victory.md), [80:9D23](x1/x1-boss-victory.md) |
| `80:E689` | [x1-checkpoint-loader](x1/x1-checkpoint-loader.md) | [80:99FC](x1/x1-checkpoint-loader.md), [80:9CFD](x1/x1-boss-victory.md) |
| `80:EFD4` | [x1-life-cycle](x1/x1-life-cycle.md) | [80:9C06](x1/x1-boss-victory.md), [80:9DA5](x1/x1-life-cycle.md) |
| `81:851D` | [x1-airborne-movement](x1/x1-airborne-movement.md), [x1-player-states](x1/x1-player-states.md) | [81:84E9](x1/x1-airborne-movement.md), [81:84F5](x1/x1-airborne-movement.md) |
| `81:94A5` | [x1-buster-charge](x1/x1-buster-charge.md) | [81:93C6](x1/x1-buster-charge.md), [81:9458](x1/x1-service-81942b.md) |
| `81:95AA` | [x1-service-819588](x1/x1-service-819588.md) | [81:8EDB](x1/x1-service-819588.md), [81:8F2F](x1/x1-service-819588.md) |
| `81:95D7` | [x1-dash-command](x1/x1-dash-command.md), [x1-player-states](x1/x1-player-states.md) | [81:8646](x1/x1-player-states.md), [81:89E8](x1/x1-dash-command.md) |
| `81:96B9` | [x1-dash-command](x1/x1-dash-command.md) | [81:9763](x1/x1-dash-command.md), [81:97C5](x1/x1-dash-command.md) |
| `81:9709` | [x1-dash-command](x1/x1-dash-command.md), [x1-service-819e04](x1/x1-service-819e04.md) | [81:8984](x1/x1-dash-command.md), [81:898F](x1/x1-dash-command.md) |
| `81:976D` | [x1-dash-command](x1/x1-dash-command.md) | [81:9757](x1/x1-dash-command.md), [81:97BC](x1/x1-dash-command.md) |
| `81:9C0B` | [x1-service-819c0b](x1/x1-service-819c0b.md) | [81:8943](x1/x1-dash-command.md), [81:9116](x1/x1-service-819c0b.md) |
| `81:9CD3` | [x1-service-8198f2](x1/x1-service-8198f2.md), [x1-wall-contact](x1/x1-wall-contact.md), [x1-water-surface](x1/x1-water-surface.md) | [81:889E](x1/x1-service-8198f2.md), [81:88DA](x1/x1-wall-contact.md) |
| `81:9D00` | [x1-airborne-movement](x1/x1-airborne-movement.md) | [81:850C](x1/x1-airborne-movement.md), [81:85DA](x1/x1-airborne-movement.md) |
| `81:9D3D` | [x1-buster-charge](x1/x1-buster-charge.md) | [81:93EE](x1/x1-buster-charge.md), [81:947E](x1/x1-service-81942b.md) |
| `81:9E04` | [x1-service-819e04](x1/x1-service-819e04.md), [x1-service-849a24](x1/x1-service-849a24.md) | [81:8961](x1/x1-dash-command.md), [81:896D](x1/x1-dash-command.md) |
| `81:9EE9` | [x1-service-819e97](x1/x1-service-819e97.md) | [81:9EBC](x1/x1-service-819e97.md), [81:9EDB](x1/x1-service-819e97.md) |
| `81:E48F` | [x1-drop-motion](x1/x1-drop-motion.md), [x1-life-cycle](x1/x1-life-cycle.md) | [81:E3D7](x1/x1-drop-motion.md), [81:E431](x1/x1-drop-motion.md) |
| `81:E8CB` | [x1-boss-door](x1/x1-boss-door.md) | [81:E75F](x1/x1-boss-door.md), [81:E790](x1/x1-boss-door.md) |
| `82:84F2` | [x1-boomerang-cutter](x1/x1-boomerang-cutter.md) | [82:8474](x1/x1-boomerang-cutter.md), [82:849A](x1/x1-boomerang-cutter.md) |
| `82:89B2` | [x1-service-8490a0](x1/x1-service-8490a0.md) | [82:8715](x1/x1-service-8490a0.md), [82:87AA](x1/x1-service-8490a0.md) |
| `82:8AD9` | [x1-service-8490a0](x1/x1-service-8490a0.md) | [82:89FD](x1/x1-service-8490a0.md), [82:8A75](x1/x1-service-8490a0.md) |
| `82:C27D` | [x1-event-14](x1/x1-event-14.md) | [82:BE46](x1/x1-event-14.md), [82:C217](x1/x1-event-14.md) |
| `82:C35C` | [x1-event-12](x1/x1-event-12.md), [x1-event-14](x1/x1-event-14.md) | [82:BEC9](x1/x1-event-12.md), [82:BF9F](x1/x1-event-12.md) |
| `82:C6B9` | [x1-event-14](x1/x1-event-14.md) | [82:C3E7](x1/x1-event-14.md), [82:C791](x1/x1-event-14.md) |
| `82:DD06` | [x1-service-82e0ef](x1/x1-service-82e0ef.md) | [82:DCFA](x1/x1-service-82e0ef.md), [82:DCFF](x1/x1-service-82e0ef.md) |
| `82:DE8C` | [x1-service-82e0ef](x1/x1-service-82e0ef.md) | [82:DE5E](x1/x1-bosspider.md), [82:DE83](x1/x1-service-82e0ef.md) |
| `82:DF2F` | [x1-bosspider](x1/x1-bosspider.md) | [82:DE9D](x1/x1-bosspider.md), [82:DEA6](x1/x1-bosspider.md) |
| `82:E0B2` | [x1-bosspider](x1/x1-bosspider.md) | [82:DDFA](x1/x1-bosspider.md), [82:DE19](x1/x1-bosspider.md) |
| `82:E0EF` | [x1-service-82e0ef](x1/x1-service-82e0ef.md) | [82:DDF7](x1/x1-bosspider.md), [82:DE16](x1/x1-bosspider.md) |
| `82:E10D` | [x1-service-82e0ef](x1/x1-service-82e0ef.md) | [82:E0FD](x1/x1-service-82e0ef.md), [82:E106](x1/x1-service-82e0ef.md) |
| `82:E17D` | [x1-bosspider](x1/x1-bosspider.md) | [82:DEB8](x1/x1-bosspider.md), [82:E0B6](x1/x1-bosspider.md) |
| `82:E4CE` | [x1-sub-tanks](x1/x1-sub-tanks.md) | [82:E3FC](x1/x1-sub-tanks.md), [82:E463](x1/x1-sub-tanks.md) |
| `82:FC41` | [x1-event-0f](x1/x1-event-0f.md) | [82:FB76](x1/x1-event-0f.md), [82:FBA4](x1/x1-event-0f.md) |
| `82:FCA9` | [x1-event-10](x1/x1-event-10.md) | [80:F646](x1/x1-event-10.md), [82:F0C9](x1/x1-event-10.md) |
| `83:8673` | [x1-ride-armor](x1/x1-ride-armor.md) | [83:8547](x1/x1-ride-armor.md), [83:886D](x1/x1-ride-armor.md) |
| `83:86DF` | [x1-ride-armor](x1/x1-ride-armor.md) | [83:81A1](x1/x1-ride-armor.md), [83:85A4](x1/x1-ride-armor.md) |
| `83:8747` | [x1-ride-armor](x1/x1-ride-armor.md) | [83:80F1](x1/x1-ride-armor.md), [83:8670](x1/x1-ride-armor.md) |
| `83:942A` | [x1-rolling-shield](x1/x1-rolling-shield.md) | [83:93D7](x1/x1-rolling-shield.md), [83:9410](x1/x1-rolling-shield.md) |
| `83:A508` | [x1-shotgun-ice](x1/x1-shotgun-ice.md) | [83:A4A7](x1/x1-shotgun-ice.md), [83:A4CD](x1/x1-shotgun-ice.md) |
| `83:BA20` | [x1-armored-armadillo](x1/x1-armored-armadillo.md) | [83:B612](x1/x1-armored-armadillo.md), [83:B741](x1/x1-armored-armadillo.md) |
| `83:FE75` | [x1-event-1b](x1/x1-event-1b.md) | [82:BB6F](x1/x1-event-1b.md), [82:E6AE](x1/x1-event-1b.md) |
| `84:8241` | [x1-service-848000](x1/x1-service-848000.md) | [84:816A](x1/x1-service-848000.md), [84:817D](x1/x1-service-848000.md) |
| `84:9129` | [x1-service-819e97](x1/x1-service-819e97.md) | [81:9916](x1/x1-service-8198f2.md), [81:9EF2](x1/x1-service-819e97.md) |
| `84:99AF` | [x1-service-8499af](x1/x1-service-8499af.md) | [81:8353](x1/x1-player-states.md), [81:9780](x1/x1-dash-command.md) |
| `84:9BC8` | [x1-rolling-shield](x1/x1-rolling-shield.md) | [83:9354](x1/x1-rolling-shield.md), [83:9CCF](x1/x1-rolling-shield.md) |
| `84:9F2A` | [x1-service-849b03](x1/x1-service-849b03.md) | [80:E15C](x1/x1-camera-scroll.md), [87:9182](x1/x1-service-849b03.md) |
| `84:A187` | [x1-event-14](x1/x1-event-14.md) | [81:E747](x1/x1-boss-door.md), [82:FE4F](x1/x1-event-14.md) |
| `84:A23A` | [x1-event-14](x1/x1-event-14.md), [x1-event-21](x1/x1-event-21.md) | [82:BD77](x1/x1-event-14.md), [87:FDDD](x1/x1-event-21.md) |
| `84:A4C6` | [x1-service-84a4ab](x1/x1-service-84a4ab.md) | [81:CEEC](x1/x1-event-1d.md), [83:C0CB](x1/x1-service-84a4ab.md) |
| `87:973C` | [x1-flame-mammoth](x1/x1-flame-mammoth.md) | [87:959D](x1/x1-flame-mammoth.md), [87:9717](x1/x1-flame-mammoth.md) |
| `87:9ED4` | [x1-bosspider](x1/x1-bosspider.md), [x1-event-1c](x1/x1-event-1c.md) | [87:9C40](x1/x1-event-1c.md), [88:8204](x1/x1-bosspider.md) |
| `87:F701` | [x1-event-21](x1/x1-event-21.md) | [87:F6EA](x1/x1-event-21.md), [87:F6F1](x1/x1-event-21.md) |
| `87:F73C` | [x1-event-21](x1/x1-event-21.md) | [87:F725](x1/x1-event-21.md), [87:F72C](x1/x1-event-21.md) |
| `87:FE3A` | [x1-event-21](x1/x1-event-21.md) | [87:FE0E](x1/x1-event-21.md), [87:FE32](x1/x1-event-21.md) |
| `88:D808` | [x1-event-0c](x1/x1-event-0c.md) | [83:E807](x1/x1-event-0c.md), [88:D66D](x1/x1-event-0c.md) |
| `80:8007` | [x1-boot-scheduler](x1/x1-boot-scheduler.md) | [00:8003](x1/x1-boot-scheduler.md) |
| `80:8016` | [x1-boot-scheduler](x1/x1-boot-scheduler.md) | [80:9B98](x1/x1-boss-victory.md) |
| `80:8097` | [x1-boot-scheduler](x1/x1-boot-scheduler.md), [x1-event-0a](x1/x1-event-0a.md) | [00:FFAC](x1/x1-boot-scheduler.md) |
| `80:8121` | [x1-interrupts](x1/x1-interrupts.md) | [80:B2E6](x1/x1-service-80b087.md) |
| `80:8168` | [x1-interrupts](x1/x1-interrupts.md), [x1-map-animation](x1/x1-map-animation.md), [x1-service-8088cd](x1/x1-service-8088cd.md) | [00:FFA4](x1/x1-boot-scheduler.md) |
| `80:83D9` | [x1-interrupts](x1/x1-interrupts.md), [x1-map-animation](x1/x1-map-animation.md), [x1-sting-chameleon](x1/x1-sting-chameleon.md) | [80:8185](x1/x1-interrupts.md) |
| `80:84A1` | [x1-interrupts](x1/x1-interrupts.md) | [00:FFA8](x1/x1-boot-scheduler.md) |
| `80:8822` | [x1-service-8088cd](x1/x1-service-8088cd.md) | [80:8190](x1/x1-interrupts.md) |
| `80:88EC` | [x1-boot-scheduler](x1/x1-boot-scheduler.md) | [80:8085](x1/x1-boot-scheduler.md) |
| `80:8979` | [x1-pause-open](x1/x1-pause-open.md) | [80:C4E5](x1/x1-pause-open.md) |
| `80:9C8F` | [x1-boss-victory](x1/x1-boss-victory.md), [x1-checkpoint-loader](x1/x1-checkpoint-loader.md) | [80:9C1A](x1/x1-boss-victory.md) |
| `80:B08B` | [x1-event-0c](x1/x1-event-0c.md), [x1-service-80b087](x1/x1-service-80b087.md) | [80:B087](x1/x1-event-0c.md) |
| `80:B171` | [x1-service-80b087](x1/x1-service-80b087.md) | [80:B0EE](x1/x1-service-80b087.md) |
| `80:B1A1` | [x1-service-80b087](x1/x1-service-80b087.md) | [80:B221](x1/x1-service-80b087.md) |
| `80:B233` | [x1-service-80b087](x1/x1-service-80b087.md) | [80:B19E](x1/x1-service-80b087.md) |
| `80:B252` | [x1-service-80b087](x1/x1-service-80b087.md) | [80:B0DA](x1/x1-service-80b087.md) |
| `80:B42C` | [x1-service-80b42c](x1/x1-service-80b42c.md) | [83:FE2A](x1/x1-camera-lock.md) |
| `80:B430` | [x1-service-80b42c](x1/x1-service-80b42c.md) | [80:B42C](x1/x1-service-80b42c.md) |
| `80:B46E` | [x1-service-80b42c](x1/x1-service-80b42c.md) | [80:B4ED](x1/x1-service-80b42c.md) |
| `80:B4FD` | [x1-service-80b4f3](x1/x1-service-80b4f3.md) | [80:B4F8](x1/x1-service-80b4f3.md) |
| `80:B584` | [x1-service-80b58d](x1/x1-service-80b58d.md) | [80:9E0E](x1/x1-checkpoint-loader.md) |
| `80:B5E6` | [x1-service-80b5e6](x1/x1-service-80b5e6.md) | [80:DE19](x1/x1-camera-scroll.md) |
| `80:B5F4` | [x1-service-80b5e6](x1/x1-service-80b5e6.md) | [80:DF0E](x1/x1-event-03.md) |
| `80:B614` | [x1-service-80b5e6](x1/x1-service-80b5e6.md) | [80:B600](x1/x1-service-80b5e6.md) |
| `80:B625` | [x1-service-80b5e6](x1/x1-service-80b5e6.md) | [80:B608](x1/x1-service-80b5e6.md) |
| `80:B636` | [x1-service-80b5e6](x1/x1-service-80b5e6.md) | [80:B605](x1/x1-service-80b5e6.md) |
| `80:B656` | [x1-service-80b5e6](x1/x1-service-80b5e6.md) | [80:B60D](x1/x1-service-80b5e6.md) |
| `80:B686` | [x1-service-80b5e6](x1/x1-service-80b5e6.md) | [80:B679](x1/x1-service-80b5e6.md) |
| `80:B6DF` | [x1-service-80b5e6](x1/x1-service-80b5e6.md) | [80:B78B](x1/x1-service-80b5e6.md) |
| `80:B79D` | [x1-service-80b58d](x1/x1-service-80b58d.md) | [80:B681](x1/x1-service-80b58d.md) |
| `80:B7D9` | [x1-service-80b58d](x1/x1-service-80b58d.md) | [80:B8C8](x1/x1-service-80b58d.md) |
| `80:B8DB` | [x1-event-02](x1/x1-event-02.md), [x1-service-819e97](x1/x1-service-819e97.md) | [80:B8D7](x1/x1-event-02.md) |
| `80:BA09` | [x1-service-8082c8](x1/x1-service-8082c8.md) | [80:83C5](x1/x1-service-8082c8.md) |
| `80:BB6A` | [x1-stage-variant](x1/x1-stage-variant.md) | [80:BB22](x1/x1-stage-variant.md) |
| `80:BC15` | [x1-stage-variant](x1/x1-stage-variant.md) | [80:BB6C](x1/x1-stage-variant.md) |
| `80:BC5B` | [x1-stage-variant](x1/x1-stage-variant.md) | [80:BADA](x1/x1-stage-variant.md) |
| `80:BC72` | [x1-stage-variant](x1/x1-stage-variant.md) | [80:BB25](x1/x1-stage-variant.md) |
| `80:BCD1` | [x1-stage-route](x1/x1-stage-route.md) | [80:9576](x1/x1-stage-route.md) |
| `80:BF4C` | [x1-stage-route](x1/x1-stage-route.md) | [80:BE4C](x1/x1-stage-route.md) |
| `80:BFE8` | [x1-stage-route](x1/x1-stage-route.md) | [80:BE5D](x1/x1-stage-route.md) |
| `80:C059` | [x1-stage-route](x1/x1-stage-route.md) | [80:C0C5](x1/x1-stage-route.md) |
| `80:C13C` | [x1-stage-route](x1/x1-stage-route.md) | [80:BD0F](x1/x1-stage-route.md) |
| `80:C231` | [x1-stage-route](x1/x1-stage-route.md) | [80:BFE1](x1/x1-stage-route.md) |
| `80:C431` | [x1-pause-open](x1/x1-pause-open.md) | [80:9EBF](x1/x1-pause-open.md) |
| `80:C695` | [x1-pause-open](x1/x1-pause-open.md) | [80:C4FF](x1/x1-pause-open.md) |
| `80:C79D` | [x1-pause-open](x1/x1-pause-open.md) | [80:C6A0](x1/x1-pause-open.md) |
| `80:C80C` | [x1-pause-open](x1/x1-pause-open.md) | [80:C6AE](x1/x1-pause-open.md) |
| `80:C86C` | [x1-pause-open](x1/x1-pause-open.md) | [80:C6B3](x1/x1-pause-open.md) |
| `80:C952` | [x1-pause-open](x1/x1-pause-open.md) | [80:C71C](x1/x1-pause-open.md) |
| `80:C96E` | [x1-pause-open](x1/x1-pause-open.md) | [80:C484](x1/x1-pause-open.md) |
| `80:CD2C` | [x1-sub-tanks](x1/x1-sub-tanks.md) | [80:C77A](x1/x1-pause-open.md) |
| `80:CDB7` | [x1-sub-tanks](x1/x1-sub-tanks.md) | [80:C777](x1/x1-pause-open.md) |
| `80:CE3E` | [x1-pause-open](x1/x1-pause-open.md) | [80:C575](x1/x1-pause-open.md) |
| `80:CE97` | [x1-pause-open](x1/x1-pause-open.md) | [80:CE46](x1/x1-pause-open.md) |
| `80:D2B3` | [x1-ride-armor](x1/x1-ride-armor.md), [x1-service-80d2c1](x1/x1-service-80d2c1.md) | [80:D229](x1/x1-ride-armor.md) |
| `80:D2C1` | [x1-service-80d2c1](x1/x1-service-80d2c1.md) | [80:D224](x1/x1-ride-armor.md) |
| `80:D2D3` | [x1-service-80d2c1](x1/x1-service-80d2c1.md) | [80:D2AD](x1/x1-event-dispatch.md) |
| `80:D2F4` | [x1-boss-door](x1/x1-boss-door.md), [x1-event-1b](x1/x1-event-1b.md) | [80:D264](x1/x1-event-1b.md) |
| `80:D316` | [x1-boss-door](x1/x1-boss-door.md) | [80:D25F](x1/x1-event-1b.md) |
| `80:D344` | [x1-boss-door](x1/x1-boss-door.md), [x1-drop-motion](x1/x1-drop-motion.md), [x1-event-1b](x1/x1-event-1b.md), [x1-event-1d](x1/x1-event-1d.md) | [80:D300](x1/x1-boss-door.md) |
| `80:D34E` | [x1-boss-door](x1/x1-boss-door.md), [x1-drop-motion](x1/x1-drop-motion.md), [x1-event-1b](x1/x1-event-1b.md), [x1-event-1d](x1/x1-event-1d.md) | [80:D324](x1/x1-boss-door.md) |
| `80:D35B` | [x1-capsule](x1/x1-capsule.md), [x1-event-09](x1/x1-event-09.md), [x1-event-0f](x1/x1-event-0f.md), [x1-event-10](x1/x1-event-10.md), [x1-event-11](x1/x1-event-11.md), [x1-event-21](x1/x1-event-21.md), [x1-map-animation](x1/x1-map-animation.md), [x1-service-819c0b](x1/x1-service-819c0b.md), [x1-service-819e45](x1/x1-service-819e45.md), [x1-service-82e0ef](x1/x1-service-82e0ef.md), [x1-service-84a4ab](x1/x1-service-84a4ab.md) | [80:D29D](x1/x1-capsule.md) |
| `80:D380` | [x1-capsule](x1/x1-capsule.md), [x1-event-10](x1/x1-event-10.md), [x1-event-21](x1/x1-event-21.md), [x1-service-819c0b](x1/x1-service-819c0b.md) | [80:D298](x1/x1-capsule.md) |
| `80:D3B1` | [x1-camera-lock](x1/x1-camera-lock.md), [x1-event-00](x1/x1-event-00.md), [x1-event-03](x1/x1-event-03.md), [x1-event-04](x1/x1-event-04.md), [x1-event-06](x1/x1-event-06.md), [x1-event-07](x1/x1-event-07.md), [x1-event-09](x1/x1-event-09.md), [x1-event-0a](x1/x1-event-0a.md), [x1-event-0c](x1/x1-event-0c.md), [x1-event-0d](x1/x1-event-0d.md), [x1-event-0e](x1/x1-event-0e.md), [x1-event-0f](x1/x1-event-0f.md), [x1-event-10](x1/x1-event-10.md), [x1-event-11](x1/x1-event-11.md), [x1-event-13](x1/x1-event-13.md), [x1-event-14](x1/x1-event-14.md), [x1-event-1b](x1/x1-event-1b.md), [x1-event-1d](x1/x1-event-1d.md), [x1-event-1e](x1/x1-event-1e.md), [x1-event-1f](x1/x1-event-1f.md), [x1-event-20](x1/x1-event-20.md), [x1-event-21](x1/x1-event-21.md), [x1-event-dispatch](x1/x1-event-dispatch.md) | [80:D2AA](x1/x1-event-00.md) |
| `80:D3D2` | [x1-camera-lock](x1/x1-camera-lock.md), [x1-event-00](x1/x1-event-00.md), [x1-event-04](x1/x1-event-04.md), [x1-event-06](x1/x1-event-06.md), [x1-event-07](x1/x1-event-07.md), [x1-event-09](x1/x1-event-09.md), [x1-event-0a](x1/x1-event-0a.md), [x1-event-0c](x1/x1-event-0c.md), [x1-event-0d](x1/x1-event-0d.md), [x1-event-0e](x1/x1-event-0e.md), [x1-event-0f](x1/x1-event-0f.md), [x1-event-10](x1/x1-event-10.md), [x1-event-11](x1/x1-event-11.md), [x1-event-14](x1/x1-event-14.md), [x1-event-1b](x1/x1-event-1b.md), [x1-event-1d](x1/x1-event-1d.md), [x1-event-1e](x1/x1-event-1e.md), [x1-event-1f](x1/x1-event-1f.md), [x1-event-21](x1/x1-event-21.md), [x1-event-dispatch](x1/x1-event-dispatch.md) | [80:D2A5](x1/x1-event-00.md) |
| `80:D3F3` | [x1-rolling-shield](x1/x1-rolling-shield.md) | [80:D23D](x1/x1-service-80d2c1.md) |
| `80:D410` | [x1-service-80d2c1](x1/x1-service-80d2c1.md) | [80:D238](x1/x1-service-80d2c1.md) |
| `80:D439` | [x1-rolling-shield](x1/x1-rolling-shield.md), [x1-shotgun-ice](x1/x1-shotgun-ice.md) | [80:D3FF](x1/x1-rolling-shield.md) |
| `80:D443` | [x1-rolling-shield](x1/x1-rolling-shield.md), [x1-service-80d2c1](x1/x1-service-80d2c1.md), [x1-shotgun-ice](x1/x1-shotgun-ice.md) | [80:D41E](x1/x1-service-80d2c1.md) |
| `80:D450` | [x1-service-819e34](x1/x1-service-819e34.md) | [80:D24A](x1/x1-service-80d2c1.md) |
| `80:D46D` | [x1-service-80d2c1](x1/x1-service-80d2c1.md), [x1-service-819e34](x1/x1-service-819e34.md) | [80:D245](x1/x1-service-80d2c1.md) |
| `80:D4A3` | [x1-bosspider](x1/x1-bosspider.md), [x1-service-879663](x1/x1-service-879663.md) | [80:D257](x1/x1-service-80d2c1.md) |
| `80:D4C0` | [x1-service-80d2c1](x1/x1-service-80d2c1.md) | [80:D252](x1/x1-service-80d2c1.md) |
| `80:D4E9` | [x1-bosspider](x1/x1-bosspider.md), [x1-service-849b03](x1/x1-service-849b03.md), [x1-service-879663](x1/x1-service-879663.md) | [80:D4AF](x1/x1-bosspider.md) |
| `80:D4F3` | [x1-bosspider](x1/x1-bosspider.md), [x1-service-80d2c1](x1/x1-service-80d2c1.md), [x1-service-849b03](x1/x1-service-849b03.md), [x1-service-879663](x1/x1-service-879663.md) | [80:D4CE](x1/x1-service-80d2c1.md) |
| `80:D500` | [x1-armored-armadillo](x1/x1-armored-armadillo.md), [x1-boomer-kuwanger](x1/x1-boomer-kuwanger.md), [x1-chill-penguin](x1/x1-chill-penguin.md), [x1-event-06](x1/x1-event-06.md), [x1-event-07](x1/x1-event-07.md), [x1-event-0c](x1/x1-event-0c.md), [x1-event-0e](x1/x1-event-0e.md), [x1-event-0f](x1/x1-event-0f.md), [x1-event-1b](x1/x1-event-1b.md), [x1-event-1f](x1/x1-event-1f.md), [x1-flame-mammoth](x1/x1-flame-mammoth.md), [x1-proximity](x1/x1-proximity.md), [x1-service-80d2c1](x1/x1-service-80d2c1.md), [x1-spark-mandrill](x1/x1-spark-mandrill.md) | [80:D271](x1/x1-chill-penguin.md) |
| `80:D51D` | [x1-chill-penguin](x1/x1-chill-penguin.md), [x1-event-07](x1/x1-event-07.md), [x1-event-0e](x1/x1-event-0e.md), [x1-service-80d2c1](x1/x1-service-80d2c1.md) | [80:D26C](x1/x1-chill-penguin.md) |
| `80:D546` | [x1-armored-armadillo](x1/x1-armored-armadillo.md), [x1-boomer-kuwanger](x1/x1-boomer-kuwanger.md), [x1-chill-penguin](x1/x1-chill-penguin.md), [x1-event-06](x1/x1-event-06.md), [x1-event-07](x1/x1-event-07.md), [x1-event-0c](x1/x1-event-0c.md), [x1-event-0e](x1/x1-event-0e.md), [x1-event-0f](x1/x1-event-0f.md), [x1-event-14](x1/x1-event-14.md), [x1-event-1b](x1/x1-event-1b.md), [x1-event-1e](x1/x1-event-1e.md), [x1-event-1f](x1/x1-event-1f.md), [x1-flame-mammoth](x1/x1-flame-mammoth.md), [x1-proximity](x1/x1-proximity.md), [x1-service-80d2c1](x1/x1-service-80d2c1.md), [x1-spark-mandrill](x1/x1-spark-mandrill.md) | [80:D50C](x1/x1-armored-armadillo.md) |
| `80:D550` | [x1-armored-armadillo](x1/x1-armored-armadillo.md), [x1-boomer-kuwanger](x1/x1-boomer-kuwanger.md), [x1-checkpoint-loader](x1/x1-checkpoint-loader.md), [x1-chill-penguin](x1/x1-chill-penguin.md), [x1-event-06](x1/x1-event-06.md), [x1-event-07](x1/x1-event-07.md), [x1-event-0c](x1/x1-event-0c.md), [x1-event-0e](x1/x1-event-0e.md), [x1-event-0f](x1/x1-event-0f.md), [x1-event-12](x1/x1-event-12.md), [x1-event-14](x1/x1-event-14.md), [x1-event-1b](x1/x1-event-1b.md), [x1-event-1d](x1/x1-event-1d.md), [x1-event-1e](x1/x1-event-1e.md), [x1-event-1f](x1/x1-event-1f.md), [x1-flame-mammoth](x1/x1-flame-mammoth.md), [x1-launch-octopus](x1/x1-launch-octopus.md), [x1-proximity](x1/x1-proximity.md), [x1-rangda-bangda](x1/x1-rangda-bangda.md), [x1-service-80d2c1](x1/x1-service-80d2c1.md), [x1-spark-mandrill](x1/x1-spark-mandrill.md) | [80:D52B](x1/x1-chill-penguin.md) |
| `80:D55D` | [x1-event-03](x1/x1-event-03.md), [x1-event-0d](x1/x1-event-0d.md), [x1-event-10](x1/x1-event-10.md) | [80:D28D](x1/x1-event-00.md) |
| `80:D5E2` | [x1-service-8280b4](x1/x1-service-8280b4.md) | [80:D77D](x1/x1-service-8280b4.md) |
| `80:D5F5` | [x1-service-8280b4](x1/x1-service-8280b4.md) | [80:D598](x1/x1-service-819588.md) |
| `80:D63B` | [x1-service-8280b4](x1/x1-service-8280b4.md) | [80:D5A1](x1/x1-service-819588.md) |
| `80:D681` | [x1-service-819588](x1/x1-service-819588.md), [x1-service-8280b4](x1/x1-service-8280b4.md) | [80:D59B](x1/x1-service-819588.md) |
| `80:D6B2` | [x1-service-819588](x1/x1-service-819588.md), [x1-service-8280b4](x1/x1-service-8280b4.md) | [80:D59E](x1/x1-service-819588.md) |
| `80:D780` | [x1-service-8280b4](x1/x1-service-8280b4.md) | [80:D72B](x1/x1-service-8280b4.md) |
| `80:D7E4` | [x1-life-cycle](x1/x1-life-cycle.md) | [80:D58B](x1/x1-life-cycle.md) |
| `80:DA24` | [x1-service-8280b4](x1/x1-service-8280b4.md) | [80:D591](x1/x1-service-819588.md) |
| `80:DB87` | [x1-event-14](x1/x1-event-14.md), [x1-event-dispatch](x1/x1-event-dispatch.md), [x1-proximity](x1/x1-proximity.md) | [80:9E7B](x1/x1-event-dispatch.md) |
| `80:DD3C` | [x1-event-0c](x1/x1-event-0c.md), [x1-event-0d](x1/x1-event-0d.md), [x1-event-13](x1/x1-event-13.md), [x1-event-14](x1/x1-event-14.md), [x1-event-15](x1/x1-event-15.md), [x1-event-1f](x1/x1-event-1f.md), [x1-event-21](x1/x1-event-21.md), [x1-event-dispatch](x1/x1-event-dispatch.md), [x1-proximity](x1/x1-proximity.md) | [80:DDC5](x1/x1-event-dispatch.md) |
| `80:DDF1` | [x1-camera-scroll](x1/x1-camera-scroll.md), [x1-event-00](x1/x1-event-00.md), [x1-service-84a333](x1/x1-service-84a333.md) | [80:D28A](x1/x1-event-00.md) |
| `80:DE75` | [x1-camera-scroll](x1/x1-camera-scroll.md) | [80:DE6F](x1/x1-camera-scroll.md) |
| `80:DE94` | [x1-camera-scroll](x1/x1-camera-scroll.md) | [80:DE6C](x1/x1-camera-scroll.md) |
| `80:DEB3` | [x1-camera-scroll](x1/x1-camera-scroll.md) | [80:DE69](x1/x1-camera-scroll.md) |
| `80:DED2` | [x1-camera-scroll](x1/x1-camera-scroll.md) | [80:DE66](x1/x1-camera-scroll.md) |
| `80:DEF1` | [x1-event-03](x1/x1-event-03.md), [x1-event-0d](x1/x1-event-0d.md) | [80:D290](x1/x1-event-00.md) |
| `80:DF3F` | [x1-event-03](x1/x1-event-03.md), [x1-event-0d](x1/x1-event-0d.md) | [80:DFDA](x1/x1-event-03.md) |
| `80:E032` | [x1-event-03](x1/x1-event-03.md), [x1-event-0d](x1/x1-event-0d.md) | [80:E02E](x1/x1-event-03.md) |
| `80:E0EA` | [x1-event-0d](x1/x1-event-0d.md) | [80:DF39](x1/x1-event-0d.md) |
| `80:E0F4` | [x1-camera-scroll](x1/x1-camera-scroll.md) | [80:DE72](x1/x1-camera-scroll.md) |
| `80:E169` | [x1-camera-scroll](x1/x1-camera-scroll.md), [x1-service-84a333](x1/x1-service-84a333.md) | [80:DE05](x1/x1-camera-scroll.md) |
| `80:E19A` | [x1-camera-scroll](x1/x1-camera-scroll.md), [x1-service-84a333](x1/x1-service-84a333.md) | [80:DE0F](x1/x1-camera-scroll.md) |
| `80:E1CB` | [x1-camera-scroll](x1/x1-camera-scroll.md), [x1-event-00](x1/x1-event-00.md) | [80:DE12](x1/x1-camera-scroll.md) |
| `80:E596` | [x1-service-80e596](x1/x1-service-80e596.md) | [80:E582](x1/x1-interrupts.md) |
| `80:E60D` | [x1-checkpoint-loader](x1/x1-checkpoint-loader.md), [x1-event-0e](x1/x1-event-0e.md) | [80:9E0B](x1/x1-checkpoint-loader.md) |
| `80:E9EE` | [x1-capsule](x1/x1-capsule.md) | [83:F5E5](x1/x1-capsule.md) |
| `80:EAA6` | [x1-service-80e596](x1/x1-service-80e596.md) | [80:EBEC](x1/x1-service-80e596.md) |
| `81:80E3` | [x1-checkpoint-loader](x1/x1-checkpoint-loader.md) | [80:E683](x1/x1-checkpoint-loader.md) |
| `81:80E7` | [x1-checkpoint-loader](x1/x1-checkpoint-loader.md) | [81:80E3](x1/x1-checkpoint-loader.md) |
| `81:812E` | [x1-buster-charge](x1/x1-buster-charge.md), [x1-service-80d2c1](x1/x1-service-80d2c1.md), [x1-wall-contact](x1/x1-wall-contact.md), [x1-water-surface](x1/x1-water-surface.md) | [80:D22C](x1/x1-buster-charge.md) |
| `81:8403` | [x1-buster-charge](x1/x1-buster-charge.md), [x1-player-states](x1/x1-player-states.md) | [81:8649](x1/x1-player-states.md) |
| `81:8481` | [x1-airborne-movement](x1/x1-airborne-movement.md) | [81:8443](x1/x1-airborne-movement.md) |
| `81:85F6` | [x1-player-states](x1/x1-player-states.md) | [81:856A](x1/x1-airborne-movement.md) |
| `81:8AD3` | [x1-life-cycle](x1/x1-life-cycle.md) | [81:8B1C](x1/x1-life-cycle.md) |
| `81:942B` | [x1-service-81942b](x1/x1-service-81942b.md) | [81:89CD](x1/x1-dash-command.md) |
| `81:9665` | [x1-player-states](x1/x1-player-states.md) | [81:8567](x1/x1-airborne-movement.md) |
| `81:9699` | [x1-wall-contact](x1/x1-wall-contact.md) | [81:85C2](x1/x1-airborne-movement.md) |
| `81:96C2` | [x1-service-8196dc](x1/x1-service-8196dc.md) | [81:8D26](x1/x1-boss-victory.md) |
| `81:96DC` | [x1-event-13](x1/x1-event-13.md), [x1-service-8196dc](x1/x1-service-8196dc.md) | [81:8269](x1/x1-event-13.md) |
| `81:96F7` | [x1-service-8499af](x1/x1-service-8499af.md) | [81:837B](x1/x1-service-8499af.md) |
| `81:9712` | [x1-dash-command](x1/x1-dash-command.md) | [81:8293](x1/x1-buster-charge.md) |
| `81:9789` | [x1-dash-command](x1/x1-dash-command.md) | [81:8296](x1/x1-buster-charge.md) |
| `81:97C8` | [x1-buster-charge](x1/x1-buster-charge.md) | [81:8290](x1/x1-buster-charge.md) |
| `81:98D5` | [x1-buster-charge](x1/x1-buster-charge.md) | [81:9890](x1/x1-buster-charge.md) |
| `81:99C9` | [x1-service-80e596](x1/x1-service-80e596.md) | [81:817F](x1/x1-service-80e596.md) |
| `81:9A66` | [x1-player-states](x1/x1-player-states.md), [x1-service-819e45](x1/x1-service-819e45.md) | [81:8299](x1/x1-buster-charge.md) |
| `81:9A89` | [x1-service-8196dc](x1/x1-service-8196dc.md) | [81:8CE9](x1/x1-service-8196dc.md) |
| `81:9AC2` | [x1-water-surface](x1/x1-water-surface.md) | [81:814B](x1/x1-player-states.md) |
| `81:9B23` | [x1-water-surface](x1/x1-water-surface.md) | [81:814E](x1/x1-player-states.md) |
| `81:9B71` | [x1-water-surface](x1/x1-water-surface.md) | [81:8182](x1/x1-water-surface.md) |
| `81:9BB5` | [x1-wall-contact](x1/x1-wall-contact.md), [x1-water-surface](x1/x1-water-surface.md) | [81:8901](x1/x1-wall-contact.md) |
| `81:9C4D` | [x1-service-819c0b](x1/x1-service-819c0b.md) | [81:9C1E](x1/x1-service-819c0b.md) |
| `81:9D1A` | [x1-dash-command](x1/x1-dash-command.md) | [81:897F](x1/x1-dash-command.md) |
| `81:9D5D` | [x1-water-surface](x1/x1-water-surface.md) | [80:D27E](x1/x1-event-0c.md) |
| `81:9D7E` | [x1-service-819588](x1/x1-service-819588.md) | [81:8255](x1/x1-service-819588.md) |
| `81:9DBE` | [x1-service-849a24](x1/x1-service-849a24.md) | [81:8739](x1/x1-service-849a24.md) |
| `81:9E34` | [x1-service-819e34](x1/x1-service-819e34.md) | [81:987D](x1/x1-buster-charge.md) |
| `81:9E45` | [x1-service-819e45](x1/x1-service-819e45.md) | [81:831B](x1/x1-player-states.md) |
| `81:9E97` | [x1-service-819e97](x1/x1-service-819e97.md) | [81:84C2](x1/x1-airborne-movement.md) |
| `81:9F08` | [x1-service-8198f2](x1/x1-service-8198f2.md) | [81:9920](x1/x1-service-8198f2.md) |
| `81:9F0E` | [x1-service-8198f2](x1/x1-service-8198f2.md) | [81:9F02](x1/x1-service-8198f2.md) |
| `81:9F17` | [x1-service-8198f2](x1/x1-service-8198f2.md) | [81:9FAB](x1/x1-event-0a.md) |
| `81:9FAE` | [x1-service-8198f2](x1/x1-service-8198f2.md) | [81:9F1D](x1/x1-service-8198f2.md) |
| `81:A187` | [x1-event-0a](x1/x1-event-0a.md) | [81:FEDC](x1/x1-event-0a.md) |
| `81:A1B5` | [x1-service-819e34](x1/x1-service-819e34.md) | [80:F784](x1/x1-service-819e34.md) |
| `81:A28B` | [x1-event-0a](x1/x1-event-0a.md) | [81:FEE2](x1/x1-event-0a.md) |
| `81:AE1E` | [x1-service-849b03](x1/x1-service-849b03.md) | [80:F817](x1/x1-service-849b03.md) |
| `81:B50C` | [x1-chill-penguin](x1/x1-chill-penguin.md), [x1-event-07](x1/x1-event-07.md) | [80:F9D1](x1/x1-chill-penguin.md) |
| `81:C429` | [x1-event-06](x1/x1-event-06.md), [x1-launch-octopus](x1/x1-launch-octopus.md) | [80:F9EA](x1/x1-event-06.md) |
| `81:CC03` | [x1-event-1d](x1/x1-event-1d.md) | [80:F9F4](x1/x1-event-1d.md) |
| `81:CF38` | [x1-service-849b03](x1/x1-service-849b03.md) | [81:CDF8](x1/x1-service-849b03.md) |
| `81:D4F8` | [x1-event-05](x1/x1-event-05.md) | [81:D39D](x1/x1-event-05.md) |
| `81:E32A` | [x1-drop-motion](x1/x1-drop-motion.md) | [80:F374](x1/x1-drop-motion.md) |
| `81:E6B5` | [x1-boss-door](x1/x1-boss-door.md) | [80:F37F](x1/x1-boss-door.md) |
| `81:E82C` | [x1-boss-door](x1/x1-boss-door.md) | [81:E801](x1/x1-boss-door.md) |
| `81:EAC6` | [x1-life-cycle](x1/x1-life-cycle.md) | [81:EABE](x1/x1-life-cycle.md) |
| `81:EE87` | [x1-service-84a4ab](x1/x1-service-84a4ab.md) | [80:F461](x1/x1-service-84a4ab.md) |
| `81:EEB7` | [x1-event-09](x1/x1-event-09.md) | [80:F466](x1/x1-event-09.md) |
| `81:F69B` | [x1-camera-lock](x1/x1-camera-lock.md), [x1-event-00](x1/x1-event-00.md) | [80:F5F6](x1/x1-camera-lock.md) |
| `81:F712` | [x1-camera-lock](x1/x1-camera-lock.md), [x1-event-00](x1/x1-event-00.md) | [81:F6A0](x1/x1-camera-lock.md) |
| `81:F762` | [x1-event-01](x1/x1-event-01.md) | [80:F5FB](x1/x1-event-01.md) |
| `81:F7C7` | [x1-event-01](x1/x1-event-01.md) | [81:F7C3](x1/x1-event-01.md) |
| `81:F875` | [x1-event-03](x1/x1-event-03.md) | [80:F605](x1/x1-event-03.md) |
| `81:F8FB` | [x1-event-03](x1/x1-event-03.md) | [81:F892](x1/x1-event-03.md) |
| `81:F91A` | [x1-event-04](x1/x1-event-04.md) | [80:F60A](x1/x1-event-04.md) |
| `81:FC47` | [x1-event-05](x1/x1-event-05.md) | [80:F60F](x1/x1-event-05.md) |
| `81:FC4D` | [x1-event-05](x1/x1-event-05.md) | [81:FCA1](x1/x1-event-05.md) |
| `81:FCA4` | [x1-event-05](x1/x1-event-05.md) | [81:FC58](x1/x1-event-05.md) |
| `81:FCD2` | [x1-event-05](x1/x1-event-05.md) | [81:FC4D](x1/x1-event-05.md) |
| `81:FCDD` | [x1-event-06](x1/x1-event-06.md) | [80:F614](x1/x1-event-06.md) |
| `81:FCE3` | [x1-event-06](x1/x1-event-06.md) | [81:FD30](x1/x1-event-06.md) |
| `81:FD33` | [x1-event-06](x1/x1-event-06.md) | [81:FCEC](x1/x1-event-06.md) |
| `81:FD61` | [x1-event-06](x1/x1-event-06.md) | [81:FCE3](x1/x1-event-06.md) |
| `81:FD6C` | [x1-event-07](x1/x1-event-07.md) | [80:F619](x1/x1-event-07.md) |
| `81:FD72` | [x1-event-07](x1/x1-event-07.md) | [81:FDBD](x1/x1-event-07.md) |
| `81:FDC0` | [x1-event-07](x1/x1-event-07.md) | [81:FD7B](x1/x1-event-07.md) |
| `81:FDEE` | [x1-event-07](x1/x1-event-07.md) | [81:FD72](x1/x1-event-07.md) |
| `81:FDF9` | [x1-event-09](x1/x1-event-09.md) | [80:F623](x1/x1-event-09.md) |
| `81:FE86` | [x1-event-0a](x1/x1-event-0a.md) | [80:F628](x1/x1-event-0a.md) |
| `81:FF12` | [x1-checkpoint-loader](x1/x1-checkpoint-loader.md), [x1-event-0b](x1/x1-event-0b.md) | [80:F62D](x1/x1-checkpoint-loader.md) |
| `82:81B2` | [x1-service-819c0b](x1/x1-service-819c0b.md), [x1-service-819e45](x1/x1-service-819e45.md) | [82:F93A](x1/x1-service-819c0b.md) |
| `82:82AC` | [x1-event-00](x1/x1-event-00.md), [x1-event-0c](x1/x1-event-0c.md), [x1-event-0d](x1/x1-event-0d.md), [x1-event-13](x1/x1-event-13.md), [x1-event-14](x1/x1-event-14.md), [x1-event-15](x1/x1-event-15.md), [x1-event-1f](x1/x1-event-1f.md), [x1-event-21](x1/x1-event-21.md), [x1-event-dispatch](x1/x1-event-dispatch.md), [x1-proximity](x1/x1-proximity.md) | [80:DD66](x1/x1-event-00.md) |
| `82:82ED` | [x1-service-819e34](x1/x1-service-819e34.md) | [81:9E34](x1/x1-service-819e34.md) |
| `82:A189` | [x1-event-0f](x1/x1-event-0f.md) | [80:FA53](x1/x1-event-0f.md) |
| `82:B88F` | [x1-event-1b](x1/x1-event-1b.md) | [80:FA71](x1/x1-event-1b.md) |
| `82:BD51` | [x1-event-1b](x1/x1-event-1b.md) | [82:BA90](x1/x1-event-1b.md) |
| `82:BD64` | [x1-event-12](x1/x1-event-12.md), [x1-event-14](x1/x1-event-14.md) | [80:FA76](x1/x1-event-12.md) |
| `82:C2B6` | [x1-event-14](x1/x1-event-14.md) | [82:BE0C](x1/x1-event-14.md) |
| `82:C305` | [x1-event-14](x1/x1-event-14.md) | [82:BE0F](x1/x1-event-14.md) |
| `82:C38C` | [x1-event-14](x1/x1-event-14.md) | [80:FA7B](x1/x1-event-14.md) |
| `82:C72D` | [x1-event-14](x1/x1-event-14.md) | [80:FA80](x1/x1-event-14.md) |
| `82:D9E8` | [x1-proximity](x1/x1-proximity.md) | [80:FA94](x1/x1-proximity.md) |
| `82:DD31` | [x1-service-82e0ef](x1/x1-service-82e0ef.md) | [82:DD9E](x1/x1-service-82e0ef.md) |
| `82:DD4B` | [x1-service-82e0ef](x1/x1-service-82e0ef.md) | [82:DD43](x1/x1-service-82e0ef.md) |
| `82:DDA1` | [x1-service-82e0ef](x1/x1-service-82e0ef.md) | [82:DD35](x1/x1-service-82e0ef.md) |
| `82:DDB7` | [x1-service-82e0ef](x1/x1-service-82e0ef.md) | [82:DDB0](x1/x1-service-82e0ef.md) |
| `82:DDFA` | [x1-bosspider](x1/x1-bosspider.md), [x1-service-82e0ef](x1/x1-service-82e0ef.md) | [82:DDF2](x1/x1-service-82e0ef.md) |
| `82:E0E0` | [x1-bosspider](x1/x1-bosspider.md) | [82:E0DD](x1/x1-bosspider.md) |
| `82:E176` | [x1-service-82e0ef](x1/x1-service-82e0ef.md) | [82:E125](x1/x1-service-82e0ef.md) |
| `82:E1B2` | [x1-service-82e0ef](x1/x1-service-82e0ef.md) | [82:DD9B](x1/x1-service-82e0ef.md) |
| `82:E28B` | [x1-service-82e0ef](x1/x1-service-82e0ef.md) | [80:F577](x1/x1-service-82e0ef.md) |
| `82:E2EB` | [x1-service-82e0ef](x1/x1-service-82e0ef.md) | [82:E2C3](x1/x1-service-82e0ef.md) |
| `82:E2EF` | [x1-service-82e0ef](x1/x1-service-82e0ef.md) | [82:E2E8](x1/x1-service-82e0ef.md) |
| `82:E324` | [x1-service-82e0ef](x1/x1-service-82e0ef.md) | [82:E2FB](x1/x1-service-82e0ef.md) |
| `82:E33A` | [x1-service-82e0ef](x1/x1-service-82e0ef.md) | [82:E333](x1/x1-service-82e0ef.md) |
| `82:E5CF` | [x1-event-1b](x1/x1-event-1b.md) | [80:F384](x1/x1-event-1b.md) |
| `82:EE62` | [x1-event-0f](x1/x1-event-0f.md) | [80:F4C2](x1/x1-event-0f.md) |
| `82:EED9` | [x1-event-0f](x1/x1-event-0f.md) | [82:EEBD](x1/x1-event-0f.md) |
| `82:F033` | [x1-event-10](x1/x1-event-10.md), [x1-event-11](x1/x1-event-11.md) | [80:F4CC](x1/x1-event-10.md) |
| `82:F0D2` | [x1-event-11](x1/x1-event-11.md) | [82:F038](x1/x1-event-10.md) |
| `82:F4E0` | [x1-event-12](x1/x1-event-12.md) | [80:F4EB](x1/x1-event-12.md) |
| `82:F8FE` | [x1-service-819c0b](x1/x1-service-819c0b.md), [x1-service-819e45](x1/x1-service-819e45.md) | [80:F540](x1/x1-service-819c0b.md) |
| `82:F9DA` | [x1-map-animation](x1/x1-map-animation.md) | [80:F54A](x1/x1-map-animation.md) |
| `82:FB2F` | [x1-checkpoint-loader](x1/x1-checkpoint-loader.md), [x1-event-0e](x1/x1-event-0e.md) | [80:F63C](x1/x1-checkpoint-loader.md) |
| `82:FB6D` | [x1-event-0f](x1/x1-event-0f.md) | [80:F641](x1/x1-event-0f.md) |
| `82:FBEC` | [x1-event-0f](x1/x1-event-0f.md) | [82:FBAA](x1/x1-event-0f.md) |
| `82:FC73` | [x1-event-0f](x1/x1-event-0f.md) | [82:FB7A](x1/x1-event-0f.md) |
| `82:FC7E` | [x1-event-0f](x1/x1-event-0f.md) | [82:FBE1](x1/x1-event-0f.md) |
| `82:FD03` | [x1-event-11](x1/x1-event-11.md) | [80:F64B](x1/x1-event-11.md) |
| `82:FD4B` | [x1-event-11](x1/x1-event-11.md) | [82:FD14](x1/x1-event-11.md) |
| `82:FDC6` | [x1-event-12](x1/x1-event-12.md) | [80:F650](x1/x1-event-12.md) |
| `82:FE07` | [x1-event-13](x1/x1-event-13.md) | [80:F655](x1/x1-event-13.md) |
| `82:FE49` | [x1-event-14](x1/x1-event-14.md) | [80:F65A](x1/x1-event-14.md) |
| `82:FE74` | [x1-event-1e](x1/x1-event-1e.md) | [80:F68C](x1/x1-event-1e.md) |
| `82:FE88` | [x1-event-1e](x1/x1-event-1e.md) | [82:FF14](x1/x1-event-1e.md) |
| `82:FEE8` | [x1-event-1e](x1/x1-event-1e.md) | [82:FEDF](x1/x1-event-1e.md) |
| `82:FF17` | [x1-event-1e](x1/x1-event-1e.md) | [82:FE90](x1/x1-event-1e.md) |
| `82:FF5C` | [x1-event-22](x1/x1-event-22.md) | [80:F6A0](x1/x1-event-22.md) |
| `83:8000` | [x1-ride-armor](x1/x1-ride-armor.md), [x1-service-80d2c1](x1/x1-service-80d2c1.md) | [80:D2BC](x1/x1-ride-armor.md) |
| `83:8605` | [x1-ride-armor](x1/x1-ride-armor.md) | [83:8184](x1/x1-ride-armor.md) |
| `83:8824` | [x1-ride-armor](x1/x1-ride-armor.md) | [83:80F7](x1/x1-ride-armor.md) |
| `83:884C` | [x1-ride-armor](x1/x1-ride-armor.md) | [83:8109](x1/x1-ride-armor.md) |
| `83:92EC` | [x1-rolling-shield](x1/x1-rolling-shield.md) | [80:F70E](x1/x1-rolling-shield.md) |
| `83:9C53` | [x1-rolling-shield](x1/x1-rolling-shield.md) | [80:F73B](x1/x1-rolling-shield.md) |
| `83:A391` | [x1-shotgun-ice](x1/x1-shotgun-ice.md) | [80:F754](x1/x1-shotgun-ice.md) |
| `83:B144` | [x1-armored-armadillo](x1/x1-armored-armadillo.md) | [80:FA2B](x1/x1-armored-armadillo.md) |
| `83:E7E1` | [x1-event-0c](x1/x1-event-0c.md) | [80:FBCA](x1/x1-event-0c.md) |
| `83:F51A` | [x1-capsule](x1/x1-capsule.md) | [80:F51D](x1/x1-capsule.md) |
| `83:F5B8` | [x1-capsule](x1/x1-capsule.md), [x1-service-80b4f3](x1/x1-service-80b4f3.md) | [83:F51E](x1/x1-capsule.md) |
| `83:F74A` | [x1-capsule](x1/x1-capsule.md) | [88:A867](x1/x1-capsule.md) |
| `83:FE44` | [x1-event-1b](x1/x1-event-1b.md) | [80:F67D](x1/x1-event-1b.md) |
| `83:FEA0` | [x1-event-1c](x1/x1-event-1c.md) | [80:F682](x1/x1-event-1c.md) |
| `83:FF36` | [x1-event-1c](x1/x1-event-1c.md) | [83:FEB9](x1/x1-event-1c.md) |
| `83:FF64` | [x1-event-1c](x1/x1-event-1c.md) | [83:FEA5](x1/x1-event-1c.md) |
| `84:8067` | [x1-service-848000](x1/x1-service-848000.md) | [84:80E6](x1/x1-service-848000.md) |
| `84:80E9` | [x1-event-1b](x1/x1-event-1b.md), [x1-service-848000](x1/x1-service-848000.md) | [84:804B](x1/x1-service-848000.md) |
| `84:80ED` | [x1-service-848000](x1/x1-service-848000.md) | [84:80C6](x1/x1-service-848000.md) |
| `84:8107` | [x1-service-848000](x1/x1-service-848000.md) | [84:80ED](x1/x1-service-848000.md) |
| `84:8158` | [x1-service-848000](x1/x1-service-848000.md) | [84:80E3](x1/x1-service-848000.md) |
| `84:8182` | [x1-service-848000](x1/x1-service-848000.md) | [84:815E](x1/x1-service-848000.md) |
| `84:81E7` | [x1-service-848000](x1/x1-service-848000.md) | [84:8165](x1/x1-service-848000.md) |
| `84:82C9` | [x1-service-848000](x1/x1-service-848000.md) | [84:82B0](x1/x1-service-848000.md) |
| `84:82F2` | [x1-service-848000](x1/x1-service-848000.md) | [84:82AB](x1/x1-service-848000.md) |
| `84:8317` | [x1-service-848000](x1/x1-service-848000.md) | [84:8103](x1/x1-service-848000.md) |
| `84:8F52` | [x1-map-animation](x1/x1-map-animation.md) | [82:FA61](x1/x1-map-animation.md) |
| `84:8F7D` | [x1-map-animation](x1/x1-map-animation.md) | [82:FA40](x1/x1-map-animation.md) |
| `84:9115` | [x1-event-02](x1/x1-event-02.md), [x1-service-8490a0](x1/x1-service-8490a0.md) | [84:9111](x1/x1-event-02.md) |
| `84:912D` | [x1-service-819e97](x1/x1-service-819e97.md) | [84:9129](x1/x1-service-819e97.md) |
| `84:915E` | [x1-service-848000](x1/x1-service-848000.md) | [84:80B8](x1/x1-service-848000.md) |
| `84:91ED` | [x1-terrain-slopes](x1/x1-terrain-slopes.md), [x1-water-surface](x1/x1-water-surface.md) | [84:91D8](x1/x1-armored-armadillo.md) |
| `84:9473` | [x1-water-surface](x1/x1-water-surface.md) | [84:920E](x1/x1-water-surface.md) |
| `84:95E6` | [x1-terrain-slopes](x1/x1-terrain-slopes.md), [x1-water-surface](x1/x1-water-surface.md) | [84:9878](x1/x1-terrain-slopes.md) |
| `84:98FA` | [x1-terrain-motion](x1/x1-terrain-motion.md) | [84:986B](x1/x1-terrain-motion.md) |
| `84:9908` | [x1-terrain-motion](x1/x1-terrain-motion.md) | [84:986E](x1/x1-terrain-motion.md) |
| `84:994C` | [x1-terrain-slopes](x1/x1-terrain-slopes.md) | [84:960D](x1/x1-terrain-slopes.md) |
| `84:9A36` | [x1-service-849a24](x1/x1-service-849a24.md) | [84:9A24](x1/x1-service-849a24.md) |
| `84:9A43` | [x1-service-849a24](x1/x1-service-849a24.md) | [84:9A2A](x1/x1-service-849a24.md) |
| `84:9D07` | [x1-service-849b03](x1/x1-service-849b03.md) | [84:9B25](x1/x1-service-849b03.md) |
| `84:9D7E` | [x1-service-849b03](x1/x1-service-849b03.md) | [84:9B3B](x1/x1-service-849b03.md) |
| `84:9E10` | [x1-armored-armadillo](x1/x1-armored-armadillo.md) | [84:9B6A](x1/x1-armored-armadillo.md) |
| `84:9F14` | [x1-service-849b03](x1/x1-service-849b03.md) | [81:AE3B](x1/x1-service-849b03.md) |
| `84:9F25` | [x1-service-849b03](x1/x1-service-849b03.md) | [82:A611](x1/x1-service-849b03.md) |
| `84:9F79` | [x1-service-849b03](x1/x1-service-849b03.md) | [81:AE69](x1/x1-service-849b03.md) |
| `84:9FC9` | [x1-boss-door](x1/x1-boss-door.md) | [81:E78C](x1/x1-boss-door.md) |
| `84:9FDC` | [x1-boss-door](x1/x1-boss-door.md) | [81:E7DA](x1/x1-boss-door.md) |
| `84:A311` | [x1-service-84a333](x1/x1-service-84a333.md) | [81:AF31](x1/x1-service-849b03.md) |
| `84:A31A` | [x1-service-84a333](x1/x1-service-84a333.md) | [87:BCEB](x1/x1-service-84a333.md) |
| `84:A37F` | [x1-drop-motion](x1/x1-drop-motion.md) | [82:DA07](x1/x1-proximity.md) |
| `84:A3F7` | [x1-drop-motion](x1/x1-drop-motion.md) | [84:A3B9](x1/x1-drop-motion.md) |
| `84:A462` | [x1-service-84a4ab](x1/x1-service-84a4ab.md) | [84:A514](x1/x1-service-84a4ab.md) |
| `84:A66D` | [x1-boss-victory](x1/x1-boss-victory.md) | [87:9639](x1/x1-boss-victory.md) |
| `84:AC63` | [x1-pause-open](x1/x1-pause-open.md) | [80:CE97](x1/x1-pause-open.md) |
| `87:86E2` | [x1-service-879663](x1/x1-service-879663.md) | [80:F899](x1/x1-service-879663.md) |
| `87:8886` | [x1-service-879663](x1/x1-service-879663.md) | [87:8787](x1/x1-service-879663.md) |
| `87:8A7E` | [x1-boomer-kuwanger](x1/x1-boomer-kuwanger.md) | [80:F9E0](x1/x1-boomer-kuwanger.md) |
| `87:90C1` | [x1-boomer-kuwanger](x1/x1-boomer-kuwanger.md) | [87:8E6D](x1/x1-boomer-kuwanger.md) |
| `87:9113` | [x1-boomer-kuwanger](x1/x1-boomer-kuwanger.md) | [87:8F42](x1/x1-boomer-kuwanger.md) |
| `87:9131` | [x1-boomer-kuwanger](x1/x1-boomer-kuwanger.md) | [87:911B](x1/x1-boomer-kuwanger.md) |
| `87:9170` | [x1-service-849b03](x1/x1-service-849b03.md) | [87:8CE0](x1/x1-boomer-kuwanger.md) |
| `87:91A7` | [x1-flame-mammoth](x1/x1-flame-mammoth.md) | [80:FA03](x1/x1-flame-mammoth.md) |
| `87:9687` | [x1-flame-mammoth](x1/x1-flame-mammoth.md), [x1-service-879663](x1/x1-service-879663.md) | [87:9711](x1/x1-flame-mammoth.md) |
| `87:971B` | [x1-flame-mammoth](x1/x1-flame-mammoth.md) | [87:938D](x1/x1-flame-mammoth.md) |
| `87:9B70` | [x1-event-1c](x1/x1-event-1c.md) | [80:FA99](x1/x1-event-1c.md) |
| `87:9BFB` | [x1-event-1c](x1/x1-event-1c.md) | [87:9BF4](x1/x1-event-1c.md) |
| `87:9C1A` | [x1-event-1c](x1/x1-event-1c.md) | [87:9C13](x1/x1-event-1c.md) |
| `87:9C55` | [x1-event-1c](x1/x1-event-1c.md) | [87:9C4B](x1/x1-event-1c.md) |
| `87:9EF1` | [x1-bosspider](x1/x1-bosspider.md), [x1-event-1c](x1/x1-event-1c.md) | [87:9EE6](x1/x1-bosspider.md) |
| `87:9FAA` | [x1-event-1c](x1/x1-event-1c.md) | [87:9BF1](x1/x1-event-1c.md) |
| `87:B216` | [x1-event-1e](x1/x1-event-1e.md) | [80:FB02](x1/x1-event-1e.md) |
| `87:B2C2` | [x1-event-1e](x1/x1-event-1e.md) | [87:B2B5](x1/x1-event-1e.md) |
| `87:B2DC` | [x1-event-1e](x1/x1-event-1e.md) | [87:B2D4](x1/x1-event-1e.md) |
| `87:B2F0` | [x1-event-1e](x1/x1-event-1e.md) | [87:B2E8](x1/x1-event-1e.md) |
| `87:BBBE` | [x1-event-1f](x1/x1-event-1f.md) | [80:FB20](x1/x1-event-1f.md) |
| `87:BBFA` | [x1-event-1f](x1/x1-event-1f.md) | [87:BBEA](x1/x1-event-1f.md) |
| `87:BC0A` | [x1-event-1f](x1/x1-event-1f.md) | [87:BC01](x1/x1-event-1f.md) |
| `87:BC86` | [x1-event-1f](x1/x1-event-1f.md) | [87:BC7F](x1/x1-event-1f.md) |
| `87:C07A` | [x1-checkpoint-loader](x1/x1-checkpoint-loader.md) | [80:FB2F](x1/x1-checkpoint-loader.md) |
| `87:CA7B` | [x1-event-1d](x1/x1-event-1d.md) | [80:FB48](x1/x1-event-1d.md) |
| `87:CE53` | [x1-service-828011](x1/x1-service-828011.md) | [87:CD6D](x1/x1-service-828011.md) |
| `87:D85C` | [x1-storm-eagle](x1/x1-storm-eagle.md) | [80:FB61](x1/x1-event-20.md) |
| `87:DE1F` | [x1-storm-eagle](x1/x1-storm-eagle.md) | [87:DC78](x1/x1-storm-eagle.md) |
| `87:EF19` | [x1-event-1d](x1/x1-event-1d.md) | [80:F3B1](x1/x1-event-1d.md) |
| `87:F477` | [x1-event-1e](x1/x1-event-1e.md) | [80:F563](x1/x1-event-1e.md) |
| `87:F5FF` | [x1-event-21](x1/x1-event-21.md) | [80:F56D](x1/x1-event-21.md) |
| `87:F68C` | [x1-event-21](x1/x1-event-21.md) | [87:F673](x1/x1-event-21.md) |
| `87:F6C4` | [x1-event-21](x1/x1-event-21.md) | [87:F6B7](x1/x1-event-21.md) |
| `87:F77E` | [x1-event-21](x1/x1-event-21.md) | [87:F76D](x1/x1-event-21.md) |
| `87:F797` | [x1-event-02](x1/x1-event-02.md) | [80:F600](x1/x1-event-02.md) |
| `87:F8A0` | [x1-event-08](x1/x1-event-08.md) | [80:F61E](x1/x1-event-08.md) |
| `87:FA9A` | [x1-event-08](x1/x1-event-08.md) | [87:F8AC](x1/x1-event-08.md) |
| `87:FAD6` | [x1-event-08](x1/x1-event-08.md) | [87:F8FD](x1/x1-event-08.md) |
| `87:FB40` | [x1-event-1d](x1/x1-event-1d.md) | [80:F687](x1/x1-event-1d.md) |
| `87:FC92` | [x1-event-1d](x1/x1-event-1d.md) | [87:FC72](x1/x1-event-1d.md) |
| `87:FCE7` | [x1-event-1f](x1/x1-event-1f.md) | [80:F691](x1/x1-event-1f.md) |
| `87:FD43` | [x1-event-1f](x1/x1-event-1f.md) | [87:FD3C](x1/x1-event-1f.md) |
| `87:FD44` | [x1-event-1f](x1/x1-event-1f.md) | [87:FCF5](x1/x1-event-1f.md) |
| `87:FD4F` | [x1-event-20](x1/x1-event-20.md) | [80:F696](x1/x1-event-20.md) |
| `87:FDC7` | [x1-event-21](x1/x1-event-21.md) | [80:F69B](x1/x1-event-21.md) |
| `87:FDF2` | [x1-event-21](x1/x1-event-21.md) | [87:FDED](x1/x1-event-21.md) |
| `87:FE3D` | [x1-event-21](x1/x1-event-21.md) | [87:FE13](x1/x1-event-21.md) |
| `87:FE5F` | [x1-event-21](x1/x1-event-21.md) | [87:FE37](x1/x1-event-21.md) |
| `87:FE83` | [x1-event-21](x1/x1-event-21.md) | [87:FE0B](x1/x1-event-21.md) |
| `87:FEAC` | [x1-event-21](x1/x1-event-21.md) | [87:FE2F](x1/x1-event-21.md) |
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
| `88:B5D6` | [x1-rangda-bangda](x1/x1-rangda-bangda.md), [x1-service-848000](x1/x1-service-848000.md) | [88:B55F](x1/x1-rangda-bangda.md) |
| `88:B610` | [x1-rangda-bangda](x1/x1-rangda-bangda.md) | [88:B48C](x1/x1-rangda-bangda.md) |
| `88:B668` | [x1-rangda-bangda](x1/x1-rangda-bangda.md), [x1-service-848000](x1/x1-service-848000.md) | [88:B590](x1/x1-rangda-bangda.md) |
| `88:DAD3` | [x1-event-0c](x1/x1-event-0c.md) | [80:FBD4](x1/x1-event-0c.md) |
| `88:DB2F` | [x1-event-0c](x1/x1-event-0c.md) | [88:DB28](x1/x1-event-0c.md) |
| `88:EBBA` | [x1-event-0c](x1/x1-event-0c.md) | [80:F632](x1/x1-event-0c.md) |
| `88:EBE7` | [x1-event-0d](x1/x1-event-0d.md) | [80:F637](x1/x1-event-0d.md) |
| `88:EC85` | [x1-event-0d](x1/x1-event-0d.md) | [88:EC12](x1/x1-event-0d.md) |

## Targets without a listing (91)

| Target | Reviews | Sites |
| --- | --- | --- |
| `80:88A2` | — | [81:B68E](x1/x1-chill-penguin.md), [81:B696](x1/x1-chill-penguin.md), [81:C8E2](x1/x1-launch-octopus.md), [81:CAA2](x1/x1-launch-octopus.md), [82:DC8D](x1/x1-bosspider.md), [83:A4F7](x1/x1-shotgun-ice.md), [83:B7A0](x1/x1-armored-armadillo.md), [83:B811](x1/x1-armored-armadillo.md), [84:9F06](x1/x1-armored-armadillo.md), [84:A4AE](x1/x1-service-84a4ab.md), [84:A4DA](x1/x1-service-84a4ab.md), [87:876B](x1/x1-service-879663.md), [87:87B8](x1/x1-service-879663.md), [87:8E8A](x1/x1-boomer-kuwanger.md), [87:8EE1](x1/x1-boomer-kuwanger.md), [87:934B](x1/x1-flame-mammoth.md), [87:935A](x1/x1-flame-mammoth.md), [87:9433](x1/x1-flame-mammoth.md), [87:DBE1](x1/x1-storm-eagle.md), [88:876F](x1/x1-sting-chameleon.md), [88:8920](x1/x1-sting-chameleon.md), [88:9DBD](x1/x1-spark-mandrill.md), [88:9DD3](x1/x1-spark-mandrill.md) |
| `80:8B90` | — | [80:9928](x1/x1-checkpoint-loader.md), [80:992D](x1/x1-checkpoint-loader.md), [80:9947](x1/x1-checkpoint-loader.md), [80:9991](x1/x1-life-cycle.md), [80:9996](x1/x1-life-cycle.md), [80:9B69](x1/x1-life-cycle.md), [80:9B6E](x1/x1-life-cycle.md), [80:9BD7](x1/x1-boss-victory.md), [80:9BDC](x1/x1-boss-victory.md), [80:9C31](x1/x1-boss-victory.md), [80:9C36](x1/x1-boss-victory.md), [80:9D91](x1/x1-life-cycle.md), [80:9D96](x1/x1-life-cycle.md) |
| `80:891B` | — | [80:9556](x1/x1-stage-route.md), [80:9930](x1/x1-checkpoint-loader.md), [80:9B71](x1/x1-life-cycle.md), [80:9BDF](x1/x1-boss-victory.md), [80:9BF3](x1/x1-boss-victory.md), [80:9C44](x1/x1-boss-victory.md), [80:9D78](x1/x1-life-cycle.md), [80:9D99](x1/x1-life-cycle.md) |
| `80:8A45` | — | [80:955F](x1/x1-stage-route.md), [80:9939](x1/x1-checkpoint-loader.md), [80:999E](x1/x1-life-cycle.md), [80:9B7A](x1/x1-life-cycle.md), [80:9BE8](x1/x1-boss-victory.md), [80:9BFC](x1/x1-boss-victory.md), [80:9C4D](x1/x1-boss-victory.md), [80:9DA2](x1/x1-life-cycle.md) |
| `80:8BCB` | — | [80:955C](x1/x1-stage-route.md), [80:9936](x1/x1-checkpoint-loader.md), [80:9B77](x1/x1-life-cycle.md), [80:9BE5](x1/x1-boss-victory.md), [80:9BF9](x1/x1-boss-victory.md), [80:9C4A](x1/x1-boss-victory.md), [80:9D7B](x1/x1-life-cycle.md), [80:9D9F](x1/x1-life-cycle.md) |
| `80:87A2` | — | [81:8CA5](x1/x1-service-8196dc.md), [81:C455](x1/x1-event-06.md), [83:B2E3](x1/x1-armored-armadillo.md), [87:91FE](x1/x1-flame-mammoth.md), [87:92FE](x1/x1-flame-mammoth.md), [87:9648](x1/x1-flame-mammoth.md), [88:9D66](x1/x1-spark-mandrill.md) |
| `80:B301` | — | [80:994C](x1/x1-checkpoint-loader.md), [80:995A](x1/x1-checkpoint-loader.md), [80:999B](x1/x1-life-cycle.md), [80:99AC](x1/x1-life-cycle.md), [80:9C41](x1/x1-boss-victory.md), [80:9C5B](x1/x1-boss-victory.md) |
| `80:8BE4` | — | [80:C022](x1/x1-stage-route.md), [80:C073](x1/x1-stage-route.md), [80:C0AE](x1/x1-stage-route.md), [80:C252](x1/x1-stage-route.md), [80:C25B](x1/x1-stage-route.md) |
| `80:8873` | — | [80:9B4C](x1/x1-life-cycle.md), [80:9BBB](x1/x1-boss-victory.md), [80:9D33](x1/x1-boss-victory.md), [80:BE93](x1/x1-stage-route.md) |
| `80:8A7B` | — | [80:C4C8](x1/x1-pause-open.md), [80:CE5B](x1/x1-pause-open.md), [81:8ACC](x1/x1-life-cycle.md), [81:9A8B](x1/x1-service-8196dc.md) |
| `80:C18D` | — | [80:BE16](x1/x1-stage-route.md), [80:BF00](x1/x1-stage-route.md), [80:BF1F](x1/x1-stage-route.md), [80:BFE4](x1/x1-stage-route.md) |
| `80:888B` | — | [80:9B51](x1/x1-life-cycle.md), [80:9E93](x1/x1-pause-open.md), [80:9EA3](x1/x1-pause-open.md) |
| `80:C2FF` | — | [80:BE28](x1/x1-stage-route.md), [80:BF0E](x1/x1-stage-route.md), [80:BF33](x1/x1-stage-route.md) |
| `80:C8DB` | — | [80:C4D8](x1/x1-pause-open.md), [80:C4ED](x1/x1-pause-open.md), [80:C4F1](x1/x1-pause-open.md) |
| `80:887F` | — | [80:C507](x1/x1-pause-open.md), [87:9650](x1/x1-flame-mammoth.md) |
| `81:8000` | — | [80:BE63](x1/x1-stage-route.md), [80:BE68](x1/x1-stage-route.md) |
| `81:9FFA` | — | [81:93CF](x1/x1-buster-charge.md), [81:9461](x1/x1-service-81942b.md) |
| `82:8AA5` | — | [82:89D0](x1/x1-service-8490a0.md), [82:8A48](x1/x1-service-8490a0.md) |
| `84:A2A7` | — | [80:CE6C](x1/x1-pause-open.md), [81:E753](x1/x1-boss-door.md) |
| `80:814E` | — | [80:9EAF](x1/x1-pause-open.md) |
| `80:8867` | — | [80:9EBC](x1/x1-pause-open.md) |
| `80:9EC3` | — | [80:9E9B](x1/x1-pause-open.md) |
| `80:9F01` | — | [80:9519](x1/x1-life-cycle.md) |
| `80:9F0F` | — | [80:996A](x1/x1-checkpoint-loader.md) |
| `80:A03E` | — | [80:9C8F](x1/x1-boss-victory.md) |
| `80:ABB0` | — | [80:9BF0](x1/x1-boss-victory.md) |
| `80:C0C9` | — | [80:BE60](x1/x1-stage-route.md) |
| `80:C1FF` | — | [80:BD12](x1/x1-stage-route.md) |
| `80:C262` | — | [80:BCE3](x1/x1-stage-route.md) |
| `80:C375` | — | [80:BF09](x1/x1-stage-route.md) |
| `80:C590` | — | [80:C497](x1/x1-pause-open.md) |
| `80:C617` | — | [80:C561](x1/x1-pause-open.md) |
| `80:C99B` | — | [80:C56F](x1/x1-pause-open.md) |
| `80:C9AE` | — | [80:C487](x1/x1-pause-open.md) |
| `80:CA31` | — | [80:C572](x1/x1-pause-open.md) |
| `80:CC56` | — | [80:C766](x1/x1-pause-open.md) |
| `80:D902` | — | [80:D84F](x1/x1-life-cycle.md) |
| `80:D90B` | — | [80:D58E](x1/x1-service-819588.md) |
| `80:ECFB` | — | [80:EBE6](x1/x1-service-80e596.md) |
| `80:EE49` | — | [80:EAD9](x1/x1-service-80e596.md) |
| `81:808F` | — | [80:BCE7](x1/x1-stage-route.md) |
| `81:9960` | — | [81:8468](x1/x1-service-819536.md) |
| `81:9C85` | — | [81:8B0A](x1/x1-life-cycle.md) |
| `81:9E0E` | — | [81:8A7B](x1/x1-life-cycle.md) |
| `81:9FD7` | — | [81:8151](x1/x1-player-states.md) |
| `81:A058` | — | [81:828D](x1/x1-dash-command.md) |
| `81:A54C` | — | [81:A2DC](x1/x1-buster-charge.md) |
| `81:BF0C` | — | [81:BA8F](x1/x1-chill-penguin.md) |
| `81:D52C` | — | [81:D472](x1/x1-event-05.md) |
| `81:F0C7` | — | [80:F48E](x1/x1-service-819c0b.md) |
| `82:8538` | — | [82:842E](x1/x1-boomerang-cutter.md) |
| `82:8929` | — | [82:87AD](x1/x1-service-8490a0.md) |
| `82:BBBC` | — | [82:BD3E](x1/x1-event-1b.md) |
| `82:BCA9` | — | [82:BD3B](x1/x1-event-1b.md) |
| `82:BCCD` | — | [82:BD49](x1/x1-event-1b.md) |
| `82:C32A` | — | [82:C1ED](x1/x1-event-14.md) |
| `82:C4E5` | — | [82:C4DD](x1/x1-event-14.md) |
| `82:C533` | — | [82:C3E4](x1/x1-event-14.md) |
| `82:C70E` | — | [82:C3EE](x1/x1-event-14.md) |
| `82:D7D0` | — | [87:C0B0](x1/x1-checkpoint-loader.md) |
| `82:DE86` | — | [82:DE2A](x1/x1-bosspider.md) |
| `82:DFC0` | — | [82:DF9B](x1/x1-service-80d2c1.md) |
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
| `83:BACA` | — | [83:B8D0](x1/x1-service-83b9c8.md) |
| `83:CC52` | — | [83:887C](x1/x1-ride-armor.md) |
| `83:CCBD` | — | [83:887F](x1/x1-ride-armor.md) |
| `83:EF1F` | — | [83:E804](x1/x1-event-0c.md) |
| `84:9156` | — | [82:EEEE](x1/x1-event-0f.md) |
| `84:9ACD` | — | [81:8136](x1/x1-airborne-movement.md) |
| `84:A008` | — | [87:9732](x1/x1-flame-mammoth.md) |
| `84:A07C` | — | [82:8481](x1/x1-boomerang-cutter.md) |
| `84:A26F` | — | [81:E74F](x1/x1-boss-door.md) |
| `84:A28B` | — | [81:E74B](x1/x1-boss-door.md) |
| `84:A544` | — | [84:9EC9](x1/x1-armored-armadillo.md) |
| `87:8000` | — | [80:EFED](x1/x1-life-cycle.md) |
| `87:813B` | — | [80:EFE9](x1/x1-life-cycle.md) |
| `87:90B1` | — | [87:8E85](x1/x1-boomer-kuwanger.md) |
| `87:B230` | — | [87:B229](x1/x1-event-1e.md) |
| `87:CF38` | — | [87:CB12](x1/x1-event-1d.md) |
| `87:DE3F` | — | [87:D9AA](x1/x1-storm-eagle.md) |
| `88:8E4F` | — | [88:8ACA](x1/x1-sting-chameleon.md) |
| `88:93A4` | — | [80:FA49](x1/x1-event-0e.md) |
