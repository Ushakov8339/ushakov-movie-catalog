// Сервис каталога фильмов: логика + LINQ-запросы. Зависит от интерфейсов репозиториев (D-SOLID)
// LINQ: Where, OrderByDescending, Take, GroupBy, Average, Sum

namespace CollectionsOopExample.Services;

using CollectionsOopExample.Dto;
using CollectionsOopExample.Entities;
using CollectionsOopExample.Repositories;

public class MovieCatalogService : IMovieCatalogService
{
    private readonly IMovieRepository _movieRepo;
    private readonly IGenreRepository _genreRepo;
    private readonly IUserRepository _userRepo;
    private readonly IReviewRepository _reviewRepo;

    public MovieCatalogService(IMovieRepository movieRepo, IGenreRepository genreRepo, IUserRepository userRepo, IReviewRepository reviewRepo)
    {
        _movieRepo = movieRepo;
        _genreRepo = genreRepo;
        _userRepo = userRepo;
        _reviewRepo = reviewRepo;
    }

    public void AddGenre(string id, string name)
    {
        _genreRepo.Add(new Genre(id, name));
    }

    public void AddMovie(int id, string title, string genreId, int releaseYear, decimal imdbRating)
    {
        _movieRepo.Add(new Movie(id, title, genreId, releaseYear, imdbRating));
    }

    public void AddUser(int id, string name, string email)
    {
        _userRepo.Add(new User(id, name, email));
    }

    public void AddReview(int movieId, int userId, int rating, string text)
    {
        var id = _reviewRepo.GetAll().Count + 1;
        _reviewRepo.Add(new Review(id, movieId, userId, rating, text, DateTime.Now));
    }

    // Запрос: поиск по названию фильма
    public IReadOnlyList<Movie> SearchByTitle(string part)
    {
        return _movieRepo.GetAll()
            .Where(m => m.Title.Contains(part, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    // Запрос: топ N по рейтингу 
    public IReadOnlyList<Movie> GetTopByRating(int count)
    {
        return _movieRepo.GetAll()
            .OrderByDescending(m => m.ImdbRating)
            .Take(count)
            .ToList();
    }

    // Запрос: статистика по фильмам 
    public IEnumerable<MovieStatResult> GetStatsByMovie()
    {
        var movies = _movieRepo.GetAll().ToDictionary(m => m.Id, m => m.Title);
        return _reviewRepo.GetAll()
            .GroupBy(r => r.MovieId)
            .Select(g =>
            {
                var title = movies.TryGetValue(g.Key, out var t) ? t : g.Key.ToString();
                return new MovieStatResult 
                { 
                    MovieTitle = title, 
                    ReviewCount = g.Count(), 
                    AverageRating = (decimal)g.Average(r => r.Rating) 
                };
            })
            .OrderByDescending(x => x.ReviewCount)
            .ToList();
    }

    // Запрос: активность пользователей 
    public IEnumerable<UserActivityResult> GetUserActivity()
    {
        var users = _userRepo.GetAll().ToDictionary(u => u.Id, u => u.Name);
        return _reviewRepo.GetAll()
            .GroupBy(r => r.UserId)
            .Select(g =>
            {
                var name = users.TryGetValue(g.Key, out var n) ? n : g.Key.ToString();
                return new UserActivityResult 
                { 
                    UserName = name, 
                    ReviewCount = g.Count(), 
                    AverageRating = (decimal)g.Average(r => r.Rating) 
                };
            })
            .OrderByDescending(x => x.ReviewCount)
            .ToList();
    }

    // Запрос: статистика по жанрам 
    public IEnumerable<GenreStatResult> GetStatsByGenre()
    {
        var genres = _genreRepo.GetAll().ToDictionary(g => g.Id, g => g.Name);
        return _movieRepo.GetAll()
            .GroupBy(m => m.GenreId)
            .Select(g =>
            {
                var name = genres.TryGetValue(g.Key, out var n) ? n : g.Key;
                return new GenreStatResult 
                { 
                    GenreName = name, 
                    MovieCount = g.Count(), 
                    AverageRating = g.Average(m => m.ImdbRating) 
                };
            })
            .OrderByDescending(x => x.AverageRating)
            .ToList();
    }
    
    // Запрос: все отзывы по названию фильма 
    public IReadOnlyList<ReviewDetailResult> GetReviewsByMovieTitle(string movieTitle)
    {
        var movie = _movieRepo.GetByTitle(movieTitle);
        if (movie == null) return [];
        var users = _userRepo.GetAll().ToDictionary(u => u.Id, u => u.Name);
        return _reviewRepo.GetAll()
            .Where(r => r.MovieId == movie.Id)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReviewDetailResult 
            { 
                UserName = users.TryGetValue(r.UserId, out var name) ? name : $"Пользователь {r.UserId}",
                Rating = r.Rating,
                Text = r.Text,
                CreatedAt = r.CreatedAt
            })
            .ToList();
    }

    
}

