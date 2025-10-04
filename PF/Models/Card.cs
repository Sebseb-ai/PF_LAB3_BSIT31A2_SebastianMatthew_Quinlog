using System.ComponentModel.DataAnnotations;

namespace PF_LAB3.Models
{
    public class Card
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        
        [Required]
        public Rarity Rarity { get; set; }
        
        [StringLength(200)]
        public string CharacterImage { get; set; }
        
        [StringLength(500)]
        public string Description { get; set; }
        
        [Range(0, 1000)]
        public int PowerLevel { get; set; }
        
        [StringLength(50)]
        public string CharacterType { get; set; }
        
        [StringLength(100)]
        public string SpecialAbility { get; set; }
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }

    public enum Rarity
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary
    }
}