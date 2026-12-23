# TodoApi

A simple REST API for managing to-do items, built with ASP.NET Core (.NET 10).
This is **Task 1 (Simple REST API)** of the NV ProjectLab Backend program.

Data is stored **in memory**, so no database is needed. All items are lost when the application stops.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2026 (optional)
- ReqBin, Postman or any other HTTP client

## How to run

```bash
git clone https://github.com/USERNAME/TodoApi.git
cd TodoApi
dotnet run
```

If the `.csproj` file is in a subfolder, go to that folder before `dotnet run`.

The console shows the address of the API, for example `http://localhost:5123`.
Use your own port in the requests below.

## Endpoints

| Method | URL			| Description		 | Success | Error |
|--------|--------------|--------------------|---------|-------|
| GET	 | `/todos`     | Get all items		 | 200	   | -	   |
| GET    | `/todos/{id}`| Get one item by ID | 200	   | 404   |
| POST   | `/todos`     | Add a new item	 | 201	   | 400   |

## Examples

### Add an item

`POST /todos`

```json
{ "title": "Task 1" }
```

Response `201 Created`:

```json
{ "id": 1, "title": "Task 1", "isDone": false }
```

### Get all items

`GET /todos`

Response `200 OK`:

```json
[
  { "id": 1, "title": "Task 1", "isDone": false }
]
```

### Errors

- `GET /todos/99` returns `404 Not Found` if the item does not exist.
- `POST /todos` with an empty `title` returns `400 Bad Request`.

To test `localhost` with ReqBin, install the ReqBin HTTP Client browser extension.

## Project structure

```
TodoApi
├── Controllers
│   └── TodosController.cs
├── Models
│   ├── Todo.cs
│   └── CreateTodo.cs
└── Program.cs
```