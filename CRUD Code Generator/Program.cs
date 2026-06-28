using CRUD_Code_Generator;
using CRUD_Code_Generator.Global;

public class Program
{
    public static void Main(string[] args)
    {

        Console.Write("Table Name: ");
        string tableName = Console.ReadLine().Trim();


        Console.Write("class name: ");
        string className = Console.ReadLine().Trim();
        

        List<Column> columns = GetColumns();

        if (columns == null)
            return;


        ///////////////////////
        
        string DataAccessLayer = ClsDataAccessLayer.Create(tableName, className, columns);

        Console.WriteLine("Press Enter to print DataAccessLayer...");
        Console.ReadKey();

        Console.Clear();
        Console.WriteLine(DataAccessLayer);
        
        ///
        
        Console.WriteLine("\nPress Enter to print BusinessLayer...");
        Console.ReadKey();

        Console.Clear();
        string BusinessLayer = ClsBusinessLayer.Create(tableName, className, columns);
        Console.WriteLine(BusinessLayer);

        ///

        Console.WriteLine("\nPress Enter to print StoredProcedure...");
        Console.ReadKey();

        Console.Clear();
        string StoredProcedure = ClsStoredProcedure.Create(tableName, className, columns);
        Console.WriteLine(StoredProcedure);
       
        /////////////////

    }

    static List<Column> GetColumns()
    {

        List<Column> columns = new List<Column>();

        Console.WriteLine("Enter columns (name:type) (PK)");
        Console.WriteLine("Press Enter When finished");

        while (true)
        {

            Console.Write("Column: ");
            string line = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(line))
                break;


            bool isPK = false;
            if (line.Contains("(PK)"))
            {
                isPK = true;
                line = line.Replace("(PK)", "").Trim();
            }

            var parts = line.Split(':');
            if (parts.Length != 2)
            {
                Console.WriteLine("Incorrect formula, please try again.");
                continue;
            }

            columns.Add(new Column
            {
                Name = parts[0].Trim(),
                Type = parts[1].Trim(),
                IsPK = isPK
            });
        }

        if (columns.Count == 0)
        {
            Console.WriteLine("No columns were entered, the program will end.");
            return null;
        }

        return columns;
    }

}