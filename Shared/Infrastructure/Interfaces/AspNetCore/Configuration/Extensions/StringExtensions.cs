using System.Text.RegularExpressions;

namespace eb12258u20241d958.API.Shared.Infrastructure.Interfaces.AspNetCore.Configuration.Extensions;

/// <summary>String extensions used for REST route naming.</summary>
/// <remarks>Kevin Lopez</remarks>
public static partial class StringExtensions
{
    public static string ToKebabCase(this string text)
    {
        if (string.IsNullOrEmpty(text))
            return text;
        return KebabCaseRegex().Replace(text, "-$1")
            .Trim()
            .ToLower();
    }

    [GeneratedRegex("(?<!^)([A-Z][a-z]|(?<=[a-z])[A-Z])", RegexOptions.Compiled)]
    private static partial Regex KebabCaseRegex();
}
