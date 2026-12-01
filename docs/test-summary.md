# Test Summary

Plain-words description of every automated test in `tests/OrderPortal.Api.Tests`, as of US-01 (customer price list).

## Starter/placeholder

1. **`Test1`** (`UnitTest1.cs`) — an empty placeholder test left over from the original project scaffold. It doesn't check anything; it always passes. Safe to remove once the project has real tests.

## Health check

2. **Health endpoint responds OK** (`HealthEndpointTests.cs`) — calling `GET /api/health` returns a 200 status and `{"status":"ok"}`.

## Practice-database safety guard

(`PracticeDatabaseGuardTests.cs`) — makes sure the app can only ever connect to a practice database, never a real one.

3. **A valid practice database name is allowed** — if the database name starts with `OrderPortal_Training_`, the app is allowed to continue.
4. **A non-practice database name is refused** — if the database name is anything else, the app refuses to start, and the error message never reveals the connection string, server, username, or password.
5. **An empty database name is refused** — if the connection string has a `Database=` entry but it's blank, the app refuses to start.
6. **A missing database name is refused** — if the connection string has no `Database=` entry at all, the app refuses to start.

## Customer price list — US-01

(`PriceListEndpointTests.cs`) — `GET /api/customers/{customerId}/price-list`. Runs against an in-memory SQLite database seeded with the same made-up data, not the real SQL Server practice database.

7. **A customer sees exactly their own prices** — calling the price list for Crescent Traders (customer 1) returns all 5 products with their own agreed prices, in full.
8. **No other customer's price ever appears** — the same response is checked against Blue Harbor Mart's and Northside Supplies' prices for the same products, confirming none of those leak through.
9. **An unknown customer gets a 404** — calling the price list for a customer ID that doesn't exist returns "not found" instead of an empty or error response.

## Result

All 9 tests pass. Run them yourself with:

```
dotnet test
```
