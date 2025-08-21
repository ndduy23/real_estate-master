using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Models
{
    public class ImagePost
    {
        [Key]
        public int ImagePostId { get; set; }
        public int ImageId { get; set; }
        public int PostId { get; set; }
        public int Index { get; set; }

        [ForeignKey(nameof(PostId))]
        [InverseProperty(nameof(Core.Models.Post.ImagePosts))]
        public Post Post { get; set; }

        [ForeignKey(nameof(ImageId))]
        [InverseProperty(nameof(Core.Models.Image.ImagePosts))]
        public Image Image { get; set; }
    }
}
