# X2 stage presentation on an admitted task

The first visible beam used to appear at Neons 193. The indexed draws
went straight to the final blit even though the native stage was still
preparing that command. X2 uploads the pending OAM and scroll before
preparing the next command. The independent OAM and view reconstruction
in `X2AirborneSearchTests.Presentation` checks this ordering.

The [interrupt observations](p01-moth-interrupt.md) distinguish a new
upload from a task that resumes after the interrupt. At 484 the processor
returned to $00:DD18. At 491 it returned to $00:817E. Both times $09CE
was already set, and $00:812B cleared the post without a fresh admission.
The native OAM, VRAM, CGRAM and RGB24 bytes all repeat from 483 to 484
and from 490 to 491. OAM, VRAM and RGB24 change on both following posts.

For an X2 stage with a live admission counter the renderer keeps one
additional target. It shows the previous submission when the counter
advances, with byte wrap. A held task or a repaint keeps the same
displayed target. A skipped draw, missing counter or different owner
breaks the chain. The first draw then shows the current stage directly.
Pause, restore, level unload, playback stop and device disposal release
the extra texture. The ordinary stage texture stays with the renderer.

The software raster reads the texture passed to the final brightness or
ordinary draw call. It checks the high-level engine's actual stage output
at 256 × 224 without a Windows device, driver scaling or desktop overlays.
The observer never moves a reference image to a different input. The
short checks render one predecessor to prepare the engine's next upload.

| Run | Exact same-display RGB24 images | First residual |
| --- | ---: | --- |
| Begin with Neons | 548 of 917 | 252, 356 pixels in x 114–143, y 157–196 |
| Begin with Burner | 204 of 797 | 190, missing weapon meter |

The regression covers Neons 1–251 and 483–484 plus Burner 1–189 and
380–394. On Neons the 21,926 differing pixels at each of 483 and 484
fell to zero. At 485, 325 pixels remain in x 139–167, y 81–104. At 491
the correct repeat still differs in 386 pixels from the reference.
Slope Jumps 1–568 and Gator Capsule 1–512 retained all prior engine
hashes. These are stability controls. The complete movies remain open.
