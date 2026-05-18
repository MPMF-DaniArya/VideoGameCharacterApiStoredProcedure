using System.ComponentModel.DataAnnotations.Schema;

namespace VideoGameCharacterApi.Models
{
    public class Skill
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string DamageType { get; set; }  
        public int CharacterId { get; set; }

        [ForeignKey("CharacterId")]
        public Character? character { get; set; }
    }
}
