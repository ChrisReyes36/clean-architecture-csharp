using Domain.Common;

namespace Domain
{
    public class Actor : BaseDomainModel
    {
        public Actor() {
            Videos = new HashSet<Video>();
        }

        public string? Name { get; set; }
        public string? Lastname { get; set; }
        public virtual ICollection<Video> Videos { get; set; }
    }
}
