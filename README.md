# Clinic Appointment API

> **Технічне завдання проєкту:** [docs/TZ.md](docs/TZ.md) — що має бути реалізовано, бізнес-правила, етапи і критерії приймання.

Командний навчальний проєкт з дисципліни **«Серверне вебпрограмування»**.

> Перед початком роботи обов'язково прочитайте [CONTRIBUTING.md](CONTRIBUTING.md)
> та загальні правила курсу в репозиторії
> [server-web-common](../../../server-web-common).

## Стек

- **ASP.NET Core 10** (Web API, контролери)
- **Entity Framework Core 10** + **PostgreSQL** (Npgsql)
- **SignalR** (real-time, з'явиться в задачах)
- **xUnit** + `WebApplicationFactory` (інтеграційні тести)
- **Docker** / Docker Compose (локальна БД)
- **GitHub Actions** (CI: build + test на кожен PR)

## Що потрібно встановити

- [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0) (`dotnet --version` → `10.0.x`)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (або Docker Engine + Compose v2)
- IDE: Visual Studio 2022/2026, JetBrains Rider або VS Code з C# Dev Kit
- Git

## Швидкий старт

```bash
# 1. Створити локальний файл конфігурації та задати власні паролі
cp .env.example .env

# 2. Запустити PostgreSQL у Docker
docker compose up -d db

# 3. Відновити локальні інструменти (dotnet-ef)
dotnet tool restore

# 4. Налаштувати рядок підключення API (замініть значення пароля на POSTGRES_PASSWORD з .env)
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=clinic;Username=postgres;Password=ВАШ_ПАРОЛЬ" --project src/ClinicAppointments.Api

# 5. Запустити API
dotnet run --project src/ClinicAppointments.Api

# 6. Запустити тести
dotnet test
```

### pgAdmin

pgAdmin запускається окремо, лише за профілем `tools`; звичайний запуск БД його не піднімає:

```bash
docker compose --profile tools up -d
```

Відкрийте http://localhost:5050 і увійдіть значеннями `PGADMIN_DEFAULT_EMAIL` та `PGADMIN_DEFAULT_PASSWORD` із `.env`. Сервер **db** буде зареєстрований автоматично. Під час першого підключення до нього введіть `POSTGRES_PASSWORD` із `.env`; сервер використовує внутрішню адресу Compose `db:5432`. Ця адреса не залежить від `POSTGRES_PORT`: змінна задає лише порт, опублікований на хості (`localhost:<POSTGRES_PORT>`), а всередині мережі Compose PostgreSQL завжди слухає `5432`.

`PGADMIN_DEFAULT_PASSWORD` потрібен лише для профілю `tools`: `docker compose up -d db` працює і без нього, а `docker compose --profile tools up -d` завершиться помилкою з підказкою, якщо пароль не задано. Обов'язковою для обох режимів є лише `POSTGRES_PASSWORD`.

Під час першого запуску pgAdmin створює внутрішню конфігураційну базу й імпортує сервер, тому вебінтерфейс може стати доступним приблизно за хвилину після запуску контейнера.

Зупинити сервіси без видалення даних: `docker compose --profile tools down`. Не використовуйте `down -v`, якщо не хочете видалити volume бази.

### Зміна пароля PostgreSQL для наявного volume

`POSTGRES_PASSWORD` використовується лише під час **першої** ініціалізації порожнього volume `db-data`. Якщо ви вже створювали БД і потім змінили пароль у `.env`, роль `postgres` у volume збереже старий пароль, і підключення з новим паролем не спрацює. Є два варіанти:

1. **Зберегти дані** — змінити пароль ролі всередині контейнера на значення з `.env` (або повернути в `.env` старий пароль):

   ```bash
   docker compose exec db psql -U postgres -d clinic -c "ALTER USER postgres WITH PASSWORD 'НОВИЙ_ПАРОЛЬ';"
   ```

   Якщо змінили `POSTGRES_USER` чи `POSTGRES_DB`, підставте свої значення замість `postgres` та `clinic`. Після цього оновіть пароль у user-secrets і в збереженому з'єднанні pgAdmin.

2. **Почати з нуля** — `docker compose down -v` видалить volume разом з усіма даними (УВАГА), після чого `docker compose up -d db` створить БД з паролем із `.env`.

### Перевірка роботи API

Після запуску API перевірте:

- http://localhost:5080/api/ping → `{"message":"pong","utc":"..."}`
- http://localhost:5080/api/info → назва API, версія збірки, середовище та час UTC
- http://localhost:5080/openapi/v1.json → OpenAPI-документ (лише в середовищі Development)

Параметри запису (`MinCancelHours`, `MaxBookingDaysAhead`, `NoShowAfterMinutes`)
налаштовуються в секції `Appointment` файлу `appsettings.json` і перевіряються під час запуску API.

### Міграції EF Core

```bash
# створити міграцію
dotnet ef migrations add <НазваМіграції> --project src/ClinicAppointments.Api

# застосувати міграції до БД
dotnet ef database update --project src/ClinicAppointments.Api
```

Правила роботи з міграціями в команді — у [CONTRIBUTING.md](CONTRIBUTING.md#міграції-ef-core).

### Рядок підключення

Параметри контейнера PostgreSQL і pgAdmin зберігаються у вашому локальному `.env` (цей файл не комітиться). Для запуску API поза Docker передайте той самий пароль через user-secrets, як у кроці 4 швидкого старту:

```bash
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=clinic;Username=postgres;Password=ВАШ_ПАРОЛЬ" --project src/ClinicAppointments.Api
```

Підставте пароль із `.env`; якщо змінили в `.env` базу, користувача чи порт — узгодьте їх у рядку підключення та [docker/pgadmin/servers.json](docker/pgadmin/servers.json). Не зберігайте реальні паролі в `appsettings.json` чи репозиторії.


## Структура рішення

```
.
├── ClinicAppointments.sln
├── Directory.Build.props          # спільні налаштування збірки (net10.0, nullable, warnings as errors)
├── Directory.Packages.props       # версії всіх NuGet-пакетів (Central Package Management)
├── .config/dotnet-tools.json      # локальні інструменти (dotnet-ef)
├── docker-compose.yml             # PostgreSQL для локальної розробки
├── src/
│   └── ClinicAppointments.Api/
│       ├── Program.cs             # точка входу, реєстрація сервісів і конвеєр HTTP
│       ├── Data/                  # AppDbContext, міграції
│       ├── Features/              # вертикальні зрізи: одна фіча = одна папка
│       │   └── Ping/              # приклад: GET /api/ping
│       └── Common/                # спільний код для кількох фіч
├── tests/
│   └── ClinicAppointments.Api.Tests/     # інтеграційні тести (xUnit + WebApplicationFactory)
└── .github/                       # CI, шаблони PR та issue, CODEOWNERS
```

Детальніше про організацію коду фіч — у [src/ClinicAppointments.Api/Features/README.md](src/ClinicAppointments.Api/Features/README.md).

## Як працюємо

Коротко: **issue → гілка від `dev` → PR у `dev` → рев'ю → захист → merge**.
Повні правила (іменування гілок, коміти, рев'ю, ліміти WIP, міграції) — у [CONTRIBUTING.md](CONTRIBUTING.md).
