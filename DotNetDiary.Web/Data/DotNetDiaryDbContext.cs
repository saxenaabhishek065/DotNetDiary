using DotNetDiary.Web.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace DotNetDiary.Web.Data
{
    public class DotNetDiaryDbContext : DbContext
    {
        public DotNetDiaryDbContext(DbContextOptions<DotNetDiaryDbContext> options) : base(options)
        {

        }
        public DbSet<BlogPost> BlogPosts { get; set; }
        public DbSet<Tag> Tags { get; set; }

        public DbSet<BlogPostLike> BlogPostsLike { get; set; }
    }
}
