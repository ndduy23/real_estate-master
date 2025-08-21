using Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Models
{
    public class User
    {
        public string Role { get; set; }
        public string Delete { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Salt { get; set; }
        public string Name { get; set; }
        public int Status { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Note { get; set; }
        public bool Active { get; set; }
        public bool IsAdmin { get; set; }
        public DateTime Created { get; set; }
        public DateTime Updated { get; set; }

        [InverseProperty("User")]
        public ICollection<Post> Posts { get; set; }
        [InverseProperty("User")]
        public ICollection<News> News { get; set; }
        [InverseProperty("User")]
        public ICollection<Ads> Ads { get; set; }

    }
}
