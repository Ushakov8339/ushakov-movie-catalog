// Точка входа. Сборка приложения: создаём конкретные репозитории и сервисы,
// передаём сервисы в консольное меню. Связь по D-SOLID - только через интерфейсы.

using CollectionsOopExample.Console;
using CollectionsOopExample.Entities;
using CollectionsOopExample.Repositories;
using CollectionsOopExample.Services;

// 1. Репозитории (слой база данных - коллекции в памяти).
var genreRepo = new GenreRepository();
var movieRepo = new MovieRepository();
var userRepo = new UserRepository();
var reviewRepo = new ReviewRepository();

// 2. Сервисы зависят от интерфейсов репозиториев (D-SOLID).
IMovieCatalogService movieCatalogService = new MovieCatalogService(movieRepo, genreRepo, userRepo, reviewRepo);

// 3. Заполняем тестовыми данными (через сервисы).
SeedData(movieCatalogService);

// 4. Консоль зависит только от интерфейсов сервисов.
var menu = new AppMenu(movieCatalogService);
menu.Run();

static void SeedData(IMovieCatalogService movieCatalogService)
{
    // Добавляем жанры
    movieCatalogService.AddGenre("drama", "Драма");
    movieCatalogService.AddGenre("action", "Боевик");
    movieCatalogService.AddGenre("comedy", "Комедия");
    movieCatalogService.AddGenre("scifi", "Научная фантастика");
    movieCatalogService.AddGenre("thriller", "Триллер");

    // Добавляем фильмы
    movieCatalogService.AddMovie(1, "Семь жизней", "drama", 2008, 8.2m);
    movieCatalogService.AddMovie(2, "Тёмный рыцарь", "action", 2008, 9.0m);
    movieCatalogService.AddMovie(3, "Форрест Гамп", "drama", 1994, 8.8m);
    movieCatalogService.AddMovie(4, "Начало", "scifi", 2010, 8.8m);
    movieCatalogService.AddMovie(5, "Евротур", "comedy", 2004, 7.6m);
    movieCatalogService.AddMovie(6, "Омерзительная восьмёрка", "action", 2016, 8.0m);
    movieCatalogService.AddMovie(7, "Престиж", "thriller", 2006, 8.5m);
    
    // Добавляем пользователей
    movieCatalogService.AddUser(1, "Сережа", "megaserega@mail.ru");
    movieCatalogService.AddUser(2, "Артем", "temicheslicho@mail.ru");
    movieCatalogService.AddUser(3, "Матвей", "genagorin@mail.ru");
    movieCatalogService.AddUser(4, "Тимофей", "timalolpro@mail.ru");

    // Добавляем рецензии
    movieCatalogService.AddReview(1, 1, 8, "Смешной и грустный...");
    movieCatalogService.AddReview(1, 2, 6, "Нормальный фильм, чтобы глянуть вечером");
    movieCatalogService.AddReview(3, 3, 7, "Трогающая история");
    movieCatalogService.AddReview(7, 1, 10, "Лучший фильм Нолана");
    movieCatalogService.AddReview(2, 2, 9, "Отличный боевик");
    movieCatalogService.AddReview(2, 4, 2, "Скучный, мне не понравился");
    movieCatalogService.AddReview(3, 2, 7, "Классика кино");
    movieCatalogService.AddReview(3, 3, 10, "Шедевр киноискусства");
    movieCatalogService.AddReview(5, 1, 9, "Любимая комедия");
    movieCatalogService.AddReview(4, 4, 3, "Ваще ниче не понял");
    movieCatalogService.AddReview(5, 3, 9, "Умора");
    movieCatalogService.AddReview(6, 4, 8, "Держал в напряжении");
    movieCatalogService.AddReview(6, 1, 8, "Долгая история, но 3 часа пролетели быстро");
}
