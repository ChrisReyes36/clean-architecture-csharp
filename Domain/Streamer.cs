using Domain.Common;

namespace Domain
{
    public class Streamer : BaseDomainModel
    {
        public string? Name { get; set; }
        public string? Url { get; set; }
        public List<Video>? Videos { get; set; }
    }
}
