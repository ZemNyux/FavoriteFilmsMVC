# FavoriteFilmsMVC

![C#](https://img.shields.io/badge/C%23-.NET-512BD4?style=flat-square&logo=csharp&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?style=flat-square&logo=.net&logoColor=white)
![EF Core](https://img.shields.io/badge/Entity%20Framework-Core-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-DB-CC2927?style=flat-square&logo=microsoftsqlserver&logoColor=white)
![i18n](https://img.shields.io/badge/i18n-uk%20%2F%20en%20%2F%20fr-blue?style=flat-square)

Приложение на **ASP.NET Core MVC**: список ТОП-10 любимых фильмов с полноценным CRUD, хранением в SQL Server через Entity Framework Core и карточками с постерами. Интерфейс мультиязычный: украинский, английский и французский.

## Возможности

- CRUD-операции с фильмами: добавление, просмотр, редактирование, удаление
- Карточки фильмов с постерами (URL картинки хранится в базе)
- Миграции EF Core и кастомные атрибуты валидации (`ValidationAttributes`)
- Работа с реальной базой данных SQL Server (`FavoriteFilmsDb`)
- **Мультиязычный интерфейс (uk / en / fr)** — frontend-локализация через `IStringLocalizer` + `.resx`

## Скриншоты

<img width="1276" height="865" alt="Главная страница" src="https://github.com/user-attachments/assets/1b239cf5-2abe-4703-8b0e-6c5c7a022dbb" />

<img width="1275" height="874" alt="Карточка фильма" src="https://github.com/user-attachments/assets/5cbbb718-d5f6-429e-afae-c33d8035a661" />

## Технологии

| Слой | Технология |
| --- | --- |
| Backend | ASP.NET Core MVC, C# |
| ORM | Entity Framework Core |
| БД | Microsoft SQL Server |
| Валидация | Data Annotations + кастомные атрибуты |
| Локализация | IStringLocalizer, .resx, RequestLocalization |

## Запуск

1. Клонировать репозиторий:
   ```bash
   git clone https://github.com/ZemNyux/FavoriteFilmsMVC.git
   cd FavoriteFilmsMVC
   ```
2. Проверить строку подключения к SQL Server в `FavoriteFilmsMVC/appsettings.json`.
3. Применить миграции и запустить:
   ```bash
   dotnet ef database update
   dotnet run
   ```

## Локализация (ДЗ: многоязычный сайт)

Домашнее задание: сделать сайт многоязычным (2–3 языка), достаточно локализации frontend. Реализовано **3 языка: украинский, английский, французский**.

Как это работает:

- **Переключатель языков UA / EN / FR** — в навбаре. Выбор сохраняется в cookie (`CookieRequestCultureProvider`), поэтому держится между перезагрузками страниц.
- **`Program.cs`**: `AddLocalization(options => options.ResourcesPath = "Resources")` + middleware `RequestLocalization` с поддержкой культур `uk`, `en`, `fr` (по умолчанию — украинская). Порядок провайдеров по умолчанию: query string `?culture=xx&ui-culture=xx` → cookie → заголовок `Accept-Language`.
- **Ресурсы**: `Resources/SharedResource.cs` (маркерный класс) + три файла переводов — `SharedResource.resx` (украинский, базовый), `SharedResource.en.resx`, `SharedResource.fr.resx`.
- **Представления**: через `_ViewImports.cshtml` во все views инжектится `IStringLocalizer<SharedResource>` как `Loc`; тексты интерфейса заменены на `@Loc["ключ"]` — заголовки, кнопки, лейблы форм, навигация, футер.
- `<html lang="">` в `_Layout.cshtml` выставляется динамически из текущей UI-культуры — это важно для доступности (screen readers) и SEO.

Проверить можно и без cookie — просто добавьте к адресу:

```
/?culture=en&ui-culture=en
/?culture=fr&ui-culture=fr
/?culture=uk&ui-culture=uk
```

## Заметки из практики

Во время разработки столкнулся с двумя классическими проблемами — и разобрался в обеих:

1. **Постеры не отображались.** Ссылки на картинки брал из Википедии, но часть URL не работала. Разбирался с миграциями и NuGet-пакетами, затем правил ссылки через SQL Server Object Explorer в VS (`FavoriteFilmsDb` → `dbo.Movies` → правка `PosterUrl`).
2. **Фильмы не добавлялись — в консоли только SELECT без INSERT.** Это типичное поведение ASP.NET Core MVC: `ModelState.IsValid` возвращал `false`, и контроллер молча возвращал форму обратно. Причина — поле `PosterUrl`, в которое приходило пустое значение. После правки валидации в методе `Create` INSERT заработал как надо.

## Связанные проекты

- [FavoriteFilmsWebAPI](https://github.com/ZemNyux/FavoriteFilmsWebAPI) — REST-версия того же домена
- [favorite-films-frontend](https://github.com/ZemNyux/favorite-films-frontend) — React-клиент к API
