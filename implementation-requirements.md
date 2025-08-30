# Требования к реализации системы планирования обеспечения пациентов

## Архитектура проекта

### Структура решения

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

### Технологический стек

- **.NET 8** с Entity Framework Core
- **PostgreSQL** с Npgsql (стандартный образ)
- **Docker Compose** для локальной разработки
- **Mapperly** для маппинга
- **FluentValidation** для валидации
- **Razor Pages** для веб-интерфейса

## Архитектурные решения

### 1. Слои архитектуры

- **Presentation Layer**: Razor Pages
- **Application Layer**: Services, Business Logic
- **Domain Layer**: Entities, Value Objects
- **Infrastructure Layer**: DbContext, Data Access

### 2. Ключевые принципы

- **Domain-Driven Design** для бизнес-логики
- **DbContext** напрямую в сервисах (без Repository Pattern)
- **Services** для бизнес-логики
- **Синхронный импорт** с валидацией и возвратом результата

### 3. Docker Compose

```yaml
version: '3.8'
services:
  web:
    build:
      context: .
      dockerfile: docker/Dockerfile.web
    ports:
      - "5000:80"
    depends_on:
      - db
    environment:
      - ConnectionStrings__DefaultConnection=Host=db;Database=recipe_planning;Username=postgres;Password=password

  db:
    image: postgres:15
    environment:
      - POSTGRES_DB=recipe_planning
      - POSTGRES_USER=postgres
      - POSTGRES_PASSWORD=password
    ports:
      - "5432:5432"
    volumes:
      - postgres_data:/var/lib/postgresql/data

volumes:
  postgres_data:
```

## Основные сущности

### 1. Patient (Пациент)

```csharp
public class Patient
{
    public int Id { get; set; }
    public string FullName { get; set; }        // PAT_FIO
    public string CardNumber { get; set; }      // CARD_NUMB
    
    // Navigation properties
    public ICollection<Prescription> Prescriptions { get; set; }
    public ICollection<PatientMedicationNeed> MedicationNeeds { get; set; }
}
```

### 2. Prescription (Рецепт)

```csharp
public class Prescription
{
    public int Id { get; set; }
    public string PrescriptionNumber { get; set; }    // REC_NUMB
    public DateTime PrescriptionDate { get; set; }    // REC_DATE
    public int ExpirationPeriod { get; set; }         // REC_EXPPERIOD
    public bool IsRealised { get; set; }              // IS_REALISED
    public DateTime? ReleaseDate { get; set; }        // RELEASE_DATE
    public bool IsRevoked { get; set; }               // IS_REVOKED
    public bool IsDeleted { get; set; }               // IS_DELETE
    public decimal PackCount { get; set; }            // PACK_COUNT
    public int PackNumber { get; set; }               // PACK_NUMB
    
    // Foreign keys
    public int PatientId { get; set; }
    public int MedicationId { get; set; }
    public int DoctorId { get; set; }
    public int PrivilegeId { get; set; }
    
    // Navigation properties
    public Patient Patient { get; set; }
    public Medication Medication { get; set; }
    public Doctor Doctor { get; set; }
    public Privilege Privilege { get; set; }
}
```

### 3. Medication (Лекарственный препарат)

```csharp
public class Medication
{
    public int Id { get; set; }
    public string Name { get; set; }              // MED_NAME
    public string Dose { get; set; }              // DOSE
    public string DosageForm { get; set; }        // MF_NAME
    
    // Navigation properties
    public ICollection<Prescription> Prescriptions { get; set; }
    public ICollection<PatientMedicationNeed> PatientNeeds { get; set; }
}
```

### 4. Privilege (Льгота)

```csharp
public class Privilege
{
    public int Id { get; set; }
    public string PrivilegeType { get; set; }     // PRIV_TYPE
    public string RecipeType { get; set; }        // REC_TYPE
    public string FinanceSource { get; set; }     // FINSOURCE_NAME
    public string CategoryCode { get; set; }      // CAT_PRIV
    
    // Navigation properties
    public ICollection<Prescription> Prescriptions { get; set; }
}
```

### 5. Doctor (Врач)

```csharp
public class Doctor
{
    public int Id { get; set; }
    public string FullName { get; set; }          // EMP_FIO
    
    // Navigation properties
    public ICollection<Prescription> Prescriptions { get; set; }
}
```

### 6. PatientMedicationNeed (Потребность пациента в препарате)

