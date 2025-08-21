using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Core.Models
{
    public class HashtagPost
    {
        [Key]
        public int HashtagPostId { get; set; }
        public int HashtagId { get; set; }
        public int PostId { get; set; }

        [ForeignKey(nameof(PostId))]
        [InverseProperty(nameof(Core.Models.Post.HashtagPost))]
        public Post Post { get; set; }

        [ForeignKey(nameof(HashtagId))]
        [InverseProperty(nameof(Core.Models.Hashtag.HashtagPost))]
        public Hashtag Hashtag { get; set; }
    }
}
