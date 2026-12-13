using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Jellyfin.Plugin.AchievementBadges.Helpers;

internal static class UiLocalizer
{
    private static readonly ConcurrentDictionary<string, Dictionary<string, string>> Bundles = new();
    private static readonly Regex LabelToken = new(
        @"\{\{label:([a-z0-9._]+)\|([^{}]*)\}\}", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    internal static string Text(string? language, string key, string fallback)
    {
        var lang = BadgeLocalizer.NormalizeLang(language);
        var bundle = Bundles.GetOrAdd(lang, static code =>
        {
            var json = ResourceReader.ReadEmbeddedText(
                $"Jellyfin.Plugin.AchievementBadges.Pages.translations.{code}.json");
            return json is null
                ? new Dictionary<string, string>()
                : JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? new();
        });
        return bundle.TryGetValue(key, out var value) ? value : fallback;
    }

    internal static string TranslateLabels(string template, string language)
    {
        return LabelToken.Replace(template, match => WebUtility.HtmlEncode(
            Text(language, match.Groups[1].Value, match.Groups[2].Value)));
    }
}
