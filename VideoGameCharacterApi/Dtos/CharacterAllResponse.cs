namespace VideoGameCharacterApi.Dtos;

public record CharacterAllResponse(
    int Id,
    string Name,
    string Game, 
    string Description,
    string ImageUrl
);
