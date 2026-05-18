namespace VideoGameCharacterApi.Dtos
{
    public record UserProfileResponse(
        Guid id,
        string email,
        string Role,
        string Username,
        string Address,
        string PhotoUrl
    );
}
