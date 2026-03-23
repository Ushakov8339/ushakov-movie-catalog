// Рецензия: идентификатор, фильм, пользователь, оценка, текст, дата.

namespace CollectionsOopExample.Entities;

public class Review
{
    public Review(int id, int movieId, int userId, int rating, string text, DateTime createdAt)
    {
        Id = id;
        MovieId = movieId;
        UserId = userId;
        Rating = rating;
        Text = text;
        CreatedAt = createdAt;
    }

    /// <summary>
    /// Идентификатор рецензии
    /// </summary>
    public int Id { get; }

    /// <summary>
    /// Идентификатор фильма
    /// </summary>
    public int MovieId { get; set; }

    /// <summary>
    /// Идентификатор пользователя
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// Оценка фильма (1-10)
    /// </summary>
    public int Rating { get; set; }

    /// <summary>
    /// Текст рецензии
    /// </summary>
    public string Text { get; set; } = "";

    /// <summary>
    /// Дата создания рецензии
    /// </summary>
    public DateTime CreatedAt { get; set; }
}

