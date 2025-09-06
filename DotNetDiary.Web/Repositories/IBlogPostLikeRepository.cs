using DotNetDiary.Web.Models.Domain;

namespace DotNetDiary.Web.Repositories
{
    public interface IBlogPostLikeRepository
    {
        Task<int> GetTotalLikes(Guid id);
        Task<BlogPostLike> AddLikeforBlog(BlogPostLike blogPostLike);

        Task<IEnumerable<BlogPostLike>> GetLikeForBlog(Guid blogpostId);
        Task DeleteLikeforBlog(Guid id);

    }
}
