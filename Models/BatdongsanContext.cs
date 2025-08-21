using Microsoft.EntityFrameworkCore;

namespace batdongsan.Models
{
    public class BatdongsanContext : DbContext
    {
        public BatdongsanContext(DbContextOptions<BatdongsanContext> options) : base(options)
        {

        }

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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().ToTable("User");
            modelBuilder.Entity<Ads>().ToTable("Ads");
            modelBuilder.Entity<Category>().ToTable("Category");
            modelBuilder.Entity<HomeConfig>().ToTable("HomeConfig");
            modelBuilder.Entity<Image>().ToTable("Image");
            modelBuilder.Entity<ImagePost>().ToTable("ImagePost");
            modelBuilder.Entity<News>().ToTable("News");
            modelBuilder.Entity<Post>().ToTable("Post");
            modelBuilder.Entity<PostProperty>().ToTable("PostProperty");
            modelBuilder.Entity<Property>().ToTable("Property");
        }
    }
}
