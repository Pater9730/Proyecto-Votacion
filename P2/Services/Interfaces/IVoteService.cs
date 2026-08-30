using P2.Models.Dtos;

namespace P2.Services.Interfaces
{
    public interface IVoteService
    {
        Task<VoteDto> CreateVote(CreateVoteDto dto, int userId);


    }
}
