using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Data.SqlClient;
using Dapper;
using ZYNDotNetCore.ConsoleApp.Models;

namespace ZYNDotNetCore.ConsoleApp
{
    public class DapperExample
    {

        private readonly string _connectionString = "Server=localhost;Database=ZYNDotNetCore;Trusted_Connection=True;TrustServerCertificate=True;";
        public void Read()
        {
            //using (IDbConnection db = new SqlConnection(_connectionString))
            //{
            //    string query = "select * from tbl_blog where DeleteFlag = 0;";
            //    var lst = db.Query(sql: query).ToList();
            //    foreach (var item in lst)
            //    {
            //        Console.WriteLine(item.BlogId);
            //        Console.WriteLine(item.BlogTitle);
            //        Console.WriteLine(item.BlogAuthor);
            //        Console.WriteLine(item.BlogContent);
            //    }

            //}

            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                string query = "select * from tbl_blog where DeleteFlag = 0;";
                var lst = db.Query<BlogDataModel>(sql: query).ToList();
                foreach (var item in lst)
                {
                    Console.WriteLine(item.BlogId);
                    Console.WriteLine(item.BlogTitle);
                    Console.WriteLine(item.BlogAuthor);
                    Console.WriteLine(item.BlogContent);
                }

            }


        }
    
        public void Create(string title, string author, string content)
        {
            string query = $@"INSERT INTO [dbo].[Tbl_Blog]
           ([BlogTitle]
           ,[BlogAuthor]
           ,[BlogContent]
           ,[DeleteFlag])
     VALUES
           (@BlogTitle
           ,@BlogAuthor
           ,@BlogContent
           ,0)";
            using(IDbConnection db = new SqlConnection(_connectionString))
            {
                int result = db.Execute(query, new 
                { 
                    BlogTitle = title,
                    BlogAuthor = author,
                    BlogContent = content,
                });
                Console.WriteLine(result == 1 ? "Saving Successful." : "Saving Failed.");
            }
        }
        
        public void Edit(int id)
        {
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                string query = @"SELECT * from tbl_blog where DeleteFlag = 0 and BlogId = @BlogId;";
                var item = db.Query<BlogDapperDataModel>(query, new BlogDapperDataModel
                {
                    BlogId = id
                }).FirstOrDefault();
                
                if(item is null)
                {
                    Console.WriteLine("No Data Found!");
                    return;
                }

                    Console.WriteLine(item.BlogId);
                    Console.WriteLine(item.BlogTitle);
                    Console.WriteLine(item.BlogAuthor);
                    Console.WriteLine(item.BlogContent);
                
             }
               
        }
    
        public void Update(int id, string title, string author, string content)
        {

            using(IDbConnection db = new SqlConnection(_connectionString))
            {
                string query = $@"UPDATE [dbo].[Tbl_Blog]
       SET [BlogTitle] = @BlogTitle
          ,[BlogAuthor] = @BlogAuthor
          ,[BlogContent] = @BlogContent
          ,[DeleteFlag] = 0
     WHERE BlogId = @BlogId;";

                int result = db.Execute(query, new
                {
                    BlogId = id,
                    BlogTitle = title,
                    BlogAuthor = author,
                    BlogContent = content
                });
                Console.WriteLine(result == 1 ? "Updating Successful." : "No Data Found.");
            }
        }
    
        public void Delete(int id)
        {
            using(IDbConnection db = new SqlConnection(_connectionString))
            {
                string query = $@"DELETE FROM [dbo].[Tbl_Blog]
      WHERE BlogId = @BlogId;";

                int result = db.Execute(query, new { BlogId = id});

                Console.WriteLine(result > 0 ? "Deleting Successful." : "No Data Found!");
            }
        }
    }
}
