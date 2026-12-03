using System;
using System.Collections.Generic;
using System.Linq;

namespace reddeadredemption2helper2026;

public static class BuildInfo
{
    public const string Version = "wrdn-8fc157";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IReadOnlyList<string> Head()
        => TOPICS.Take(2).ToArray();
}
