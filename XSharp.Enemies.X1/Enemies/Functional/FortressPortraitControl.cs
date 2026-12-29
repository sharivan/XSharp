namespace XSharp.Enemies.X1;

internal sealed partial class IntroPortraitControl
{
    // $AF:D808, selectors two, six and seven.
    private static readonly Script Threat = new(0xD848, 0, (8, 4));
    private static readonly Script WoundedQuiet = new(0xD87D, 0, (10, 9), (10, 10));
    private static readonly Script WoundedTalking = new(0xD885, 0, (10, 9), (10, 11));
    private byte previousMouth;
    private bool quiet;
    private bool betweenSpeeches;

    // $87:ACD5..ADCC. The speaker on the left and the one on the right
    // can each fail allocation independently. Their lifetime follows
    // the cue byte, including values seen after the text task is gone.
    private bool AdvanceFortress(byte cue, byte mouth)
    {
        if (Phase == 0)
        {
            if (Speaker == IntroSpeaker.ArmorAlly ? cue == 3 : cue != 0)
            {
                previousMouth = mouth;
                Select(Speaker == IntroSpeaker.ArmorCaptor ? (byte)2 : (byte)1);
            }
            return true;
        }

        if (Speaker == IntroSpeaker.ArmorCaptor)
        {
            switch (Phase)
            {
                case 2:
                    // The last picture is still submitted on cue two.
                    if (cue == 2) Phase = 4;
                    break;
                case 4:
                    betweenSpeeches = cue != 6;
                    if (!betweenSpeeches) Select(6);
                    break;
                case 6:
                    if (cue == 7) return false;
                    break;
            }
            return true;
        }

        if (cue == (Speaker == IntroSpeaker.ArmorAlly ? 5 : 2))
            return false;
        if (Speaker == IntroSpeaker.WoundedAlly)
        {
            // A change between two nonzero hold values also restarts
            // the program. Both restarts consume one visit immediately.
            if (mouth != previousMouth)
            {
                quiet = previousMouth == 0;
                Select(1);
                previousMouth = mouth;
            }
            Tick();
        }
        else if (mouth == 0)
            Tick();
        else
            Select(1);
        return true;
    }
}
