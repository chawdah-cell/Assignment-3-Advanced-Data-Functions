using System.Collections.Generic;

namespace Assignment_3_Advanced_Data_Functions.Models
{
    public class Blog
    {
        public int BlogId { get; set; }
        public string Url { get; set; } = string.Empty;
        public bool IsPublic { get; set; }

        public int BlogTypeId { get; set; }
        public BlogType BlogType { get; set; } = null!;

        public ICollection<Post> Posts { get; set; } = new List<Post>();
    }
}