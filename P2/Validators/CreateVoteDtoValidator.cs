using FluentValidation;
using P2.Models.Dtos;

namespace P2.Validators
{
    public class CreateVoteDtoValidator : AbstractValidator<CreateVoteDto>
    {
        public CreateVoteDtoValidator()
        {
            RuleFor(x => x.CandidateId)
                .GreaterThan(0).WithMessage("Debe indicar un candidato válido");
        }
    }
}
