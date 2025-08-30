# Система планирования обеспечения пациентов льготными лекарственными средствами

## Описание
Система предназначена для оценки обеспеченности пациентов лекарствами по льготным рецептам. У каждого пациента есть личная карточка с перечислением льгот и препаратов, по каждому препарату рассчитывается обеспеченность на определенный период.

## Технологический стек
- **.NET 8** с Entity Framework Core
- **PostgreSQL** с Npgsql
- **Docker Compose** для локальной разработки
- **Mapperly** для маппинга
- **FluentValidation** для валидации
- **Razor Pages** для веб-интерфейса

## Структура проекта
```
RecipePlanningSystem/
├── src/
│   ├── RecipePlanning.Web/          # ASP.NET Core Web App (Razor Pages)
│   ├── RecipePlanning.Core/         # Domain entities, business logic
│   ├── RecipePlanning.Infrastructure/ # Data access, DbContext
│   └── RecipePlanning.Services/     # Application services
├── docker/
│   └── Dockerfile.web
├── docker-compose.yml
└── README.md
```

## Запуск проекта

### Требования
- Docker Desktop
- .NET 8 SDK (для локальной разработки)

### Запуск через Docker Compose
```bash
# Клонирование репозитория
git clone <repository-url>
cd RecipePlanningSystem

# Запуск через Docker Compose
docker-compose up --build
```

Приложение будет доступно по адресу: http://localhost:5000

### Локальная разработка
```bash
# Восстановление зависимостей
dotnet restore

# Запуск базы данных
docker-compose up db -d

# Применение миграций
cd src/RecipePlanning.Web
dotnet ef database update

# Запуск приложения
dotnet run
```

## Основные функции
1. **Импорт данных** - загрузка рецептов из XML-файлов
2. **Управление пациентами** - создание и редактирование карточек пациентов
3. **Расчет обеспеченности** - автоматический расчет периодов обеспеченности препаратами
4. **Управление потребностями** - настройка потребностей пациентов в препаратах
5. **Отчетность** - просмотр обеспеченности по пациентам

## API Endpoints
- `GET /patients` - список пациентов
- `GET /patients/{id}` - карточка пациента
- `GET /patients/{id}/coverage` - обеспеченность пациента
- `GET /patients/{id}/needs` - потребности пациента
- `GET /import` - страница импорта
- `POST /import/xml` - импорт XML-файла

## База данных
- **PostgreSQL 15**
- Автоматическое создание схемы через Entity Framework Migrations
- Индексы для оптимизации поиска по пациентам

## Разработка
Проект использует архитектуру с разделением на слои:
- **Core** - доменные сущности и бизнес-логика
- **Infrastructure** - доступ к данным и DbContext
- **Services** - сервисы приложения
- **Web** - веб-интерфейс на Razor Pages
