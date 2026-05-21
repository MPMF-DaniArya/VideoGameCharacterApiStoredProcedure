namespace VideoGameCharacterApi.Dtos;

public class UpdateCharacterRequest
{
    public string Name { get; set; } 
    public string Game { get; set; } 
    public string? Description { get; set; } 
    public IFormFile? ImageUrl { get; set; }
}
