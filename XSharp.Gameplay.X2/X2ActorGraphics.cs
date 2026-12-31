namespace XSharp.Gameplay.X2;

/// <summary>
/// $00:DA22 reads the sheet/resource pair at $06:A34D and copies the
/// resident $7F:8200 and $7F:8300 entries into the newly admitted owner.
/// An owner keeps its page when slot one loads another set.
/// </summary>
internal readonly record struct X2ActorGraphics(byte Group, byte TilePage, byte Flags11)
{
    internal static X2ActorGraphics Resolve(ReadOnlySpan<byte> image, X2ObjectGraphicsLoader loader,
        byte stage, byte? initialCompletedSet, byte initialLastResource, byte id, byte group)
    {
        if (image.Length < 0x2B * 0x8000 || image.Length % 0x8000 != 0)
            throw new ArgumentException("Supply the headerless X2 image including bank 2A.", nameof(image));
        if (id is 0 or > 0x80)
            throw new ArgumentOutOfRangeException(nameof(id));
        int entry = 6 * 0x8000 + 0x234D + (id - 1) * 2;
        if (image[entry] != group)
            throw new InvalidDataException("Unexpected X2 actor sheet.");
        return ResolveResource(image, loader, stage, initialCompletedSet, initialLastResource, image[entry + 1], group);
    }

    // Small handlers such as $04:D889 address the loaded resource directly.
    internal static X2ActorGraphics ResolveResource(ReadOnlySpan<byte> image, X2ObjectGraphicsLoader loader,
        byte stage, byte? initialCompletedSet, byte initialLastResource, byte resource, byte group)
    {
        if (loader.Attributes(resource) != 0)
            return new(group, loader.TilePage(resource), loader.Attributes(resource));
        if (initialCompletedSet is byte loadSet)
        {
            var list = X2ObjectGraphicsMetadata.ReadLoadSet(image.Slice(0x2A * 0x8000, 0x8000), stage, loadSet);
            if (list.Length != 0 && list[^1].Resource == initialLastResource)
                for (int i = list.Length - 1; i >= 0; i--)
                {
                    var entryLoad = list[i];
                    if (entryLoad.Resource != resource) continue;
                    return new(group, (byte) (entryLoad.DestinationWord >> 4),
                        (byte) (0x20 | (entryLoad.DestinationWord >> 12) | (entryLoad.PalettePage >> 3)));
                }
        }
        throw new NotSupportedException("X2 actor startup requires resident object graphics metadata.");
    }

    // Actor motion supplies flips. Children with the same sheet inherit
    // their owner's OBJ page, palette and priority even when queued apart.
    internal X2Cx4SpriteRecord Pose(X2Cx4SpriteRecord sprite)
    {
        if (sprite.Group != Group)
            throw new ArgumentException("The pose needs its own sheet.", nameof(sprite));
        return sprite with { Flags = (byte)((sprite.Flags & 0xC0) | Flags11), TilePage = TilePage };
    }
}
