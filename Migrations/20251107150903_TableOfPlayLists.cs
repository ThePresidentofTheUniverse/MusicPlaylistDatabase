using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MusicPlaylistDatabase.Migrations
{
    /// <inheritdoc />
    public partial class TableOfPlayLists : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PlayLists",
                columns: table => new
                {
                    PlayListID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlaylistName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PlayListDuration = table.Column<TimeSpan>(type: "time", nullable: false),
                    PlayListTotalTracks = table.Column<int>(type: "int", nullable: false),
                    PlayListImage = table.Column<byte[]>(type: "varbinary(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayLists", x => x.PlayListID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlayLists");
        }
    }
}
