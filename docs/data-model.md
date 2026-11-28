# Модель данных

## 1. Термины курса → термины темы

| Термин курса | Термин моей темы |
|---|---|
| Ticket | Заявка на повреждение кабеля (`CableTicket`) |
| Site | Участок сети (`NetworkSite`) |
| User | Пользователь (`User`) |
| Создаёт | Диспетчер сетей |
| Исполняет | Электромонтёр |

## 2. Сущности и поля

### CableTicket — заявка на повреждение кабеля
| Поле | Тип | Ключ | Описание |
|---|---|---|---|
| id | int | PK | машинный идентификатор |
| number | varchar(16) | UNIQUE | человеческий номер («КБ-104»), выдаётся sequence |
| title | varchar(80) | CHECK | заголовок, 5–80 символов |
| description | varchar(500) | CHECK | описание, 10–500 символов |
| status | varchar(16) | CHECK | New, InProgress, Closed, Cancelled |
| siteId | int | FK → NetworkSite.id | участок сети |
| createdByUserId | int | FK → User.id | кто создал (диспетчер) |
| assigneeUserId | int, NULL | FK → User.id | электромонтёр; при создании пусто |
| createdAt | datetimeoffset | | момент создания, задаёт сервер |

### NetworkSite — участок сети (справочник)
| Поле | Тип | Ключ | Описание |
|---|---|---|---|
| id | int | PK | идентификатор |
| name | varchar(100) | UNIQUE | название участка |

### User — пользователь
| Поле | Тип | Ключ | Описание |
|---|---|---|---|
| id | int | PK | идентификатор |
| login | varchar(50) | UNIQUE | логин |
| role | varchar(16) | CHECK | Dispatcher / Electrician / Manager |
| passwordHash | text, NULL | | хэш пароля ASP.NET Identity; исходный пароль не хранится |

## 3. ER-диаграмма

```mermaid
erDiagram
    NetworkSite ||--o{ CableTicket : "один участок — много заявок"
    User ||--o{ CableTicket : "один пользователь создаёт много заявок"
    User ||--o{ CableTicket : "один электромонтёр назначен на много заявок"

    NetworkSite {
        int id PK
        varchar name
    }
    User {
        int id PK
        varchar login
        varchar role
    }
    CableTicket {
        int id PK
        varchar number
        varchar title
        varchar description
        varchar status
        int siteId FK
        int createdByUserId FK
        int assigneeUserId FK
        datetimeoffset createdAt
    }
```

## 4. Связи словами

- Один участок сети — много заявок. Название участка хранится
  один раз в NetworkSite, в заявке — только siteId.
- Один пользователь создаёт много заявок (createdByUserId).
- Один электромонтёр может быть назначен на много заявок
  (assigneeUserId).
- У новой заявки исполнитель может отсутствовать
  (assigneeUserId = NULL), пока диспетчер не назначит.

## 5. Проверка 3НФ

Название участка сети хранится в сущности NetworkSite один раз.
Заявка CableTicket содержит только внешний ключ siteId.
При переименовании участка меняется одна строка в справочнике,
а не десятки заявок. Поэтому текст названия в заявках не
дублируется — третья нормальная форма соблюдена.
