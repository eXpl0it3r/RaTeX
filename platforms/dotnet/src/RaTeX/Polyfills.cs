// init-only properties use IsExternalInit, which is in the BCL on .NET 5+ but absent on netstandard2.0.
// Defining it here satisfies the C# compiler without affecting runtime behavior.
#if NETSTANDARD2_0
namespace System.Runtime.CompilerServices
{
    internal static class IsExternalInit { }
}
#endif
