using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using RaTeX.Interop;
using RaTeX.Json;

namespace RaTeX;

/// <summary>
/// Entry point for RaTeX rendering.
/// Wraps the <c>ratex_ffi</c> native library via P/Invoke and returns a platform-agnostic
/// <see cref="DisplayList"/> that callers can render to any canvas.
/// </summary>
/// <example>
/// <code>
/// var displayList = RaTeXEngine.ParseAndLayout(@"\frac{-b \pm \sqrt{b^2-4ac}}{2a}");
/// foreach (var item in displayList.Items)
/// {
///     if (item is GlyphPathItem glyph)
///         DrawGlyph(glyph.Font, glyph.CharCode, glyph.X * fontSize, glyph.Y * fontSize);
/// }
/// </code>
/// </example>
public static class RaTeXEngine
{
    static RaTeXEngine() => NativeLibraryLoader.EnsureRegistered();

    /// <summary>
    /// Parse <paramref name="latex"/> and compute its display list.
    /// </summary>
    /// <param name="latex">LaTeX expression (without surrounding <c>$</c> delimiters).</param>
    /// <param name="options">Rendering options. Defaults to display mode with black ink.</param>
    /// <returns>A <see cref="DisplayList"/> with geometry in em units.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="latex"/> is <see langword="null"/>.</exception>
    /// <exception cref="RaTeXException">The expression could not be parsed or laid out.</exception>
    public static DisplayList ParseAndLayout(string latex, RaTeXOptions? options = null)
    {
        if (latex is null) throw new ArgumentNullException(nameof(latex));

        options ??= RaTeXOptions.Default;

        RatexResult result;
        unsafe
        {
            var nativeColor = options.Color.HasValue
                ? new RatexColor { R = options.Color.Value.R, G = options.Color.Value.G,
                                   B = options.Color.Value.B, A = options.Color.Value.A }
                : new RatexColor { R = 0f, G = 0f, B = 0f, A = 1f };

            var opts = new RatexOptions
            {
                StructSize = (nuint)sizeof(RatexOptions),
                DisplayMode = options.DisplayMode ? 1 : 0,
                Color = (IntPtr)(&nativeColor),
            };

            result = NativeMethods.ratex_parse_and_layout(latex, in opts);
        }

        if (result.ErrorCode != 0)
        {
            var errPtr = NativeMethods.ratex_get_last_error();
            var errMsg = PtrToStringUtf8(errPtr) ?? "unknown error";
            throw new RaTeXException(errMsg);
        }

        try
        {
            var json = PtrToStringUtf8(result.Data)
                ?? throw new RaTeXException("native engine returned null display list");

            var raw = JsonSerializer.Deserialize(json, DisplayListContext.Default.DisplayListJson)
                ?? throw new RaTeXException("failed to deserialize display list");

            return new DisplayList
            {
                Version = raw.Version,
                Width   = raw.Width,
                Height  = raw.Height,
                Depth   = raw.Depth,
                Items   = FilterNulls(raw.Items),
            };
        }
        finally
        {
            NativeMethods.ratex_free_display_list(result.Data);
        }
    }

    private static DisplayItem[] FilterNulls(DisplayItem?[] items)
    {
        int count = 0;
        foreach (var item in items)
            if (item is not null) count++;

        if (count == items.Length)
            return items!;

        var result = new DisplayItem[count];
        int i = 0;
        foreach (var item in items)
            if (item is not null) result[i++] = item;
        return result;
    }

    private static string? PtrToStringUtf8(IntPtr ptr)
    {
        if (ptr == IntPtr.Zero) return null;

#if NET5_0_OR_GREATER
        return Marshal.PtrToStringUTF8(ptr);
#else
        // netstandard2.0: walk to find the null terminator, then decode as UTF-8.
        int length = 0;
        while (Marshal.ReadByte(ptr, length) != 0) length++;
        if (length == 0) return "";
        var bytes = new byte[length];
        Marshal.Copy(ptr, bytes, 0, length);
        return Encoding.UTF8.GetString(bytes);
#endif
    }
}
