namespace P2.Models
{
    public class Candidate
    {
        public int Id { get; set; }
        public int Age { get; set; }
        public string Name { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PoliticalParty {  get; set; } = string.Empty;
        public string DocumentNumber { get; set; } = string.Empty;

    }
}
