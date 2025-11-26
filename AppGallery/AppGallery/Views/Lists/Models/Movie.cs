using System.Text.RegularExpressions;

namespace AppGallery.Views.Lists.Models;

public class Movie
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public TimeSpan Duration { get; set; }
    public short LaunchYear { get; set; }

    public override string ToString()
    {
        return $"{Id} - {Name} - {LaunchYear}";
    }
}

public class GroupedMovie : List<Movie>
{
    public string CompanyName { get; set; } = string.Empty;
}

public class MovieList
{
    public static List<GroupedMovie> GetGroupedList()
    {
        List<Movie> disney =
        [
            new()
            {
                Id = 1,
                Name = "The Shaw shank Redemption",
                Description =
                    "Two imprisoned men bond over a number of years, finding solace and eventual redemption through acts of common decency.",
                Duration = TimeSpan.FromMinutes(142),
                LaunchYear = 1994
            },
            new()
            {
                Id = 2,
                Name = "The Godfather",
                Description =
                    "The aging patriarch of an organized crime dynasty transfers control of his clandestine empire to his reluctant son.",
                Duration = TimeSpan.FromMinutes(175),
                LaunchYear = 1972
            }
        ];

        GroupedMovie disneyGroup = new() { CompanyName = "Disney" };
        disneyGroup.AddRange(disney);

        List<Movie> warner =
        [
            new()
            {
                Id = 3,
                Name = "The Dark Knight",
                Description =
                    "When the menace known as the Joker wreaks havoc and chaos on the people of Gotham, Batman must accept one of the greatest psychological and physical tests of his ability to fight injustice.",
                Duration = TimeSpan.FromMinutes(152),
                LaunchYear = 2008
            },
            new()
            {
                Id = 4,
                Name = "12 Angry",
                Description =
                    "A jury holdout attempts to prevent a miscarriage of justice by forcing his colleagues to reconsider the evidence.",
                Duration = TimeSpan.FromMinutes(96),
                LaunchYear = 1957
            },
            new()
            {
                Id = 5,
                Name = "Schindler's List",
                Description =
                    "In German-occupied Poland during World War II, industrialist Oskar Schindler gradually becomes concerned for his Jewish workforce after witnessing their",
                Duration = TimeSpan.FromMinutes(195),
                LaunchYear = 1993
            }
        ];

        GroupedMovie warnerGroup = new() { CompanyName = "Warner" };
        warnerGroup.AddRange(warner);

        List<Movie> paramount =
        [
            new()
            {
                Id = 6,
                Name = "The Lord of the Rings",
                Description =
                    " A meek Hobbit from the Shire and eight companions set out on a journey to destroy the powerful One Ring and save Middle-earth from the Dark Lord Sauron.",
                Duration = TimeSpan.FromMinutes(178),
                LaunchYear = 2001
            },
            new()
            {
                Id = 7,
                Name = "Pulp Fiction",
                Description =
                    "The lives of two mob hitmen, a boxer, a gangster and his wife, and a pair of diner bandits intertwine in four tales of violence and redemption.",
                Duration = TimeSpan.FromMinutes(154),
                LaunchYear = 1994
            },
            new()
            {
                Id = 8,
                Name = "The Lord of the Rings",
                Description =
                    "A meek Hobbit from the Shire and eight companions set out on a journey to destroy the powerful One Ring and save Middle-earth from the Dark Lord Sauron.",
                Duration = TimeSpan.FromMinutes(201),
                LaunchYear = 2003
            },
            new()
            {
                Id = 9,
                Name = "Forrest Gump",
                Description =
                    "The presidencies of Kennedy and Johnson, the events of Vietnam, Watergate and other historical events unfold from the perspective",
                Duration = TimeSpan.FromMinutes(142),
                LaunchYear = 1994
            },
            new()
            {
                Id = 10,
                Name = "Inception",
                Description =
                    "A thief who steals corporate secrets through the use of dream-sharing technology is given the inverse task of planting an idea into the mind of a C.E.O.",
                Duration = TimeSpan.FromMinutes(148),
                LaunchYear = 2010
            }
        ];

        GroupedMovie paramountGroup = new() { CompanyName = "Paramount" };
        paramountGroup.AddRange(paramount);

        List<GroupedMovie> groupedMovies = [disneyGroup, warnerGroup, paramountGroup];

        return groupedMovies;
    }

    public static List<Movie> GetMovies()
    {
        List<Movie> movies =
        [
            new()
            {
                Id = 1,
                Name = "The Shaw shank Redemption",
                Description =
                    "Two imprisoned men bond over a number of years, finding solace and eventual redemption through acts of common decency.",
                Duration = TimeSpan.FromMinutes(142),
                LaunchYear = 1994
            },
            new()
            {
                Id = 2,
                Name = "The Godfather",
                Description =
                    "The aging patriarch of an organized crime dynasty transfers control of his clandestine empire to his reluctant son.",
                Duration = TimeSpan.FromMinutes(175),
                LaunchYear = 1972
            },
            new()
            {
                Id = 3,
                Name = "The Dark Knight",
                Description =
                    "When the menace known as the Joker wreaks havoc and chaos on the people of Gotham, Batman must accept one of the greatest psychological and physical tests of his ability to fight injustice.",
                Duration = TimeSpan.FromMinutes(152),
                LaunchYear = 2008
            },
            new()
            {
                Id = 4,
                Name = "12 Angry",
                Description =
                    "A jury holdout attempts to prevent a miscarriage of justice by forcing his colleagues to reconsider the evidence.",
                Duration = TimeSpan.FromMinutes(96),
                LaunchYear = 1957
            },
            new()
            {
                Id = 5,
                Name = "Schindler's List",
                Description =
                    "In German-occupied Poland during World War II, industrialist Oskar Schindler gradually becomes concerned for his Jewish workforce after witnessing their",
                Duration = TimeSpan.FromMinutes(195),
                LaunchYear = 1993
            },
            new()
            {
                Id = 6,
                Name = "The Lord of the Rings",
                Description =
                    " A meek Hobbit from the Shire and eight companions set out on a journey to destroy the powerful One Ring and save Middle-earth from the Dark Lord Sauron.",
                Duration = TimeSpan.FromMinutes(178),
                LaunchYear = 2001
            },
            new()
            {
                Id = 7,
                Name = "Pulp Fiction",
                Description =
                    "The lives of two mob hitmen, a boxer, a gangster and his wife, and a pair of diner bandits intertwine in four tales of violence and redemption.",
                Duration = TimeSpan.FromMinutes(154),
                LaunchYear = 1994
            },
            new()
            {
                Id = 8,
                Name = "The Lord of the Rings",
                Description =
                    "A meek Hobbit from the Shire and eight companions set out on a journey to destroy the powerful One Ring and save Middle-earth from the Dark Lord Sauron.",
                Duration = TimeSpan.FromMinutes(201),
                LaunchYear = 2003
            },
            new()
            {
                Id = 9,
                Name = "Forrest Gump",
                Description =
                    "The presidencies of Kennedy and Johnson, the events of Vietnam, Watergate and other historical events unfold from the perspective",
                Duration = TimeSpan.FromMinutes(142),
                LaunchYear = 1994
            },
            new()
            {
                Id = 10,
                Name = "Inception",
                Description =
                    "A thief who steals corporate secrets through the use of dream-sharing technology is given the inverse task of planting an idea into the mind of a C.E.O.",
                Duration = TimeSpan.FromMinutes(148),
                LaunchYear = 2010
            }
        ];
        return movies;
    }
}