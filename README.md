Лабораторные работы Барс Груп


**Группа: ТРИС-1-23**

**Студент: Александров Максим Игоревич**

**Курс: 4**

Тема: Учет состояния сети с прогнозированием потенциальных проблем 
(подсистема «Управление техническим обслуживанием» АО «Компания ТрансТелеКом»)
Подходящая тема из списка №14. Повреждение кабеля



## Лабораторная работа 1.

| № | Тема | Статус | Ссылка |
|---|------|--------|--------|
| 1 | Анализ, требования и выбор темы | В работе |[docs/lab-01-requirements.md]|

Стек:

- Vue 3
- ASP.NET Core
- PostgreSQL
Структура репозитория

## Лабораторная работа 2. Архитектура и модель данных

- [Архитектура](docs/architecture.md)
- [Модель данных](docs/data-model.md)
- [Контракт API](docs/api-contract.md)
- [Матрица требований](docs/requirements-matrix.md)
- [Отчёт](docs/reports/lab-02.md)

## Лабораторная работа 3. Vue: каркас и экраны

- [Проект](frontend/src/App.vue)


Открыть в браузере: http://localhost:5173

Остановить сервер: Ctrl+C в терминале

## Лабораторная работа 4. Vue: компоненты и маршруты

- Адрес `/` открывает список.
- Адрес `/new` открывает форму создания.
- Адрес `/login` открывает форму входа.
- Шапка с меню остается видимой на всех маршрутах.
- Таблица получает массив через props; источник — `src/api/tickets.js` начиная с ЛР6, `ticketsStore.js` использовался в ЛР4–5 и оставлен как учебный артефакт.

## Лабораторная работа 5. Vue: форма и список в памяти

- Поля формы связаны через `v-model`.
- Для `siteId` используется модификатор `.number`.
- Отправка формы не перезагружает страницу (`@submit.prevent`).
- Новая запись со статусом `New` появляется в общем списке.
- Тема короче 5 символов отклоняется с текстом ошибки.
- Данные хранятся в памяти и очищаются после F5.

## Лабораторная работа 6. Vue: клиент API

- Список и форма получают данные через асинхронные функции `getTickets` и `createTicket`.
- Реализована имитация сервера (mock) с задержкой и разными кодами ответа.
- Список имеет 4 состояния: загрузка, пустой, данные, ошибка.
- Кнопка создания блокируется во время запроса (защита от двойного клика).
- `id` и `number` новой заявки берутся из ответа сервера, а не придумываются на клиенте.
- Настроены переменные окружения (`.env`), файл с секретами исключен из Git.

## Лабораторная работа 7. Каркас ASP.NET Core Web API

- Создан проект `backend/` (ASP.NET Core Web API).
- Настроен порт `5000`.
- Добавлены служебные адреса: `/health` (проверка живости) и `/info` (информация).
- Доступен Swagger UI: `http://localhost:5000/swagger`.

Открыть в браузере: http://localhost:5000/swagger

Запуск backend из корня репозитория:

```bash
cd backend
dotnet restore
dotnet run
```

## Лабораторная работа 8. REST API заявок

- Отчёт по проверкам: [docs/reports/lab-08.md](docs/reports/lab-08.md).
- `POST /api/cable-tickets` — создать заявку (ответ `201`).
- `GET /api/cable-tickets` и `GET /api/cable-tickets/{id}` — список и одна заявка.
- `PATCH /api/cable-tickets/{id}/assignee` — назначить электромонтёра.
- `PATCH /api/cable-tickets/{id}/status` — изменить статус отдельно от назначения.
- Коллекция запросов Postman: [docs/api-collection/cable-tickets.postman_collection.json](docs/api-collection/cable-tickets.postman_collection.json).

Для ЛР8 API работает по адресу `http://localhost:5000`, Swagger — `http://localhost:5000/swagger`.
На этапе ЛР8 заявки хранились в памяти. Начиная с ЛР10 EF Core сохраняет их в PostgreSQL; созданная заявка остаётся после перезапуска API. `GET /health` — liveness-проверка процесса, доступность PostgreSQL проверяет `GET /health/ready`.

## Лабораторная работа 9. PostgreSQL и SQL

- Отчёт по схеме, SQL-запросам и проверкам PostgreSQL: [docs/reports/lab-09.md](docs/reports/lab-09.md).
- Схема: [db/schema.sql](db/schema.sql).
- Учебные строки: [db/seed.sql](db/seed.sql).
- Фильтрация, сортировка, JOIN и GROUP BY: [db/queries.sql](db/queries.sql).

Для локального запуска:

```bash
createdb course_tickets
psql -d course_tickets -f db/schema.sql
psql -d course_tickets -f db/seed.sql
psql -d course_tickets -f db/queries.sql
```

Имя БД можно заменить. Пароль — тот, который задан при установке PostgreSQL.

## Лабораторная работа 10. EF Core и PostgreSQL

- Отчёт по миграции и рестарт-тесту: [docs/reports/lab-10.md](docs/reports/lab-10.md).
- `backend/Data/AppDbContext.cs` описывает схему приложения и её ограничения.
- `backend/Migrations/` содержит начальную миграцию и снимок модели.
- `backend/Models/` содержит заявки, участки и пользователей.

Для запуска API задайте локально строку подключения:

