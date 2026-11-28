# Контракт API

Базовый адрес в разработке: http://localhost:5000

## Таблица запросов

| Метод и путь | Тело | Успех | Ошибка |
|---|---|---|---|
| POST /api/auth/login | login, password | 200, HTTP-only cookie | 401 |
| POST /api/auth/logout | — | 204, cookie очищена | 401 |
| GET /api/auth/me | — | 200, текущий пользователь | 401 |
| GET /api/network-sites | — | 200, список участков для формы | 401 |
| GET /api/users/electricians | — | 200, список исполнителей для диспетчера | 401, 403 |
| GET /api/cable-tickets?assigneeUserId={id} | — | 200, массив (у диспетчера/руководителя фильтр; электромонтёру — только свои) | 401 |
| GET /api/cable-tickets/{id} | — | 200, объект | 401, 403, 404 |
| POST /api/cable-tickets | title, siteId, description | 201, id, number, status: New | 400, 401, 403 |
| PATCH /api/cable-tickets/{id}/assignee | assigneeUserId | 200 | 400, 401, 403, 404, 409 |
| PATCH /api/cable-tickets/{id}/status | status | 200 | 400, 401, 403, 404, 409 |
| GET /api/cable-tickets/summary | — | 200, количество заявок по статусам (Manager) | 401, 403 |

- DELETE не используется. Отмена — это статус Cancelled.
- Пути /api/cable-tickets/create нет: действие несёт метод POST.
- Назначение и смена статуса — два разных PATCH.

## Примеры JSON

### Создание заявки

POST /api/cable-tickets

```json
{
  "title": "Обрыв кабеля на участке Москва-Замоскворечье",
  "siteId": 1,
  "description": "Повреждение на магистрали, после шторма нет сигнала"
}
```

Ответ 201:

```json
{
  "id": 17,
  "number": "КБ-205",
  "title": "Обрыв кабеля на участке Москва-Замоскворечье",
  "description": "Повреждение на магистрали, после шторма нет сигнала",
  "status": "New",
  "siteId": 1,
  "siteName": "Москва — Замоскворечье",
  "createdByUserId": 1,
  "createdByFullName": "dispatcher.demo",
  "assigneeUserId": null,
  "assigneeFullName": null,
  "createdAt": "2026-11-28T09:00:00+00:00"
}
```

Клиент не присылает id, number, status и исполнителя —
их определяет сервер.

### Назначение электромонтёра

PATCH /api/cable-tickets/17/assignee

```json
{ "assigneeUserId": 8 }
```

Ответ 200:

```json
{ "id": 17, "assigneeUserId": 8, "status": "New" }
```

### Перевод в работу / закрытие / отмена

PATCH /api/cable-tickets/17/status

```json
{ "status": "InProgress" }
```

Ответ 200:

```json
{ "id": 17, "status": "InProgress" }
```

Допустимые значения status: New, InProgress, Closed, Cancelled.

### Ошибки

400 — некорректна заявка или указанный участок/пользователь отсутствует:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "Некорректные данные",
  "status": 400,
  "errors": { "siteId": ["Участок с таким номером не найден"] }
}
```

401 — нет аутентифицированной сессии; 403 — пользователь вошёл, но роль или принадлежность заявки не разрешает действие.

404 — заявки с таким id нет:

```json
{ "title": "Заявка не найдена", "status": 404 }
```

409 — переход не разрешён текущим состоянием заявки:

```json
{ "title": "Конфликт состояния", "detail": "Недопустимый переход статуса", "status": 409 }
```
