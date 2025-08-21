using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace batdongsan.Models
{
    public class PostProperty
    {
        [Key]
        public int PostPropertyId { get; set; }
        public int PropertyId { get; set; }
        public int PostId { get; set; }
        public string Value { get; set; }
        public string Note { get; set; }
        
        [ForeignKey("PropertyId")]
        [InverseProperty(nameof(batdongsan.Models.Post.PostProperties))]
        public Property Property { get; set; }

        [ForeignKey("PostId")]
        [InverseProperty(nameof(batdongsan.Models.Post.PostProperties))]
        public Post Post { get; set; }
    }
}
