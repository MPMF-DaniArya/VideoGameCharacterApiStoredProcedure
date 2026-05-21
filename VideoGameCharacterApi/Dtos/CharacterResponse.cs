namespace VideoGameCharacterApi.Dtos;

public record SkillResponse(int SkillId, string SkillName, string DamageType);

public class CharacterResponse
{
    public int CharacterId { get; set; }
    public string CharacterName { get; set; } = string.Empty;
    public string Game { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;

    public List<SkillResponse> Skills { get; set; } = new List<SkillResponse>();
}