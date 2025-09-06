
using DotNetDiary.Web.Data;
using DotNetDiary.Web.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace DotNetDiary.Web.Repositories
{
    public class BlogPostLikeRepository : IBlogPostLikeRepository
    {
        private readonly DotNetDiaryDbContext dotNetDiaryDbContext;

        public BlogPostLikeRepository(DotNetDiaryDbContext dotNetDiaryDbContext)
        {
            this.dotNetDiaryDbContext = dotNetDiaryDbContext;
        }

        public async Task<BlogPostLike> AddLikeforBlog(BlogPostLike blogPostLike)
        {
            await dotNetDiaryDbContext.BlogPostsLike.AddAsync(blogPostLike);
            await dotNetDiaryDbContext.SaveChangesAsync();
            return blogPostLike;
        }

        public Task DeleteLikeforBlog(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<BlogPostLike>> GetLikeForBlog(Guid blogpostId)
        {
            return await dotNetDiaryDbContext.BlogPostsLike.Where(x => x.BlogPostId == blogpostId).ToListAsync();
        } 

        public async Task<int> GetTotalLikes(Guid id)
        {
            var likeCount = await dotNetDiaryDbContext.BlogPostsLike.CountAsync(x=>x.Id == id);
            return likeCount;
        }
    }
}
