using DotNetDiary.Web.Data;
using DotNetDiary.Web.Models.Domain;
using DotNetDiary.Web.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace DotNetDiary.Web.Repositories
{
    public class TagRepository : ITagRepository
    {
        private readonly DotNetDiaryDbContext dotNetDiaryDbContext;

        public TagRepository(DotNetDiaryDbContext dotNetDiaryDbContext)
        {
            this.dotNetDiaryDbContext = dotNetDiaryDbContext;
        }
        public async Task<Tag> AddAsync(Tag tag)
        {
           
            await dotNetDiaryDbContext.Tags.AddAsync(tag);
            await dotNetDiaryDbContext.SaveChangesAsync();
            return tag;
        }

        public async Task<Tag?> DeleteAsync(Guid id)
        {
            var tag = await dotNetDiaryDbContext.Tags.FindAsync(id);
            if(tag!=null)
            {
                dotNetDiaryDbContext.Remove(tag);
                await dotNetDiaryDbContext.SaveChangesAsync();
                return tag;
            }
            return null;

        }

        public async Task<IEnumerable<Tag>> GetAllAsync()
        {       
            return await dotNetDiaryDbContext.Tags.ToListAsync();           
        }

        public async Task<Tag?> GetByIdAsync(Guid id)
        {
            var tag = await dotNetDiaryDbContext.Tags.Where(u=>u.Id==id).FirstOrDefaultAsync();
            if(tag!=null)
            {
                return tag;
            }
            return null;
        }

        public async Task<Tag?> UpdateAsync(Tag tag)
        {
            var existingTag = await dotNetDiaryDbContext.Tags.FindAsync(tag.Id);
            if (existingTag != null)
            {
                existingTag.Name = tag.Name;
                existingTag.DisplayName = tag.DisplayName;
                await dotNetDiaryDbContext.SaveChangesAsync();
                return existingTag;
            }
            return null;
        }
    }
}
