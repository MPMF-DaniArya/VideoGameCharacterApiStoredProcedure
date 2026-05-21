namespace VideoGameCharacterApi.Dtos;

public record CreateCharacterRequest
(
    string? Name,
    string? Game,
    string? Description,
    IFormFile? ImageFile
);
