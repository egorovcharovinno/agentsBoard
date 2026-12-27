# agentsBoard

A personal task board that shows an agent's work on tickets live, in three columns
(To Do / In Progress / Done). Cards are created and updated through a small REST API; the web
page is read-only and refreshes itself every 1.5 seconds.

- `src/AgentsBoard.Api/` — ASP.NET Core Minimal API on .NET 10, embedded SQLite storage.
- `web/` — Next.js + TypeScript board (npm).
- `src/AgentsBoard.Mcp/` — MCP server (stdio) through which an agent drives the board over the REST API.

## Prerequisites

- .NET SDK 10
- Node.js 24 with npm 11

## Run the API (port 5080)

From the repository root:

```
dotnet run --project src/AgentsBoard.Api
```

The API listens on `http://localhost:5080` (localhost only, no authentication). Change the
address with the `Urls` setting, e.g. `dotnet run --project src/AgentsBoard.Api -- --urls http://localhost:5090`
(then point the web app at it with `AGENTSBOARD_API_URL`).

### Database file

SQLite, no server needed. The file and its schema are created on the first start (EF Core
migrations are applied at startup):

```
src/AgentsBoard.Api/App_Data/agentsboard.db
```

The startup log prints the full path (`Board database file: ...`). A relative path is resolved
against the API project folder, so it does not depend on where you start the API from. Use another
file with the `ConnectionStrings__Board` environment variable, e.g.
`ConnectionStrings__Board="Data Source=C:/data/board.db"`. Delete the file to start with an empty
board. It is git-ignored.

## Run the web board (port 3000)

From the repository root, in a second terminal:

```
npm --prefix web install
npm --prefix web run dev
```

Open http://localhost:3000. The page talks to the API through its own `/api/board` route, so the
browser only needs port 3000. If the API runs elsewhere, set `AGENTSBOARD_API_URL` (default
`http://localhost:5080`) before starting the web app. When the API is down the page shows
"API unreachable" and recovers on its own.

Production build: `npm --prefix web run build` then `npm --prefix web run start` (also port 3000).

## Run the MCP server (stdio)

`src/AgentsBoard.Mcp` is a console program that an MCP client starts as a child process. It speaks
the Model Context Protocol on stdin/stdout and calls the REST API described below; it never opens
the database file, so the API has to be running.

From the repository root, build once and let the client start the server without a build step
(a fast start, and stdout stays reserved for protocol messages):

```
dotnet build agentsBoard.sln
dotnet run --no-build --project src/AgentsBoard.Mcp
```

- Board address: `AGENTSBOARD_API_URL`, default `http://localhost:5080` (the same variable the web
  app reads). It must be an absolute http or https URL without credentials, query or fragment;
  otherwise the server exits with code 1 and one line on stderr.
- Every call to the API has a 5-second timeout and is not retried.
- Logs go to stderr: one line per tool call with the tool name, the card key and the outcome.
  Card text is not logged.

| Tool | Arguments | Result |
|---|---|---|
| `list_cards` | — | all cards, ordered by key number |
| `get_card` | `key` | one card |
| `create_card` | `key`, `title`, optional `description`, `status`, `phase`, `pendingGate` | the new card |
| `update_card` | `key`, optional `title`, `description`, `phase`, `pendingGate` | the updated card |
| `set_card_status` | `key`, `status` | the card in its new column |

A successful call returns the card (or the list) as JSON with the same fields as the API.
`update_card` is partial like PATCH: leave an argument out to keep the field, pass `""` to clear
`description`, `phase` or `pendingGate`.

A failed call is a tool error with a short text, and the server keeps running:

- `Invalid card key '<key>': expected AB-<number>, for example AB-12.` — the key is checked before any request is made;
- `Card <key> not found.` and `Card <key> already exists.`;
- the API's validation messages, for example `One or more validation errors occurred. title: ...`;
- `Board API returned <status>.` for anything unexpected;
- `Board API unreachable at <address>. Is the API running?` when the API is down or does not answer in time.

## Checks

```
dotnet build agentsBoard.sln
npm --prefix web run lint
npm --prefix web run build
```

There is no automated test suite yet.

## API

All routes are under `/api/cards`; JSON uses camelCase. Errors are RFC 7807 ProblemDetails
(`application/problem+json`); validation errors carry an `errors` map keyed by field name.

| Method | Route | Body | Result |
|---|---|---|---|
| GET | `/api/cards` | — | 200, all cards ordered by key number |
| GET | `/api/cards/{key}` | — | 200, or 404 |
| POST | `/api/cards` | `key`, `title`, optional `description`, `status`, `phase`, `pendingGate` | 201 + `Location`, 400, or 409 if the key exists |
| PATCH | `/api/cards/{key}` | any of `title`, `description`, `phase`, `pendingGate` | 200, 400, or 404 |
| PUT | `/api/cards/{key}/status` | `status` | 200, 400, or 404 |

- `key` matches `AB-<number>` (`^AB-[1-9][0-9]{0,8}$`) and is chosen by the caller.
- `status` is one of `ToDo`, `InProgress`, `Done` (new cards default to `ToDo`).
- PATCH is partial: a field that is left out or `null` is unchanged; `""` clears `description`,
  `phase` or `pendingGate`. The title cannot be cleared.
- Limits: title 200, description 10000, phase 100, pendingGate 200 characters.

Examples (bash):

```
curl -s http://localhost:5080/api/cards
curl -s http://localhost:5080/api/cards/AB-1
curl -s -X POST http://localhost:5080/api/cards -H "Content-Type: application/json" \
  -d '{"key":"AB-1","title":"Board skeleton","status":"InProgress","phase":"plan","pendingGate":"plan approval"}'
curl -s -X PATCH http://localhost:5080/api/cards/AB-1 -H "Content-Type: application/json" \
  -d '{"phase":"implement","pendingGate":""}'
curl -s -X PUT http://localhost:5080/api/cards/AB-1/status -H "Content-Type: application/json" \
  -d '{"status":"Done"}'
```
