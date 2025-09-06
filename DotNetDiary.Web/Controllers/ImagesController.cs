using DotNetDiary.Web.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DotNetDiary.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImagesController : ControllerBase
    {
        private readonly IImageRepository imageRepository;

        public ImagesController(IImageRepository imageRepository)
        {
            this.imageRepository = imageRepository;
        }

        [HttpPost]

        public async Task<IActionResult> Upload(IFormFile file)
        {
            //to call repository
            var imageURL = await imageRepository.UploadAsync(file);
            if (imageURL == null) 
            { 
                return Problem("Something went wrong",null,(int)System.Net.HttpStatusCode.InternalServerError);
            }
            return new JsonResult(new { imageURL = imageURL });
        }
    }
}
