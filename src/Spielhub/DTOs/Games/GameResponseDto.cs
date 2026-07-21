namespace Spielhub.DTOs.Games
{
    public class GameResponseDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Slug { get; set; }
        public string Description { get; set; }
        public string PublisherName { get; set; } // Lấy qua Publisher.Profile.DisplayName
        public bool IsActive { get; set; }
    }
}
