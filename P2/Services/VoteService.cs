using P2.Models;
using P2.Repository.Interfaces;
using P2.Services.Interfaces;

namespace P2.Services
{
    public class VoteService : IVotoService
    {
        private readonly IVoteRepository _voteRepository;

        public VoteService(IVoteRepository voteRepository)
        {
            _voteRepository = voteRepository;
        }

        public async Task <Vote> CreateVote(Vote dto)
        {



           return await _voteRepository.CreateVote(dto);
        }
    }
}
