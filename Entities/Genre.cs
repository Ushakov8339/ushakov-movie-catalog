// Жанр фильма: идентификатор и название; Справочник для каталога

namespace CollectionsOopExample.Entities;

public class Genre
{
    public Genre(string id, string name)
    {
        Id = id;
        Name = name;
    }

    /// <summary>
    /// Идентификатор жанра
    /// </summary>
    public string Id { get; }

    /// <summary>
    /// Название жанра
    /// </summary>
    public string Name { get; set; } = "";
}

