using P2.Models;

namespace P2.Services.Interfaces
{
    public interface IVotoService
    {
        Task<Vote> CreateVote(Vote dto);
    }
}
