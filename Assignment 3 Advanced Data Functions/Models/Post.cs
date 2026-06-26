namespace Assignment_3_Advanced_Data_Functions.Models
{
    public class Post
    {
        public int PostId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;

        public int BlogId { get; set; }
        public Blog Blog { get; set; } = null!;

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int PostTypeId { get; set; }
        public PostType PostType { get; set; } = null!;
    }
}