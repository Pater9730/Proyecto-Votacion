using FluentValidation;
using P2.Models.Dtos;

namespace P2.Validators
{
    public class CreateCandidateDtoValidator : AbstractValidator<CreateCandidateDto>
    {
        public CreateCandidateDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre es obligatorio")
                .MaximumLength(100).WithMessage("El nombre no puede superar los 100 caracteres");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("El apellido es obligatorio")
                .MaximumLength(100).WithMessage("El apellido no puede superar los 100 caracteres");

            RuleFor(x => x.Age)
                .GreaterThanOrEqualTo(18).WithMessage("El candidato debe ser mayor de edad");

            RuleFor(x => x.Politicalparty)
                .NotEmpty().WithMessage("El partido político es obligatorio")
                .MaximumLength(100).WithMessage("El partido político no puede superar los 100 caracteres");

            RuleFor(x => x.DocumentNumber)
                .NotEmpty().WithMessage("El número de documento es obligatorio")
                .Matches(@"^\d+$").WithMessage("El número de documento solo puede contener dígitos");
        }
    }
}
