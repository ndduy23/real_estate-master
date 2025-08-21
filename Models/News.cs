using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace batdongsan.Models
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
        public string Status { get; set; }
        public int UserId { get; set; }
        public int CategoryId { get; set; }

        [ForeignKey("UserId")]
        [InverseProperty(nameof(batdongsan.Models.User.News))]
        public User User { get; set; }

        [ForeignKey("CategoryId")]
        [InverseProperty(nameof(batdongsan.Models.Category.News))]
        public Category Category { get; set; }
    }
}