```csharp
public class PatientMedicationNeed
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public int MedicationId { get; set; }
    public decimal DailyNeed { get; set; }        // Потребность в день
    public NeedType NeedType { get; set; }        // Тип потребности
    public int? DaysInterval { get; set; }        // Интервал в днях (если не ежедневно)
    public DateTime CreatedAt { get; set; }
    
    // Navigation properties
    public Patient Patient { get; set; }
    public Medication Medication { get; set; }
}

public enum NeedType
{
    Daily,      // N раз в сутки
    Interval    // Раз в N дней
}
```

### 7. CoveragePeriod (Период обеспеченности)

```csharp
public class CoveragePeriod
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public int MedicationId { get; set; }
    public int PrescriptionId { get; set; }
    public DateTime StartDate { get; set; }       // RELEASE_DATE
    public DateTime EndDate { get; set; }         // RELEASE_DATE + Период обеспеченности
    public decimal CoverageDays { get; set; }     // Период обеспеченности в днях
    
    // Navigation properties
    public Patient Patient { get; set; }
    public Medication Medication { get; set; }
    public Prescription Prescription { get; set; }
}
```

## Основные сервисы

### 1. PatientService

```csharp
public interface IPatientService
{
    Task<Patient> GetPatientAsync(int id);
    Task<List<Patient>> SearchPatientsAsync(string patientName);
    Task<List<Patient>> InsertPatientsAsync(List<CreatePatientDto> dtos);
}
```

### 2. PrescriptionService

```csharp
public interface IPrescriptionService
{
    Task<List<Prescription>> GetPatientPrescriptionsAsync(int patientId);
}
```

### 3. CoverageService

```csharp
public interface ICoverageService
{
    Task<CoverageReport> CalculatePatientCoverageAsync(int patientId);
    Task<List<CoveragePeriod>> GetPatientCoveragePeriodsAsync(int patientId);
    Task RecalculateCoverageAsync();
}
```

### 4. ImportService

```csharp
public interface IImportService
{
    Task<ImportResult> ImportXmlAsync(IFormFile file);
}
```

### 5. PatientMedicationNeedService

```csharp
public interface IPatientMedicationNeedService
{
    Task<PatientMedicationNeed> GetPatientMedicationNeedAsync(int patientId, int medicationId);
    Task<PatientMedicationNeed> SetPatientMedicationNeedAsync(int patientId, int medicationId, SetNeedDto dto);
    Task<List<PatientMedicationNeed>> GetPatientNeedsAsync(int patientId);
}
```

## API Endpoints (Razor Pages)

### 1. Пациенты

- `GET /patients` - список пациентов
- `GET /patients/{id}` - карточка пациента
- `GET /patients/search` - поиск пациентов

### 2. Обеспеченность

- `GET /patients/{id}/coverage` - обеспеченность пациента

### 3. Потребности

- `GET /patients/{id}/needs` - потребности пациента
- `POST /patients/{id}/needs` - установка потребности
- `PUT /patients/{id}/needs/{medicationId}` - изменение потребности

### 4. Импорт

- `GET /import` - страница импорта
- `POST /import/xml` - **синхронный импорт с валидацией**

## Логика импорта

### 1. Валидация XML

```csharp
public async Task<ValidationResult> ValidateXmlAsync(IFormFile file)
{
    // Проверка структуры XML
    // Валидация обязательных полей
    // Проверка форматов дат
    // Возврат списка ошибок
}
```

### 2. Обработка XML

```csharp
public async Task<ImportResult> ProcessXmlAsync(IFormFile file)
{
    // Парсинг XML
    // Фильтрация: IS_REVOKED = 0, IS_DELETE = 0
    // Проверка существования записей
    // Создание/обновление сущностей
    // Расчет обеспеченности
}
```

### 3. Бизнес-правила импорта

- Импортируем все рецепты: IS_REVOKED = 0, IS_DELETE = 0
- Если запись существует, рецепт игнорируем
- IS_REALISED = 1 - препарат выдан, есть RELEASE_DATE
- IS_REALISED = 0 - препарат не выдан, RELEASE_DATE пустая

## Расчет обеспеченности

### 1. Формула расчета

```
Период обеспеченности (дни) = (PACK_COUNT × Дозировка) / Потребность пациента
Дата начала обеспеченности = RELEASE_DATE
Дата окончания обеспеченности = RELEASE_DATE + Период обеспеченности
```

