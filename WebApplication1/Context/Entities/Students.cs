namespace WebApplication1.Context.Entities
{
    public class Students
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int RollNumber { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public bool? isDeleted { get; set; }
    }
}
