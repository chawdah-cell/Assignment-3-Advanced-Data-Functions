using System.Collections.Generic;
using System.Reflection.Metadata;

namespace Assignment_3_Advanced_Data_Functions.Models
{
    public class BlogType
    {
        public int BlogTypeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;

        public ICollection<Blog> Blogs { get; set; } = new List<Blog>();
    }
}