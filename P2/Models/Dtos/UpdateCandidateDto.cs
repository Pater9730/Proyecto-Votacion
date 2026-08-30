using System.ComponentModel.DataAnnotations;

namespace P2.Models.Dtos
{
    public class UpdateCandidateDto
    {
       
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; } 
        public string LastName { get; set; } = string.Empty;
        public string PoliticalParty { get; set; } = string.Empty;
        public string DocumentNumber { get; set; } = string.Empty;
    }
}
