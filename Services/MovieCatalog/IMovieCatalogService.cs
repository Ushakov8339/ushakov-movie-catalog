// Абстракция сервиса каталога фильмов. Консоль зависит от интерфейса (D-SOLID)

namespace CollectionsOopExample.Services;

using CollectionsOopExample.Dto;
using CollectionsOopExample.Entities;

public interface IMovieCatalogService
{
    void AddGenre(string id, string name);
    void AddMovie(int id, string title, string genreId, int releaseYear, decimal imdbRating);
    void AddUser(int id, string name, string email);
    void AddReview(int movieId, int userId, int rating, string text);
    IReadOnlyList<Movie> SearchByTitle(string part);
    IReadOnlyList<ReviewDetailResult> GetReviewsByMovieTitle(string movieTitle);
    IReadOnlyList<Movie> GetTopByRating(int count);
    IEnumerable<MovieStatResult> GetStatsByMovie();
    IEnumerable<UserActivityResult> GetUserActivity();
    IEnumerable<GenreStatResult> GetStatsByGenre();
}

