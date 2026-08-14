using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MovieApi.Migrations
{
    /// <inheritdoc />
    public partial class Inital : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Actors",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BirthYear = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Actors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Genres",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genres", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Movie",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Year = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Duration = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movie", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ActorMovie",
                columns: table => new
                {
                    ActorsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MoviesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActorMovie", x => new { x.ActorsId, x.MoviesId });
                    table.ForeignKey(
                        name: "FK_ActorMovie_Actors_ActorsId",
                        column: x => x.ActorsId,
                        principalTable: "Actors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ActorMovie_Movie_MoviesId",
                        column: x => x.MoviesId,
                        principalTable: "Movie",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GenreMovie",
                columns: table => new
                {
                    GenresId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MoviesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GenreMovie", x => new { x.GenresId, x.MoviesId });
                    table.ForeignKey(
                        name: "FK_GenreMovie_Genres_GenresId",
                        column: x => x.GenresId,
                        principalTable: "Genres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GenreMovie_Movie_MoviesId",
                        column: x => x.MoviesId,
                        principalTable: "Movie",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MovieDetails",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Synopsis = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Language = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Budget = table.Column<int>(type: "int", nullable: false),
                    MovieId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovieDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MovieDetails_Movie_MovieId",
                        column: x => x.MovieId,
                        principalTable: "Movie",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Review",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReviewerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    MovieId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Review", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Review_Movie_MovieId",
                        column: x => x.MovieId,
                        principalTable: "Movie",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Actors",
                columns: new[] { "Id", "BirthYear", "Name" },
                values: new object[,]
                {
                    { new Guid("252eb2ae-8204-404d-8a0e-223539403a56"), "1958", "Viggo Mortensen" },
                    { new Guid("369180e9-b1b3-4013-bfb6-a077b4811c47"), "1967", "Carrie-Anne Moss" },
                    { new Guid("d0ecbd4d-90ea-4bf2-b6a1-9f9cdc2d28f6"), "1964", "Keanu Reeves" },
                    { new Guid("f919f010-152e-4940-98f3-c9d3e2c17847"), "1977", "Orlando Bloom" },
                    { new Guid("ff3e7149-babc-4009-ba63-f7518597e4e4"), "1977", "Liv Tyler" }
                });

            migrationBuilder.InsertData(
                table: "Genres",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { new Guid("5d335e7f-b9b1-4d80-8cad-abfa493125b8"), "Action movie", "Action" },
                    { new Guid("dea218c4-c170-41ed-bfe2-dd25b9037c4c"), "A fantasy movie", "Fantasy" },
                    { new Guid("faab6ed1-8075-4583-8a99-d6601892cb96"), "A cyberpunk movie", "Cyberpunk" }
                });

            migrationBuilder.InsertData(
                table: "Movie",
                columns: new[] { "Id", "Duration", "Title", "Year" },
                values: new object[,]
                {
                    { new Guid("0e6912ac-43e1-4890-a640-52b092f2ae4f"), 178, "The Lord of the Rings: Fellowship of the Ring", "2001" },
                    { new Guid("4579536e-a102-4646-b2a2-4c2bb744936e"), 136, "The Matrix", "1999" },
                    { new Guid("af769cd4-0245-49e6-8254-edc054f33122"), 179, "The Lord of the Rings: Two Towers", "2002" }
                });

            migrationBuilder.InsertData(
                table: "ActorMovie",
                columns: new[] { "ActorsId", "MoviesId" },
                values: new object[,]
                {
                    { new Guid("252eb2ae-8204-404d-8a0e-223539403a56"), new Guid("0e6912ac-43e1-4890-a640-52b092f2ae4f") },
                    { new Guid("252eb2ae-8204-404d-8a0e-223539403a56"), new Guid("af769cd4-0245-49e6-8254-edc054f33122") },
                    { new Guid("369180e9-b1b3-4013-bfb6-a077b4811c47"), new Guid("4579536e-a102-4646-b2a2-4c2bb744936e") },
                    { new Guid("d0ecbd4d-90ea-4bf2-b6a1-9f9cdc2d28f6"), new Guid("4579536e-a102-4646-b2a2-4c2bb744936e") },
                    { new Guid("f919f010-152e-4940-98f3-c9d3e2c17847"), new Guid("0e6912ac-43e1-4890-a640-52b092f2ae4f") },
                    { new Guid("f919f010-152e-4940-98f3-c9d3e2c17847"), new Guid("af769cd4-0245-49e6-8254-edc054f33122") },
                    { new Guid("ff3e7149-babc-4009-ba63-f7518597e4e4"), new Guid("0e6912ac-43e1-4890-a640-52b092f2ae4f") },
                    { new Guid("ff3e7149-babc-4009-ba63-f7518597e4e4"), new Guid("af769cd4-0245-49e6-8254-edc054f33122") }
                });

            migrationBuilder.InsertData(
                table: "GenreMovie",
                columns: new[] { "GenresId", "MoviesId" },
                values: new object[,]
                {
                    { new Guid("5d335e7f-b9b1-4d80-8cad-abfa493125b8"), new Guid("0e6912ac-43e1-4890-a640-52b092f2ae4f") },
                    { new Guid("5d335e7f-b9b1-4d80-8cad-abfa493125b8"), new Guid("4579536e-a102-4646-b2a2-4c2bb744936e") },
                    { new Guid("5d335e7f-b9b1-4d80-8cad-abfa493125b8"), new Guid("af769cd4-0245-49e6-8254-edc054f33122") },
                    { new Guid("dea218c4-c170-41ed-bfe2-dd25b9037c4c"), new Guid("0e6912ac-43e1-4890-a640-52b092f2ae4f") },
                    { new Guid("dea218c4-c170-41ed-bfe2-dd25b9037c4c"), new Guid("af769cd4-0245-49e6-8254-edc054f33122") },
                    { new Guid("faab6ed1-8075-4583-8a99-d6601892cb96"), new Guid("4579536e-a102-4646-b2a2-4c2bb744936e") }
                });

            migrationBuilder.InsertData(
                table: "MovieDetails",
                columns: new[] { "Id", "Budget", "Language", "MovieId", "Synopsis" },
                values: new object[,]
                {
                    { new Guid("2caf9230-ad96-4d98-a0a3-dddaf5d8c070"), 93000000, "English", new Guid("0e6912ac-43e1-4890-a640-52b092f2ae4f"), "Set in Middle-earth, the story tells of the Dark Lord Sauron, who seeks the One Ring, which contains part of his might, to return to power. The Ring has found its way to the young hobbit Frodo Baggins. The fate of Middle-earth hangs in the balance as Frodo and eight companions (who form the eponymous Fellowship of the Ring) begin their perilous journey to Mount Doom in the land of Mordor, the only place where the Ring can be destroyed" },
                    { new Guid("ab1ac8dd-5897-4bdd-b1c7-b5eb978265c6"), 94000000, "English", new Guid("af769cd4-0245-49e6-8254-edc054f33122"), "Frodo and Sam continue their journey toward Mordor to destroy the One Ring, now allied with Gollum, the ring's untrustworthy former bearer. Merry and Pippin escape their orc captors, meet Treebeard the Ent, and help to plan an attack on Isengard, the fortress of Sauron's vassal, the treacherous wizard Saruman. Aragorn, Legolas, and Gimli come to the war-torn nation of Rohan and are reunited with the resurrected Gandalf, before joining king Théoden to fight Saruman's army at the Battle of Helm's Deep. " },
                    { new Guid("fdbef550-bba9-4e7e-a5b6-ea5ec3604d7a"), 63000000, "English", new Guid("4579536e-a102-4646-b2a2-4c2bb744936e"), "It depicts a dystopian future in which humanity is unknowingly trapped inside the Matrix, a simulated reality created by intelligent machines. The plot follows the computer hacker Neo, who is recruited by Morpheus into a rebellion against the machines. " }
                });

            migrationBuilder.InsertData(
                table: "Review",
                columns: new[] { "Id", "Comment", "MovieId", "Rating", "ReviewerName" },
                values: new object[,]
                {
                    { new Guid("40bd2204-dd13-4edf-bfa6-3487efbc02e1"), "What about second breakfast?", new Guid("0e6912ac-43e1-4890-a640-52b092f2ae4f"), 3, "Pippin" },
                    { new Guid("419869ef-d680-4778-8e81-181637707ba5"), "worst Sci-fi movie ever", new Guid("4579536e-a102-4646-b2a2-4c2bb744936e"), 1, "Amanda" },
                    { new Guid("48d02ff7-ef48-4112-8864-fedff5cf14e0"), "Best Sci-fi movie ever", new Guid("4579536e-a102-4646-b2a2-4c2bb744936e"), 5, "Bengt" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ActorMovie_MoviesId",
                table: "ActorMovie",
                column: "MoviesId");

            migrationBuilder.CreateIndex(
                name: "IX_GenreMovie_MoviesId",
                table: "GenreMovie",
                column: "MoviesId");

            migrationBuilder.CreateIndex(
                name: "IX_MovieDetails_MovieId",
                table: "MovieDetails",
                column: "MovieId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Review_MovieId",
                table: "Review",
                column: "MovieId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ActorMovie");

            migrationBuilder.DropTable(
                name: "GenreMovie");

            migrationBuilder.DropTable(
                name: "MovieDetails");

            migrationBuilder.DropTable(
                name: "Review");

            migrationBuilder.DropTable(
                name: "Actors");

            migrationBuilder.DropTable(
                name: "Genres");

            migrationBuilder.DropTable(
                name: "Movie");
        }
    }
}
