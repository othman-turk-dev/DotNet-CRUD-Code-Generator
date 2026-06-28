using System.Text;
using CRUD_Code_Generator.Global;

namespace CRUD_Code_Generator
{
    public static class ClsStoredProcedure
    {
        public static string Create(string tableName, string ClassName, List<Column> columns)
        {

            var sb = new StringBuilder();


            //Add
            sb.AppendLine("-- Add Operation\n");

            sb.AppendLine($"CREATE PROCEDURE SP_AddNew{ClassName}");

            foreach (var col in columns)
            {

                if (!col.IsPK)
                {

                    sb.AppendLine($"@{col.Name} {MapToSqlType(col.Type)},");
                }

            }

            var colNames = string.Join(", ", columns.Where(c => !c.IsPK).Select(c => c.Name));
            var paramNames = string.Join(", ", columns.Where(c => !c.IsPK).Select(c => "@" + c.Name));

            sb.AppendLine($"@NewID INT OUTPUT");
            sb.AppendLine("AS");
            sb.AppendLine("BEGIN");
            sb.AppendLine($"INSERT INTO {tableName} ({colNames})");
            sb.AppendLine($"VALUES ({paramNames})");

            sb.AppendLine($"SET @NewID = SCOPE_IDENTITY();");
            sb.AppendLine("END\n\n");


            // Update
            sb.AppendLine("-- Update Operation\n");

            sb.AppendLine($"CREATE PROCEDURE SP_Update{ClassName}");
            var AllInfoForItems = string.Join(", ", columns.Select(c => "@" + c.Name + " " + MapToSqlType(c.Type)));

            sb.AppendLine(AllInfoForItems);

            sb.AppendLine("AS");
            sb.AppendLine("BEGIN");
            sb.AppendLine($"UPDATE {tableName}");
            sb.AppendLine("SET");

            var Set = "";

            Set = string.Join(", ", columns.Where(c => !c.IsPK).Select(c => c.Name + " = @" + c.Name));

            sb.AppendLine(Set);

            string Where = string.Join(" AND ", columns.Where(c => c.IsPK).Select(c => c.Name + " = @" + c.Name));

            sb.AppendLine($"    Where {Where}");
            sb.AppendLine("END\n\n");


            // Delete
            sb.AppendLine("-- Delete Operation\n");
            sb.AppendLine($"CREATE PROCEDURE SP_Delete{ClassName}");

            string GetPK = string.Join(" , ", columns.Where(c => c.IsPK).Select(c => "@" + c.Name + " " + MapToSqlType(c.Type)));

            sb.AppendLine(GetPK);
            sb.AppendLine("AS");
            sb.AppendLine("BEGIN");

            sb.AppendLine($"    Delete From {tableName} where {Where}");
            sb.AppendLine("END\n\n");


            // Get by ID
            sb.AppendLine("-- Get By ID Operation\n");
            sb.AppendLine($"CREATE PROCEDURE SP_Get{ClassName}ByID");

            sb.AppendLine(GetPK);
            sb.AppendLine("AS");
            sb.AppendLine("BEGIN");
            sb.AppendLine($"    Select * From {tableName} where {Where}");
            sb.AppendLine("END\n\n");


            // Get All
            sb.AppendLine("-- Get All Operation\n");
            sb.AppendLine($"CREATE PROCEDURE SP_GetAll{ClassName}");
            sb.AppendLine("(");
            sb.AppendLine("    @Filter NVARCHAR(MAX) = ''");
            sb.AppendLine(")");
            sb.AppendLine("AS");
            sb.AppendLine("BEGIN");
            sb.AppendLine($"    DECLARE @query NVARCHAR(MAX)");
            sb.AppendLine($"    SET @query = 'SELECT * FROM {tableName} ' + @Filter");
            sb.AppendLine("    EXEC(@query);");
            sb.AppendLine("END\n\n");

            // Is Exist
            sb.AppendLine("-- Get Is Exist Operation\n");
            sb.AppendLine($"CREATE PROCEDURE SP_IsExist{ClassName}ByID");

            sb.AppendLine(GetPK);

            sb.AppendLine("AS");
            sb.AppendLine("BEGIN");

            sb.AppendLine($"IF EXISTS(SELECT * FROM {tableName} WHERE {Where})");
            sb.AppendLine("     RETURN 1;");
            sb.AppendLine("ELSE");
            sb.AppendLine("     RETURN 0;");
            sb.AppendLine("END\n\n");


            return sb.ToString();
        }
        private static string MapToSqlType(string csharpType)
        {

            string type = csharpType?.ToLower().Trim() ?? "";

            switch (type)
            {
                case "int":
                case "int32":
                    return "INT";

                case "long":
                case "int64":
                    return "BIGINT";

                case "short":
                case "int16":
                    return "SMALLINT";

                case "byte":
                    return "TINYINT";

                case "string":
                    return "NVARCHAR(MAX)";

                case "bool":
                case "boolean":
                    return "BIT";

                case "datetime":
                case "datetime2":
                    return "DATETIME";

                case "float":
                    return "FLOAT";

                case "double":
                    return "FLOAT(53)";

                case "decimal":
                    return "DECIMAL(18,2)";

                case "char":
                    return "NCHAR(1)";

                default:
                    return "NVARCHAR(MAX)";

            }
        }
    
    }
}
