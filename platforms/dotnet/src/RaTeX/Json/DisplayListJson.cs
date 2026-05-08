using System.Text.Json.Serialization;
using RaTeX;

namespace RaTeX.Json;

/// <summary>
/// Internal JSON-shaped model for <see cref="DisplayList"/>.
/// Uses nullable item arrays so unknown future variants (which the converter returns as null)
/// are tolerated without deserialization errors; <see cref="RaTeXEngine"/> filters them before
/// returning the public <see cref="DisplayList"/>.
/// </summary>
internal sealed class DisplayListJson
{
    public int Version { get; init; }
    public double Width { get; init; }
    public double Height { get; init; }
    public double Depth { get; init; }
    public DisplayItem?[] Items { get; init; } = [];
}
