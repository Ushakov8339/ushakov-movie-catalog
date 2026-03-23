// Абстракция доступа к фильмам D-SOLID

namespace CollectionsOopExample.Repositories;

using CollectionsOopExample.Entities;

public interface IMovieRepository
{
    void Add(Movie movie);
    Movie? GetById(int id);
    Movie? GetByTitle(string title);
    IReadOnlyList<Movie> GetAll();
}

