using System.Text.Json.Serialization;
using RaTeX;

namespace RaTeX.Json;

/// <summary>
/// System.Text.Json source-generation context for all RaTeX model types.
/// Using source generation instead of reflection makes deserialization AOT-safe on .NET 7+
/// and avoids startup reflection costs on all platforms.
/// </summary>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[JsonSerializable(typeof(DisplayListJson))]
[JsonSerializable(typeof(DisplayItem))]
[JsonSerializable(typeof(GlyphPathItem))]
[JsonSerializable(typeof(LineItem))]
[JsonSerializable(typeof(RectItem))]
[JsonSerializable(typeof(PathItem))]
[JsonSerializable(typeof(PathCommand))]
[JsonSerializable(typeof(MoveToCommand))]
[JsonSerializable(typeof(LineToCommand))]
[JsonSerializable(typeof(CubicToCommand))]
[JsonSerializable(typeof(QuadToCommand))]
[JsonSerializable(typeof(CloseCommand))]
[JsonSerializable(typeof(RaTeXColor))]
[JsonSerializable(typeof(DisplayItem?[]))]
[JsonSerializable(typeof(PathCommand?[]))]
internal partial class DisplayListContext : JsonSerializerContext { }
