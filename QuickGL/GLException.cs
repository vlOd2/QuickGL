namespace QuickGL;

/// <summary>
/// Represents an error that can occur during a QuickGL operation
/// </summary>
public class GLException(string message) : Exception(message)
{
}