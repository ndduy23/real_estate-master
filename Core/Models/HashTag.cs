using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Core.Models
{
    public class Hashtag
    {
        [Key]
        public int HashtagId { get; set; }
        public string Title { get; set; }
        public string KeyWord { get; set; }
        public string Location { get; set; }

        [InverseProperty(nameof(Core.Models.Hashtag))]
        public ICollection<HashtagNews> HashtagNews { get; set; }

        [InverseProperty(nameof(Core.Models.Hashtag))]
        public ICollection<HashtagPost> HashtagPost { get; set; }
    }   
}
