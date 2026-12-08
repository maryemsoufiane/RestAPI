# Users REST API

A small **ASP.NET Core Web API** (.NET 10) that covers the main HTTP verbs on a `users` resource, including partial updates with **JSON Patch**. Data is held in an in-memory list, so no database is required.

I built this project to practise REST fundamentals in ASP.NET Core: routing, controllers, model binding and status codes.

## Tech Stack

- C# / .NET 10
- ASP.NET Core MVC controllers
- `Microsoft.AspNetCore.JsonPatch` with Newtonsoft.Json for `PATCH` support

## Project Structure

```
users/
├── Controllers/userController.cs   REST endpoints
├── Models/Users.cs                 User model (Id, FirstName, LastName, Email)
└── Program.cs                      Application setup
```

## API Endpoints

Base path: `/api/user`

| Method | Path | Description |
|---|---|---|
| `GET` | `/api/user` | Return a sample user |
| `GET` | `/api/user/all` | List all users in the in-memory list |
| `POST` | `/api/user` | Add a user |
| `PUT` | `/api/user/{id}` | Replace a user's first name, last name and email |
| `PATCH` | `/api/user/{id}` | Partially update a user with a JSON Patch document |
| `DELETE` | `/api/user/{id}` | Remove a user |

`PUT`, `PATCH` and `DELETE` return `404 Not Found` when the id does not exist.

Example `PATCH` body:

```json
[
  { "op": "replace", "path": "/email", "value": "new.address@example.com" }
]
```

## Getting Started

Prerequisite: the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/maryemsoufiane/RestAPI.git
cd RestAPI/users
dotnet run
```

The API listens on `http://localhost:5138`. Users are stored in memory and reset each time the application restarts.

## Author

**Maryem Soufiane** — [GitHub](https://github.com/maryemsoufiane)
