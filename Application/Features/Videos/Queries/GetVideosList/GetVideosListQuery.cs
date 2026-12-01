using MediatR;

namespace Application.Features.Videos.Queries.GetVideosList
{
    public class GetVideosListQuery(string username) : IRequest<List<VideosVm>>
    {
        public string Username { get; set; } = username ?? throw new ArgumentNullException(nameof(username));
    }
}