### 2. Критерии расчета

- Препарат выдан: IS_REALISED = 1 (есть RELEASE_DATE)
- Задана потребность пациента по препарату

### 3. Типы потребности

- **Daily**: N раз в сутки (потребность = N)
- **Interval**: раз в N дней (потребность = 1/N)

## База данных

### 1. Миграции

- Entity Framework Core Migrations
- Автоматическое создание схемы
- Индексы для оптимизации поиска

### 2. Индексы

- Patient.CardNumber
- Prescription.PrescriptionNumber
- Prescription.PatientId
- Prescription.IsRealised
- CoveragePeriod.PatientId
- CoveragePeriod.MedicationId

### 3. Ограничения

- Уникальность PrescriptionNumber
- Уникальность PatientMedicationNeed (PatientId, MedicationId)
- Внешние ключи для всех связей

## Задачи по реализации сервисов

### 1. PatientService - Полная реализация

**Файл:** `src/RecipePlanning.Services/Services/PatientService.cs`

**Требуемые методы:**

- `SearchPatientsAsync(PatientSearchDto searchDto)` - поиск пациентов по ФИО или номеру карты
- `GetPatientByIdAsync(Guid id)` - получение пациента с полной иерархией льгот и препаратов
- `DeletePatientAsync(Guid id)` - удаление пациента (если нет связанных данных)

**Логика `SearchPatientsAsync`:**

```csharp
// Поиск по ФИО (содержит) или номеру карты (точное совпадение)
// Пагинация: Page, PageSize
// Возврат: PatientSearchResultDto с пациентами и метаданными
```

**Логика `GetPatientByIdAsync`:**

```csharp
// Загрузка пациента с Include для всех связанных данных
// Построение иерархии: Patient -> Privileges -> PrivilegeCodes -> Medications
// Группировка льгот по типу (Федеральная/Региональная)
// Группировка кодов льгот по CAT_PRIV
// Для каждого препарата загрузить PatientMedicationNeed и рассчитать CoverageStatus
```

### 2. MedicationService - Полная реализация

**Файл:** `src/RecipePlanning.Services/Services/MedicationService.cs`

**Требуемые методы:**

- `SearchMedicationsAsync(string searchTerm, int page = 1, int pageSize = 20)` - поиск препаратов
- `GetMedicationByIdAsync(Guid id)` - получение препарата с рецептами

**Логика поиска:**

```csharp
// Поиск по названию (содержит), дозировке, форме выпуска
// Пагинация
// Возврат: список MedicationDto с количеством рецептов
```

### 3. PatientMedicationNeedService - Полная реализация

**Файл:** `src/RecipePlanning.Services/Services/PatientMedicationNeedService.cs`

**Требуемые методы:**

- `GetPatientNeedsAsync(Guid patientId)` - все потребности пациента
- `GetPatientNeedByIdAsync(Guid id)` - конкретная потребность
- `CreatePatientNeedAsync(CreatePatientMedicationNeedDto dto)` - создание потребности
- `UpdatePatientNeedAsync(Guid id, UpdatePatientMedicationNeedDto dto)` - обновление потребности
- `DeletePatientNeedAsync(Guid id)` - удаление потребности

**Валидация:**

```csharp
// DailyNeed > 0
// NeedType = Daily: DaysInterval = null
// NeedType = Weekly: DaysInterval = 7
// NeedType = Interval: DaysInterval > 0
// Уникальность: один PatientMedicationNeed на пару (PatientId, MedicationId)
```

### 4. CoverageService - Полная реализация

**Файл:** `src/RecipePlanning.Services/Services/CoverageService.cs`

**Требуемые методы:**

- `GetPatientCoverageReportAsync(Guid patientId)` - отчет по обеспеченности пациента
- `CalculateCoverageForAllPatientsAsync()` - пересчет для всех пациентов
- `CalculateCoverageForPatientAsync(Guid patientId)` - пересчет для конкретного пациента
- `GetPatientMedicationCoverageAsync(Guid patientId, Guid medicationId)` - обеспеченность по препарату

**Логика расчета обеспеченности:**

