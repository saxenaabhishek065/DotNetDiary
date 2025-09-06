using DotNetDiary.Web.Data;
using DotNetDiary.Web.Models.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DotNetDiary.Web.Repositories
{
    public class BlogRepository : IBlogPostRepository
    {
        private readonly DotNetDiaryDbContext dotNetDiaryDbContext;

        public BlogRepository(DotNetDiaryDbContext dotNetDiaryDbContext)
        {
            this.dotNetDiaryDbContext = dotNetDiaryDbContext;
        }
        public async Task<BlogPost> AddAsync(BlogPost blogPost)
        {
            await dotNetDiaryDbContext.BlogPosts.AddAsync(blogPost);
            await dotNetDiaryDbContext.SaveChangesAsync();
            return blogPost;
        }
        public Task<BlogPost?> DeleteAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<BlogPost>> GetAllAsync()
        {
            return await dotNetDiaryDbContext.BlogPosts.Include(x => x.Tags).ToListAsync();
            
        }

        public async Task<BlogPost?> GetByIdAsync(Guid id)
        {
            return await dotNetDiaryDbContext.BlogPosts.Include(x => x.Tags).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<BlogPost?> GetByUrlHandleAsync(string urlHandle)
        {
            var blog = await dotNetDiaryDbContext.BlogPosts.Include(x=>x.Tags)
                .FirstOrDefaultAsync(u=>u.UrlHandle == urlHandle);
            return blog;
        }

        public async Task<BlogPost?> UpdateAsync(BlogPost blogPost)
        {
            var existingBlogPost = await dotNetDiaryDbContext.BlogPosts.Include(x=>x.Tags).FirstOrDefaultAsync(x=>x.Id == blogPost.Id);
            if(existingBlogPost!=null)
            {
                existingBlogPost.Heading = blogPost.Heading;
                existingBlogPost.PageTitle = blogPost.PageTitle;
                existingBlogPost.PageContent = blogPost.PageContent;
                existingBlogPost.ShortDescription = blogPost.ShortDescription;
                existingBlogPost.PublishedDate = blogPost.PublishedDate;
                existingBlogPost.FeaturedImageUrl = blogPost.FeaturedImageUrl;
                existingBlogPost.UrlHandle = blogPost.UrlHandle;
                existingBlogPost.IsVisible = blogPost.IsVisible;
                existingBlogPost.Tags = blogPost.Tags;
                await dotNetDiaryDbContext.SaveChangesAsync();
                return existingBlogPost;
            }
            return null;
            
        }

    }
}
