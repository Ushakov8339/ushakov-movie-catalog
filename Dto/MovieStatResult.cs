// Результат запроса «статистика по фильму»

namespace CollectionsOopExample.Dto;

public class MovieStatResult
{
    /// <summary>
    /// Название фильма.
    /// </summary>
    public string MovieTitle { get; set; } = "";

    /// <summary>
    /// Количество рецензий по фильму
    /// </summary>
    public int ReviewCount { get; set; }

    /// <summary>
    /// Средняя оценка по всем рецензиям
    /// </summary>
    public decimal AverageRating { get; set; }
}

