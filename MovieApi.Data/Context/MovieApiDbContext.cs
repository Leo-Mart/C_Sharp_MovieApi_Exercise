using Microsoft.EntityFrameworkCore;
using MovieApi.Core.Interfaces;
using MovieApi.Core.Models;

namespace MovieApi.Data.Context;

public class MovieApiDbContext(DbContextOptions<MovieApiDbContext> options) : DbContext(options), IMovieApiDbContext
{
    public DbSet<Movie> Movie { get; set; } = default!;
    public DbSet<Actor> Actors { get; set; }
    public DbSet<Genre> Genres { get; set; }
    public DbSet<MovieDetails> MovieDetails { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Genre>().HasData(
            new Genre
            {
                Id = Guid.Parse("5d335e7f-b9b1-4d80-8cad-abfa493125b8"),
                Name = "Action",
                Description = "Action movie"
            },
            new Genre
            {
                Id = Guid.Parse("dea218c4-c170-41ed-bfe2-dd25b9037c4c"),
                Name = "Fantasy",
                Description = "A fantasy movie"
            },
            new Genre
            {
                Id = Guid.Parse("faab6ed1-8075-4583-8a99-d6601892cb96"),
                Name = "Cyberpunk",
                Description = "A cyberpunk movie"
            },
            new Genre
            {
                Id = Guid.Parse("037e89c4-d002-4e6a-affd-42bc42082c56"),
                Name = "Documentary",
                Description = "A Documentary"
            }

        );

        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = Guid.Parse("b1d57907-4783-43ef-afa3-f32228a84470"),
                Email = "test@test.se",
                FirstName = "Herr",
                LastName = "Test",
                Password = "password123"
            },
            new User
            {
                Id = Guid.Parse("ba8afb01-d0bf-470d-bbd2-01f92191a22d"),
                Email = "testtest@test.se",
                FirstName = "Fröken",
                LastName = "Test",
                Password = "password123"
            }
        );

        modelBuilder.Entity<Actor>().HasData(
            new Actor
            {
                Id = Guid.Parse("252eb2ae-8204-404d-8a0e-223539403a56"),
                Name = "Viggo Mortensen",
                BirthYear = "1958"
            },
            new Actor
            {
                Id = Guid.Parse("f919f010-152e-4940-98f3-c9d3e2c17847"),
                Name = "Orlando Bloom",
                BirthYear = "1977"
            },
            new Actor
            {
                Id = Guid.Parse("ff3e7149-babc-4009-ba63-f7518597e4e4"),
                Name = "Liv Tyler",
                BirthYear = "1977"
            },
            new Actor
            {
                Id = Guid.Parse("369180e9-b1b3-4013-bfb6-a077b4811c47"),
                Name = "Carrie-Anne Moss",
                BirthYear = "1967"
            },
            new Actor
            {
                Id = Guid.Parse("d0ecbd4d-90ea-4bf2-b6a1-9f9cdc2d28f6"),
                Name = "Keanu Reeves",
                BirthYear = "1964"
            }

        );

        modelBuilder.Entity<MovieDetails>().HasData(
            new MovieDetails
            {
                Id = Guid.Parse("2caf9230-ad96-4d98-a0a3-dddaf5d8c070"),
                Synopsis = "Set in Middle-earth, the story tells of the Dark Lord Sauron, who seeks the One Ring, which contains part of his might, to return to power. The Ring has found its way to the young hobbit Frodo Baggins. The fate of Middle-earth hangs in the balance as Frodo and eight companions (who form the eponymous Fellowship of the Ring) begin their perilous journey to Mount Doom in the land of Mordor, the only place where the Ring can be destroyed",
                Language = "English",
                Budget = 93000000,
                MovieId = Guid.Parse("0e6912ac-43e1-4890-a640-52b092f2ae4f")
            },
            new MovieDetails
            {
                Id = Guid.Parse("ab1ac8dd-5897-4bdd-b1c7-b5eb978265c6"),
                Synopsis = "Frodo and Sam continue their journey toward Mordor to destroy the One Ring, now allied with Gollum, the ring's untrustworthy former bearer. Merry and Pippin escape their orc captors, meet Treebeard the Ent, and help to plan an attack on Isengard, the fortress of Sauron's vassal, the treacherous wizard Saruman. Aragorn, Legolas, and Gimli come to the war-torn nation of Rohan and are reunited with the resurrected Gandalf, before joining king Théoden to fight Saruman's army at the Battle of Helm's Deep. ",
                Language = "English",
                Budget = 94000000,
                MovieId = Guid.Parse("af769cd4-0245-49e6-8254-edc054f33122")
            },
            new MovieDetails
            {
                Id = Guid.Parse("fdbef550-bba9-4e7e-a5b6-ea5ec3604d7a"),
                Synopsis = "It depicts a dystopian future in which humanity is unknowingly trapped inside the Matrix, a simulated reality created by intelligent machines. The plot follows the computer hacker Neo, who is recruited by Morpheus into a rebellion against the machines. ",
                Language = "English",
                Budget = 63000000,
                MovieId = Guid.Parse("4579536e-a102-4646-b2a2-4c2bb744936e")
            }
        );
        modelBuilder.Entity<Movie>().HasData(
            new Movie
            {
                Id = Guid.Parse("0e6912ac-43e1-4890-a640-52b092f2ae4f"),
                Title = "The Lord of the Rings: Fellowship of the Ring",
                Year = "2001",
                Duration = 178,
            },
            new Movie
            {
                Id = Guid.Parse("af769cd4-0245-49e6-8254-edc054f33122"),
                Title = "The Lord of the Rings: Two Towers",
                Year = "2002",
                Duration = 179,
            }, new Movie
            {
                Id = Guid.Parse("4579536e-a102-4646-b2a2-4c2bb744936e"),
                Title = "The Matrix",
                Year = "1999",
                Duration = 136,
            }
        );

        modelBuilder.Entity<Review>().HasData(
            new Review
            {
                Id = Guid.Parse("48d02ff7-ef48-4112-8864-fedff5cf14e0"),
                ReviewerName = "Bengt",
                Comment = "Best Sci-fi movie ever",
                Rating = 5,
                MovieId = Guid.Parse("4579536e-a102-4646-b2a2-4c2bb744936e")
            },
            new Review
            {
                Id = Guid.Parse("419869ef-d680-4778-8e81-181637707ba5"),
                ReviewerName = "Amanda",
                Comment = "worst Sci-fi movie ever",
                Rating = 1,
                MovieId = Guid.Parse("4579536e-a102-4646-b2a2-4c2bb744936e")
            },
            new Review
            {
                Id = Guid.Parse("40bd2204-dd13-4edf-bfa6-3487efbc02e1"),
                ReviewerName = "Pippin",
                Comment = "What about second breakfast?",
                Rating = 3,
                MovieId = Guid.Parse("0e6912ac-43e1-4890-a640-52b092f2ae4f")
            }
        );

        modelBuilder.Entity<Movie>()
            .HasMany(m => m.Actors)
            .WithMany(a => a.Movies)
            .UsingEntity(e => e.HasData(
                new { MoviesId = Guid.Parse("0e6912ac-43e1-4890-a640-52b092f2ae4f"), ActorsId = Guid.Parse("252eb2ae-8204-404d-8a0e-223539403a56") },
                new { MoviesId = Guid.Parse("0e6912ac-43e1-4890-a640-52b092f2ae4f"), ActorsId = Guid.Parse("f919f010-152e-4940-98f3-c9d3e2c17847") },
                new { MoviesId = Guid.Parse("0e6912ac-43e1-4890-a640-52b092f2ae4f"), ActorsId = Guid.Parse("ff3e7149-babc-4009-ba63-f7518597e4e4") },
                new { MoviesId = Guid.Parse("af769cd4-0245-49e6-8254-edc054f33122"), ActorsId = Guid.Parse("252eb2ae-8204-404d-8a0e-223539403a56") },
                new { MoviesId = Guid.Parse("af769cd4-0245-49e6-8254-edc054f33122"), ActorsId = Guid.Parse("f919f010-152e-4940-98f3-c9d3e2c17847") },
                new { MoviesId = Guid.Parse("af769cd4-0245-49e6-8254-edc054f33122"), ActorsId = Guid.Parse("ff3e7149-babc-4009-ba63-f7518597e4e4") },
                new { MoviesId = Guid.Parse("4579536e-a102-4646-b2a2-4c2bb744936e"), ActorsId = Guid.Parse("369180e9-b1b3-4013-bfb6-a077b4811c47") },
                new { MoviesId = Guid.Parse("4579536e-a102-4646-b2a2-4c2bb744936e"), ActorsId = Guid.Parse("d0ecbd4d-90ea-4bf2-b6a1-9f9cdc2d28f6") }
            ));
        //  modelBuilder.Entity<MovieEntity>()
        //     .HasMany(m => m.Actors)
        //     .WithMany(a => a.Movies)
        //     .UsingEntity<Dictionary<string, object>>("ActorMovie"
        //     ).HasData(
        //         new { MoviesId = Guid.Parse("0e6912ac-43e1-4890-a640-52b092f2ae4f"), ActorsId = Guid.Parse("252eb2ae-8204-404d-8a0e-223539403a56") },
        //         new { MoviesId = Guid.Parse("0e6912ac-43e1-4890-a640-52b092f2ae4f"), ActorsId = Guid.Parse("f919f010-152e-4940-98f3-c9d3e2c17847") },
        //         new { MoviesId = Guid.Parse("0e6912ac-43e1-4890-a640-52b092f2ae4f"), ActorsId = Guid.Parse("ff3e7149-babc-4009-ba63-f7518597e4e4") },
        //         new { MoviesId = Guid.Parse("af769cd4-0245-49e6-8254-edc054f33122"), ActorsId = Guid.Parse("252eb2ae-8204-404d-8a0e-223539403a56") },
        //         new { MoviesId = Guid.Parse("af769cd4-0245-49e6-8254-edc054f33122"), ActorsId = Guid.Parse("f919f010-152e-4940-98f3-c9d3e2c17847") },
        //         new { MoviesId = Guid.Parse("af769cd4-0245-49e6-8254-edc054f33122"), ActorsId = Guid.Parse("ff3e7149-babc-4009-ba63-f7518597e4e4") },
        //         new { MoviesId = Guid.Parse("4579536e-a102-4646-b2a2-4c2bb744936e"), ActorsId = Guid.Parse("369180e9-b1b3-4013-bfb6-a077b4811c47") },
        //         new { MoviesId = Guid.Parse("4579536e-a102-4646-b2a2-4c2bb744936e"), ActorsId = Guid.Parse("d0ecbd4d-90ea-4bf2-b6a1-9f9cdc2d28f6") }
        //     );

        modelBuilder.Entity<Movie>()
            .HasMany(m => m.Genres)
            .WithMany(g => g.Movies)
            .UsingEntity(e => e.HasData(
                new { MoviesId = Guid.Parse("0e6912ac-43e1-4890-a640-52b092f2ae4f"), GenresId = Guid.Parse("5d335e7f-b9b1-4d80-8cad-abfa493125b8") },
                new { MoviesId = Guid.Parse("0e6912ac-43e1-4890-a640-52b092f2ae4f"), GenresId = Guid.Parse("dea218c4-c170-41ed-bfe2-dd25b9037c4c") },
                new { MoviesId = Guid.Parse("af769cd4-0245-49e6-8254-edc054f33122"), GenresId = Guid.Parse("5d335e7f-b9b1-4d80-8cad-abfa493125b8") },
                new { MoviesId = Guid.Parse("af769cd4-0245-49e6-8254-edc054f33122"), GenresId = Guid.Parse("dea218c4-c170-41ed-bfe2-dd25b9037c4c") },
                new { MoviesId = Guid.Parse("4579536e-a102-4646-b2a2-4c2bb744936e"), GenresId = Guid.Parse("5d335e7f-b9b1-4d80-8cad-abfa493125b8") },
                new { MoviesId = Guid.Parse("4579536e-a102-4646-b2a2-4c2bb744936e"), GenresId = Guid.Parse("faab6ed1-8075-4583-8a99-d6601892cb96") }
            ));
        // modelBuilder.Entity<MovieEntity>()
        //     .HasMany(m => m.Genres)
        //     .WithMany(g => g.Movies)
        //     .UsingEntity<Dictionary<string, object>>("GenreMovie").HasData(
        //         new { MoviesId = Guid.Parse("0e6912ac-43e1-4890-a640-52b092f2ae4f"), GenresId = Guid.Parse("5d335e7f-b9b1-4d80-8cad-abfa493125b8") },
        //         new { MoviesId = Guid.Parse("0e6912ac-43e1-4890-a640-52b092f2ae4f"), GenresId = Guid.Parse("dea218c4-c170-41ed-bfe2-dd25b9037c4c") },
        //         new { MoviesId = Guid.Parse("af769cd4-0245-49e6-8254-edc054f33122"), GenresId = Guid.Parse("5d335e7f-b9b1-4d80-8cad-abfa493125b8") },
        //         new { MoviesId = Guid.Parse("af769cd4-0245-49e6-8254-edc054f33122"), GenresId = Guid.Parse("dea218c4-c170-41ed-bfe2-dd25b9037c4c") },
        //         new { MoviesId = Guid.Parse("4579536e-a102-4646-b2a2-4c2bb744936e"), GenresId = Guid.Parse("5d335e7f-b9b1-4d80-8cad-abfa493125b8") },
        //         new { MoviesId = Guid.Parse("4579536e-a102-4646-b2a2-4c2bb744936e"), GenresId = Guid.Parse("faab6ed1-8075-4583-8a99-d6601892cb96") }
        //     );
        base.OnModelCreating(modelBuilder);
    }

}
