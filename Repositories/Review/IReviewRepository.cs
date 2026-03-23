// Абстракция доступа к рецензиям D-SOLID

namespace CollectionsOopExample.Repositories;

using CollectionsOopExample.Entities;

public interface IReviewRepository
{
    void Add(Review review);
    Review? GetById(int id);
    IReadOnlyList<Review> GetAll();
}

