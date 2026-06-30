# Lab Management API

REST API для управления лабораторными работами и отчётами, разработанный на **ASP.NET Core Web API**.

> **Цель проекта** — не создание полноценной информационной системы, а практическое изучение принципов построения современных REST API, механизмов аутентификации и авторизации, работы с Entity Framework Core и инструментов тестирования API.

Проект был реализован в рамках самостоятельного изучения backend-разработки для лучшего понимания архитектуры веб-приложений и взаимодействия между клиентом и сервером.

---

# Основные возможности

- Регистрация и аутентификация пользователей
- JWT Authentication
- Авторизация по ролям (Student / Teacher / Admin)
- Полный CRUD для лабораторных работ
- Полный CRUD для отчётов
- Валидация входных данных
- Хеширование паролей (BCrypt)
- Автоматическая документация API (Swagger/OpenAPI)
- Тестирование API через Postman

---

# Используемый стек технологий

### Backend

- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- LINQ

### Безопасность

- JWT (JSON Web Token)
- BCrypt.Net

### Инструменты

- Swagger (OpenAPI)
- Postman

---

# Архитектура проекта

```
Postman / Swagger
        │
        ▼
HTTP Request
        │
        ▼
Kestrel Web Server
        │
        ▼
Middleware Pipeline
(Authentication / Authorization)
        │
        ▼
Controllers
        │
        ▼
Services
        │
        ▼
Entity Framework Core
        │
        ▼
SQLite Database
```

---

# Что было реализовано

## Аутентификация

- регистрация пользователей;
- вход в систему;
- генерация JWT;
- передача JWT через Bearer Token;
- хранение пользовательских Claims внутри токена.

---

## Авторизация

Реализовано разграничение прав доступа.

| Роль | Возможности |
|------|-------------|
| Student | Просмотр данных |
| Teacher | CRUD Labs / Reports |
| Admin | Полный доступ |

---

## REST API

### Labs

- GET
- GET by Id
- POST
- PUT
- PATCH
- DELETE

### Reports

- GET
- GET by Id
- POST
- PUT
- PATCH
- DELETE

---

# Проверка API

Проект можно тестировать двумя способами:

- Swagger UI
- Postman Collection

В репозитории находится готовая коллекция Postman с:

- Environment;
- автоматическим сохранением JWT после входа;
- готовыми запросами для Auth;
- CRUD-запросами для Labs;
- CRUD-запросами для Reports.

---

# Запуск проекта

```bash
git clone https://github.com/nik-koval/LabManagementAPI.git

cd LabManagementAPI

dotnet restore

dotnet ef database update

dotnet run
```

После запуска Swagger доступен по адресу:

```
https://localhost:XXXX/swagger
```

---

# Получение JWT

Регистрация

```
POST /api/Auth/register
```

Вход

```
POST /api/Auth/login
```

После успешного входа сервер возвращает JWT.

Для доступа к защищённым endpoint необходимо передавать токен в заголовке:

```
Authorization: Bearer <JWT_TOKEN>
```

---

# Что было изучено в рамках проекта

В ходе разработки были изучены и применены:

- REST API
- HTTP
- CRUD
- DTO
- Entity Framework Core
- SQLite
- LINQ
- Data Validation
- JWT Authentication
- Role-based Authorization
- BCrypt
- Middleware Pipeline
- Dependency Injection
- Service Layer
- Swagger / OpenAPI
- Postman

---

# Возможные направления развития

Проект можно расширить следующими возможностями:

- глобальная обработка исключений (Exception Middleware);
- логирование запросов;
- Docker;
- PostgreSQL;
- Unit Tests;
- Refresh Token;
- пагинация и фильтрация;
- OpenAPI-first разработка.

---

# Автор

**Николай Коваль**

Учебный проект, созданный для практического изучения разработки и тестирования REST API на платформе ASP.NET Core.
