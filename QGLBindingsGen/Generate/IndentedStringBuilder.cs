using System.Globalization;
using System.Text;

namespace QGLBindingsGen.Generate;

public class IndentedStringBuilder
{
    private const string INDENT = "    ";
    private readonly StringBuilder builder = new();
    private bool atLineStart = true;

    public int IndentLevel { get; set; }

    public int Length
    {
        get => builder.Length;
        set => builder.Length = value;
    }

    public int Capacity
    {
        get => builder.Capacity;
        set => builder.Capacity = value;
    }

    public IndentedStringBuilder Indent()
    {
        IndentLevel++;
        return this;
    }

    public IndentedStringBuilder Unindent()
    {
        if (IndentLevel > 0)
            IndentLevel--;
        return this;
    }

    public IndentedStringBuilder Clear()
    {
        builder.Clear();
        atLineStart = true;
        return this;
    }

    public override string ToString() => builder.ToString();

    private void EnsureIndented()
    {
        if (!atLineStart || IndentLevel <= 0)
            return;

        for (int i = 0; i < IndentLevel; i++)
            builder.Append(INDENT);

        atLineStart = false;
    }

    private void AppendIndentedText(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return;

        ReadOnlySpan<char> span = value.AsSpan();
        int start = 0;

        for (int i = 0; i < span.Length; i++)
        {
            if (span[i] == '\n')
            {
                int len = i - start;

                if (len > 0)
                {
                    EnsureIndented();
                    builder.Append(span.Slice(start, len));
                }

                builder.Append('\n');
                atLineStart = true;
                start = i + 1;
            }
        }

        if (start < span.Length)
        {
            EnsureIndented();
            builder.Append(span[start..]);
            atLineStart = false;
        }
    }

    #region Append
    public IndentedStringBuilder Append(bool value)
    {
        EnsureIndented();
        builder.Append(value);
        atLineStart = false;
        return this;
    }

    public IndentedStringBuilder Append(byte value)
    {
        EnsureIndented();
        builder.Append(value);
        atLineStart = false;
        return this;
    }

    public IndentedStringBuilder Append(sbyte value)
    {
        EnsureIndented();
        builder.Append(value);
        atLineStart = false;
        return this;
    }

    public IndentedStringBuilder Append(char value)
    {
        if (value == '\n')
        {
            builder.Append(value);
            atLineStart = true;
            return this;
        }

        EnsureIndented();
        builder.Append(value);
        atLineStart = value == '\r';
        return this;
    }

    public IndentedStringBuilder Append(char value, int repeatCount)
    {
        if (repeatCount <= 0)
            return this;

        if (value == '\n')
        {
            builder.Append(value, repeatCount);
            atLineStart = true;
            return this;
        }

        EnsureIndented();
        builder.Append(value, repeatCount);
        atLineStart = false;
        return this;
    }

    public IndentedStringBuilder Append(char[]? value)
    {
        if (value is null || value.Length == 0)
            return this;
        AppendIndentedText(new string(value));
        return this;
    }

    public IndentedStringBuilder Append(char[]? value, int startIndex, int charCount)
    {
        if (value is null)
            return this;
        AppendIndentedText(new string(value, startIndex, charCount));
        return this;
    }

    public IndentedStringBuilder Append(ReadOnlySpan<char> value)
    {
        if (value.IsEmpty)
            return this;
        AppendIndentedText(value.ToString());
        return this;
    }

    public IndentedStringBuilder Append(ReadOnlyMemory<char> value)
    {
        if (value.IsEmpty)
            return this;
        AppendIndentedText(new string(value.Span));
        return this;
    }

    public IndentedStringBuilder Append(string? value)
    {
        AppendIndentedText(value);
        return this;
    }

    public IndentedStringBuilder Append(string? value, int startIndex, int count)
    {
        if (value is null)
            return this;
        AppendIndentedText(value.Substring(startIndex, count));
        return this;
    }

    public IndentedStringBuilder Append(StringBuilder? value)
    {
        if (value is not null)
            AppendIndentedText(value.ToString());
        return this;
    }

    public IndentedStringBuilder Append(StringBuilder? value, int startIndex, int count)
    {
        if (value is not null)
            AppendIndentedText(value.ToString(startIndex, count));
        return this;
    }

    public IndentedStringBuilder Append(short value)
    {
        EnsureIndented();
        builder.Append(value);
        atLineStart = false;
        return this;
    }

    public IndentedStringBuilder Append(int value)
    {
        EnsureIndented();
        builder.Append(value);
        atLineStart = false;
        return this;
    }

    public IndentedStringBuilder Append(long value)
    {
        EnsureIndented();
        builder.Append(value);
        atLineStart = false;
        return this;
    }

    public IndentedStringBuilder Append(ushort value)
    {
        EnsureIndented();
        builder.Append(value);
        atLineStart = false;
        return this;
    }

    public IndentedStringBuilder Append(uint value)
    {
        EnsureIndented();
        builder.Append(value);
        atLineStart = false;
        return this;
    }

    public IndentedStringBuilder Append(ulong value)
    {
        EnsureIndented();
        builder.Append(value);
        atLineStart = false;
        return this;
    }

    public IndentedStringBuilder Append(float value)
    {
        EnsureIndented();
        builder.Append(value);
        atLineStart = false;
        return this;
    }

