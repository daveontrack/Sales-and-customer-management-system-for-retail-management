# API Integration Preparation

The frontend is prepared for a future ASP.NET Core 8 Web API and Supabase PostgreSQL backend without changing existing demo-data behavior.

## Configuration

Set the API base URL in a local `.env` file:

```env
VITE_API_BASE_URL=http://localhost:5000/api
```

The Vite variable is read by `src/lib/api.ts`.

## Client Architecture

- `src/lib/api.ts` contains the fetch-based HTTP client.
- `src/lib/authToken.ts` provides injectable token storage helpers for future JWT support.
- `src/types/api.ts` contains shared request and response types.
- `src/hooks/useApi.ts` provides reusable loading and error state.
- `src/services/*Service.ts` contains one module per backend domain.

## Current Behavior

- Demo data remains the active data source.
- No endpoint calls are made yet.
- Service modules are intentionally empty until the backend contract is agreed.
- Token handling is injectable so JWT can be added later without changing UI components.

## Remaining Work Before Backend Integration

- Agree on ASP.NET Core route contracts and DTOs.
- Implement service methods using the shared `api` client.
- Replace demo-data reads and writes with API calls incrementally.
- Add authentication flow and token refresh handling.
- Add retry, cancellation, and pagination behavior where required.
EOF