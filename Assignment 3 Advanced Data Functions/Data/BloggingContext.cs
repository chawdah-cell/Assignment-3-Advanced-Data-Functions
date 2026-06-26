using Assignment_3_Advanced_Data_Functions.Models;
using Microsoft.EntityFrameworkCore;

namespace Assignment_3_Advanced_Data_Functions.Data
{
    public class BloggingContext : DbContext
    {
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<BlogType> BlogTypes { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<PostType> PostTypes { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseInMemoryDatabase("BloggingDb");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BlogType>().HasData(
                new BlogType { BlogTypeId = 1, Name = "Personal", Status = "Active" },
                new BlogType { BlogTypeId = 2, Name = "Corporate", Status = "Active" },
                new BlogType { BlogTypeId = 3, Name = "Archived", Status = "Inactive" }
            );

            modelBuilder.Entity<PostType>().HasData(
                new PostType { PostTypeId = 1, Name = "Article", Status = "Active" },
                new PostType { PostTypeId = 2, Name = "Review", Status = "Active" },
                new PostType { PostTypeId = 3, Name = "Draft", Status = "Inactive" }
            );

            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Name = "Alice Johnson", Email = "alice.johnson@example.com" },
                new User { UserId = 2, Name = "Brian Smith", Email = "brian.smith@example.com" },
                new User { UserId = 3, Name = "Chloe Adams", Email = "chloe.adams@example.com" }
            );

            modelBuilder.Entity<Blog>().HasData(
                new Blog { BlogId = 1, Url = "https://alicecodes.dev", IsPublic = true, BlogTypeId = 1 },
                new Blog { BlogId = 2, Url = "https://corpnews.example.com", IsPublic = true, BlogTypeId = 2 },
                new Blog { BlogId = 3, Url = "https://oldblog.example.com", IsPublic = false, BlogTypeId = 3 }
            );

            modelBuilder.Entity<Post>().HasData(
                new Post { PostId = 1, Title = "Getting Started with EF Core", Content = "...", BlogId = 1, UserId = 1, PostTypeId = 1 },
                new Post { PostId = 2, Title = "My Favorite IDE", Content = "...", BlogId = 1, UserId = 1, PostTypeId = 2 },
                new Post { PostId = 3, Title = "Q1 Company Update", Content = "...", BlogId = 2, UserId = 2, PostTypeId = 1 },
                new Post { PostId = 4, Title = "Unfinished Thoughts", Content = "...", BlogId = 2, UserId = 2, PostTypeId = 3 },
                new Post { PostId = 5, Title = "An Old Post", Content = "...", BlogId = 3, UserId = 3, PostTypeId = 1 },
                new Post { PostId = 6, Title = "Another Article", Content = "...", BlogId = 1, UserId = 3, PostTypeId = 1 }
            );
        }
    }
}