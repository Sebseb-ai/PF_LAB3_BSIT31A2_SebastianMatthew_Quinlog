using Microsoft.EntityFrameworkCore;
using PF_LAB3.Models;

namespace PF_LAB3.Data
{
    public class GreedDbContext : DbContext
    {
        public GreedDbContext(DbContextOptions<GreedDbContext> options) : base(options)
        {
        }

        public DbSet<Card> Cards { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Seed some initial data
            modelBuilder.Entity<Card>().HasData(
                new Card
                {
                    Id = 1,
                    Name = "Gon Freecss",
                    Rarity = Rarity.Rare,
                    CharacterImage = "/images/gon.jpg",
                    Description = "The main protagonist with incredible potential",
                    PowerLevel = 850,
                    CharacterType = "Enhancer",
                    SpecialAbility = "Jajanken"
                },
                new Card
                {
                    Id = 2,
                    Name = "Killua Zoldyck",
                    Rarity = Rarity.Epic,
                    CharacterImage = "/images/killua.jpg",
                    Description = "Assassin with lightning speed",
                    PowerLevel = 920,
                    CharacterType = "Transmuter",
                    SpecialAbility = "Godspeed"
                }
            );
        }
    }
}