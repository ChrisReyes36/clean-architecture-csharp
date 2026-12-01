using Application.Contracts.Persistence;
using Application.Exceptions;
using Domain;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Features.Streamers.Commands.DeleteStreamer
{
    public class DeleteStreamerCommandHandler(IStreamerRepository streamerRepository, ILogger<DeleteStreamerCommandHandler> logger) : IRequestHandler<DeleteStreamerCommand>
    {
        private readonly IStreamerRepository _streamerRepository = streamerRepository;
        private readonly ILogger<DeleteStreamerCommandHandler> _logger = logger;

        public async Task Handle(DeleteStreamerCommand request, CancellationToken cancellationToken)
        {
            var streamerToDelete = await _streamerRepository.GetByIdAsync(request.Id);

            if (streamerToDelete == null)
            {
                _logger.LogWarning("Streamer not found with id {StreamerId}", request.Id);
                throw new NotFoundException(nameof(Streamer), request.Id);
            }

            await _streamerRepository.DeleteAsync(streamerToDelete);

            _logger.LogInformation("The streamer {StreamerId} was successfully deleted", request.Id);

        }
    }
}
