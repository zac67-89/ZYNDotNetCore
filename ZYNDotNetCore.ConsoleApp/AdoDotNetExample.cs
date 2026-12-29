using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace ZYNDotNetCore.ConsoleApp
{
    public class AdoDotNetExample
    {
        private readonly string _connectionString = "Server=localhost;Database=ZYNDotNetCore;Trusted_Connection=True;TrustServerCertificate=True;";
        public void Read()
        {
            string connectionString = "Server=localhost;Database=ZYNDotNetCore;Trusted_Connection=True;TrustServerCertificate=True;";
            Console.WriteLine("Connection String: " + connectionString);
            SqlConnection connection = new SqlConnection(connectionString);

            Console.WriteLine("Connection Opening...");
            connection.Open();
            Console.WriteLine("Connection Opened.");

            string query = @"SELECT [BlogId]
      ,[BlogTitle]
      ,[BlogAuthor]
      ,[BlogContent]
      ,[DeleteFlag]
  FROM [dbo].[Tbl_Blog] WHERE [DeleteFlag] = 0";
            SqlCommand command = new SqlCommand(query, connection);
            //SqlDataAdapter data = new SqlDataAdapter(command);
            //DataTable dt = new DataTable();
            //data.Fill(dt);
            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Console.WriteLine(reader["BlogId"]);
                Console.WriteLine(reader["BlogTitle"]);
                Console.WriteLine(reader["BlogAuthor"]);
                Console.WriteLine(reader["BlogContent"]);
                // Console.WriteLine(reader["DeleteFlag"]);
            }

            Console.WriteLine("Connection Closing...");
            connection.Close();
            Console.WriteLine("Connection Closed.");

            Console.ReadKey();

            //           DataSet
            //           DataTable
            //DataRow
            //DataColumn

            //foreach (DataRow dr in dt.Rows)
            //            {
            //                Console.WriteLine(dr["BlogId"]);
            //                Console.WriteLine(dr["BlogTitle"]);
            //                Console.WriteLine(dr["BlogAuthor"]);
            //                Console.WriteLine(dr["BlogContent"]);
            //                // Console.WriteLine(dr["DelteFlag"]);
        }
    
        public void Create()
        {

            Console.WriteLine("Blog Title: ");
            string title = Console.ReadLine();

            Console.WriteLine("Blog Author: ");
            string author = Console.ReadLine();

            Console.WriteLine("Blog Content: ");
            string content = Console.ReadLine();

            string connectionString2 = "Server=localhost;Database=ZYNDotNetCore;Trusted_Connection=True;TrustServerCertificate=True;";
            SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();

            string query= $@"INSERT INTO [dbo].[Tbl_Blog]
           ([BlogTitle]
           ,[BlogAuthor]
           ,[BlogContent]
           ,[DeleteFlag])
     VALUES
           (@BlogTitle
           ,@BlogAuthor
           ,@BlogContent
           ,0)";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@BlogTitle", title);
            cmd.Parameters.AddWithValue("@BlogAuthor", author);
            cmd.Parameters.AddWithValue("@BlogContent", content);

            int result = cmd.ExecuteNonQuery();

            //SqlDataAdapter adapter = new SqlDataAdapter(cmd2);
            //DataTable dt = new DataTable();
            //adapter.Fill(dt);

            connection.Close();

            Console.WriteLine(result == 1 ? "Saving Successful." : "Saving Failed.");

        }
    
        public void Edit()
        {
            Console.Write("Blog Id: ");
            string id = Console.ReadLine();
            SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();

            string query = @"SELECT [BlogId]
      ,[BlogTitle]
      ,[BlogAuthor]
      ,[BlogContent]
      ,[DeleteFlag]
  FROM [dbo].[Tbl_Blog] where BlogId = @BlogId
";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@BlogId", id);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);



            connection.Close();

            if(dt.Rows.Count == 0)
            {
                Console.WriteLine("No Record Found.");
                return;
            }

            DataRow dr = dt.Rows[0];
            Console.WriteLine(dr["BlogId"]);
            Console.WriteLine(dr["BlogTitle"]);
            Console.WriteLine(dr["BlogAuthor"]);
            Console.WriteLine(dr["BlogContent"]);         }
    
        public void Update()
        {
            Console.WriteLine("Blog Id: ");
            string id = Console.ReadLine();
            
            Console.WriteLine("Blog Title: ");
            string title = Console.ReadLine();

            Console.WriteLine("Blog Author: ");
            string author = Console.ReadLine();

            Console.WriteLine("Blog Content: ");
            string content = Console.ReadLine();

            SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();

            string query = $@"UPDATE [dbo].[Tbl_Blog]
   SET [BlogTitle] = @BlogTitle
      ,[BlogAuthor] = @BlogAuthor
      ,[BlogContent] = @BlogContent
      ,[DeleteFlag] = 0
 WHERE BlogId = @BlogId";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@BlogId", id);
            cmd.Parameters.AddWithValue("@BlogTitle", title);
            cmd.Parameters.AddWithValue("@BlogAuthor", author);
            cmd.Parameters.AddWithValue("@BlogContent", content);

            int result = cmd.ExecuteNonQuery();

            //SqlDataAdapter adapter = new SqlDataAdapter(cmd2);
            //DataTable dt = new DataTable();
            //adapter.Fill(dt);

            connection.Close();

            Console.WriteLine(result == 1 ? "Update Successful." : "Update Failed.");
        }
    
        
           public void Delete()
        {
            Console.Write("Blog Id: ");
            string id = Console.ReadLine();

            string query = @"DELETE FROM [dbo].[Tbl_Blog]
                     WHERE BlogId = @BlogId";

            SqlConnection connection = new SqlConnection(_connectionString);
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@BlogId", id);

            connection.Open();

            int result = cmd.ExecuteNonQuery();

            connection.Close();

            Console.WriteLine(result > 0
                ? "Deletion Successful"
                : "Deletion Failed");
        }
    }
}

