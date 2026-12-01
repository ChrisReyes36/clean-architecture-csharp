using Domain;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Persistence
{
    public class StreamerDbContextSeed
    {
        public static async Task SeedAsync(StreamerDbContext context, ILogger<StreamerDbContextSeed> logger)
        {
            if (!context.Streamers!.Any())
            {
                context.Streamers!.AddRange(GetPreconfiguredStreamer());
                await context.SaveChangesAsync();
                logger.LogInformation("We are inserting new records at db {DbContext}", nameof(StreamerDbContext));
            }
        }

        private static IEnumerable<Streamer> GetPreconfiguredStreamer()
        {
            return
            [
                new() { CreatedBy = "creyes", Name = "Maxi HBP", Url = "http://www.hbp.com"},
                new() { CreatedBy = "creyes", Name = "Amazon VIP", Url = "http://www.amazonvip.com"},
            ];
        }
    }
}
