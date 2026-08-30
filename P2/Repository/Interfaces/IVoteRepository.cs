using P2.Models;

namespace P2.Repository.Interfaces
{
    public interface IVoteRepository
    {
        Task <Vote> CreateVote(Vote vote);
        Task<bool> HasUserVoted(int userId);
    }
}
