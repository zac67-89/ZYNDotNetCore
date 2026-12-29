using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using ZYNDotNetCore.ConsoleApp;

Console.WriteLine("Hello, World!");



// C#  <=> Database

// ADO.NET
// Dapper (ORM)
// EFCore / Entity Framework Core (ORM)

// nuget

// Ctrl + . 

// ""

AdoDotNetExample adoDotNetExample = new AdoDotNetExample();

//adoDotNetExample.Create();
//adoDotNetExample.Edit();
adoDotNetExample.Delete();
//adoDotNetExample.Update();
//adoDotNetExample.Read();

Console.ReadKey();