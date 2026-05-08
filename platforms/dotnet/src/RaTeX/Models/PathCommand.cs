using System.Text.Json.Serialization;
using RaTeX.Json;

namespace RaTeX;

/// <summary>
/// A path drawing command inside a <see cref="PathItem"/>.
/// Discriminated by the <c>"type"</c> JSON field.
/// </summary>
[JsonConverter(typeof(PathCommandConverter))]
public abstract class PathCommand { }

public sealed class MoveToCommand : PathCommand
{
    public double X { get; init; }
    public double Y { get; init; }
}

public sealed class LineToCommand : PathCommand
{
    public double X { get; init; }
    public double Y { get; init; }
}

public sealed class CubicToCommand : PathCommand
{
    public double X1 { get; init; }
    public double Y1 { get; init; }
    public double X2 { get; init; }
    public double Y2 { get; init; }
    public double X { get; init; }
    public double Y { get; init; }
}

public sealed class QuadToCommand : PathCommand
{
    public double X1 { get; init; }
    public double Y1 { get; init; }
    public double X { get; init; }
    public double Y { get; init; }
}

public sealed class CloseCommand : PathCommand { }
