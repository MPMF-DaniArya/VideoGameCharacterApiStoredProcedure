namespace VideoGameCharacterApi.Dtos;

public record CharacterAllResponse(
    int Id,
    string Name,
    string Role,
    string Game, 
    string? ImageUrl
);
