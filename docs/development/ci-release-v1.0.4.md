# v1.0.4 release audio validation failure

The GitHub job [144587836989](https://github.com/sharivan/XSharp/actions/runs/47198898209/job/144587836989)
was inspected on2026-12-04 through its step summaries and full decoded log.
It checked out`70db41c08b771282bec1f065a973d69478baa915` for tag`v1.0.4`.
Both executable builds succeeded. Step9, **Verify and pack both builds**, failed
before archive creation with:

```text
Missing packaged audio manifest:
XSharpDemo/bin/Release/net9.0-windows7.0/Assets/Sounds/Native/X1/Music/manifest.json
```

The Demo intentionally sets`XSharpNativeAudioIncludeMusic=false`.
`build/NativeAudioAssets.targets` excludes/prunes all native Music folders,
while retaining the native SFX and metadata used by mixed player/armor profiles.
The embedded Penguin level declares`OST/X1/12 - Chill Penguin.mp3`.
The verifier incorrectly required all three native music manifests in both
applications, contradicting the host distribution policy.

The release package descriptors now state their native music policy explicitly:
Demo requires shared SFX metadata plus the declared Penguin OST, and rejects
unused native Music files. Sandbox retains the full X1/X2/X3 music-manifest
requirements. Executable/resource files, original-ROM exclusion, complete level
catalog copying and per-level hashes remain mandatory. Input/cache validation
still requires the full restored native audio because Sandbox consumes it.

The older`tools/Test-NativeAudioAssetCopy.ps1` fixture had the same obsolete
assumption and is updated to test distinct host music policies while checking
SFX copying and the engine's transitive-copy exclusion.

Validation:

- Eight new cases execute the actual PowerShell block extracted from the workflow
  on tiny fixture packages. Missing SFX/Penguin OST/Sandbox music, unused Demo
  music, original ROMs and changed level hashes are rejected. The historical
  tag's validator reproduces the remote failure on the same minimal fixture.
- Five existing MSBuild distribution cases still pass, including build/publish
  and pruning a previously populated output. Total:13 passing Python cases.
- The PowerShell copy test passes both hosts' Output/Publish targets and checks
  that native audio does not propagate from the engine library.
- The current real Debug Demo/Sandbox outputs pass the fixed workflow validation,
  including all41 Sandbox level hashes. Only the7z invocations are stubbed in
  these checks; no duplicate multi-gigabyte archives are generated.

```powershell
python -m unittest tools.tests.test_release_package_policy tools.tests.test_native_audio_distribution -v
pwsh -NoProfile -File tools/Test-NativeAudioAssetCopy.ps1
```

This is a locally validated workflow repair. No remote workflow was re-run,
no release was published and no tag was moved. The failed historical run is
not a green CI result. Publishing the workflow change and starting a run that
uses the corrected definition is a separate authorized remote action.
