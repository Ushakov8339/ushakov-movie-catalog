// Консольный слой: бесконечное меню. Зависит только от интерфейсов сервисов (D-SOLID)
// Не создаёт сервисы и репозитории получает их извне
// Результаты сервисов выводим через свойства DTO, без кортежей

namespace CollectionsOopExample.Console;
using CollectionsOopExample.Services;

public class AppMenu
{
    private readonly IMovieCatalogService _movieCatalogService;

    public AppMenu(IMovieCatalogService movieCatalogService)
    {
        _movieCatalogService = movieCatalogService;
    }

    /// <summary>
    /// Бесконечный цикл меню: показ пунктов, ввод выбора, выполнение, снова меню.
    /// </summary>
    public void Run()
    {
        while (true)
        {
            PrintMenu();
            var key = System.Console.ReadLine()?.Trim() ?? "";

            if (key == "0") break;

            switch (key)
            {
                case "1": ShowMovieSearch(); break;
                case "2": ShowTopMoviesByRating(); break;
                case "3": ShowMovieStats(); break;
                case "4": ShowUserActivity(); break;
                case "5": ShowGenreStats(); break;
                case "6": ShowReviewsByMovie(); break;
                default:
                    System.Console.WriteLine("Неизвестный пункт.");
                    break;
            }

            System.Console.WriteLine();
        }

        System.Console.WriteLine("Выход.");
    }

    private void PrintMenu()
    {
        System.Console.WriteLine("--- Кинотека ---");
        System.Console.WriteLine("1 — Поиск фильма по названию");
        System.Console.WriteLine("2 — Топ-5 фильмов по рейтингу");
        System.Console.WriteLine("3 — Статистика по фильмам");
        System.Console.WriteLine("4 — Активность пользователей");
        System.Console.WriteLine("5 — Статистика по жанрам");
        System.Console.WriteLine("6 — Все отзывы по фильму");
        System.Console.WriteLine("0 — Выход");
        System.Console.Write("Выбор: ");
    }

    private void ShowMovieSearch()
    {
        System.Console.Write("Введите часть названия фильма: ");
        var part = System.Console.ReadLine()?.Trim() ?? "фильм";
        var list = _movieCatalogService.SearchByTitle(part);
        System.Console.WriteLine("Найдено фильмов:");
        foreach (var m in list)
            System.Console.WriteLine($"  {m.Title} ({m.ReleaseYear}) [{m.GenreId}] — {m.ImdbRating}/10");
        if (list.Count == 0) System.Console.WriteLine("  Ничего не найдено.");
    }

    private void ShowTopMoviesByRating()
    {
        var list = _movieCatalogService.GetTopByRating(5);
        System.Console.WriteLine("Топ-5 фильмов по рейтингу:");
        foreach (var m in list)
            System.Console.WriteLine($"  {m.Title} ({m.ReleaseYear}) — {m.ImdbRating}/10");
    }

    private void ShowMovieStats()
    {
        System.Console.WriteLine("Статистика по фильмам:");
        foreach (var item in _movieCatalogService.GetStatsByMovie())
            System.Console.WriteLine($"  {item.MovieTitle}: рецензий {item.ReviewCount}, средняя оценка {item.AverageRating:F1}");
    }

    private void ShowUserActivity()
    {
        System.Console.WriteLine("Активность пользователей:");
        foreach (var item in _movieCatalogService.GetUserActivity())
            System.Console.WriteLine($"  {item.UserName}: рецензий {item.ReviewCount}, средняя оценка {item.AverageRating:F1}");
    }

    private void ShowGenreStats()
    {
        System.Console.WriteLine("Статистика по жанрам:");
        foreach (var item in _movieCatalogService.GetStatsByGenre())
            System.Console.WriteLine($"  {item.GenreName}: фильмов {item.MovieCount}, средний рейтинг {item.AverageRating:F1}");
    }
    private void ShowReviewsByMovie()
    {
        System.Console.Write("Введите название фильма: ");
        var title = System.Console.ReadLine()?.Trim() ?? "";
        var reviews = _movieCatalogService.GetReviewsByMovieTitle(title);
        System.Console.WriteLine("Отзывы по фильму:");
        foreach (var r in reviews)
            System.Console.WriteLine($"  {r.UserName} ({r.Rating}/10): {r.Text}");
        if (reviews.Count == 0) System.Console.WriteLine("  Ничего не найдено.");
    }
    
}

