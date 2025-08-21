using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Models
{
    public class Ads
    {
        [Key]
        public int AdsId { get; set; }

        [Required]
        public string Title { get; set; }

        [Column("ImageId")]
        public int ImageId { get; set; }

        [Column("UserId")]
        public int UserId { get; set; }

        public string Description { get; set; }
        public string Note { get; set; }
        public bool IsActived { get; set; }
        public int TypeLocation { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime Created { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime Updated { get; set; }

        [ForeignKey("UserId")]
        [InverseProperty(nameof(Core.Models.User.Ads))]
        public User User { get; set; }

        
        [ForeignKey("ImageId")]
        [InverseProperty(nameof(Core.Models.Image.Ads))]
        public Image Image { get; set; }
    }
}
