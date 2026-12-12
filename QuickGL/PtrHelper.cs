using System.Runtime.CompilerServices;

namespace QuickGL;

/// <summary>
/// Provides utility methods for working with pointers to data in stack-allocated spans
/// </summary>
public unsafe class PtrHelper
{
    /// <summary>
    /// Helper function to get a pointer to stack allocated span's data
    /// </summary>
    /// <param name="span">the span to convert</param>
    /// <typeparam name="T">the type of the span</typeparam>
    /// <returns>the pointer to the span's data</returns>
    public static T* ToPtr<T>(Span<T> span) where T : unmanaged => (T*)Unsafe.AsPointer(ref span.GetPinnableReference());

    /// <summary>
    /// Helper function to get a pointer to stack allocated read only span's data<br/>
    /// NOTE: Make sure the function accesing the returned pointer does not try to modify it
    /// </summary>
    /// <param name="span">the span to convert</param>
    /// <typeparam name="T">the type of the span</typeparam>
    /// <returns>the pointer to the span's data</returns>
    public static T* ToPtr<T>(ReadOnlySpan<T> span) where T : unmanaged => (T*)Unsafe.AsPointer(ref Unsafe.AsRef(in span.GetPinnableReference()));
}
