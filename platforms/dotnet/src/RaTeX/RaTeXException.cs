namespace RaTeX;

/// <summary>Thrown when the native RaTeX engine fails to parse or lay out a LaTeX expression.</summary>
public sealed class RaTeXException : Exception
{
    public RaTeXException(string message) : base(message) { }
    public RaTeXException(string message, Exception inner) : base(message, inner) { }
}
