using System.Text.Json.Serialization;

namespace RaTeX;

/// <summary>
/// RGBA color with each channel normalized to [0, 1].
/// Matches the <c>RatexColor</c> struct in the C ABI and the JSON protocol.
/// </summary>
public readonly struct RaTeXColor : IEquatable<RaTeXColor>
{
    public float R { get; }
    public float G { get; }
    public float B { get; }
    public float A { get; }

    public static readonly RaTeXColor Black = new(0f, 0f, 0f, 1f);
    public static readonly RaTeXColor White = new(1f, 1f, 1f, 1f);

    /// <summary>
    /// Primary constructor. Also used by System.Text.Json for deserialization
    /// (parameter names match JSON keys under the snake_case naming policy).
    /// </summary>
    [JsonConstructor]
    public RaTeXColor(float r, float g, float b, float a = 1f)
    {
        R = r; G = g; B = b; A = a;
    }

    public bool Equals(RaTeXColor other) => R == other.R && G == other.G && B == other.B && A == other.A;
    public override bool Equals(object? obj) => obj is RaTeXColor c && Equals(c);
    public override int GetHashCode()
    {
        unchecked
        {
            int h = 17;
            h = h * 31 + R.GetHashCode();
            h = h * 31 + G.GetHashCode();
            h = h * 31 + B.GetHashCode();
            h = h * 31 + A.GetHashCode();
            return h;
        }
    }
    public static bool operator ==(RaTeXColor left, RaTeXColor right) => left.Equals(right);
    public static bool operator !=(RaTeXColor left, RaTeXColor right) => !left.Equals(right);
    public override string ToString() => $"rgba({R:F3}, {G:F3}, {B:F3}, {A:F3})";
}
