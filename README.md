# Order Portal (Training)

A training project for the Claude Code course. All data is made up.

## Structure

- `src/OrderPortal.Api` — ASP.NET Core Web API (.NET 10, controllers, OpenAPI)
- `tests/OrderPortal.Api.Tests` — xUnit tests, including integration tests with `WebApplicationFactory`
- `web/order-portal-web` — Angular 21 app (standalone components, no SSR)

## Running it

- API: `dotnet run --project src/OrderPortal.Api`
- API tests: `dotnet test`
- Angular app: `npm start` from `web/order-portal-web`

See `CLAUDE.md` for the rules this project follows.
