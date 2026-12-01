using FluentValidation;

namespace Application.Features.Streamers.Commands.UpdateStreamer
{
    public class UpdateStreamerCommandValidator : AbstractValidator<UpdateStreamerCommand>
    {
        public UpdateStreamerCommandValidator()
        {
            RuleFor(param => param.Name).NotNull().WithMessage("{Nombre} no permite valores nulos");

            RuleFor(param => param.Url).NotNull().WithMessage("{Nombre} no permite valores nulos");
        }
    }
}
