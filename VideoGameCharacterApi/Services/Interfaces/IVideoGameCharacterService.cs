using VideoGameCharacterApi.Dtos;

namespace VideoGameCharacterApi.Services.Interfaces;

public interface IVideoGameCharacterService
{
    Task<PagedResult<CharacterAllResponse>> GetAllCharactersAsync(CharacterQueryParameters @params);
    Task<CharacterResponse?> GetCharacterByIdAsync(int id);
    Task<CharacterAllResponse> AddCharacterAsync(CreateCharacterRequest character, string? dbPath);
    Task<bool> UpdateCharacterAsync(int id, UpdateCharacterRequest character, string? imagePath);
    //Task<bool> DeleteCharacterAsync(int id);
}
