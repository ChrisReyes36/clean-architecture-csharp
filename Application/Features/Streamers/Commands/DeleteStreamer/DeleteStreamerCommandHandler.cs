using Application.Contracts.Persistence;
using Application.Exceptions;
using Application.Features.Streamers.Commands.UpdateStreamer;
using AutoMapper;
using Domain;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Features.Streamers.Commands.DeleteStreamer
{
    public class DeleteStreamerCommandHandler(IStreamerRepository streamerRepository, IMapper mapper, ILogger<DeleteStreamerCommandHandler> logger) : IRequestHandler<DeleteStreamerCommand>
    {
        private readonly IStreamerRepository _streamerRepository = streamerRepository;
        private readonly IMapper _mapper = mapper;
        private readonly ILogger<DeleteStreamerCommandHandler> _logger = logger;

        public async Task Handle(DeleteStreamerCommand request, CancellationToken cancellationToken)
        {
            var streamerToDelete = await _streamerRepository.GetByIdAsync(request.Id);

            if (streamerToDelete == null)
            {
                _logger.LogError($"Streamer not found with id {request.Id}");
                throw new NotFoundException(nameof(Streamer), request.Id);
            }

            await _streamerRepository.DeleteAsync(streamerToDelete);

            _logger.LogInformation($"The streamer {request.Id} was successfully deleted");

        }
    }
}
