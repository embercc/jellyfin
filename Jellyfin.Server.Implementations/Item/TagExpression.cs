using System;
using System.Collections.Generic;
using System.Linq;

namespace Jellyfin.Server.Implementations.Item;

/// <summary>
/// Parses tag expressions that use <c>&amp;&amp;</c> and <c>||</c>, with <c>&amp;&amp;</c> taking precedence.
/// </summary>
internal static class TagExpression
{
    /// <summary>
    /// Splits an expression into OR groups of AND tags.
    /// </summary>
    /// <param name="expression">The raw expression, for example <c>#漫威&amp;&amp;#复仇者联盟</c>.</param>
    /// <returns>The parsed groups. Empty when the expression has no tags.</returns>
    public static IReadOnlyList<IReadOnlyList<string>> Parse(string? expression)
    {
        if (string.IsNullOrWhiteSpace(expression))
        {
            return [];
        }

        var groups = new List<IReadOnlyList<string>>();
        foreach (var orPart in expression.Split("||", StringSplitOptions.None))
        {
            var tags = orPart
                .Split("&&", StringSplitOptions.None)
                .Select(tag => tag.Trim())
                .Where(tag => tag.Length > 0)
                .ToArray();

            if (tags.Length > 0)
            {
                groups.Add(tags);
            }
        }

        return groups;
    }
}
