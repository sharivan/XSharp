"""P02 and B167. Factor the detached child's recipient and outgoing response."""

from native_x3_catfish_enemy_control import PROGRAM


def instrument():
    """Keep the compiled classes intact. Vary two visit inputs and one camera sample policy."""
    program = PROGRAM

    def insert(old, new):
        nonlocal program
        if program.count(old) != 1:
            raise ValueError(f"Expected a unique detached-child test location {old}")
        program = program.replace(old, new)

    # The same player inputs run five times. Trial 1 keeps both actual outcomes.
    # Trial 2 preserves HP. Trial 3 substitutes the nonlethal weapon routine.
    # Trial 4 combines both. Trial 5 also samples the late camera on the last burst.
    insert("while ((line =", r"""foreach (bool child in new[] { false, true })
    foreach (bool destroyed in new[] { false, true })
    {
        var control = new X3ChargedFrostShieldControl();
        control.Begin((16, 24), true, child);
        if (!child)
            typeof(X3ChargedFrostShieldControl).GetProperty("Phase")!.SetValue(control, (byte)4);
        control.Contact(destroyed, (17, 23));
        Console.WriteLine($"= {(child ? 1 : 0)} {(destroyed ? 1 : 0)} {control.Routine} {control.Phase} " +
            $"{(control.CanDamage ? 1 : 0)}");
    }
foreach (byte phase in new byte[] { 0, 12 })
{
    var control = new X3ChargedFrostShieldControl();
    control.Begin((16, 24), true, true);
    control.Contact(false, (17, 23));
    typeof(X3ChargedFrostShieldControl).GetProperty("Routine")!.SetValue(control, (byte)8);
    typeof(X3ChargedFrostShieldControl).GetProperty("Phase")!.SetValue(control, phase);
    control.Step(default, (v, b) => throw new InvalidOperationException("Unexpected terrain visit"));
    Console.WriteLine($"+ {phase} {control.Routine} {control.Phase} {(control.ReflectionRequested ? 1 : 0)} " +
        $"{(control.FragmentImage.HasValue ? 1 : 0)} {control.ReflectionOrigin.X.Floor()} {control.ReflectionOrigin.Y.Floor()}");
}
int trial = 0;
while ((line =""")
    insert("    void Bodies()", "    trial++;\n    void Bodies(int frame)")
    insert("            Bodies();", "            Bodies(t);")
    insert("            VisitReceiver(body);", r"""            if (frame >= 5031 && body is Crablaster crab)
            {
                int m = crab.CameraEventSlotAddress;
                void Damage(Sprite source, Sprite attacker, FixedSingle amount)
                {
                    if (attacker is not X3FrostShieldWeapon shield)
                        throw new InvalidOperationException("Expected Frost Shield");
                    Console.WriteLine($"! {trial} {frame} {m} {Address(shield)} {shield.NativeWeaponIndex} " +
                        $"{(shield.Detached ? 1 : 0)} {crab.Health.Floor()} {amount.Floor()} " +
                        $"{(crab.Invincible ? 1 : 0)} {shield.Damage.Floor()} {shield.TraceController?.Routine}");
                }
                var child = engine.Entities.OfType<X3FrostShieldWeapon>().SingleOrDefault(f =>
                    Pending(f) && f.Alive && f.Shooter == player && f.Detached);
                bool gate = frame == 5032 && m == 0x0D58;
                if (gate)
                {
                    if (child == null || !X3EnemyDamage.TryReceiver02(child, 1, out byte damage))
                        throw new InvalidOperationException("Expected receiver two");
                    int corrected = X3EnemyDamageData.Receiver02[0x21];
                    Console.WriteLine($"@ {trial} {frame} {m} {crab.Health.Floor()} {damage} {corrected} " +
                        $"{Address(child)} {child.NativeWeaponIndex} {child.Damage.Floor()} " +
                        $"{(child.CanHit(crab) ? 1 : 0)} {child.TraceController?.Routine} {child.TraceController?.Phase}");
                    if (trial is 2 or 4 or 5) crab.Health += damage - corrected;
                }
                crab.TakeDamageEvent += Damage;
                VisitReceiver(body);
                crab.TakeDamageEvent -= Damage;
                if (gate)
                {
                    Console.WriteLine($"# {trial} {frame} {m} {crab.Health.Floor()} {ByteField(crab,"pendingDeath")} " +
                        $"{(crab.Invincible ? 1 : 0)} {child!.Damage.Floor()} {(child.CanHit(crab) ? 1 : 0)} " +
                        $"{child.TraceController?.Routine} {child.TraceController?.Phase}");
                    var ctrl = (X3ChargedFrostShieldControl)typeof(X3FrostShieldWeapon)
                        .GetField("charge", instance)!.GetValue(child)!;
                    if (ctrl.Routine != 6 || ctrl.Phase != 12 || !ctrl.Alive)
                        throw new InvalidOperationException("Unexpected post-hit child");
                    if (trial >= 3)
                        typeof(X3ChargedFrostShieldControl).GetProperty("Routine")!.SetValue(ctrl, (byte)8);
                    Console.WriteLine($"% {trial} {frame} {ctrl.Routine} {ctrl.Phase} {ctrl.Timer} " +
                        $"{ctrl.ReflectionOrigin.X.Floor()} {ctrl.ReflectionOrigin.Y.Floor()}");
                }
            }
            else VisitReceiver(body);""")
    insert("                        else Activate(chip);", r"""                        else if (trial == 5 && t >= 5385 && chip is X3FrostFragment piece)
                        {
                            var saved = engine.Camera.LeftTop;
                            engine.Camera.LeftTop = (player.Origin.X.Floor() - 128, 128);
                            void ObserveFragmentPosition()
                            {
                                Console.WriteLine($"~ {trial} {t} {saved.X.Floor()} {engine.Camera.LeftTop.X.Floor()} " +
                                    $"{piece.NativeSlot.Address} {piece.Origin.X.RawValue >> 8} {piece.Origin.Y.RawValue >> 8} " +
                                    $"{piece.Velocity.X.RawValue >> 8} {piece.Velocity.Y.RawValue >> 8}");
                            }
                            if (t == 5451 && piece.NativeSlot.Address == 0x18B8) ObserveFragmentPosition();
                            Activate(chip);
                            if (t == 5385 || t == 5450) ObserveFragmentPosition();
                            engine.Camera.LeftTop = saved;
                        }
                        else Activate(chip);""")
    insert("        int countActive =", r"""        if (t >= 5031)
        {
            int fragmentCount = engine.Entities.OfType<X3FrostFragment>().Count(Pending);
            int impacts = engine.Entities.OfType<X3WeaponImpact>().Count(Pending);
            Console.WriteLine($"& {trial} {t} {fragmentCount} {impacts}");
        }
        int countActive =""")
    return program
