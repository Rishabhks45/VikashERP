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

## Product Editor and Purchase Entry

- Product add/edit and purchase creation use native Blazor controls styled with
  Tailwind. Product image and gallery inputs use the existing multipart upload
  API, with editor previews routed to the API for API-hosted assets and legacy
  Web-hosted image paths kept intact.
- Supplier and variant selection, KG/PCS inputs, charges and totals, and the
  purchase approval service are unchanged. Duplicate submits are guarded while
  a purchase or product save is in flight.
- Isolated QA covers product create/edit, image upload and preview, gallery
  changes, and creating a ₹483 draft with its expected line, charge, tax and
  rounding values. Approval requires a configured godown. The two previously
  reported finance issues are outside this frontend change.
  Browser approval and reload passed with a godown configured in the test DB.

## Suppliers, Brokers and Broker Ledger

- Supplier and broker directories now use a shared native Tailwind table,
  with search, single-column filtering, sorting and pagination, and accessible
  browser dialogs for forms.
- The broker ledger uses native date and broker selection controls, preserving
  the existing filtered balance calculation. The previous PDF button called
  an unavailable JavaScript function; Print / Save PDF uses the browser print
  path instead, showing the statement without navigation or action controls.
- Supplier and broker delete still return the deleted record on refresh in the
  existing API. The Web UI warns when it sees the returned record; the API,
  database rules and financial behavior are unchanged.

## Sales Invoices register

- The register at `/sales` uses the native Tailwind table and summary cards.
  Customer or invoice search, column sorting/filtering, pagination, status and
  date filters, and New, View, Print and draft-only Edit remain available.
  The original date defaults, timezone formatting and totals are unchanged.
- Print opens the existing invoice PDF view in the signed-in tab. A new tab
  did not inherit a session-only login and redirected to Sign in. This change
  leaves the authentication provider and API policies untouched.
- Draft creation/editing, approval and payment controls are separate migration
  work; the register migration is not sign-off on those flows.

## Sales invoice collection controls

- Cash and A/C inputs, quick-fill actions, dues display and the three-choice dues
  dialog now use native Tailwind controls. The existing settlement arithmetic,
  due decisions and API payload are unchanged. Cancel and Escape do not save.
- The real API persisted mixed payments and the existing write-off behavior
  on isolated draft updates. This slice does not certify draft editing end to
  end: reloading after an archive exposed a baseline duplicate-line bug. The separately approved backend fix below resolves that issue.
- The rest of the editor, approval, and post-approval payment flows remain
  outside this UI slice. See BUSINESS_LOGIC_ISSUES.md before signing off sales.
- The editor now reports an approval rejection rather than a success toast.
  It uses the existing API result and does not change approval requirements.

## Approved backend correction: Sales invoice lines

- Sales reads and stock posting exclude replaced rows that are marked deleted,
  and ordinary edits preserve existing rows as audit history. No database
  migration, roles, or financial formulas changed.
- On a disposable PostgreSQL database, the real API passed two edits, invoice
  PDF generation, and approval. Exactly one stock movement posted (−5 PCS and
  −10 KG); ₹250 total, ₹75 paid and ₹175 due were unchanged.

## Sales invoice customer and date

- The customer panel, live local search, customer picker, invoice date,
  retail fields, header actions and loading placeholders now use Tailwind.
- New and Retail open in the current signed-in tab. Customer profiles opens
  the existing directory and its New Customer action rather than a missing route.
- Real API browser QA confirmed draft prefill, customer/search selection,
  default freight, backdated-save guard, retail optional fields and a 360 px
  panel layout. The Trade Ledger line inputs and remaining legacy blocks
  still require migration.

## Sales invoice Trade Ledger

- Product and variant selection, KG/PCS quantities, rate and freight inputs,
  line totals, GST toggle, remarks and draft/commit actions now use Tailwind
  controls. The calculation and API submission code is unchanged.
- Real browser/API/PostgreSQL verification covered adding and removing rows,
  exact tax and rounding, draft save and reload, approval, and two correct
  stock postings for the two active lines. The two-line fixture totaled
  ₹558 with ₹100 paid and ₹458 due.
- The draft queue, audit summary, UPI display and footer still contain legacy
  markup. Production and the staging release branch were not changed.

## Sales workspace visual pass

- Sales Invoices uses a single compact totals strip, dedicated status tabs
  and simpler inline row actions. Date/search filters, sortable columns,
  pagination, and same-tab printing still use the original data and routes.
- The invoice editor uses a persistent desktop summary and payment panel
  with the single primary approval action. GST, loading and rounding are
  shown at their stored precision instead of rolled into a rounded label.
- The pending draft queue uses the actual API for refresh, and existing
  drafts can open the editor or their printable view. No draft deletion
  endpoint exists; the old inert delete button is not shown. Unsaved
  invoices do not claim a printable file. The UPI QR opens on demand.
- These two Sales screens no longer use MudBlazor markup. Other Web pages
  and shared providers still depend on MudBlazor. No backend, calculation,
  staging or release-branch changes.

## Matte black and warm white

- Staff navigation uses a matte-black rail and a pale marker for the active
  menu. The work surface stays warm white with charcoal primary buttons.
- Sign-in, password screens, shared Tailwind components and the transitional
  MudBlazor palette use neutral controls. The dark-mode setting still works.
  Sales statuses use separate green, amber and red cues with text labels.
- Release static publish and isolated browser checks verify the palette
  values, sign-in, readable dark mode, the 360 px navigation drawer and
  Sales filters. No release-branch, staging, API or database changes.
