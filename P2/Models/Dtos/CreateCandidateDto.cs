using System.ComponentModel.DataAnnotations;

namespace P2.Models.Dtos
{
    public class CreateCandidateDto
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }

        [Required(ErrorMessage = "LastName is required")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Politicalparty is required")]
        public string Politicalparty { get; set; } = string.Empty;
        public string DocumentNumber { get; set; } = string.Empty;
    }
}
