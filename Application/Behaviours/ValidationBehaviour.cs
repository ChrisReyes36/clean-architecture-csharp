using FluentValidation;
using MediatR;
using ValidationException = Application.Exceptions.ValidationException;

namespace Application.Behaviours
{
    public class ValidationBehaviour<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators) : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators = validators;

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            if (_validators.Any())
            {
                var context = new ValidationContext<TRequest>(request);

                var validationResults = await Task.WhenAll(_validators.Select(validation => validation.ValidateAsync(context, cancellationToken)));

                var failures = validationResults.SelectMany(result => result.Errors).Where(failure => failure != null).ToList();

                if (failures.Count > 0)
                {
                    throw new Exceptions.ValidationException(failures);
                }
            }

            return await next(cancellationToken);
        }
    }
}
