using System.Globalization;
using System.Text;

namespace Sice.Domain.ValueObjects;

/// <summary>
/// Normalizes Spanish names for search indexes and file-system-safe folder names.
/// Deterministic and culture-independent so results are stable across machines.
/// </summary>
public static class NameNormalizer
{
    /// <summary>
    /// Produces an accent-free, upper-cased, single-spaced token usable for
    /// case/diacritic-insensitive search (e.g. "José Ángel" → "JOSE ANGEL").
    /// </summary>
    public static string ToSearchText(params string?[] parts)
    {
        var joined = string.Join(' ', parts.Where(p => !string.IsNullOrWhiteSpace(p)));
        var stripped = StripDiacritics(joined);
        var upper = stripped.ToUpperInvariant();
        return CollapseWhitespace(upper);
    }

    /// <summary>
    /// Removes diacritics using Unicode decomposition, preserving base letters.
    /// The letter "ñ" is preserved as "N" only in <see cref="ToSearchText"/>-style
    /// contexts; here we keep it as "N" to keep folder names ASCII-safe.
    /// </summary>
    public static string StripDiacritics(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        var normalized = value.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(normalized.Length);
        foreach (var ch in normalized)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(ch);
            if (category != UnicodeCategory.NonSpacingMark)
            {
                sb.Append(ch);
            }
        }

        return sb.ToString().Normalize(NormalizationForm.FormC);
    }

    public static string CollapseWhitespace(string value)
    {
        var sb = new StringBuilder(value.Length);
        var previousWasSpace = false;
        foreach (var ch in value.Trim())
        {
            var isSpace = char.IsWhiteSpace(ch);
            if (isSpace)
            {
                if (!previousWasSpace)
                {
                    sb.Append(' ');
                }
            }
            else
            {
                sb.Append(ch);
            }

            previousWasSpace = isSpace;
        }

        return sb.ToString();
    }
}
