using P2.Models.Dtos;

namespace P2.Services.Interfaces
{
    public interface IVotoService
    {
        Task<VoteDto> CreateVote(CreateVoteDto dto);
    }
}
