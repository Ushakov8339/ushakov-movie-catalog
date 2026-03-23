// Фильм: id, название, жанр, год выпуска, рейтинг IMDb.

namespace CollectionsOopExample.Entities;

public class Movie
{
    public Movie(int id, string title, string genreId, int releaseYear, decimal imdbRating)
    {
        Id = id;
        Title = title;
        GenreId = genreId;
        ReleaseYear = releaseYear;
        ImdbRating = imdbRating;
    }

    /// <summary>
    /// Идентификатор фильма
    /// </summary>
    public int Id { get; }

    /// <summary>
    /// Название фильма
    /// </summary>
    public string Title { get; set; } = "";

    /// <summary>
    /// Идентификатор жанра
    /// </summary>
    public string GenreId { get; set; } = "";

    /// <summary>
    /// Год выпуска фильма
    /// </summary>
    public int ReleaseYear { get; set; }

    /// <summary>
    /// Рейтинг IMDb (0.0 - 10.0)
    /// </summary>
    public decimal ImdbRating { get; set; }
}

