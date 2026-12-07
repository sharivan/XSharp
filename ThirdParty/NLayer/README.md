# Pinned NLayer decoder with a reservoir wrap correction

This is the source used by NLayer 3.0.0, pinned to upstream commit
`046c7ce422970f8f0f0bc205d6c6341bcb7debf1`. `UPSTREAM.json` records the
original Git blob SHA-1 for each imported file. This is a source subset, not
a Git checkout or generated audio collection. The upstream MIT license is
retained and copied to `ThirdPartyLicenses/NLayer.txt` in application outputs.
Imported C# files have mechanically normalized line endings/trailing whitespace;
the recorded blob identities refer to the upstream bytes before normalization.

The only decoder modification is in `Decoder/BitReservoir.cs`: initialization
is tracked independently from the write cursor. Upstream uses `-1` both for
an empty/reset buffer and a cursor that has wrapped at 8192 bytes. On an exact
wrap, the following MPEG Layer III frame can incorrectly lose its reference
to earlier main data, return no samples, or consume stale bytes. A newly
extracted long X1 MP3 lost one 1152-sample frame this way and failed the
engine's existing gapless length validation.

The patch adds `_hasData`, sets it after filling the reservoir, and clears it
in `Reset`. It preserves MPEG timing, encoder delay/padding handling, PCM16
cache layout and public assembly identity. No missing samples are padded and
no manifest validation is bypassed.

`XSharp.Audio.Tests/Mp3ReservoirRegressionTests.cs` exercises the exact circular
wrap with and without a previous-frame overlap, plus a seek/reset case.
`NativeCollectionTests` additionally validates real extracted MP3 length and
loop-boundary reads when the external fixture manifest is supplied. See
`docs/development/regression-testing.md` for fixture preparation and execution.

When updating the dependency, compare this patch against upstream, rerun both
synthetic and real-file regressions, and update the pinned provenance. Avoid
shipping a second NuGet copy of NLayer alongside this project reference.
