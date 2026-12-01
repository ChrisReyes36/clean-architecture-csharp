using Application.Contracts.Persistence;
using Application.Exceptions;
using AutoMapper;
using Domain;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Features.Streamers.Commands.UpdateStreamer
{
    public class UpdateStreamerCommandHandler(IStreamerRepository streamerRepository, IMapper mapper, ILogger<UpdateStreamerCommandHandler> logger) : IRequestHandler<UpdateStreamerCommand>
    {
        private readonly IStreamerRepository _streamerRepository = streamerRepository;
        private readonly IMapper _mapper = mapper;
        private readonly ILogger<UpdateStreamerCommandHandler> _logger = logger;

        public async Task Handle(UpdateStreamerCommand request, CancellationToken cancellationToken)
        {
            var streamerToUpdate = await _streamerRepository.GetByIdAsync(request.Id);

            if (streamerToUpdate == null)
            {
                _logger.LogWarning("Streamer not found with id {StreamerId}", request.Id);
                throw new NotFoundException(nameof(Streamer), request.Id);
            }

            _mapper.Map(request, streamerToUpdate);

            await _streamerRepository.UpdateAsync(streamerToUpdate);

            _logger.LogInformation("The streamer {StreamerId} was successfully updated", request.Id);

        }
    }
}
