using QGLBindingsGen.CParsing;

namespace QGLBindingsGen.Generate;

internal static class GeneratorStringBuilder
{
    extension (IndentedStringBuilder builder)
    {
        public IndentedStringBuilder AppendHeader(string ns, List<string> imports = null)
            => builder
                .AppendLine($"// This file has been automatically generated")
                .AppendLine($"// Any changes made will be lost when regenerated")
                .AppendLine("using QuickGL;")
                .AppendLine("using System.Runtime.InteropServices;")
                .AppendJoin(Environment.NewLine, imports?.Select(i => $"using {i};") ?? [])
                .AppendLine()
                .AppendLine()
                .AppendLine("#pragma warning disable IDE1006")
                .AppendLine()
                .Append("namespace ")
                .Append(ns)
                .AppendLine(";");

        public IndentedStringBuilder AppendDefinition(CDefinition def)
        {
            if (def.Callback == null)
                return builder.AppendLine($"public struct {def.Name} {{ }}");

            return builder
                .AppendLine("[UnmanagedFunctionPointer(CallingConvention.Winapi)]")
                .Append("public unsafe delegate ").Append(def.Callback.ReturnType).Append(' ').Append(def.Name)
                .Append('(')
                .Append(string.Join(", ", 
                    def.Callback.Args.Select(p => $"{p.Value} {p.Key}")
                ))
                .Append(");")
                .AppendLine();
        }

        public IndentedStringBuilder AppendEnum(CEnum e)
        {
            builder
                .Append("public enum ")
                .Append(e.Name)
                .AppendLine()
                .AppendLine("{")
                .Indent();

            foreach (KeyValuePair<string, string> value in e.Values)
            {
                if (value.Value != "")
                {
                    if (value.Value.StartsWith('-'))
                        builder.AppendLine($"{value.Key} = unchecked((int){value.Value}),");
                    else
                        builder.AppendLine($"{value.Key} = {value.Value},");
                }
                else
                    builder.AppendLine($"{value.Key},");
            }

            return builder
                .Unindent()
                .AppendLine("}");
        }

        public IndentedStringBuilder AppendFuncWrapper(CFunction func)
            => builder
                .Append("public static ").Append(func.ReturnType).Append(' ').Append(func.Name)
                .Append('(')
                .Append(string.Join(", ",
                    func.Args.Select(p => $"{p.Value} {p.Key}")
                ))
                .Append(')')
                .AppendLine()
                .Append('{')
                .Indent()
                .Append("QGLFeature.VerifyFunc((nint)_").Append(func.Name).AppendLine(");")
                .Append('_').Append(func.Name).Append('(').Append(string.Join(", ", func.Args.Keys)).AppendLine(");")
                .Unindent()
                .Append('}');

        public IndentedStringBuilder AppendStruct(CStruct s)
        {
            builder
                .AppendLine("[StructLayout(LayoutKind.Sequential)]")
                .Append("public unsafe struct ").AppendLine(s.Name)
                .AppendLine("{")
                .Indent();

            foreach (KeyValuePair<string, CType> field in s.Fields)
            {
                if (field.Value.NativeConvertedName != null)
                    builder.Append("/// pointer to ").AppendLine(field.Value.NativeConvertedName);
                builder.Append("public ").Append(field.Value).Append(' ').Append(field.Key).AppendLine(";");
            }

            return builder
                .Unindent()
                .AppendLine("}");
        }

        public IndentedStringBuilder AppendConstant(CConstant @const)
        {
            string val = @const.Value;
            bool isNumerical = char.IsAsciiDigit(val[0]) || (val[0] == '-' && val.Length > 1 && char.IsAsciiDigit(val[1]));
            CType type = @const.CType;

            if (type.PointerCount == 0 && isNumerical)
            {
                if (type.Name == "float" && !val.ToLower().EndsWith('f') && val.Contains('.'))
                {
                    val += "F";
                    Logger.Info($"Appended suffix to float constant {@const.Name}: {val}");
                }
                else if (type.Name == "double" && !val.ToLower().EndsWith('d') && val.Contains('.'))
                {
                    val += "D";
                    Logger.Info($"Appended suffix to double constant {@const.Name}: {val}");
                }
                else if (type.Name == "uint" && !val.ToLower().EndsWith('u'))
                {
                    val += "U";
                    Logger.Info($"Appended suffix to uint constant {@const.Name}: {val}");
                }
                else if (type.Name == "long" && !val.ToLower().EndsWith('l'))
                {
                    val += "L";
                    Logger.Info($"Appended suffix to long constant {@const.Name}: {val}");
                }
                else if (type.Name == "ulong" && !val.ToLower().EndsWith("ul"))
                {
                    val += "UL";
                    Logger.Info($"Appended suffix to ulong constant {@const.Name}: {val}");
                }
            }

            return builder.Append("public const ")
                .Append(type)
                .Append(' ')
                .Append(@const.Name)
                .Append(" = ")
                .Append(val)
                .AppendLine(";");
        }
    }
}
