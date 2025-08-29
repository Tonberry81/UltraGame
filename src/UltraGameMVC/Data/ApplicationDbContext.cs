using Microsoft.EntityFrameworkCore;
using UltraGameMVC.Models;

namespace UltraGameMVC.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Platform> Platforms { get; set; }
        public DbSet<Game> Games { get; set; }
        public DbSet<GameConsole> GameConsoles { get; set; }
        public DbSet<Accessory> Accessories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed data for Platform            
            var platforms = new List<Platform>()
            {
                new Platform()
                {
                    Id = Guid.Parse("5175d5bc-246a-466d-ade2-6e45ac05d074"),
                    Name = "Nintendo Entertainment System"
                },
                new Platform()
                {
                    Id = Guid.Parse("bb740562-775e-4c4c-be2d-28baa35c012d"),
                    Name = "Super Nintendo Entertainment System"
                },
                new Platform()
                {
                    Id = Guid.Parse("115521b4-7484-4426-bc78-bd41a1b1b3ef"),
                    Name = "Nintendo 64"
                }
            };

            // Seed difficulties to the database
            modelBuilder.Entity<Platform>().HasData(platforms);


            // Seed data for GameConsoles
            var gameConsoles = new List<GameConsole>
            {
                new GameConsole
                {
                    Id = Guid.Parse("f7248fc3-2585-4efb-8d1d-1c555f4087f6"),
                    Name = "Nintendo Entertainment System",
                    Description = "Action set complete",
                    Condition = "Used and old",
                    Price = 238.68M,
                    ImageUrl = "https://en.wikipedia.org/wiki/Nintendo_Entertainment_System#/media/File:NES-Console-Set.png",
                    PlatformId = Guid.Parse("5175d5bc-246a-466d-ade2-6e45ac05d074")
                },
                new GameConsole
                {
                    Id = Guid.Parse("6884f7d7-ad1f-4101-8df3-7a6fa7387d81"),
                    Name = "Super Nintendo Entertainment System",
                    Description = "Super set complete",
                    Condition = "Good condition, the console is not yellow",
                    Price = 362.65M,
                    ImageUrl = "https://en.wikipedia.org/wiki/Super_Nintendo_Entertainment_System#/media/File:SNES-Mod1-Console-Set.jpg",
                    PlatformId = Guid.Parse("bb740562-775e-4c4c-be2d-28baa35c012d")
                },
                new GameConsole
                {
                    Id = Guid.Parse("14ceba71-4b51-4777-9b17-46602cf66153"),
                    Name = "Nintendo 64",
                    Description = "Complete with 1 controller",
                    Price = 149.50M,
                    ImageUrl = "https://en.wikipedia.org/wiki/Nintendo_64#/media/File:N64-Console-Set.png",
                    PlatformId = Guid.Parse("bb740562-775e-4c4c-be2d-28baa35c012d")
                },
            };

            modelBuilder.Entity<GameConsole>().HasData(gameConsoles);


            // Seed data for Games
            var games = new List<Game>
            {
                new Game
                {
                    Id = Guid.Parse("67c43a30-4ea3-453f-9dc6-3e44090c1007"),
                    Title = "The Legend of Zelda",
                    Description = "CIB",
                    Condition = "Used, the map is worn down",
                    Price = 113.69M,
                    ImageUrl = "https://en.wikipedia.org/wiki/The_Legend_of_Zelda_(video_game)#/media/File:Legend_of_zelda_cover_(with_cartridge)_gold.png",
                    PlatformId = Guid.Parse("5175d5bc-246a-466d-ade2-6e45ac05d074")
                },
                new Game
                {
                    Id = Guid.Parse("ef916d2a-410c-4e6f-aac3-8363ac970194"),
                    Title = "Mike Tyson's Punch-Out!!",
                    Description = "CIB, include the letter",
                    Condition = "Used, the letter is tore down a bit",
                    Price = 445.00M,
                    ImageUrl = "https://en.wikipedia.org/wiki/Punch-Out!!_(1987_video_game)#/media/File:Mike_Tyson's_Punch-Out!!_NES_Box.jpg",
                    PlatformId = Guid.Parse("5175d5bc-246a-466d-ade2-6e45ac05d074")
                },
                new Game
                {
                    Id = Guid.Parse("f972baa1-523e-4d02-8302-6fab1b6efae6"),
                    Title = "The Adventures of Bayou Billy",
                    Description = "CIB",
                    Condition = "Used",
                    Price = 31.49M,
                    ImageUrl = "https://en.wikipedia.org/wiki/The_Adventures_of_Bayou_Billy#/media/File:Bayou_Billy_box.jpg",
                    PlatformId = Guid.Parse("bb740562-775e-4c4c-be2d-28baa35c012d")
                },
                new Game
                {
                    Id = Guid.Parse("8e8b4184-64cd-4fcc-9471-c20984a8e383"),
                    Title = "Super Metroid",
                    Description = "CIB",
                    Condition = "Near mint",
                    Price = 327.63M,
                    ImageUrl = "https://en.wikipedia.org/wiki/Super_Metroid#/media/File:Smetroidbox.jpg",
                    PlatformId = Guid.Parse("bb740562-775e-4c4c-be2d-28baa35c012d")
                },
                new Game
                {
                    Id = Guid.Parse("71de21d6-b3f4-4f83-bddf-25b601a59dec"),
                    Title = "Illusion of Gaia",
                    Description = "CIB, include the map",
                    Condition = "Used",
                    Price = 94.74M,
                    ImageUrl = "https://en.wikipedia.org/wiki/Illusion_of_Gaia#/media/File:Iogbox.jpg",
                    PlatformId = Guid.Parse("5175d5bc-246a-466d-ade2-6e45ac05d074")
                },
                new Game
                {
                    Id = Guid.Parse("67a8c728-6276-429e-8a66-bec209b208e6"),
                    Title = "GoldenEye 007",
                    Description = "CIB",
                    Condition = "Near mint",
                    Price = 76.38M,
                    ImageUrl = "https://en.wikipedia.org/wiki/GoldenEye_007_(1997_video_game)#/media/File:GoldenEye007box.jpg",
                    PlatformId = Guid.Parse("bb740562-775e-4c4c-be2d-28baa35c012d")
                },
            };

            modelBuilder.Entity<Game>().HasData(games);

            // Seed data for Accessory
            var accessory = new List<Accessory>
            {
                new Accessory
                {
                    Id = Guid.Parse("625ee88a-edab-4556-90a3-37146ab84af1"),
                    Name = "Nintendo 64 controller",
                    Description = "Black",
                    Condition = "Used",
                    Price = 60.00M,
                    ImageUrl = "https://en.wikipedia.org/wiki/Nintendo_64_controller#/media/File:N64-Controller-Gray.jpg",
                    PlatformId = Guid.Parse("bb740562-775e-4c4c-be2d-28baa35c012d")
                },

            };

            modelBuilder.Entity<Accessory>().HasData(accessory);
        }
    }
}
