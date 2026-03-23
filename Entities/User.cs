// Пользователь: данные для написания рецензий

namespace CollectionsOopExample.Entities;

public class User
{
    public User(int id, string name, string email)
    {
        Id = id;
        Name = name;
        Email = email;
    }

    /// <summary>
    /// Идентификатор пользователя
    /// </summary>
    public int Id { get; }

    /// <summary>
    /// Имя пользователя
    /// </summary>
    public string Name { get; set; } = "";

    /// <summary>
    /// Адрес электронной почты
    /// </summary>
    public string Email { get; set; } = "";
}

