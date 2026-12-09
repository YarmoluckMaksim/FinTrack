# FinTrack — правила проекта

ASP.NET Core MVC, .NET 10 (`net10.0`), EF Core 10 + SQLite (`fintrack.db`). Решение: `FinTrack.slnx`.

## Слои и зависимости
- `FinTrack.Shared` — без зависимостей (enum'ы, общие типы).
- `FinTrack.Business` → Shared. Сущности, `IEntity`/`Entity`, `DomainException`, бизнес-правила.
- `FinTrack.Data` → Business, Shared. `FinTrackDbContext`, `DbSeeder`, `AddData()`.
- `FinTrack.Application` → Business, Data, Shared. Прикладные сервисы, DTO, `AddApplication()` (внутри вызывает `AddData()`), инициализация БД.
- `FinTrack.Web` → Application, Shared. `DisableTransitiveProjectReferences=true`.
- Web **НЕ** ссылается на Data/Business и **не** использует EF Core (никаких `DbContext`, `Microsoft.EntityFrameworkCore` в Web).
- Не добавлять ProjectReference в обход этой схемы.
- EF Core подключён в Data с `PrivateAssets="compile"`: в Application и Web он недоступен при компиляции (только runtime). Application не трогает `FinTrackDbContext` напрямую — доступ к данным только через публичные интерфейсы Data (`IDataInitializer`, репозитории `I…Repository`, `IUnitOfWork`), реализации в Data — `internal`. Не добавлять пакет EF в Application/Web.

## Web
- Весь UI строго по `docs/design.md` (макет: `docs/mockup.png`).
- Контроллеры тонкие: ViewModel → сервис Application (через интерфейс) → View.
- Никакой бизнес-логики и `DbContext` в контроллерах и View.
- View работают только с ViewModel/DTO, не с сущностями.

## Business / Application
- Бизнес-правила — в Business, методами сущностей; нарушения — `DomainException`.
- Прикладная логика (права, текущий пользователь, сохранение, транзакции) — в Application-сервисах за интерфейсами.
- Сервисы возвращают DTO, а не сущности.
- Денежные суммы (баланс, бюджеты, итоги) считаются в Business в памяти (методы сущностей / доменная логика), а не через `SUM`/`ORDER BY`/сравнения по суммам в SQL: SQLite хранит `decimal` как TEXT, такие запросы дают неверный результат или не транслируются. Из БД загружать нужные записи, агрегировать в C#.
- Коллекции навигаций: lazy через private backing field (`private List<T>? _items; public ICollection<T> Items => _items ??= [];`) + в конфигурации сущности `HasField("_items")`.
- В Business нет EF-атрибутов (`[Key]`, `[Required]`, `[MaxLength]`, `[Index]` …); вся настройка БД — Fluent API в Data через `IEntityTypeConfiguration<T>` (`Data/Configurations`, подключаются `ApplyConfigurationsFromAssembly`).
- Сущности создаются фабрикой (`User.Create(...)`) с валидацией → `DomainException` с ключом `ERR_…` (ключ = `Message`, переводится в Web из .resx); для EF — private конструктор.
- Unit of Work: репозитории **НЕ** вызывают `SaveChanges()`; `IUnitOfWork` (Data) вызывается один раз в конце метода сервиса Application.
- Observer-уведомления (`ITransactionObserver`) — только после успешного `SaveChanges()`.
- Повторяющиеся платежи: `RecurringPaymentWorker : BackgroundService` в Web, создаёт scope через `IServiceScopeFactory` и вызывает только `IRecurringPaymentService` (никакой логики/данных в самом воркере).
- Ошибки бизнес-правил Application отдаёт в Web как `ServiceResult` с ключом `ERR_…` (Web не видит `DomainException`).

## Аутентификация
- Встроенный Cookie Authentication (без ASP.NET Identity; из Identity используется только `PasswordHasher` за `IPasswordHasher` в Application — без ручной криптографии).
- `[Authorize]` глобально (`AuthorizeFilter`), `[AllowAnonymous]` только на `AuthController` и `Home/Error`.
- Текущий пользователь — `ICurrentUser` (Application), реализация `HttpCurrentUser` в Web.
- Seed-пользователь: `demo@fintrack.cz` / `Demo123!`.

## Локализация
- Все UI-тексты только из `FinTrack.Web/Resources/Language.resx` (en, нейтральный) + `Language.cs-CZ.resx` (чешский). Хардкод текста во View/контроллерах запрещён.
- Новый ключ добавлять сразу в оба файла.
- Ключи UPPER_SNAKE с префиксом: `LBL_` (подписи), `BTN_` (кнопки), `MSG_` (сообщения), `ERR_` (ошибки), `TTL_` (заголовки), `NAV_` (навигация).
- Доступ: `IStringLocalizer<FinTrack.Web.Resources.Language>`; во View уже внедрён как `L` (`_ViewImports.cshtml`).
- Культура по умолчанию `cs-CZ` (Accept-Language игнорируется; смена — `?culture=en-US` или cookie).

## Стиль кода
- Идентификаторы на английском; private поля с префиксом `_`.
- Block-scoped namespaces (`namespace X { ... }`), не file-scoped.
- Короткие комментарии на чешском.

## База данных
- Без ASP.NET Identity (кроме `PasswordHasher`, см. «Аутентификация»).
- Без миграций: `EnsureCreated()` + `DbSeeder` при старте (`IServiceProvider.InitializeDatabase()` из Application → `IDataInitializer` в Data).
- При изменении модели удалить `fintrack.db` — пересоздастся с seed-данными.

## Команды
- Сборка: `dotnet build`
- Запуск: `dotnet run --project FinTrack.Web`
