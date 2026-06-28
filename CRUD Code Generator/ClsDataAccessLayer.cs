using System.Text;
using CRUD_Code_Generator.Global;

namespace CRUD_Code_Generator
{
    public static class ClsDataAccessLayer
    {
        public static string Create(string tableName, string className, List<Column> columns)
        {

            var sb = new StringBuilder();


            sb.AppendLine("using System.Data;");
            sb.AppendLine("using Microsoft.Data.SqlClient;");
            sb.AppendLine();
            sb.AppendLine("namespace DataAccessLayer");
            sb.AppendLine("{");
            sb.AppendLine($"public static class Cls{className}Data");
            sb.AppendLine("{");

            // AddNew
            sb.Append($"public static int AddNew{className}(");

            bool first = true;
            foreach (var col in columns)
            {
                if (col.IsPK) continue;
                if (!first) sb.Append(", ");
                sb.Append($"{col.Type} {col.Name}");
                first = false;
            }
            sb.AppendLine(")");
            sb.AppendLine("{\n");
            sb.AppendLine($"    int {columns.Find(c => c.IsPK)?.Name ?? "ID"} = -1;\n");
            sb.AppendLine($"    using(SqlConnection connection = new SqlConnection(ClsDataAccessSettings.ConnectionString))");
            sb.AppendLine("{");

            // Query insert
            sb.AppendLine($"    string query = @\"INSERT INTO {tableName} ");

            var insertCols = string.Join(", ", columns.FindAll(c => !c.IsPK).ConvertAll(c => c.Name));
            sb.AppendLine($"                                 ({insertCols})");
            sb.AppendLine("                                 VALUES ");

            var paramCols = string.Join(", ", columns.FindAll(c => !c.IsPK).ConvertAll(c => "@" + c.Name));
            sb.AppendLine($"                                 ({paramCols});\n");
            sb.AppendLine("                                 SELECT SCOPE_IDENTITY();\";\n");

            sb.AppendLine("    using(SqlCommand command = new SqlCommand(query, connection))");
            sb.AppendLine("{\n");

            // Parameters add
            foreach (var col in columns)
            {
                if (col.IsPK) continue;
                sb.AppendLine($"    command.Parameters.AddWithValue(\"@{col.Name}\", {col.Name});");
            }

            sb.AppendLine();
            sb.AppendLine("    try");
            sb.AppendLine("    {\n");
            sb.AppendLine("        connection.Open();");
            sb.AppendLine("        object result = command.ExecuteScalar();\n");
            sb.AppendLine("        if (result != null && int.TryParse(result.ToString(), out int insertedID))");
            sb.AppendLine("        {");
            sb.AppendLine($"            {columns.Find(c => c.IsPK)?.Name ?? "ID"} = insertedID;");
            sb.AppendLine("        }\n");
            sb.AppendLine("    }");
            sb.AppendLine("    catch (Exception ex)");
            sb.AppendLine("    {\n");
            sb.AppendLine("        // Handle error");
            sb.AppendLine("        return -1;");
            sb.AppendLine("    }");
            sb.AppendLine("    }");
            sb.AppendLine("    }\n");
            sb.AppendLine($"    return {columns.Find(c => c.IsPK)?.Name ?? "ID"};");
            sb.AppendLine("\n}");
            sb.AppendLine();


            // GetByID
            var pkCol = columns.Find(c => c.IsPK);
            if (pkCol != null)
            {
                sb.AppendLine($"public static bool Get{className}By{pkCol.Name}({pkCol.Type} {pkCol.Name}, {GenerateRefParameters(columns, pkCol.Name)})");
                sb.AppendLine("{\n");
                sb.AppendLine("    bool isFound = false;\n");
                sb.AppendLine("    using(SqlConnection connection = new SqlConnection(ClsDataAccessSettings.ConnectionString))");
                sb.AppendLine("{\n");
                sb.AppendLine($"    string query = @\"SELECT * FROM {tableName} WHERE {pkCol.Name} = @{pkCol.Name}\";\n");
                sb.AppendLine("    using(SqlCommand command = new SqlCommand(query, connection))");
                sb.AppendLine("    {\n");
                sb.AppendLine($"    command.Parameters.AddWithValue(\"@{pkCol.Name}\", {pkCol.Name});\n");
                sb.AppendLine("    try");
                sb.AppendLine("    {\n");
                sb.AppendLine("        connection.Open();");
                sb.AppendLine("        using(SqlDataReader reader = command.ExecuteReader())");
                sb.AppendLine("    {");
                sb.AppendLine("        if (reader.Read())");
                sb.AppendLine("        {");
                sb.AppendLine("            isFound = true;\n");
                foreach (var col in columns)
                {
                    if (col.Name == pkCol.Name) continue;
                    string castType;
                    switch (col.Type)
                    {
                        case "int":
                            castType = "(int)";
                            break;
                        case "bool":
                            castType = "(bool)";
                            break;
                        case "string":
                            castType = "(string)";
                            break;
                        case "DateTime":
                            castType = "(DateTime)";
                            break;
                        case "float":
                            castType = "(float)";
                            break;
                        case "byte":
                            castType = "(byte)";
                            break;
                        default:
                            castType = "(" + col.Type + ")";
                            break;
                    }
                    sb.AppendLine($"            {col.Name} = {castType}reader[\"{col.Name}\"];");
                }
                sb.AppendLine("        }");
                sb.AppendLine("        else");
                sb.AppendLine("        {");
                sb.AppendLine("            isFound = false;");
                sb.AppendLine("        }");
                sb.AppendLine("    }");
                sb.AppendLine("    }");
                sb.AppendLine("    catch (Exception ex)");
                sb.AppendLine("    {\n\n");
                sb.AppendLine("        return false;");
                sb.AppendLine("    }");
                sb.AppendLine("    }");
                sb.AppendLine("    }\n");
                sb.AppendLine("    return isFound;\n");
                sb.AppendLine("}");
                sb.AppendLine();
            }


            // Update
            sb.Append($"public static bool Update{className}(");
            first = true;
            foreach (var col in columns)
            {
                if (!first) sb.Append(", ");
                sb.Append($"{col.Type} {col.Name}");
                first = false;
            }
            sb.AppendLine(")");
            sb.AppendLine("{\n");
            sb.AppendLine("    int rowsAffected = 0;\n");
            sb.AppendLine("    using(SqlConnection connection = new SqlConnection(ClsDataAccessSettings.ConnectionString))");
            sb.AppendLine("{\n");
            sb.AppendLine($"    string query = @\"UPDATE {tableName} SET");
            var updateCols = string.Join(", ", columns.FindAll(c => !c.IsPK).ConvertAll(c => $"{c.Name} = @{c.Name}"));
            sb.AppendLine($"                                 {updateCols}");
            sb.AppendLine();
            sb.AppendLine($"                                 WHERE {pkCol?.Name} = @{pkCol?.Name}\";");
            sb.AppendLine();
            sb.AppendLine("    using(SqlCommand command = new SqlCommand(query, connection))");
            sb.AppendLine("{\n");
            foreach (var col in columns)
            {
                sb.AppendLine($"    command.Parameters.AddWithValue(\"@{col.Name}\", {col.Name});");
            }
            sb.AppendLine();
            sb.AppendLine("    try");
            sb.AppendLine("    {\n");
            sb.AppendLine("        connection.Open();");
            sb.AppendLine("        rowsAffected = command.ExecuteNonQuery();");
            sb.AppendLine("    }");
            sb.AppendLine("    catch (Exception ex)");
            sb.AppendLine("    {\n\n");
            sb.AppendLine("        return false;");
            sb.AppendLine("    }");
            sb.AppendLine("    }");
            sb.AppendLine("    }\n");
            sb.AppendLine("    return rowsAffected > 0;\n");
            sb.AppendLine("}");
            sb.AppendLine();


            // Delete
            sb.AppendLine($"public static bool Delete{className}({pkCol?.Type} {pkCol?.Name})");
            sb.AppendLine("{\n");
            sb.AppendLine("    int rowsAffected = 0;\n");
            sb.AppendLine("    using(SqlConnection connection = new SqlConnection(ClsDataAccessSettings.ConnectionString))");
            sb.AppendLine("{\n");
            sb.AppendLine($"    string query = @\"DELETE FROM {tableName} WHERE {pkCol?.Name} = @{pkCol?.Name}\";\n");
            sb.AppendLine("    using(SqlCommand command = new SqlCommand(query, connection))");
            sb.AppendLine("{\n");
            sb.AppendLine($"    command.Parameters.AddWithValue(\"@{pkCol?.Name}\", {pkCol?.Name});\n");
            sb.AppendLine("    try");
            sb.AppendLine("    {\n");
            sb.AppendLine("        connection.Open();");
            sb.AppendLine("        rowsAffected = command.ExecuteNonQuery();");
            sb.AppendLine("    }");
            sb.AppendLine("    catch (Exception ex)");
            sb.AppendLine("    {\n\n");
            sb.AppendLine("    return false;");
            sb.AppendLine("    }");
            sb.AppendLine("    }");
            sb.AppendLine("    }\n");
            sb.AppendLine("    return rowsAffected > 0;\n");
            sb.AppendLine("}");


            // IsExist
            sb.AppendLine($"public static bool Is{className}Exist({pkCol?.Type} {pkCol?.Name})");
            sb.AppendLine("{\n");
            sb.AppendLine("    bool isFound = false;\n");
            sb.AppendLine("    using(SqlConnection connection = new SqlConnection(ClsDataAccessSettings.ConnectionString))");
            sb.AppendLine("{\n");
            sb.AppendLine($"    string query = @\"SELECT Found=1 FROM {tableName} WHERE {pkCol?.Name} = @{pkCol?.Name}\";\n");
            sb.AppendLine("    using(SqlCommand command = new SqlCommand(query, connection))");
            sb.AppendLine("{\n");
            sb.AppendLine($"    command.Parameters.AddWithValue(\"@{pkCol?.Name}\", {pkCol?.Name});\n");
            sb.AppendLine("    try");
            sb.AppendLine("    {");
            sb.AppendLine("        connection.Open();");
            sb.AppendLine("        using(SqlDataReader reader = command.ExecuteReader())");
            sb.AppendLine("    {");
            sb.AppendLine("        isFound = reader.HasRows;");
            sb.AppendLine("    }");
            sb.AppendLine("    }");
            sb.AppendLine("    catch (Exception ex)");
            sb.AppendLine("    {\n\n");
            sb.AppendLine("        return false;");
            sb.AppendLine("    }");
            sb.AppendLine("    }");
            sb.AppendLine("    }\n");
            sb.AppendLine("    return isFound;\n");
            sb.AppendLine("}");


            //GetAll
            sb.AppendLine($"public static DataTable GetAll{tableName}()");
            sb.AppendLine("{\n");
            sb.AppendLine("    DataTable dt = new DataTable();");
            sb.AppendLine("    using(SqlConnection connection = new SqlConnection(ClsDataAccessSettings.ConnectionString))\n");
            sb.AppendLine("{\n");
            sb.AppendLine($"    string query = @\"Select * from {tableName}\";\n");
            sb.AppendLine("     using(SqlCommand command = new SqlCommand(query, connection))");
            sb.AppendLine("{\n");
            sb.AppendLine("    try");
            sb.AppendLine("    {");
            sb.AppendLine("        connection.Open();\n");
            sb.AppendLine("        using(SqlDataReader reader = command.ExecuteReader())");
            sb.AppendLine("    {");
            sb.AppendLine("        if(reader.HasRows)");
            sb.AppendLine("    {");
            sb.AppendLine("             dt.Load(reader);");
            sb.AppendLine("    }");
            sb.AppendLine("    }");
            sb.AppendLine("    }");
            sb.AppendLine("    catch (Exception ex)");
            sb.AppendLine("    {\n\n");
            sb.AppendLine("        return null;");
            sb.AppendLine("    }");
            sb.AppendLine("    }");
            sb.AppendLine("    }\n");
            sb.AppendLine("    return dt;\n");
            sb.AppendLine("    }");
            sb.AppendLine();
            sb.AppendLine("  }");
            sb.AppendLine("}");

            return sb.ToString();
        }

        // Helper to generate ref parameters without the primary key
        private static string GenerateRefParameters(List<Column> columns, string excludeColumn)
        {
            var sb = new StringBuilder();
            bool first = true;
            foreach (var col in columns)
            {
                if (col.Name == excludeColumn) continue;
                if (!first) sb.Append(", ");
                sb.Append($"ref {col.Type} {col.Name}");
                first = false;
            }
            return sb.ToString();
        }
    
    }
}
