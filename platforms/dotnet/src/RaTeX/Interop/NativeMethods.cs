using System.Runtime.InteropServices;

namespace RaTeX.Interop;

internal static partial class NativeMethods
{
    internal const string LibName = "ratex_ffi";

#if NET7_0_OR_GREATER
    // Source-generated P/Invoke — marshaling code emitted at compile time, AOT-safe.

    /// <summary>Parse a LaTeX string and return a heap-allocated JSON DisplayList.</summary>
    [LibraryImport(LibName, StringMarshalling = StringMarshalling.Utf8)]
    internal static partial RatexResult ratex_parse_and_layout(string latex, in RatexOptions opts);

    /// <summary>Free the JSON string returned by <see cref="ratex_parse_and_layout"/>. NULL is a no-op.</summary>
    [LibraryImport(LibName)]
    internal static partial void ratex_free_display_list(IntPtr json);

    /// <summary>
    /// Return a pointer to the last error message on this thread.
    /// The pointer is valid until the next call to <see cref="ratex_parse_and_layout"/> on this thread.
    /// Do NOT free the returned pointer.
    /// </summary>
    [LibraryImport(LibName)]
    internal static partial IntPtr ratex_get_last_error();
#else
    // Classic P/Invoke for netstandard2.0 consumers (Unity, .NET Framework, Xamarin).

    [DllImport(LibName, CharSet = CharSet.Ansi, ExactSpelling = true)]
    internal static extern RatexResult ratex_parse_and_layout(string latex, in RatexOptions opts);

    [DllImport(LibName, ExactSpelling = true)]
    internal static extern void ratex_free_display_list(IntPtr json);

    [DllImport(LibName, ExactSpelling = true)]
    internal static extern IntPtr ratex_get_last_error();
#endif
}
