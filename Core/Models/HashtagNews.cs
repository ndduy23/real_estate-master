using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Core.Models
{
    public class HashtagNews
    {
        [Key]
        public int HashtagNewsId { get; set; }
        public int HashtagId { get; set; }
        public int NewsId { get; set; }

        [ForeignKey(nameof(NewsId))]
        [InverseProperty(nameof(Core.Models.News.HashtagNews))]
        public News News { get; set; }

        [ForeignKey(nameof(HashtagId))]
        [InverseProperty(nameof(Core.Models.Hashtag.HashtagNews))]
        public Hashtag Hashtag { get; set; }
    }
}
