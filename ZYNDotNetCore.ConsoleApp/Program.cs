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

//AdoDotNetExample adoDotNetExample = new AdoDotNetExample();
//adoDotNetExample.Create();
//adoDotNetExample.Edit();
//adoDotNetExample.Delete();
//adoDotNetExample.Update();
//adoDotNetExample.Read();

DapperExample dapperExample = new DapperExample();
//dapperExample.Create("My Blog Title", "John Doe", "This is the content of my blog.");
//dapperExample.Edit(1);
//dapperExample.Edit(6);
//dapperExample.Read();
//dapperExample.Update(5, "Updated Blog Title", "Updated Blog Author", "Updated Blog Content");
dapperExample.Delete(7);

//EFCoreExample eFCoreExample = new EFCoreExample();
//eFCoreExample.Read();
//eFCoreExample.Create("Sunny Sky", "Winnie The Pooh", "He loves sunny skies.");
//eFCoreExample.Update(6,"Sunny Sky", "Winnie The Pooh", "He loves sunny skies.");
//eFCoreExample.Edit(6);
//eFCoreExample.Delete(6);

Console.ReadKey();