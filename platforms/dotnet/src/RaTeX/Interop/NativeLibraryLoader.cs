using System.Runtime.InteropServices;

namespace RaTeX.Interop;

internal static class NativeLibraryLoader
{
    private static bool _registered;

    internal static void EnsureRegistered()
    {
        if (_registered) return;
        _registered = true;

#if NET5_0_OR_GREATER
        NativeLibrary.SetDllImportResolver(
            typeof(NativeLibraryLoader).Assembly,
            static (libraryName, assembly, searchPath) =>
            {
                if (libraryName != NativeMethods.LibName)
                    return IntPtr.Zero;

                // Try the default probing paths first (handles runtimes/{rid}/native/ from NuGet).
                if (NativeLibrary.TryLoad(libraryName, assembly, searchPath, out var handle))
                    return handle;

                // Fallback: probe adjacent to the assembly (useful for single-file publish
                // scenarios where the native binary is extracted to a temp directory).
                var baseDir = System.AppContext.BaseDirectory;
                if (!string.IsNullOrEmpty(baseDir))
                {
                    var candidates = new[]
                    {
                        System.IO.Path.Combine(baseDir, $"{libraryName}.dll"),
                        System.IO.Path.Combine(baseDir, $"lib{libraryName}.so"),
                        System.IO.Path.Combine(baseDir, $"lib{libraryName}.dylib"),
                    };
                    foreach (var candidate in candidates)
                    {
                        if (NativeLibrary.TryLoad(candidate, out handle))
                            return handle;
                    }
                }

                return IntPtr.Zero;
            });
#endif
    }
}
