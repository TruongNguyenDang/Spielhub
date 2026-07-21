using System.ComponentModel.DataAnnotations;

namespace Spielhub.DTOs.Games
{
    public class GameCreateUpdateDto
    {
        [Required(ErrorMessage = "Game name is required")]
        [MaxLength(150)]
        public string Name {get; set;} = string.Empty;
        [Required]
        [MaxLength(150)]
        public string Slug {get; set;} = string.Empty;
        [Required]
        public string Description {get; set;} = string.Empty;

        public string SecretApiKey {get; set;} = string.Empty;
    }
}

