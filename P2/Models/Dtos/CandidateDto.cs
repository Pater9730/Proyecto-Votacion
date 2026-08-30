namespace P2.Models.Dtos
{
    public class CandidateDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string PoliticalParty { get; set; } = string.Empty;
    }
}
