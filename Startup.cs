using System;
using System.Collections.Generic;
using System.Linq;

namespace reddeadredemption2helper2026;

public static class BuildInfo
{
public sealed record Score(string Name, int Points);

    public const string Version = "wrdn-8fc157";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IEnumerable<Score> Ranked()
        => TOPICS.Select((t, i) => new Score(t, i * 7 + 3));
}
