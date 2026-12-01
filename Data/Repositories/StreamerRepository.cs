using Application.Contracts.Persistence;
using Domain;
using Infrastructure.Persistence;

namespace Infrastructure.Repositories
{
    public class StreamerRepository(StreamerDbContext context) : RepositoryBase<Streamer>(context), IStreamerRepository
    {
    }
}
