namespace VideoGameCharacterApi.Dtos
{
    public record CharacterQueryParameters(
        string? SearchQuery = null,
        string SortBy = null,
        int PageNumber = 1,
        int PageSize = 10
    );
}
