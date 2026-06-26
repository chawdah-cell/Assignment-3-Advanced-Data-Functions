using System.Collections.Generic;

namespace Assignment_3_Advanced_Data_Functions.Models
{
    public class PostType
    {
        public int PostTypeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;

        public ICollection<Post> Posts { get; set; } = new List<Post>();
    }
}