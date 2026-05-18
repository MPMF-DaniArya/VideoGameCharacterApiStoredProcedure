namespace VideoGameCharacterApi.Dtos
{
    public class CharacterSkillFlatDto
    {
        public int CharacterId { get; set; }
        public string CharacterName { get; set; } = string.Empty;
        public string Game { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string? ImagePath { get; set; }
        public int? SkillId { get; set; }
        public string? SkillName { get; set; }
        public string? DamageType { get; set; }
    }
}
