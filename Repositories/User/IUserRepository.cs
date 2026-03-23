// Абстракция доступа к пользователям D-SOLID

namespace CollectionsOopExample.Repositories;

using CollectionsOopExample.Entities;

public interface IUserRepository
{
    void Add(User user);
    User? GetById(int id);
    IReadOnlyList<User> GetAll();
}

