namespace VideoGameCharacterApi.Dtos
{
    public record UserProfileResponse(
        Guid Id,
        string Email,
        string Role,
        string Username,
        string Address,
        string PhotoUrl
    );
}
