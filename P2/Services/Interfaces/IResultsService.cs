using P2.Models.Dtos;

namespace P2.Services.Interfaces
{
    public interface IResultsService
    {
        Task<ResultsDto> GetWinner();
        Task<ResultsDto> GetByCandidateId(int id);
    }
}
