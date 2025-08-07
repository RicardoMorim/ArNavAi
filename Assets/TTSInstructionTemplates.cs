using System.Collections.Generic;

public class TTSInstructionTemplates
{
    // Movement templates - {0} = direction, {1} = connection description
    public static string[] MovementTemplates = new string[]
    {
        "Head {0} {1}",
        "Go {0} {1}",
        "Continue {0} {1}",
        "Walk {0} {1}",
        "Proceed {0} {1}",
        "Make your way {0} {1}",
    };

    // Connector phrases to link movement with destination
    public static string[] ConnectorPhrases = new string[]
    {
        "to reach",
        "to get to",
        "until you reach",
        "and you'll find",
        "to arrive at",
        "towards",
    };

    // Destination templates - {0} = destination name, {1} = destination description
    public static string[] DestinationTemplates = new string[]
    {
        "{0}, {1}",
        "{0} - {1}",
        "the {0}, {1}",
        "{0}. Look for {1}",
        "{0}, which is {1}",
    };

    // Direction words for different angle ranges
    public static Dictionary<string, string[]> DirectionVariations = new Dictionary<
        string,
        string[]
    >
    {
        ["straight"] = new[] { "straight ahead", "forward", "directly ahead", "straight" },
        ["slight_right"] = new[]
        {
            "slightly to your right",
            "a bit to the right",
            "just right of center",
        },
        ["right"] = new[] { "to your right", "right", "sharply right", "turning right" },
        ["back_right"] = new[] { "back and to the right", "behind you to the right", "back right" },
        ["back"] = new[] { "behind you", "back the way you came", "turn around", "backward" },
        ["back_left"] = new[] { "back and to the left", "behind you to the left", "back left" },
        ["left"] = new[] { "to your left", "left", "sharply left", "turning left" },
        ["slight_left"] = new[]
        {
            "slightly to your left",
            "a bit to the left",
            "just left of center",
        },
        ["up"] = new[] { "upstairs", "up", "up to the next floor", "up the stairs" },
        ["down"] = new[] { "downstairs", "down", "down to the lower floor", "down the stairs" },
    };
}