    public IndentedStringBuilder Append(double value)
    {
        EnsureIndented();
        builder.Append(value);
        atLineStart = false;
        return this;
    }

    public IndentedStringBuilder Append(decimal value)
    {
        EnsureIndented();
        builder.Append(value);
        atLineStart = false;
        return this;
    }

    public IndentedStringBuilder Append(object? value)
    {
        if (value is not null)
            AppendIndentedText(value.ToString());
        return this;
    }
    #endregion

    #region AppendLine
    public IndentedStringBuilder AppendLine()
    {
        builder.AppendLine();
        atLineStart = true;
        return this;
    }

    public IndentedStringBuilder AppendLine(string? value)
    {
        AppendIndentedText(value);
        builder.AppendLine();
        atLineStart = true;
        return this;
    }
    #endregion

    #region AppendFormat
    public IndentedStringBuilder AppendFormat(string format, object? arg0)
    {
        AppendIndentedText(string.Format(CultureInfo.CurrentCulture, format, arg0));
        return this;
    }

    public IndentedStringBuilder AppendFormat(string format, object? arg0, object? arg1)
    {
        AppendIndentedText(string.Format(CultureInfo.CurrentCulture, format, arg0, arg1));
        return this;
    }

    public IndentedStringBuilder AppendFormat(string format, object? arg0, object? arg1, object? arg2)
    {
        AppendIndentedText(string.Format(CultureInfo.CurrentCulture, format, arg0, arg1, arg2));
        return this;
    }

    public IndentedStringBuilder AppendFormat(string format, params object?[] args)
    {
        AppendIndentedText(string.Format(CultureInfo.CurrentCulture, format, args));
        return this;
    }

    public IndentedStringBuilder AppendFormat(IFormatProvider? provider, string format, params object?[] args)
    {
        AppendIndentedText(string.Format(provider, format, args));
        return this;
    }
    #endregion

    #region AppendJoin
    public IndentedStringBuilder AppendJoin<T>(string? separator, IEnumerable<T> values)
    {
        AppendIndentedText(string.Join(separator, values));
        return this;
    }

    public IndentedStringBuilder AppendJoin<T>(char separator, IEnumerable<T> values)
    {
        AppendIndentedText(string.Join(separator, values));
        return this;
    }

    public IndentedStringBuilder AppendJoin(string? separator, params object?[] values)
    {
        AppendIndentedText(string.Join(separator, values));
        return this;
    }

    public IndentedStringBuilder AppendJoin(char separator, params object?[] values)
    {
        AppendIndentedText(string.Join(separator, values));
        return this;
    }

    public IndentedStringBuilder AppendJoin(string? separator, params string?[] values)
    {
        AppendIndentedText(string.Join(separator, values));
        return this;
    }

    public IndentedStringBuilder AppendJoin(char separator, params string?[] values)
    {
        AppendIndentedText(string.Join(separator, values));
        return this;
    }
    #endregion

    #region Insert
    public IndentedStringBuilder Insert(int index, bool value)
    {
        builder.Insert(index, value);
        return this;
    }

    public IndentedStringBuilder Insert(int index, byte value)
    {
        builder.Insert(index, value);
        return this;
    }

    public IndentedStringBuilder Insert(int index, sbyte value)
    {
        builder.Insert(index, value);
        return this;
    }

    public IndentedStringBuilder Insert(int index, char value)
    {
        builder.Insert(index, value);
        return this;
    }

    public IndentedStringBuilder Insert(int index, char[]? value)
    {
        builder.Insert(index, value);
        return this;
    }

    public IndentedStringBuilder Insert(int index, char[]? value, int startIndex, int charCount)
    {
        builder.Insert(index, value, startIndex, charCount);
        return this;
    }

    public IndentedStringBuilder Insert(int index, ReadOnlySpan<char> value)
    {
        builder.Insert(index, value);
        return this;
    }

    public IndentedStringBuilder Insert(int index, string? value)
    {
        builder.Insert(index, value);
        return this;
    }

    public IndentedStringBuilder Insert(int index, string? value, int count)
    {
        builder.Insert(index, value, count);
        return this;
    }

    public IndentedStringBuilder Insert(int index, short value)
    {
        builder.Insert(index, value);
        return this;
    }

    public IndentedStringBuilder Insert(int index, int value)
    {
        builder.Insert(index, value);
        return this;
    }

    public IndentedStringBuilder Insert(int index, long value)
    {
        builder.Insert(index, value);
        return this;
    }

    public IndentedStringBuilder Insert(int index, ushort value)
    {
        builder.Insert(index, value);
        return this;
    }

    public IndentedStringBuilder Insert(int index, uint value)
    {
        builder.Insert(index, value);
        return this;
    }

    public IndentedStringBuilder Insert(int index, ulong value)
    {
        builder.Insert(index, value);
        return this;
    }

    public IndentedStringBuilder Insert(int index, float value)
    {
        builder.Insert(index, value);
        return this;
    }

    public IndentedStringBuilder Insert(int index, double value)
    {
        builder.Insert(index, value);
        return this;
    }

    public IndentedStringBuilder Insert(int index, decimal value)
    {
        builder.Insert(index, value);
        return this;
    }

    public IndentedStringBuilder Insert(int index, object? value)
    {
        builder.Insert(index, value);
        return this;
    }
    #endregion
}