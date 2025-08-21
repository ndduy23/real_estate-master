using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Core.Models
{
    [Table("Territories")]
    public class Territories
    {
        [Key]
        public int TerritoriesID { get; set; }
        public byte? RegionId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; }
        public int? Parent { get; set; }
        public int? Order { get; set; }
        public string Slug { get; set; }
        public byte Status { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedTime { get; set; } = DateTime.Now;
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedTime { get; set; } = DateTime.Now;
        public byte Deleted { get; set; } = 0;

        [NotMapped]
        public byte? LevelObject { get; set; } = 1; //Default province

        [InverseProperty("Territories")]
        public ICollection<Post> Posts { get; set; }
    }
}
