# Bosspider milestone

The engine now has Bosspider battle states and the Petitpider subordinate. The existing X1 object event `0x63` constructs the boss, and the existing boss-door flow starts it. The boss uses its embedded sprite sheet, a separate eye overlay, connections between four lanes, three health-dependent travel speeds, a vulnerability interval, retreat, subordinate spawning and the existing defeat sequence.

Run the tests with a .NET SDK that supports `net9.0`.

```powershell
dotnet test XSharp.Tests/XSharp.Tests.csproj
```

Three additional source checks run when `XSHARP_TEST_ROM_X1` points to a user-supplied headerless Mega Man X USA ROM. These check SHA-1 `449A00631208FBCC8D58209E66D0D488674B7FB1` before interpreting any offsets.

```powershell
$env:XSHARP_TEST_ROM_X1 = 'C:\path\to\Megaman X (USA).sfc'
dotnet test XSharp.Tests/XSharp.Tests.csproj
```

The source checks compare the engine values against the original lane table at `$86:D65C`, Petitpider launch tuples at `$86:D664`, connection rows at `$86:D692`, speed table at `$86:D6A2` and collision boxes at `$86:D652`, `$86:D657` and `$86:C3D7`. The local USA disassembly was used to inspect Bosspider `$82:DB76..E282` and Petitpider `$88:8162..82C3`. FredYeye's public disassembly targets Rockman X Japan, which has different table addresses.

The deterministic tests exercise the actual movement state callbacks through 3,072 generated descents and verify connection-following, arrival, the 24-frame vulnerability boundary, retreat and per-attack speed latching. They also cover selection branches, launch parameters, gravity and landing.

Full game parity remains open. In particular, connection artwork is currently drawn by the engine and crossings use planned coordinates instead of the original collision-marker probing. Intro movement and timing, animation frame durations, eye alignment, allocation pressure, RNG consumption, synchronized save/load and the original screen-wide defeat effect still need original-runtime frame traces and game execution. Other pending X1/X2/X3 bosses remain outside this milestone.
