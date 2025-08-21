using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace batdongsan.Models
{
    public class Post
    {
        [Key]
        public int PostId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Metadata { get; set; }
        public string Area { get; set; }
        public string Price { get; set; }
        public string Rooms { get; set; }
        public string Toilets { get; set; }
        public string Floors { get; set; }
        public string Note { get; set; }
        public int TerritoriesId { get; set; }
        public int UserId { get; set; }
        public int CategoryId { get; set; }
        [Column(TypeName ="datetime")]
        public DateTime Created { get; set; }
        [Column(TypeName ="datetime")]
        public DateTime Updated { get; set; }
        [Column(TypeName ="datetime")]
        public DateTime UploadTime { get; set; }
        public int Status { get; set; }

        [ForeignKey("TerritoriesId")]
        public Territories Territories { get; set; }


        [ForeignKey("UserId")]
        [InverseProperty(nameof(batdongsan.Models.User.Posts))]
        public User User { get; set; }

        [ForeignKey("CategoryId")]
        [InverseProperty(nameof(batdongsan.Models.Category.Post))]
        public Category Category { get; set; }

        [InverseProperty("Post")]
        public ICollection<PostProperty> PostProperties { get; set; }

        [InverseProperty("Post")]
        public ICollection<ImagePost> ImagePosts { get; set; }
    }
}
