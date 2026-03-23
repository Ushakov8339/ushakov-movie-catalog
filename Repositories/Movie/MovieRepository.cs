// Хранение фильмов в памяти. «База данных» один List
// Видимость данных: коллекция объявлена явно в классе

namespace CollectionsOopExample.Repositories;

using CollectionsOopExample.Entities;

public class MovieRepository : IMovieRepository
{
    /// <summary>
    /// База данных: список фильмов
    /// </summary>
    private readonly List<Movie> _movies = [];

    public void Add(Movie movie) => _movies.Add(movie);

    public Movie? GetById(int id) => _movies.FirstOrDefault(m => m.Id == id);
    
    public Movie? GetByTitle(string title) => _movies.FirstOrDefault(m => m.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
    
    public IReadOnlyList<Movie> GetAll() => _movies;
}

