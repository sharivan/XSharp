using XSharp.LevelEditing;

namespace XSharp.Editor;

internal static class EditorNativeKeyValues
{
    internal static List<EntityKeyValueDefinition> For(Type actor)
    {
        var values = new List<EntityKeyValueDefinition>();
        void Flag(string name, int mask, string description) => values.Add(new()
        {
            Name = name,
            Type = "bool",
            Mask = mask,
            Nonzero = true,
            Description = description
        });
        void Choice(string name, int mask, string description, params string[] choices) => values.Add(new()
        {
            Name = name,
            Mask = mask,
            Nonzero = choices.Length == 2 && mask != 1,
            Description = description,
            Choices = choices.Select((label, i) => (label, i)).ToDictionary(p => p.label, p => p.i)
        });
        // Source-reviewed masks: see docs/editor-native-keyvalues.md. No inferred generic subtype field.
        if (actor.Name is "DodgeBlaster" or "Scriver" or "BariteLaser" or "GasPipe" or "Morgun" or "PararoidR5" or "PararoidV1" or "Crusher")
            Choice("facing", 0x40, "Initial horizontal facing.", "Left", "Right");
        if (actor.Name == "Tombot")
        {
            Choice("facing", 1, "Preset horizontal facing. Immediate takeoff can also face right toward X.", "Left", "Right");
            Flag("immediate_takeoff", 16, "Skip the initial 16-update lift, as when released by an igloo.");
        }
        if (actor.Name == "Scriver")
            Choice("behavior", 0x0F, "X2 native initialization selects jumping for zero and proximity drilling for nonzero.", "Jumping", "Proximity drilling");
        if (actor.Name == "ArmorSoldier")
            Flag("starts_armored", 0x80, "Start inside the enemy Ride Armor instead of as an exposed pilot.");
        if (actor.Name is "GasPipe" or "Trapper")
            Flag("upside_down", 0x80, "Use the inverted mounting orientation.");
        if (actor.Name == "Escanail")
            Choice("facing", 0xF0, "Initial facing and movement reversal.", "Left", "Right");
        if (actor.Name == "Refleczer")
        {
            Choice("facing", 1, "Initial horizontal facing.", "Left", "Right");
            Flag("upside_down", 2, "Ceiling mounting.");
        }
        if (actor.Name == "NotorBanger")
            Flag("jump_after_burst", 1, "After its firing burst, enter the original jumping phase.");
        if (actor.Name == "Trapper")
            values.Add(new()
            {
                Name = "attack_range",
                Mask = 0x7F,
                Choices = new()
                {
                    ["128 pixels"] = 0,
                    ["96 pixels"] = 1,
                    ["64 pixels"] = 2
                },
                Description = "Original charge detection range."
            });
        if (actor.Name == "SeaAttacker")
            Flag("extended_rise", 255, "Use the alternate native rise table. Spawned groups then contain two fish instead of three.");
        if (actor.Name == "MetalWing")
            Flag("immediate_flight", 128, "Use the one-tick cruise wait instead of the original randomized wait.");
        if (actor.Name == "BallDeVoux")
            Flag("starts_grounded", 128, "Start in the rolling terrain-following mode instead of the airborne mode.");
        if (actor.Name is "BattonBone" or "BattonM501")
            Flag("vertical_escape_limit", 128, "Escape when vertical distance from home reaches 192 pixels, in addition to the horizontal limit.");
        if (actor.Name == "RayField")
        {
            values.Add(new()
            {
                Name = "beam_pattern",
                Mask = 14,
                Shift = 1,
                Choices = new()
                {
                    ["Pattern A"] = 0,
                    ["Pattern B"] = 1,
                    ["Pattern C"] = 2,
                    ["Pattern D"] = 3,
                    ["Alternating"] = 4
                },
                Description = "Native beam selector; only the original five supported patterns are offered."
            });
            Flag("delayed_charge", 16, "Use a 20-frame initial/rearm wait instead of one frame.");
        }
        if (actor.Name == "BariteLaser")
        {
            Flag("carrier_mounted", 128, "Use the attached carrier's vertical position and firing cycle.");
            Flag("stationary_firing_cycle", 1, "After attachment, skip repositioning and wait 60 frames before firing.");
        }
        if (actor.Name == "Helit")
            Flag("descending_missiles", 128, "Missiles descend to the player's height before beginning horizontal flight. The body forwards this flag to its missiles.");
        if (actor.Name == "LiftPlatform")
            values.Add(new()
            {
                Name = "route",
                Mask = 255,
                Choices = new()
                {
                    ["Down, up"] = 0,
                    ["Right, left"] = 1,
                    ["Left, right"] = 2,
                    ["Down, left, up, right"] = 3,
                    ["Up, down"] = 4
                },
                Description = "Original movement route, in traversal order."
            });
        return values;
    }
}
