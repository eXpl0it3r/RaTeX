using System.Text.Json;
using System.Text.Json.Serialization;
#if NET7_0_OR_GREATER
using System.Text.Json.Serialization.Metadata;
#endif

namespace RaTeX.Json;

#pragma warning disable CS8619 // nullability of reference types in return type

/// <summary>
/// Custom converter for <see cref="DisplayItem"/> that dispatches on the <c>"type"</c> discriminator field.
/// Unknown variants return <see langword="null"/> per the DisplayList protocol's forward-compatibility rules.
/// </summary>
internal sealed class DisplayItemConverter : JsonConverter<DisplayItem?>
{
    public static readonly DisplayItemConverter Instance = new();

    public override DisplayItem? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;

        if (!root.TryGetProperty("type", out var typeProp))
            return null;

        return typeProp.GetString() switch
        {
            "GlyphPath" => JsonElementExtensions.Deserialize<GlyphPathItem>(root, options),
            "Line"      => JsonElementExtensions.Deserialize<LineItem>(root, options),
            "Rect"      => JsonElementExtensions.Deserialize<RectItem>(root, options),
            "Path"      => JsonElementExtensions.Deserialize<PathItem>(root, options),
            _           => null, // ignore unknown variants for forward compatibility
        };
    }

    public override void Write(Utf8JsonWriter writer, DisplayItem? value, JsonSerializerOptions options)
        => throw new NotSupportedException("DisplayItem serialization is not supported.");
}

/// <summary>
/// Custom converter for <see cref="PathCommand"/> that dispatches on the <c>"type"</c> discriminator field.
/// </summary>
internal sealed class PathCommandConverter : JsonConverter<PathCommand?>
{
    public static readonly PathCommandConverter Instance = new();

    public override PathCommand? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;

        if (!root.TryGetProperty("type", out var typeProp))
            return null;

        return typeProp.GetString() switch
        {
            "MoveTo"  => JsonElementExtensions.Deserialize<MoveToCommand>(root, options),
            "LineTo"  => JsonElementExtensions.Deserialize<LineToCommand>(root, options),
            "CubicTo" => JsonElementExtensions.Deserialize<CubicToCommand>(root, options),
            "QuadTo"  => JsonElementExtensions.Deserialize<QuadToCommand>(root, options),
            "Close"   => JsonElementExtensions.Deserialize<CloseCommand>(root, options),
            _         => null,
        };
    }

    public override void Write(Utf8JsonWriter writer, PathCommand? value, JsonSerializerOptions options)
        => throw new NotSupportedException("PathCommand serialization is not supported.");
}

// Shared deserialization helper: uses the AOT-safe JsonTypeInfo<T> overload on net7+,
// falls back to the reflection-based overload on netstandard2.0 (AOT not a concern there).
file static class JsonElementExtensions
{
#if NET7_0_OR_GREATER
    [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("Trimming", "IL2026")]
    [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("AOT", "IL3050")]
#endif
    internal static T? Deserialize<T>(JsonElement element, JsonSerializerOptions options)
    {
#if NET7_0_OR_GREATER
        // Retrieve the pre-generated JsonTypeInfo<T> from the source-gen context baked into options.
        // When the caller used DisplayListContext.Default.Options, this path is fully AOT-safe.
        if (options.TryGetTypeInfo(typeof(T), out var info))
            return element.Deserialize((JsonTypeInfo<T>)info);
#endif
        return element.Deserialize<T>(options);
    }
}
