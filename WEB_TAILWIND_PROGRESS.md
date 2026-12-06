# Web Tailwind migration progress

## Shared UI and purchase detail

- Web notifications now use the Tailwind toast host. Existing success, information, warning, and error call sites use the application notification interface instead of the previous UI library.
- The reusable confirmation component now renders Tailwind controls with separate pending state, focus on Cancel, and Escape handling.
- General settings uses the Tailwind design tokens instead of dependency-provided CSS variables.
- Purchase entry details use semantic markup and a responsive Tailwind table. The existing purchase read and approval services, draft predicate, GST/charge/rounding displays, and quantity/rate rules are preserved. The approve button is disabled during its request.

## Scope and remaining gates

This is an incremental frontend-only change. The Web project still contains legacy MudBlazor screens, layout providers and theme integration. Do not uninstall the package until the dependent UI is replaced. No changes to MAUI, API, database or financial rules are included.

The Release Web build completed with zero errors, using a cloud-only WebAssembly task-host override (not committed). The existing authentication harness passed nine checks. These tests are not approval, finance or workflow sign-off. Retest the purchase approval and confirmation actions in the browser on an isolated database before marking their functionality verified.

Next slices: shared table, form and dialog controls; inventory and commercial editors; sales, supplier, broker and customer workflows; administration and dashboards; final removal of package, assets, imports, DI, and theme/CSS references. Recheck routes and real API workflows before sign-off, without a staging deployment.

## Holiday Calendar and Rate Master

- Holiday Calendar now uses native calendar controls and Blazor inputs. The
  Web date contract uses `DateOnly`, matching the existing API. Sending a
  timestamp previously caused the holiday create request to be rejected.
- Rate Master now uses a Tailwind table with search, column filtering,
  sorting, grouping, pagination and an in-flight guard for margin updates.
  The existing product API and selling-rate formula are unchanged.
- Isolated browser verification covers Holiday create, edit, cancel/delete,
  reload persistence, validation and mobile layout. Rate Master verification
  covers search, grouping, selling-rate recalculation and persisted margin.
  These checks do not certify the other remaining Web routes.
