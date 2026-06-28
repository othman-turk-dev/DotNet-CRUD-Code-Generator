using System.Text;
using CRUD_Code_Generator.Global;

namespace CRUD_Code_Generator
{
    public static class ClsBusinessLayer
    {

        public static string Create(string tableName, string className, List<Column> props)
        {

            var sb = new StringBuilder();

            sb.AppendLine("using System.Data;");
            sb.AppendLine("using DataAccessLayer;");
            sb.AppendLine();
            sb.AppendLine("namespace BusinessLayer");
            sb.AppendLine("{");
            sb.AppendLine($"public class Cls{className}");
            sb.AppendLine("{");


            // Enum enMode
            sb.AppendLine("    public enum enMode { AddNew = 0, Update = 1 };");
            sb.AppendLine("    public enMode Mode = enMode.AddNew;");
            sb.AppendLine();

            // Properties
            foreach (var p in props)
            {
                sb.AppendLine($"    public {p.Type} {p.Name} {{ get; set; }}");
            }

            sb.AppendLine($"    public Cls{className}()");
            sb.AppendLine("    {");
            foreach (var p in props)
            {
                string defaultValue = GetDefaultValue(p.Type, p.Name);
                sb.AppendLine($"        this.{p.Name} = {defaultValue};");
            }
            sb.AppendLine();
            sb.AppendLine("        Mode = enMode.AddNew;");
            sb.AppendLine("    }");

            sb.AppendLine($"    private Cls{className}({GenerateConstructorParams(props)})");
            sb.AppendLine("    {");
            foreach (var p in props)
            {
                sb.AppendLine($"        this.{p.Name} = {p.Name};");
            }
            sb.AppendLine();
            sb.AppendLine("        Mode = enMode.Update;");
            sb.AppendLine("    }");
            sb.AppendLine();

            sb.AppendLine("    public bool Save()");
            sb.AppendLine("    {\n");
            sb.AppendLine("        switch (Mode)");
            sb.AppendLine("        {");
            sb.AppendLine("            case enMode.AddNew:");
            sb.AppendLine("                if (_AddNew())");
            sb.AppendLine("                {");
            sb.AppendLine("                    Mode = enMode.Update;\n");
            sb.AppendLine("                    return true;");
            sb.AppendLine("                }");
            sb.AppendLine("                else return false;");
            sb.AppendLine();
            sb.AppendLine("            case enMode.Update:");
            sb.AppendLine("                return _Update();\n");
            sb.AppendLine("        }\n");
            sb.AppendLine("        return false;\n");
            sb.AppendLine("    }");

            sb.AppendLine("    private bool _AddNew()");
            sb.AppendLine("    {\n");
            sb.AppendLine($"        this.{props[0].Name} = Cls{className}Data.AddNew{className}({GeneratePropertyListForDAL(props, true)});\n");
            sb.AppendLine($"        return this.{props[0].Name} != -1;");
            sb.AppendLine("    }");

            sb.AppendLine("    private bool _Update()");
            sb.AppendLine("    {\n");
            sb.AppendLine($"        return Cls{className}Data.Update{className}({GeneratePropertyListForDAL(props, false)});");
            sb.AppendLine("    }");
            sb.AppendLine();

            sb.AppendLine($"    public static Cls{className} FindBy{props[0].Name}({props[0].Type} {props[0].Name})");
            sb.AppendLine("    {\n");
            for (int i = 1; i < props.Count; i++)
            {
                var p = props[i];
                sb.AppendLine($"        {p.Type} {p.Name} = {GetDefaultValue(p.Type, p.Name)};");
            }
            sb.AppendLine();
            sb.AppendLine($"        bool IsFound = Cls{className}Data.Get{className}By{props[0].Name}({props[0].Name}, {GenerateRefParams(props, 1)});");
            sb.AppendLine();
            sb.AppendLine("        if (IsFound)");
            sb.AppendLine("            return new Cls" + className + "(" + GenerateParamList(props) + ");\n");
            sb.AppendLine("        else");
            sb.AppendLine("            return null;\n");
            sb.AppendLine("    }");

            sb.AppendLine($"    public static DataTable GetAll{tableName}()");
            sb.AppendLine("    {\n");
            sb.AppendLine($"        return Cls{className}Data.GetAll{tableName}();");
            sb.AppendLine("    }");

            sb.AppendLine($"    public static bool Delete{className}({props[0].Type} {props[0].Name})");
            sb.AppendLine("    {\n");
            sb.AppendLine($"        return Cls{className}Data.Delete{className}({props[0].Name});");
            sb.AppendLine("    }");

            sb.AppendLine($"    public static bool Is{className}Exist({props[0].Type} {props[0].Name})");
            sb.AppendLine("    {\n");
            sb.AppendLine($"        return Cls{className}Data.Is{className}Exist({props[0].Name});");
            sb.AppendLine("    }\n");

            sb.AppendLine();
            sb.AppendLine("    }");
            sb.AppendLine("}");


            return sb.ToString();
        }

        private static string GetDefaultValue(string type, string name)
        {
            switch (type.ToLower())
            {
                case "string":
                    return "\"\"";
                case "int":
                case "long":
                case "short":
                case "byte":
                case "float":
                case "double":
                case "decimal":
                    return "-1";
                case "bool":
                    if (name.ToLower().Contains("active") || name.ToLower().Contains("is"))
                        return "true";
                    return "false";
                case "datetime":
                    return "DateTime.MinValue";
                default:
                    return "null";
            }
        }
        private static string GenerateConstructorParams(List<Column> props)
        {
            var parts = new List<string>();
            foreach (var p in props)
            {
                parts.Add($"{p.Type} {p.Name}");
            }
            return string.Join(", ", parts);
        }
        private static string GeneratePropertyListForDAL(List<Column> props, bool excludeFirst)
        {
            int start = excludeFirst ? 1 : 0;
            var list = new List<string>();
            for (int i = start; i < props.Count; i++)
            {
                list.Add($"this.{props[i].Name}");
            }
            return string.Join(", ", list);
        }
        private static string GenerateRefParams(List<Column> props, int startIndex)
        {
            var list = new List<string>();
            for (int i = startIndex; i < props.Count; i++)
            {
                list.Add($"ref {props[i].Name}");
            }
            return string.Join(", ", list);
        }
        private static string GenerateParamList(List<Column> props)
        {
            var list = new List<string>();
            foreach (var p in props)
            {
                list.Add(p.Name);
            }
            return string.Join(", ", list);
        }

    }
}
