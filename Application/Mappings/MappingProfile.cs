using Application.Features.Streamers.Commands.CreateStreamer;
using Application.Features.Videos.Queries.GetVideosList;
using AutoMapper;
using Domain;

namespace Application.Mappings
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            CreateMap<Video, VideosVm>();
            CreateMap<CreateStreamerCommand, Streamer>();
        }
    }
}
