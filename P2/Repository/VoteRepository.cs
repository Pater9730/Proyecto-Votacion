using Microsoft.EntityFrameworkCore;
using P2.Models;
using P2.Repository.Interfaces;

namespace P2.Repository
{
    public class VoteRepository : IVoteRepository
    {
        private readonly AppDbContext _context;
        public VoteRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Vote> CreateVote(Vote vote)
        {
            _context.Votos.Add(vote);
            await _context.SaveChangesAsync();
            return vote;

        }

        public async Task<bool> HasUserVoted(int userId)
        {
            return await _context.Votos.AnyAsync(v => v.UserId == userId);
        }

    }
}
