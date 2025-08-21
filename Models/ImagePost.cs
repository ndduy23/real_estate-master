using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace batdongsan.Models
{
    public class ImagePost
    {
        [Key]
        public int ImagePostId { get; set; }
        public int ImageId { get; set; }
        public int PostId { get; set; }
        public string Index { get; set; }

        [ForeignKey(nameof(PostId))]
        [InverseProperty(nameof(batdongsan.Models.Post.ImagePosts))]
        public Post Post { get; set; }

        [ForeignKey(nameof(ImageId))]
        [InverseProperty(nameof(batdongsan.Models.Image.ImagePosts))]
        public Image Image { get; set; }
    }
}
