using Application.Contracts.Persistence;
using AutoMapper;
using MediatR;

namespace Application.Features.Videos.Queries.GetVideosList
{
    public class GetVideosListQueryHandler(IVideoRepository videoRepository, IMapper mapper) : IRequestHandler<GetVideosListQuery, List<VideosVm>>
    {
        private readonly IVideoRepository _videoRepository = videoRepository;
        private readonly IMapper _mapper = mapper;

        public async Task<List<VideosVm>> Handle(GetVideosListQuery request, CancellationToken cancellationToken)
        {
            var videoList = await _videoRepository.GetVideoByUsername(request.Username);
            return _mapper.Map<List<VideosVm>>(videoList);
        }
    }
}
