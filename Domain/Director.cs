using Domain.Common;

namespace Domain
{
    public class Director: BaseDomainModel
    {
        public string? Name { get; set; }
        public string? Lastname { get; set; }
        public int VideoId { get; set; }
        public virtual Video? Video { get; set; }
    }
}
