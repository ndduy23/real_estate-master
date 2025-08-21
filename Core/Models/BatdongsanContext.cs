using Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Core.Models
{
    public class BatdongsanContext : DbContext
    {
        public BatdongsanContext(DbContextOptions<BatdongsanContext> options) : base(options)
        {

        }
        public DbSet<Territories> Territories { get; set; }
        public DbSet<Hashtag> HashTags { get; set; }
        public DbSet<HashtagNews> HashTagNews { get; set; }
        public DbSet<HashtagPost> HashTagPost { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Ads> Ads { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<HomeConfig> HomeConfigs { get; set; }
        public DbSet<Image> Images { get; set; }
        public DbSet<ImagePost> ImagePosts { get; set; }
        public DbSet<News> News { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<PostProperty> PostProperties { get; set; }
        public DbSet<Property> Properties { get; set; }
       
    }
}
