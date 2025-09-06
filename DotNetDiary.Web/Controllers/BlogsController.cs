using DotNetDiary.Web.Models.ViewModels;
using DotNetDiary.Web.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DotNetDiary.Web.Controllers
{
    public class BlogsController : Controller
    {
        private readonly IBlogPostRepository blogPostRepository;
        private readonly IBlogPostLikeRepository blogPostLikeRepository;
        private readonly SignInManager<IdentityUser> signInManager;
        private readonly UserManager<IdentityUser> userManager;

        public BlogsController(IBlogPostRepository blogPostRepository, IBlogPostLikeRepository blogPostLikeRepository, SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager)
        {
            this.blogPostRepository = blogPostRepository;
            this.blogPostLikeRepository = blogPostLikeRepository;
            this.signInManager = signInManager;
            this.userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string urlhandle)
        {
            var liked = false;
            var blogPost = await blogPostRepository.GetByUrlHandleAsync(urlhandle);
            var blogDetailsVM = new BlogDetailsVM();
            if (blogPost != null)
            {
                var totallikes = await blogPostLikeRepository.GetTotalLikes(blogPost.Id);

                if(signInManager.IsSignedIn(User))
                {
                    //Get Like for this user for this blog
                    var likesforBlog = await blogPostLikeRepository.GetLikeForBlog(blogPost.Id);
                    var userId = userManager.GetUserId(User);
                    if (userId != null)
                    {
                        var likefromUser = likesforBlog.FirstOrDefault(x => x.UserId == Guid.Parse(userId));
                        liked = likefromUser != null;
                    }
                }

                blogDetailsVM = new BlogDetailsVM
                {
                    Id = blogPost.Id,
                    PageContent = blogPost.PageContent,
                    PageTitle = blogPost.PageTitle,
                    Heading = blogPost.Heading,
                    PublishedDate = blogPost.PublishedDate,
                    Author = blogPost.Author,
                    ShortDescription = blogPost.ShortDescription,
                    FeaturedImageUrl = blogPost.FeaturedImageUrl,
                    UrlHandle = blogPost.UrlHandle,
                    IsVisible = blogPost.IsVisible,
                    TotalLikes = totallikes,
                    Tags = blogPost.Tags,
                    Liked = liked
                };
            }
            return View(blogDetailsVM);
        }

    }
}
