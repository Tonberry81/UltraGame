namespace UltraGameMVC.Models
{
    public class GameConsole
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Condition { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public Guid PlatformId { get; set; }
        public Platform Platform { get; set; } = null!;
    }
}
