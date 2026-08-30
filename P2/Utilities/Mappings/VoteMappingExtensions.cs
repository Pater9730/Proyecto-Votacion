using P2.Models;
using P2.Models.Dtos;

namespace P2.Utilities.Mappings
{
    public static class VoteMappingExtensions
    {
        public static VoteDto ToDto(this Vote entity)
        {
            return new VoteDto
            {
                Id = entity.Id,
                CandidateId = entity.CandidateId
            };
        }

        public static Vote ToEntity(this CreateVoteDto dto, int userId)
        {
            return new Vote { CandidateId = dto.CandidateId, UserId = userId };
        }
    }
}
