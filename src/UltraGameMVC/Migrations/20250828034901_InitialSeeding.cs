using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace UltraGameMVC.Migrations
{
    /// <inheritdoc />
    public partial class InitialSeeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Platforms",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("115521b4-7484-4426-bc78-bd41a1b1b3ef"), "Nintendo 64" },
                    { new Guid("5175d5bc-246a-466d-ade2-6e45ac05d074"), "Nintendo Entertainment System" },
                    { new Guid("bb740562-775e-4c4c-be2d-28baa35c012d"), "Super Nintendo Entertainment System" }
                });

            migrationBuilder.InsertData(
                table: "Accessories",
                columns: new[] { "Id", "Condition", "Description", "ImageUrl", "Name", "PlatformId", "Price" },
                values: new object[] { new Guid("625ee88a-edab-4556-90a3-37146ab84af1"), "Used", "Black", "https://en.wikipedia.org/wiki/Nintendo_64_controller#/media/File:N64-Controller-Gray.jpg", "Nintendo 64 controller", new Guid("bb740562-775e-4c4c-be2d-28baa35c012d"), 60.00m });

            migrationBuilder.InsertData(
                table: "GameConsoles",
                columns: new[] { "Id", "Condition", "Description", "ImageUrl", "Name", "PlatformId", "Price" },
                values: new object[,]
                {
                    { new Guid("14ceba71-4b51-4777-9b17-46602cf66153"), "", "Complete with 1 controller", "https://en.wikipedia.org/wiki/Nintendo_64#/media/File:N64-Console-Set.png", "Nintendo 64", new Guid("bb740562-775e-4c4c-be2d-28baa35c012d"), 149.50m },
                    { new Guid("6884f7d7-ad1f-4101-8df3-7a6fa7387d81"), "Good condition, the console is not yellow", "Super set complete", "https://en.wikipedia.org/wiki/Super_Nintendo_Entertainment_System#/media/File:SNES-Mod1-Console-Set.jpg", "Super Nintendo Entertainment System", new Guid("bb740562-775e-4c4c-be2d-28baa35c012d"), 362.65m },
                    { new Guid("f7248fc3-2585-4efb-8d1d-1c555f4087f6"), "Used and old", "Action set complete", "https://en.wikipedia.org/wiki/Nintendo_Entertainment_System#/media/File:NES-Console-Set.png", "Nintendo Entertainment System", new Guid("5175d5bc-246a-466d-ade2-6e45ac05d074"), 238.68m }
                });

            migrationBuilder.InsertData(
                table: "Games",
                columns: new[] { "Id", "Condition", "Description", "ImageUrl", "PlatformId", "Price", "Title" },
                values: new object[,]
                {
                    { new Guid("67a8c728-6276-429e-8a66-bec209b208e6"), "Near mint", "CIB", "https://en.wikipedia.org/wiki/GoldenEye_007_(1997_video_game)#/media/File:GoldenEye007box.jpg", new Guid("bb740562-775e-4c4c-be2d-28baa35c012d"), 76.38m, "GoldenEye 007" },
                    { new Guid("67c43a30-4ea3-453f-9dc6-3e44090c1007"), "Used, the map is worn down", "CIB", "https://en.wikipedia.org/wiki/The_Legend_of_Zelda_(video_game)#/media/File:Legend_of_zelda_cover_(with_cartridge)_gold.png", new Guid("5175d5bc-246a-466d-ade2-6e45ac05d074"), 113.69m, "The Legend of Zelda" },
                    { new Guid("71de21d6-b3f4-4f83-bddf-25b601a59dec"), "Used", "CIB, include the map", "https://en.wikipedia.org/wiki/Illusion_of_Gaia#/media/File:Iogbox.jpg", new Guid("5175d5bc-246a-466d-ade2-6e45ac05d074"), 94.74m, "Illusion of Gaia" },
                    { new Guid("8e8b4184-64cd-4fcc-9471-c20984a8e383"), "Near mint", "CIB", "https://en.wikipedia.org/wiki/Super_Metroid#/media/File:Smetroidbox.jpg", new Guid("bb740562-775e-4c4c-be2d-28baa35c012d"), 327.63m, "Super Metroid" },
                    { new Guid("ef916d2a-410c-4e6f-aac3-8363ac970194"), "Used, the letter is tore down a bit", "CIB, include the letter", "https://en.wikipedia.org/wiki/Punch-Out!!_(1987_video_game)#/media/File:Mike_Tyson's_Punch-Out!!_NES_Box.jpg", new Guid("5175d5bc-246a-466d-ade2-6e45ac05d074"), 445.00m, "Mike Tyson's Punch-Out!!" },
                    { new Guid("f972baa1-523e-4d02-8302-6fab1b6efae6"), "Used", "CIB", "https://en.wikipedia.org/wiki/The_Adventures_of_Bayou_Billy#/media/File:Bayou_Billy_box.jpg", new Guid("bb740562-775e-4c4c-be2d-28baa35c012d"), 31.49m, "The Adventures of Bayou Billy" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Accessories",
                keyColumn: "Id",
                keyValue: new Guid("625ee88a-edab-4556-90a3-37146ab84af1"));

            migrationBuilder.DeleteData(
                table: "GameConsoles",
                keyColumn: "Id",
                keyValue: new Guid("14ceba71-4b51-4777-9b17-46602cf66153"));

            migrationBuilder.DeleteData(
                table: "GameConsoles",
                keyColumn: "Id",
                keyValue: new Guid("6884f7d7-ad1f-4101-8df3-7a6fa7387d81"));

            migrationBuilder.DeleteData(
                table: "GameConsoles",
                keyColumn: "Id",
                keyValue: new Guid("f7248fc3-2585-4efb-8d1d-1c555f4087f6"));

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: new Guid("67a8c728-6276-429e-8a66-bec209b208e6"));

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: new Guid("67c43a30-4ea3-453f-9dc6-3e44090c1007"));

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: new Guid("71de21d6-b3f4-4f83-bddf-25b601a59dec"));

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: new Guid("8e8b4184-64cd-4fcc-9471-c20984a8e383"));

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: new Guid("ef916d2a-410c-4e6f-aac3-8363ac970194"));

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: new Guid("f972baa1-523e-4d02-8302-6fab1b6efae6"));

            migrationBuilder.DeleteData(
                table: "Platforms",
                keyColumn: "Id",
                keyValue: new Guid("115521b4-7484-4426-bc78-bd41a1b1b3ef"));

            migrationBuilder.DeleteData(
                table: "Platforms",
                keyColumn: "Id",
                keyValue: new Guid("5175d5bc-246a-466d-ade2-6e45ac05d074"));

            migrationBuilder.DeleteData(
                table: "Platforms",
                keyColumn: "Id",
                keyValue: new Guid("bb740562-775e-4c4c-be2d-28baa35c012d"));
        }
    }
}
