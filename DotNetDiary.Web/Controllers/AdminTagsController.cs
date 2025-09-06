using DotNetDiary.Web.Data;
using DotNetDiary.Web.Models.Domain;
using DotNetDiary.Web.Models.ViewModels;
using DotNetDiary.Web.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DotNetDiary.Web.Controllers
{
    public class AdminTagsController : Controller
    {
        private readonly ITagRepository tagRepository;
        public AdminTagsController(ITagRepository tagRepository)
        {
            this.tagRepository = tagRepository;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> AddTags()
        {
            return View();
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ActionName("AddTags")]
        public async Task<IActionResult> AddTags(AddTagRequest addTagRequest)
        { 
            //var name =  addTagRequest.Name;
            //var displayName = addTagRequest.DisplayName;
            var addTag = new Tag
            {
                Id = new Guid(),
                Name = addTagRequest.Name,
                DisplayName = addTagRequest.DisplayName
            };
            await tagRepository.AddAsync(addTag);
            return RedirectToAction("List");
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> List()
        {
           var tags = await tagRepository.GetAllAsync();
           return View(tags);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var tag = await tagRepository.GetByIdAsync(id);
            if (tag != null)
            {
                var edittagrequest = new EditTagRequest
                {
                    Id = tag.Id,
                    Name = tag.Name,
                    displayName = tag.DisplayName
                };

                return View(edittagrequest);
            }
            return View(null);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Edit(EditTagRequest edittagrequest)
        {
            var tag = new Tag
            {
                Id = edittagrequest.Id,
                Name = edittagrequest.Name,
                DisplayName = edittagrequest.displayName
            };

            var updatedtag = await tagRepository.UpdateAsync(tag);
            if (updatedtag != null)
            {
                return RedirectToAction("Edit", new { id = edittagrequest.Id });
            }
            return RedirectToAction("Edit", new { id = edittagrequest.Id });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Delete(EditTagRequest editTagRequest)
        {
            var deletedTag = await tagRepository.DeleteAsync(editTagRequest.Id);
            if (deletedTag != null)
            {
                return RedirectToAction("List");
            }
            return RedirectToAction("Edit");
        }
    }
}
