using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace batdongsan.Models
{
    public class Property
    {
        [Key]
        public int PropertyId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Note { get; set; }
        public DateTime Created { get; set; }
        public DateTime Updated { get; set; }

        [InverseProperty("Property")]
        public ICollection<PostProperty> PostProperties { get; set; }
    }
}
