// Хранение пользователей в памяти. «База данных» один List
// Видимость данных: коллекция объявлена явно в классе

namespace CollectionsOopExample.Repositories;

using CollectionsOopExample.Entities;

public class UserRepository : IUserRepository
{
    /// <summary>
    /// База данных: список пользователей
    /// </summary>
    private readonly List<User> _users = [];

    public void Add(User user) => _users.Add(user);

    public User? GetById(int id) => _users.FirstOrDefault(u => u.Id == id);

    public IReadOnlyList<User> GetAll() => _users;
}

