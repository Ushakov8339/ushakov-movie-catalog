// Абстракция доступа к жанрам D-SOLID

namespace CollectionsOopExample.Repositories;

using CollectionsOopExample.Entities;

public interface IGenreRepository
{
    void Add(Genre genre);
    Genre? GetById(string id);
    IReadOnlyList<Genre> GetAll();
}

