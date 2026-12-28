using XSharp.Engine.Collision;
using Body = XSharp.Bosses.X2.MorphMothControl;
using Contact = XSharp.Bosses.X2.MorphMothControl.Contact;

namespace XSharp.Bosses.X2;

/// <summary>Flat foreground probes and local roof edits for both X2 Morph Moth rooms.</summary>
public static class MorphMothTerrain
{
    // $08:CD5E receives the moved slot. Inputs carries only this service's results.
    public static Body.Inputs Resolve(Body body, Func<int, int, CollisionData> materialAt)
    {
        var box = MorphMothContact.CollisionBox(body.Adult, body.Shape, body.Right);
        var hit = X2FlatTerrain.Resolve(body.X, body.Y, body.X - body.Horizontal, body.Y + body.Upward,
            body.Upward, box.Center.X.Floor(), box.Center.Y.Floor(), box.Width.Floor() / 2,
            box.Height.Floor() / 2, body.Adult ? 8 : 4, materialAt, body.Flight);
        Contact contacts = Contact.None;
        if (hit.Wall)
            contacts |= body.Horizontal < 0 ? Contact.Left : Contact.Right;
        if (hit.Floor)
            contacts |= Contact.Ground;
        if (hit.Ceiling)
            contacts |= Contact.Ceiling;

        // $29:8A90 probes the raw material 48 pixels below the corrected origin
        // only on a sweep wall impact. $08:CB5C does not mask the high two bits.
        return new Body.Inputs
        {
            Contacts = contacts,
            CorrectedX = hit.Wall ? hit.X256 : null,
            CorrectedY = hit.Floor || hit.Ceiling ? hit.Y256 : null,
            TileBelow = hit.Wall && body.State == Body.Phase.Sweep
                ? (byte)materialAt(hit.X256 >> 8, (hit.Y256 >> 8) + 48) : (byte)0
        };
    }

    /// <summary>Apply one of eight $03:B16C updates. The callback takes world
    /// pixel X, Y and a foreground map ID. Writes must be local to this room.</summary>
    public static void OpenRoofPair(bool rematch, int step, Action<int, int, int> setMap,
        Action<int, int>? explode = null)
    {
        if ((uint)step >= 8)
            throw new ArgumentOutOfRangeException(nameof(step));
        // $06:D380 carries the sample points. $06:D360 selects $04:DE24
        // commands, each replacing two vertically adjacent foreground maps.
        int center = rematch ? 0x480 : 0x1480;
        int y = rematch ? 0x508 : 0x708;
        int distance = 8 + step * 16;
        var (leftTop, leftBottom, rightTop, rightBottom) = (rematch, step) switch
        {
            (false, 0) => (0x049, 0x049, 0, 0),
            (false, 1) => (0x048, 0x048, 0, 0),
            (false, 7) => (0x285, 0x2AF, 0x161, 0x162),
            (true, 7) => (0x10D, 0x10E, 0x0EF, 0x10F),
            _ => (0, 0, 0, 0)
        };
        setMap(center - distance, y, leftTop);
        setMap(center - distance, y + 16, leftBottom);
        explode?.Invoke(center - distance, y + 16);
        setMap(center + distance, y, rightTop);
        setMap(center + distance, y + 16, rightBottom);
        explode?.Invoke(center + distance, y + 16);
    }
}
