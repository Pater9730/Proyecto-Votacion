using P2.Utilities.Exceptions;
using P2.Models.Dtos;
using P2.Repository.Interfaces;
using P2.Services.Interfaces;

namespace P2.Services
{
    public class ResultsService : IResultsService
    {
        private readonly IResultsRepository _resultsRepository;

        public ResultsService(IResultsRepository resultsRepository)
        {
            _resultsRepository = resultsRepository;
        }

        public async Task<ResultsDto> GetWinner()
        {
            var winner = await _resultsRepository.GetWinner();
            if (winner is null || winner.TotalVotos == 0)
            {
                throw new VotesException("No hay votos registrados");
            }
            return winner;
        }

        public async Task<ResultsDto> GetByCandidateId(int id)
        {
            var result = await _resultsRepository.GetByCandidateId(id);
            if (result is null)
            {
                throw new VotesException("Candidato no encontrado");
            }
            return result;
        }
    }
}
