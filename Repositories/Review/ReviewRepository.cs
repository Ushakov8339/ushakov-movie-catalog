// Хранение рецензий в памяти «База данных» один List
// Видимость данных: коллекция объявлена явно в классе

namespace CollectionsOopExample.Repositories;

using CollectionsOopExample.Entities;

public class ReviewRepository : IReviewRepository
{
    /// <summary>
    /// База данных: список рецензий
    /// </summary>
    private readonly List<Review> _reviews = [];

    public void Add(Review review) => _reviews.Add(review);

    public Review? GetById(int id) => _reviews.FirstOrDefault(r => r.Id == id);

    public IReadOnlyList<Review> GetAll() => _reviews;
}

