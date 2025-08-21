using Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Models
{
    public class Image
    {
        [Key]
        public int ImageId { get; set; }
        public string Link { get; set; }
        public string Name { get; set; }
        public string Note { get; set; }
        public string Size { get; set; }
        public string Url { get; set; }

        [Column(TypeName ="datetime")]
        public DateTime Created { get; set; }
        [Column(TypeName ="datetime")]
        public DateTime Updated { get; set; }

        [InverseProperty(nameof(Core.Models.Image))]
        public ICollection<ImagePost> ImagePosts { get; set; }

        [InverseProperty(nameof(Core.Models.Image))]
        public ICollection<Ads> Ads { get; set; }

        [InverseProperty(nameof(Core.Models.Image))]
        public ICollection<News> News { get; set; }
    }
}
