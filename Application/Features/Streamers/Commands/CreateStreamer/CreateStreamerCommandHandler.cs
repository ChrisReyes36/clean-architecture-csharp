using Application.Contracts.Infrastructure;
using Application.Contracts.Persistence;
using Application.Models;
using AutoMapper;
using Domain;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Features.Streamers.Commands.CreateStreamer
{
    public class CreateStreamerCommandHandler(IStreamerRepository streamerRepository, IMapper mapper, IEmailService emailService, ILogger<CreateStreamerCommandHandler> logger) : IRequestHandler<CreateStreamerCommand, int>
    {
        private readonly IStreamerRepository _streamerRepository = streamerRepository;
        private readonly IMapper _mapper = mapper;
        private readonly IEmailService _emailService = emailService;
        private readonly ILogger<CreateStreamerCommandHandler> _logger = logger;

        public async Task<int> Handle(CreateStreamerCommand request, CancellationToken cancellationToken)
        {
            var streamerEntity = _mapper.Map<Streamer>(request);
            var newStreamer = await _streamerRepository.AddAsync(streamerEntity);

            _logger.LogInformation("The streamer {StreamerId} was successfully created", newStreamer.Id);

            await SendEmail(newStreamer);

            return newStreamer.Id;
        }

        private async Task SendEmail(Streamer streamer)
        {
            var email = new Email
            {
                To = "christopherreyes456@gmail.com",
                Body = "La compañia de streamer se creó correctamente",
                Subject = "Mensaje de alerta"
            };

            try
            {
                var sent = await _emailService.SendEmail(email);
                if (!sent)
                {
                    _logger.LogWarning("The email for streamer {StreamerId} could not be sent", streamer.Id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending the email for streamer {StreamerId}", streamer.Id);
            }

        }
    }
}
