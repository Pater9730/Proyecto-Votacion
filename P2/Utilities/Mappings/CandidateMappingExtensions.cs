using P2.Models;
using P2.Models.Dtos;

namespace P2.Utilities.Mappings
{
    public static class CandidateMappingExtensions
    {
        public static Candidate ToEntity(this CreateCandidateDto dto)
        {
            return new Candidate
            {
                Name = dto.Name,
                LastName = dto.LastName,
                Age = dto.Age,
                Politicalparty = dto.Politicalparty,
                DocumentNumber = dto.DocumentNumber
            };
        }

        public static void ApplyTo(this UpdateCandidateDto dto, Candidate entity)
        {
            entity.Name = dto.Name;
            entity.LastName = dto.LastName;
            entity.Age = dto.Age;
            entity.Politicalparty = dto.Politicalparty;
            entity.DocumentNumber = dto.DocumentNumber;
        }

        public static CandidateDto ToDto(this Candidate entity)
        {
            return new CandidateDto
            {
                Id = entity.Id,
                Name = entity.Name,
                LastName = entity.LastName,
                Age = entity.Age,
                Politicalparty = entity.Politicalparty
            };
        }
    }
}
