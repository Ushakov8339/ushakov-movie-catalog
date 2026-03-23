// Результат запроса «активность пользователя»

namespace CollectionsOopExample.Dto;

public class UserActivityResult
{
    /// <summary>
    /// Имя пользователя
    /// </summary>
    public string UserName { get; set; } = "";

    /// <summary>
    /// Количество написанных рецензий
    /// </summary>
    public int ReviewCount { get; set; }

    /// <summary>
    /// Средняя оценка, которую дает пользователь
    /// </summary>
    public decimal AverageRating { get; set; }
}

