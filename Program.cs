using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTableExemple1
{
    internal class Program
    {
        static public void CreateEmployeeTable(DataTable EmployeesTable)
        {

            //EmployeesTable.Columns.Add("ID", typeof(int));
            //EmployeesTable.Columns.Add("Name", typeof(string));
            //EmployeesTable.Columns.Add("Country", typeof(string));
            //EmployeesTable.Columns.Add("Salary", typeof(double));
            //EmployeesTable.Columns.Add("Date", typeof(DateTime));

            // New Manner of Defining Columns
            DataColumn dtColumn;

            dtColumn = new DataColumn();
            dtColumn.ColumnName = "ID";
            dtColumn.DataType = typeof(int);
            dtColumn.AutoIncrement = true;
            dtColumn.AutoIncrementSeed = 1;
            dtColumn.AutoIncrementStep = 1;
            dtColumn.Caption = "Employee ID";
            dtColumn.ReadOnly = true;
            dtColumn.Unique = true;
            EmployeesTable.Columns.Add(dtColumn);

            dtColumn = new DataColumn();
            dtColumn.ColumnName = "Name";
            dtColumn.DataType = typeof(string);
            dtColumn.AutoIncrement = false ;
            dtColumn.Caption = "Employee Name";
            dtColumn.ReadOnly = false;
            dtColumn.Unique = false;
            EmployeesTable.Columns.Add(dtColumn);

            dtColumn = new DataColumn();
            dtColumn.ColumnName = "Country";
            dtColumn.DataType = typeof(string);
            dtColumn.AutoIncrement = false;
            dtColumn.Caption = "Employee Country";
            dtColumn.ReadOnly = false;
            dtColumn.Unique = false;
            EmployeesTable.Columns.Add(dtColumn);

            dtColumn = new DataColumn();
            dtColumn.ColumnName = "Salary";
            dtColumn.DataType = typeof(double);
            dtColumn.AutoIncrement = false;
            dtColumn.Caption = "Employee Salary";
            dtColumn.ReadOnly = false;
            dtColumn.Unique = false;
            EmployeesTable.Columns.Add(dtColumn);

            dtColumn = new DataColumn();
            dtColumn.ColumnName = "Date";
            dtColumn.DataType = typeof(DateTime);
            dtColumn.AutoIncrement = false;
            dtColumn.Caption = "Employee Date";
            dtColumn.ReadOnly = false;
            dtColumn.Unique = false;
            EmployeesTable.Columns.Add(dtColumn);


            //Defining PrimaryKey
            DataColumn[] PrimaryKeys = new DataColumn[1];
            PrimaryKeys[0] = EmployeesTable.Columns["ID"];
            // PrimaryKeys[1] = EmployeesTable.Columns["Name"];
            EmployeesTable.PrimaryKey = PrimaryKeys;


            // Add Rows :
            EmployeesTable.Rows.Add(null, "Mohamed Benlajdid", "Morocco", 9000, DateTime.Now);
            EmployeesTable.Rows.Add(null, "Meryem Benlajdid", "Morocco", 8000, DateTime.Now);
            EmployeesTable.Rows.Add(null, "Nourdin Benlajdid", "Morocco", 10000, DateTime.Now);
            EmployeesTable.Rows.Add(null, "Ayoub Benlajdid", "Morocco", 13000, DateTime.Now);
            EmployeesTable.Rows.Add(null, "Amira Jellali", "Englend", 13000, DateTime.Now);
            EmployeesTable.Rows.Add(null, "Khadija Taleb", "Morocco", 9000, DateTime.Now);
            EmployeesTable.Rows.Add(null, "Hamid ElFachel", "Spain", 16000, DateTime.Now);
        }
        static public void PrintEmployeeTable(DataTable EmployeesTable)
        {
            if(EmployeesTable != null)
            {
                foreach(DataRow Row in EmployeesTable.Rows)
                {
                    Console.WriteLine("EmployeeID = {0} \n Name = {1} \n Country = {2} \n Salary = {3} \n Date = {4} ",
                        Row["ID"], Row["Name"], Row["Country"], Row["Salary"], Row["Date"]);
                    Console.WriteLine("-----------------------------------------------");
                }
            }
        }
        static public void AggreagateMethodsForTable(DataTable EmployeesTable,string Where = "")
        {
            int EmpNumbers = 0;
            double SumOfSalaries = 0, AverageSalaries = 0, MaxSalary = 0, MinSalary = 0;
            EmpNumbers = EmployeesTable.Rows.Count;
            SumOfSalaries = Convert.ToDouble(EmployeesTable.Compute("Sum(Salary)", Where));
            AverageSalaries = Convert.ToDouble(EmployeesTable.Compute("Avg(Salary)", Where));
            MaxSalary = Convert.ToDouble(EmployeesTable.Compute("Max(Salary)", Where));
            MinSalary = Convert.ToDouble(EmployeesTable.Compute("Min(Salary)", Where));

            if(Where != string.Empty)
            {
                Console.WriteLine("Aggreagate Fonction With Condition : {0} : ",Where );
            }
            else
            {

                Console.WriteLine("Aggreagate Fonction Without Condition : ");
            }
            Console.WriteLine("Number Of Employess : " + EmpNumbers);
            Console.WriteLine("Sum Of Salaries : " + SumOfSalaries);
            Console.WriteLine("Average Of Salaries : " + AverageSalaries);
            Console.WriteLine("Max Salary : " + MaxSalary);
            Console.WriteLine("Min Salary : " + MinSalary);
            Console.WriteLine("-----------------------------------------------");

        }
        static public void PrintEmployeesRowsWithCondition(DataTable EmployeesTable,string Condtion)
        {
            DataRow[] RowsResult = EmployeesTable.Select(Condtion);
            if (EmployeesTable != null)
            {
                foreach (DataRow Row in RowsResult)
                {
                    Console.WriteLine("EmployeeID = {0} \n Name = {1} \n Country = {2} \n Salary = {3} \n Date = {4} ",
                        Row["ID"], Row["Name"], Row["Country"], Row["Salary"], Row["Date"]);
                    Console.WriteLine("-----------------------------------------------");
                }
            }
        }
        static public void PrintDataTableByOrder(DataTable EmployeesTable,string OrderType)
        {
            EmployeesTable.DefaultView.Sort = OrderType;
            EmployeesTable = EmployeesTable.DefaultView.ToTable();
            PrintEmployeeTable(EmployeesTable);

        }
        static public void DeleteRowsFromDataTable(DataTable EmployeesTable, string Condtion)
        {
            DataRow[] Results = EmployeesTable.Select(Condtion);
            foreach(var RecordRow in Results)
            {
                RecordRow.Delete();
            }
            EmployeesTable.AcceptChanges();
        }
        static public void UpdateRowsFromDataTable(DataTable EmployeesTable, string Condtion)
        {
            DataRow[] Results = EmployeesTable.Select(Condtion);
            foreach (var RecordRow in Results)
            {
                RecordRow["Name"] = "Said Daboz";
                RecordRow["Salary"] = 9000;
            }
            //EmployeesTable.AcceptChanges();
        }
        static public void PrintTableByTableView(DataTable EmployeesTable)
        {
            DataView EmployeesViewTable = EmployeesTable.DefaultView;
            for(int i = 0; i < EmployeesViewTable.Count;i++)
            {
                Console.WriteLine("EmployeeID = {0} \n Name = {1} \n Country = {2} \n Salary = {3} \n Date = {4} ",
                        EmployeesViewTable[i][0], EmployeesViewTable[i][1],
                        EmployeesViewTable[i][2], EmployeesViewTable[i][3],
                        EmployeesViewTable[i][4]);
                Console.WriteLine("-----------------------------------------------");
            }
        }
        static public void FilterDataViewByCondition(DataView EmployeesViewTable, string Condition)
        {
            EmployeesViewTable.RowFilter = Condition;

            for (int i = 0; i < EmployeesViewTable.Count; i++)
            {
                Console.WriteLine("EmployeeID = {0} \n Name = {1} \n Country = {2} \n Salary = {3} \n Date = {4} ",
                        EmployeesViewTable[i][0], EmployeesViewTable[i][1],
                        EmployeesViewTable[i][2], EmployeesViewTable[i][3],
                        EmployeesViewTable[i][4]);
                Console.WriteLine("-----------------------------------------------");
            }

        }
        static public void SortDataViewByCondition(DataView EmployeesViewTable, string Condition)
        {
            EmployeesViewTable.Sort = Condition;

            for (int i = 0; i < EmployeesViewTable.Count; i++)
            {
                Console.WriteLine("EmployeeID = {0} \n Name = {1} \n Country = {2} \n Salary = {3} \n Date = {4} ",
                        EmployeesViewTable[i][0], EmployeesViewTable[i][1],
                        EmployeesViewTable[i][2], EmployeesViewTable[i][3],
                        EmployeesViewTable[i][4]);
                Console.WriteLine("-----------------------------------------------");
            }

        }
        static public void DefiningDataSetContainTables(DataTable EmployeesTable,DataTable Departments)
        {
            DataSet dataSet = new DataSet();
            dataSet.Tables.Add(EmployeesTable);
            dataSet.Tables.Add(Departments);
            PrintEmployeeTable(dataSet.Tables["EmployeesTable"]);

            foreach(DataRow Row in dataSet.Tables["DepartmentsTable"].Rows)
            {
                Console.WriteLine("Department ID = " + Row["DepartmentID"]);
                Console.WriteLine("Department Name = " + Row["DepartmentName"]);
                Console.WriteLine("-------------------------------------------");

            }

        }

        static void Main(string[] args)
        {
            DataTable DepartmentsTable = new DataTable("DepartmentsTable");
            DepartmentsTable.Columns.Add("DepartmentID", typeof(int));
            DepartmentsTable.Columns.Add("DepartmentName",typeof(string));

            DepartmentsTable.Rows.Add(1, "Marketing");
            DepartmentsTable.Rows.Add(2, "IT");
            DepartmentsTable.Rows.Add(3, "HR");

            DataTable EmployeesTable = new DataTable("EmployeesTable");
            CreateEmployeeTable(EmployeesTable);

            DefiningDataSetContainTables(EmployeesTable, DepartmentsTable);



            //PrintEmployeeTable(EmployeesTable);

            DataView EmployeesViewTable = EmployeesTable.DefaultView;
            Console.WriteLine("Sorting DataView By Name asc : ");
           // SortDataViewByCondition(EmployeesViewTable, "Name asc");

            //FilterDataViewByCondition(EmployeesViewTable, "Country in ('Spain','Englend')");

            //DeleteRowsFromDataTable(EmployeesTable, "ID = 6");
            //UpdateRowsFromDataTable(EmployeesTable, "ID = 6");
            // EmployeesTable.Clear();
            //PrintTableByTableView(EmployeesTable);
            //PrintEmployeeTable(EmployeesTable);
            

            //AggreagateMethodsForTable(EmployeesTable);
            // PrintEmployeesRowsWithCondition(EmployeesTable, "Country in('Englend','Spain')");
            // AggreagateMethodsForTable(EmployeesTable, "Country in('Englend','Spain')");

            //Console.WriteLine("Sorting By ID asc");
            //  PrintDataTableByOrder(EmployeesTable,"ID asc");
            //  Console.WriteLine("Sorting By ID desc");
            //  PrintDataTableByOrder(EmployeesTable, "ID desc");
            // Console.WriteLine("Sorting By Name asc");
            //PrintDataTableByOrder(EmployeesTable, "Name asc");

            Console.ReadKey();
        }
    }
}
