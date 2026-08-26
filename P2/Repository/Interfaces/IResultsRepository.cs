using P2.Models.Dtos;

namespace P2.Repository.Interfaces
{
    public interface IResultsRepository
    {
        Task<ResultsDto?> GetWinner();
        Task<ResultsDto?> GetByCandidateId(int id);
    }
}
