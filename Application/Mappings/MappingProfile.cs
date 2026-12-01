using Application.Features.Streamers.Commands.CreateStreamer;
using Application.Features.Videos.Queries.GetVideosList;
using Application.Features.Streamers.Commands.UpdateStreamer;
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
            CreateMap<UpdateStreamerCommand, Streamer>();
        }
    }
}
