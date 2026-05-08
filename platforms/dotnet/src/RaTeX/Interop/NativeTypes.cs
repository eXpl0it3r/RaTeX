using System.Runtime.InteropServices;

namespace RaTeX.Interop;

/// <summary>
/// Blittable mirror of <c>RatexColor</c> from ratex.h.
/// All channels are normalized floats in [0, 1].
/// </summary>
[StructLayout(LayoutKind.Sequential)]
internal struct RatexColor
{
    public float R;
    public float G;
    public float B;
    public float A;
}

/// <summary>
/// Blittable mirror of <c>RatexOptions</c> from ratex.h.
/// Always set <see cref="StructSize"/> to <c>sizeof(RatexOptions)</c> before passing to native.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
internal struct RatexOptions
{
    /// <summary>Must equal sizeof(RatexOptions). Used by Rust for forward-compatibility checking.</summary>
    public nuint StructSize;

    /// <summary>0 = inline ($...$), 1 = display block ($$...$$).</summary>
    public int DisplayMode;

    /// <summary>Pointer to a <see cref="RatexColor"/>, or <see cref="IntPtr.Zero"/> for default black.</summary>
    public IntPtr Color;
}

/// <summary>
/// Blittable mirror of <c>RatexResult</c> from ratex.h.
/// On success <see cref="ErrorCode"/> is 0 and <see cref="Data"/> points to a heap-allocated UTF-8 JSON string;
/// free it with <c>ratex_free_display_list</c>. On error <see cref="Data"/> is <see cref="IntPtr.Zero"/>.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
internal struct RatexResult
{
    public IntPtr Data;
    public int ErrorCode;
}
