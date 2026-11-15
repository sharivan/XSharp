# Synthetic audio fixtures

No game audio is included. Python generated 16,020 stereo PCM16 frames at
32,040 Hz: left=int(10000*sin(i*0.13)), right=int(9000*cos(i*0.07)).
FFmpeg 9.0.2 encoded FLAC and LAME VBR quality-2 MP3 (44,100 Hz). The MP3
reference is FFmpeg decoded float32 PCM for gapless alignment/tolerance checks.
These tiny original synthetic signals exercise the runtime without a ROM,
extractor, encoder executable, graphics device or audio device.
