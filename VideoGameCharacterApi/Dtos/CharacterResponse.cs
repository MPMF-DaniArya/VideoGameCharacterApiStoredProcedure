namespace VideoGameCharacterApi.Dtos;

public record SkillResponse(int Id, string Name, string DamageType);

public record CharacterResponse(
    int Id,
    string Name,
    string Role,
    string Game, 
    string? ImageUrl,
    List<SkillResponse> Skills
);
