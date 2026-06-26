using System;
using System.Linq;
using Assignment_3_Advanced_Data_Functions.Data;
using Microsoft.EntityFrameworkCore;

namespace Assignment_3_Advanced_Data_Functions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var db = new BloggingContext())
            {
                db.Database.EnsureCreated();

                var query = from post in db.Posts
                            join blog in db.Blogs on post.BlogId equals blog.BlogId
                            join blogType in db.BlogTypes on blog.BlogTypeId equals blogType.BlogTypeId
                            join postType in db.PostTypes on post.PostTypeId equals postType.PostTypeId
                            join user in db.Users on post.UserId equals user.UserId
                            where postType.Status == "Active"
                               && blogType.Status == "Active"
                            orderby user.Name
                            select new
                            {
                                BlogUrl = blog.Url,
                                BlogIsPublic = blog.IsPublic,
                                BlogTypeName = blogType.Name,
                                PostUserName = user.Name,
                                PostUserEmail = user.Email,
                                UserTotalPostCount = db.Posts.Count(p => p.UserId == user.UserId),
                                PostTypeName = postType.Name
                            };

                var results = query.ToList();

                Console.WriteLine("Blog / Post Report");
                Console.WriteLine("===================================================================");

                foreach (var row in results)
                {
                    Console.WriteLine($"Blog URL          : {row.BlogUrl}");
                    Console.WriteLine($"Blog Is Public    : {row.BlogIsPublic}");
                    Console.WriteLine($"Blog Type Name    : {row.BlogTypeName}");
                    Console.WriteLine($"User Name         : {row.PostUserName}");
                    Console.WriteLine($"User Email        : {row.PostUserEmail}");
                    Console.WriteLine($"User Total Posts  : {row.UserTotalPostCount}");
                    Console.WriteLine($"Post Type Name    : {row.PostTypeName}");
                    Console.WriteLine("-------------------------------------------------------------------");
                }

                Console.WriteLine($"Total rows returned: {results.Count}");
                Console.WriteLine();
                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
            }
        }
    }
}