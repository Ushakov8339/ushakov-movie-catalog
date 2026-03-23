// Хранение жанров, «База» Dictionary для быстрого поиска по id

namespace CollectionsOopExample.Repositories;

using CollectionsOopExample.Entities;

public class GenreRepository : IGenreRepository
{
    /// <summary>
    /// Словарь: ключ - id жанра, значение - объект
    /// </summary>
    private readonly Dictionary<string, Genre> _genres = [];

    public void Add(Genre genre) => _genres[genre.Id] = genre;

    public Genre? GetById(string id) => _genres.TryGetValue(id, out var g) ? g : null;

    public IReadOnlyList<Genre> GetAll() => _genres.Values.ToList();
}

