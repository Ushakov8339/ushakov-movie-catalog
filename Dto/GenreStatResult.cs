// Результат запроса «статистика по жанру»

namespace CollectionsOopExample.Dto;

public class GenreStatResult
{
    /// <summary>
    /// Название жанра
    /// </summary>
    public string GenreName { get; set; } = "";

    /// <summary>
    /// Количество фильмов в жанре
    /// </summary>
    public int MovieCount { get; set; }

    /// <summary>
    /// Средний рейтинг фильмов в жанре
    /// </summary>
    public decimal AverageRating { get; set; }
}

