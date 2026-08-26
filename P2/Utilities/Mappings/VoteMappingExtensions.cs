using P2.Models;
using P2.Models.Dtos;

namespace P2.Utilities.Mappings
{
    public static class VoteMappingExtensions
    {
        public static Vote ToEntity(this CreateVoteDto dto)
        {
            return new Vote
            {
                CandidateId = dto.CandidateId
            };
        }

        public static VoteDto ToDto(this Vote entity)
        {
            return new VoteDto
            {
                Id = entity.Id,
                CandidateId = entity.CandidateId
            };
        }
    }
}
