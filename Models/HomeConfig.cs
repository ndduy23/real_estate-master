using System;
using System.ComponentModel.DataAnnotations;

namespace batdongsan.Models
{
    public class HomeConfig
    {
        [Key]
        public int HomeConfigId { get; set; }
        public string Value { get; set; }
        public string Url { get; set; }
        public int CategoryId { get; set; }
        public DateTime Created { get; set; }
        public DateTime Updated { get; set; }
        public Category Category { get; set; }
    }
}