```csharp
// 1. Получить все рецепты пациента по препарату (IS_REALISED = 1)
// 2. Получить потребность пациента по препарату
// 3. Для каждого рецепта:
//    - StartDate = RELEASE_DATE
//    - CoverageDays = (PACK_COUNT * DailyNeed) / PatientNeed.DailyNeed
//    - EndDate = StartDate + CoverageDays дней
// 4. Объединить пересекающиеся периоды
// 5. Определить CoverageStatus:
//    - Sufficient: обеспеченность > 30 дней
//    - EndingSoon: обеспеченность 7-30 дней
//    - NoCoverage: обеспеченность < 7 дней или нет данных
```

**Формула расчета:**

```csharp
// Для NeedType.Daily: CoverageDays = (PackCount * DailyNeed) / PatientNeed.DailyNeed
// Для NeedType.Weekly: CoverageDays = (PackCount * 7) / PatientNeed.DailyNeed
// Для NeedType.Interval: CoverageDays = (PackCount * DaysInterval) / PatientNeed.DailyNeed
```

### 5. ImportService - Доработка

**Файл:** `src/RecipePlanning.Services/Services/ImportService.cs`

**Доработки:**

- Добавить валидацию XML структуры
- Улучшить обработку ошибок
- Добавить логирование процесса импорта
- Оптимизировать производительность (batch operations)

**Методы для доработки:**

- `ValidateXmlAsync(Stream xmlStream)` - валидация без сохранения
- `GetImportStatisticsAsync()` - статистика импорта

### 6. Маппинг с Mapperly

**Файл:** `src/RecipePlanning.Services/Mappers/`

**Требуемые мапперы:**

- `PatientMapper` - Entity <-> DTO
- `MedicationMapper` - Entity <-> DTO
- `PatientMedicationNeedMapper` - Entity <-> DTO
- `CoverageMapper` - расчет CoverageStatus

**Пример маппера:**

```csharp
[Mapper]
public partial class PatientMapper
{
    public partial PatientDto ToDto(Patient entity);
    public partial PatientSearchResultDto ToSearchResult(List<Patient> entities, int totalCount, int currentPage, int totalPages);
}
```

### 7. Валидация с FluentValidation

**Файл:** `src/RecipePlanning.Services/Validators/`

**Требуемые валидаторы:**

- `CreatePatientMedicationNeedDtoValidator`
- `UpdatePatientMedicationNeedDtoValidator`
- `PatientSearchDtoValidator`

**Пример валидатора:**

```csharp
public class CreatePatientMedicationNeedDtoValidator : AbstractValidator<CreatePatientMedicationNeedDto>
{
    public CreatePatientMedicationNeedDtoValidator()
    {
        RuleFor(x => x.PatientId).NotEmpty();
        RuleFor(x => x.MedicationId).NotEmpty();
        RuleFor(x => x.DailyNeed).GreaterThan(0);
        RuleFor(x => x.NeedType).IsInEnum();
        RuleFor(x => x.DaysInterval)
            .GreaterThan(0)
            .When(x => x.NeedType == NeedType.Interval);
    }
}
```

### 8. Регистрация сервисов

**Файл:** `src/RecipePlanning.Services/DependencyInjection/ServiceCollectionExtensions.cs`

**Добавить:**

```csharp
// Валидаторы
services.AddValidatorsFromAssemblyContaining<CreatePatientMedicationNeedDtoValidator>();

// Мапперы
services.AddMapperly();
```

### Приоритет реализации

**Высокий приоритет:**

1. PatientService.GetPatientByIdAsync - для отображения карточки пациента
2. CoverageService.CalculateCoverageForPatientAsync - для расчета обеспеченности
3. PatientMedicationNeedService - для управления потребностями

**Средний приоритет:**

1. PatientService.SearchPatientsAsync - для поиска
2. MedicationService - для отображения препаратов
3. Валидация и маппинг

**Низкий приоритет:**

1. Оптимизация производительности
2. Расширенное логирование
3. Дополнительные валидации

### Критерии готовности

**Готово к тестированию когда:**

- ✅ Все сервисы реализованы и зарегистрированы
- ✅ Маппинг работает корректно
- ✅ Валидация обрабатывает ошибки
- ✅ Расчет обеспеченности работает по формуле
- ✅ Страницы Razor отображают данные без ошибок
- ✅ Импорт XML создает все необходимые сущности

**Готово к демонстрации когда:**

- ✅ Можно найти пациента по ФИО/карте
- ✅ Отображается иерархия льгот и препаратов
- ✅ Показывается статус обеспеченности
- ✅ Можно создать/изменить потребность пациента
- ✅ Импорт XML работает с валидацией
