namespace VideoGameCharacterApi.Dtos
{
    public class CreateTokenRequest
    {
        public string JwtToken { get; set; }
        public string RefreshToken { get; set; }
    }
}
