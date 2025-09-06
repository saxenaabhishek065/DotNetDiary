using DotNetDiary.Web.Models.Domain;
using DotNetDiary.Web.Models.ViewModels;
using DotNetDiary.Web.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DotNetDiary.Web.Controllers
{
    public class AdminBlogPostController : Controller
    {
        private readonly ITagRepository tagRepository;
        private readonly IBlogPostRepository blogPostRepository;

        public AdminBlogPostController(ITagRepository tagRepository, IBlogPostRepository blogPostRepository)
        {
            this.tagRepository = tagRepository;
            this.blogPostRepository = blogPostRepository;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Add()
        {
            //Get All Tags
            var tags = await tagRepository.GetAllAsync();
            var model = new AddBlogPostVM
            {
                Tags = tags.Select(x => new SelectListItem { Text = x.DisplayName, Value = x.Id.ToString() })
            };
            return View(model);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Add(AddBlogPostVM addBlogPostVM)
        {
            var blogPost = new BlogPost
            {
                Id = new Guid(),
                Heading = addBlogPostVM.Heading,
                PageTitle = addBlogPostVM.PageTitle,
                PageContent = addBlogPostVM.PageContent,
                ShortDescription = addBlogPostVM.ShortDescription,
                FeaturedImageUrl = addBlogPostVM.FeaturedImageUrl,
                UrlHandle = addBlogPostVM.UrlHandle,
                PublishedDate = addBlogPostVM.PublishedDate,
                Author = addBlogPostVM.Author,
                IsVisible = addBlogPostVM.IsVisible,
                //Tags = (ICollection<Tag>)addBlogPostVM.Tags
            };
            //map selected tags
            var selectedTags = new List<Tag>();

            foreach(var selectedTagId in addBlogPostVM.SelectedTags)
            {
                var selectedTagAsId = Guid.Parse(selectedTagId);
                var existingTag = await tagRepository.GetByIdAsync(selectedTagAsId);
                if (existingTag != null)
                {
                    selectedTags.Add(existingTag);
                }
            }
            blogPost.Tags = selectedTags;
           

            await blogPostRepository.AddAsync(blogPost);
            return RedirectToAction("Add");
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> List()
        {
            var blogposts = await blogPostRepository.GetAllAsync();
            return View(blogposts);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Edit(Guid Id)
        {
            //Retreive result
            var blogpost = await blogPostRepository.GetByIdAsync(Id);
            var tagdomainmodel = await tagRepository.GetAllAsync();
            var editblogpost = new EditBlogPostVM
            {
                Id = blogpost.Id,
                Heading = blogpost.Heading,
                PageTitle = blogpost.PageTitle,
                PageContent = blogpost.PageContent,
                ShortDescription = blogpost.ShortDescription,
                FeaturedImageUrl = blogpost.FeaturedImageUrl,
                UrlHandle = blogpost.UrlHandle,
                Author = blogpost.Author,
                PublishedDate = blogpost.PublishedDate,
                IsVisible = blogpost.IsVisible,
                Tags = tagdomainmodel.Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }),
                SelectedTags = blogpost.Tags.Select(x => x.Id.ToString()).ToArray()
            };

            return View(editblogpost);

        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Edit(EditBlogPostVM editblogpost)
        {
            //map view model to domain model
            var blogpostmodel = new BlogPost
            {
                Id = editblogpost.Id,
                Heading = editblogpost.Heading,
                PageTitle = editblogpost.PageTitle,
                PageContent = editblogpost.PageContent,
                ShortDescription = editblogpost.ShortDescription,
                Author = editblogpost.Author,
                PublishedDate = editblogpost.PublishedDate,
                FeaturedImageUrl = editblogpost.FeaturedImageUrl,
                UrlHandle = editblogpost.UrlHandle,
                IsVisible = editblogpost.IsVisible,

            };
            var selectedTags = new List<Tag>();
            foreach (var stag in editblogpost.SelectedTags)
            {
                if(Guid.TryParse(stag, out var tag))
                {
                    var foundTag = await tagRepository.GetByIdAsync(tag);
                    if(foundTag != null)
                    {
                        selectedTags.Add(foundTag);
                    }
                }
            }
            blogpostmodel.Tags = selectedTags;
            await blogPostRepository.UpdateAsync(blogpostmodel);
            return RedirectToAction("List");
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            return View();
        }
    }
}
