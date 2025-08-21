using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Models
{
    public class Post
    {
        [Key]
        public int PostId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Metadata { get; set; }
        public long Price { get; set; }
        public int Length { get; set; }
        public int With { get; set; }
        public int Rooms { get; set; }
        public string Toilets { get; set; }
        public string Floors { get; set; }
        public string Note { get; set; }
        public int DirectionType { get; set; }
        public int Contract { get; set; }
        public int UserId { get; set; }
        public int ViewCount { get; set; }
        public int CategoryId { get; set; }
        [Column(TypeName ="datetime")]
        public DateTime Created { get; set; }
        [Column(TypeName ="datetime")]
        public DateTime Updated { get; set; }
        [Column(TypeName ="datetime")]
        public DateTime UploadTime { get; set; }
        public int Status { get; set; }

        public int TerritoriesId { get; set; }
        [ForeignKey(nameof(Core.Models.Post.TerritoriesId))]
        [InverseProperty(nameof(Core.Models.Territories.Posts))]
        public Territories Territories { get; set; }
        public string DetailAdress { get; set; }

        [ForeignKey(nameof(Core.Models.Post.UserId))]
        [InverseProperty(nameof(Core.Models.User.Posts))]
        public User User { get; set; }

        [ForeignKey(nameof(Core.Models.Post.CategoryId))]
        [InverseProperty(nameof(Core.Models.Category.Post))]
        public Category Category { get; set; }

        [InverseProperty(nameof(Core.Models.Post))]
        public ICollection<PostProperty> PostProperties { get; set; }

        [InverseProperty(nameof(Core.Models.Post))]
        public ICollection<ImagePost> ImagePosts { get; set; }

        [InverseProperty(nameof(Core.Models.Post))]
        public ICollection<HashtagPost> HashtagPost { get; set; }
    }
}