```bash
cd backend
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=course_tickets;Username=ВАШ_ПОЛЬЗОВАТЕЛЬ;Password=ВАШ_ПАРОЛЬ"
dotnet ef database update
psql -d course_tickets -f ../db/seed.sql
dotnet run
```

В репозиторий попадает только идентификатор хранилища User Secrets, учётные данные хранятся локально.

## Лабораторная работа 11. Вход и права

- Аутентификация реализована через HTTP-only cookie ASP.NET Core; пароль проверяет `PasswordHasher<AppUser>` и в PostgreSQL хранится только хэш.
- Гость получает `401`, аутентифицированный пользователь без нужной роли или с чужой заявкой — `403`.
- Матрица действий: [docs/role-matrix.md](docs/role-matrix.md).
- Отчёт: [docs/reports/lab-11.md](docs/reports/lab-11.md).
- `frontend/.env.example` по умолчанию направляет запросы в API; mock включается только через `VITE_USE_MOCK=true`.

Учебные учётные записи: `dispatcher.demo` / `Dispatcher123!`, `electrician.demo` / `Electrician123!`, `manager.demo` / `Manager123!`. Эти пароли предназначены только для локальной БД.

Для примера локальной конфигурации см. [backend/appsettings.Development.json.example](backend/appsettings.Development.json.example); реальную строку подключения храните в User Secrets.

## Лабораторная работа 12. Сквозная сборка

- Отчёт: [docs/reports/lab-12.md](docs/reports/lab-12.md).
- Приёмочный чек-лист трёх критериев ЛР1: [docs/acceptance-check.md](docs/acceptance-check.md).
- Известные дефекты: [docs/known-defects.md](docs/known-defects.md).
- Backend по умолчанию работает на `http://localhost:5000`, Vue — на `http://localhost:5173`, PostgreSQL — на `localhost:5432`.

### Версии и подготовка чистого окружения

- Node.js: проверено на `26.12.0`; допустимая версия указана в `frontend/package.json` (`22.18+` либо `24.12+`).
- .NET SDK: проверено на `10.0.402`; backend нацелен на `net10.0`.
- PostgreSQL: проверено на `18.6`.
- Установите `dotnet-ef` версии `10.0.0`, если инструмент ещё не установлен: `dotnet tool install --global dotnet-ef --version 10.0.0`.

Создайте пустую БД (если локальная роль PostgreSQL отличается, укажите пользователя с правом создания БД):

```bash
createdb -U ВАШ_ПОЛЬЗОВАТЕЛЬ course_tickets
```

Настройте секрет и примените миграции:

```bash
cd backend
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=course_tickets;Username=ВАШ_ПОЛЬЗОВАТЕЛЬ;Password=ВАШ_ПАРОЛЬ"
dotnet ef database update
psql -d course_tickets -U ВАШ_ПОЛЬЗОВАТЕЛЬ -f ../db/seed.sql
dotnet run
```

Не переносите строку подключения в Git. Миграции создают схему; `seed.sql` добавляет демонстрационные участки и пользователей.

Во втором терминале:

```bash
cd frontend
cp .env.example .env
npm install
npm run dev
```

Откройте `http://localhost:5173`. Cookie-вход требует credentials; API разрешает конкретные origin `http://localhost:5173` и `http://127.0.0.1:5173`. `VITE_USE_MOCK=false`, `VITE_API_BASE_URL=http://localhost:5000` должны совпадать с адресом API. Проверка PostgreSQL: `http://localhost:5000/health/ready`.

### Сквозной сценарий приёмки

1. Войдите `dispatcher.demo` / `Dispatcher123!`.
2. Нажмите «Создать», выберите участок, заполните тему и описание. На странице списка сохраните показанные `id` и `number`.
3. В строке этой заявки выберите `electrician.demo` и нажмите «Назначить».
4. Выйдите и войдите `electrician.demo` / `Electrician123!`; в списке будет назначенная заявка. Нажмите «В работу».
5. В DevTools → Network найдите POST создания, его `201` и `id` в Response; сверяйте тот же ID с интерфейсом и SQL в [acceptance-check.md](docs/acceptance-check.md).
6. Перезапустите API и обновите список: ID и номер должны сохраниться.

#### Если порт 5000 занят

На macOS порт 5000 может быть занят AirPlay Receiver. В этом случае используйте, например, 5081 и синхронно укажите адрес API для двух процессов:

```bash
cd backend
dotnet run --urls http://localhost:5081
```

Во втором терминале запустите frontend с API URL:

```bash
cd frontend
VITE_API_BASE_URL=http://localhost:5081 VITE_USE_MOCK=false npm run dev -- --host localhost
```

Разрешённый CORS origin остаётся адресом frontend (`http://localhost:5173`), поэтому менять CORS при смене только порта API не нужно. Укажите фактические адреса в отчёте.

## Лабораторная работа 13. Предзащита

- Отчёт: [docs/reports/lab-13.md](docs/reports/lab-13.md).
- Чек-лист повторного прохода критериев и 7-минутного демо: [docs/predefense-check.md](docs/predefense-check.md).
- Дефекты и ограничения с результатом повторной проверки: [docs/known-defects.md](docs/known-defects.md).
- Рабочий план пояснительной записки с трассировкой на фактические файлы: [docs/kursovaya-zapiska.md](docs/kursovaya-zapiska.md).

