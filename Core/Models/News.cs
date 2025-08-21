using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Models
{
    public class News
    {
        [Key]
        public int NewsId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Metadata { get; set; }
        public string Body { get; set; }
        public string Note { get; set; }
        [Column(TypeName ="datetime")]
        public DateTime UploadTime { get; set; }
        [Column(TypeName ="datetime")]
        public DateTime Created { get; set; }
        [Column(TypeName ="datetime")]
        public DateTime Updated { get; set; }
        public int Status { get; set; }
        public int UserId { get; set; }
        public int CategoryId { get; set; }
        public int Order { get; set; }
        public int ImageId { get; set; }

        [InverseProperty(nameof(Core.Models.News))]
        public ICollection<HashtagNews> HashtagNews { get; set; }

        [ForeignKey(nameof(Core.Models.News.UserId))]
        [InverseProperty(nameof(Core.Models.User.News))]
        public User User { get; set; }

        [ForeignKey(nameof(Core.Models.News.ImageId))]
        [InverseProperty(nameof(Core.Models.Image.News))]
        public Image Image { get; set; }

        [ForeignKey(nameof(Core.Models.News.CategoryId))]
        [InverseProperty(nameof(Core.Models.Category.News))]
        public Category Category { get; set; }
    }
}
