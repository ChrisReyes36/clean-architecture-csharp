using Application.Contracts.Persistence;
using Domain;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class VideoRepository(StreamerDbContext context) : RepositoryBase<Video>(context), IVideoRepository
    {
        public async Task<Video?> GetVideoByName(string name)
        {
            return await _context.Videos!.Where(video => video.Name == name).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Video>> GetVideoByUsername(string username)
        {
            return await _context.Videos!.Where(video => video.CreatedBy == username).ToListAsync();
        }
    }
}
