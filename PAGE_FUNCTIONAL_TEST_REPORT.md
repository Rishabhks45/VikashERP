# VikashERP page-function QA

**Newer coverage:** [6 December overnight QA](OVERNIGHT_QA_2026-12-06.md) includes signed-in Web, isolated PostgreSQL/API workflows, and two confirmed finance findings. The rest of this file records the initial milestone.

Milestone 1, based on master 7e407dbb. **Not a full functional sign-off.** The source audit found 38 Web page files and 40 baseline route templates (including the BOM-prefixed /counter route); the branch adds a logout compatibility route.

.NET 10 Release API build passed. The Web Release produced static assets and loaded in Chromium. The minified Tailwind CSS was included and byte-matched the built file. The Web app passed both untrimmed and trimmed Release publish and the same seven Chromium smoke checks on each. The cloud used a temporary in-process MSBuild workaround; compression was disabled for the trimmed verification run. Project publish defaults are unchanged. Inherited advisory warnings and legacy MudBlazor warnings are not resolved.

No production database, file storage, email, order creation, payment or approval was used.

| Page | Functionality | Expected Result | Actual Result | Status |
|---|---|---|---|---|
| Login | Direct static entry | WASM startup renders sign-in | Verified in local Chromium | PASS |
| Login | Empty submit | Validation prevents the call | Verified in Chromium, no API writes | PASS |
| Login | Mobile and dark mode | Fits 360px; dark preference survives reload | Verified in Chromium | PASS |
| Login / logout | Session, remember me, claims, refresh and logout | Original auth endpoints and normalized UI role claims; only safe reads replayed | Nine isolated .NET assertion groups passed; real browser JWT flow not signed off | PASS (harness) |
| Login / logout | Actual browser-issued login/token refresh and roles | Isolated API sessions issued and authorized correctly | No seeded account was used | NOT RUN |
| Forgot Password | Link/menu and form | Recovery page opens with email field | Verified in Chromium | PASS |
| Forgot Password | Email delivery | Existing reset service delivers to test inbox | No mail sent | NOT RUN |
| Reset Password | Missing URL token | Help shown without a mutation | Verified in Chromium | PASS |
| Reset Password | Valid and expired token workflow | Reset using real test token; reject expired token | Not run against API | NOT RUN |
| Products | Anonymous direct link | Redirect to login; protected contents not loaded | Verified in Chromium | PASS |
| Products | Authorized list/search/sort/paging/details/delete | Real products and actions retain behavior | Native page compiled; no test DB mutations | NOT RUN |
| Categories | CRUD, search, status, confirmations | Real records update and persist using existing API | Native page compiled; no browser CRUD | NOT RUN |
| Material Catalog | Search, filters, specifications and variants | Render only actual API-backed products | Native page compiled; no seeded browser comparison | NOT RUN |
| Material Catalog | RFQ and current rates | Quote/rate data backed by an actual service | Baseline had simulated quote confirmation and rates; new UI does not claim success | GAP |
| Purchases | Search, filter, access and approve Draft | Existing listing and Draft-only approval still work | Native page compiled; no approval against isolated DB | NOT RUN |
| Sales print | PDF, retries, download and print | Existing invoice PDF loads/downloads | Native preview compiled; no PDF fetched in functional test | NOT RUN |
| Not Found | Unmatched deep link | Standalone route renders not-found screen | Verified in Chromium | PASS |
| Workspace | Protected UI, roles, mobile sidebar and preferences | Role-based menu stays consistent with baseline | Native layout compiled; signed-in browser flow pending | NOT RUN |
| API CORS | Existing local origin, configured origin and unlisted origin | Only explicitly allowed origins receive cross-origin permission | Verified local API preflight, no DB access | PASS |

## Remaining baseline page checks

| Page | Functionality | Expected Result | Actual Result | Status |
|---|---|---|---|---|
| AddEditProduct (/products/add, /products/edit/{Id:guid}) | Loading, rendering, navigation, responsive layout and enabled actions | Match supported baseline behavior | Not exercised against a seeded API in Chromium | NOT RUN |
| AnalyticsDashboard (/, /analytics) | Page actions and filters, saved state, reports and calculated totals as applicable | Match supported baseline behavior | Not exercised against a seeded API in Chromium | NOT RUN |
| BrokerPayments (/broker-payments) | Page actions and filters, saved state, reports and calculated totals as applicable | Match supported baseline behavior | Not exercised against a seeded API in Chromium | NOT RUN |
| DailyRevenue (/audit) | Page actions and filters, saved state, reports and calculated totals as applicable | Match supported baseline behavior | Not exercised against a seeded API in Chromium | NOT RUN |
| EmailTemplates (/admin/email-templates, /notification-templates) | Page actions and filters, saved state, reports and calculated totals as applicable | Match supported baseline behavior | Not exercised against a seeded API in Chromium | NOT RUN |
| Expenses (/expenses) | Page actions and filters, saved state, reports and calculated totals as applicable | Match supported baseline behavior | Not exercised against a seeded API in Chromium | NOT RUN |
| Holidays (/admin/holidays) | Page actions and filters, saved state, reports and calculated totals as applicable | Match supported baseline behavior | Not exercised against a seeded API in Chromium | NOT RUN |
| QuickPayments (/quick-payments) | Page actions and filters, saved state, reports and calculated totals as applicable | Match supported baseline behavior | Not exercised against a seeded API in Chromium | NOT RUN |
| SalaryConfiguration (/admin/salary-config) | Page actions and filters, saved state, reports and calculated totals as applicable | Match supported baseline behavior | Not exercised against a seeded API in Chromium | NOT RUN |
| StaffAccounts (/admin/staff) | Page actions and filters, saved state, reports and calculated totals as applicable | Match supported baseline behavior | Not exercised against a seeded API in Chromium | NOT RUN |
| SystemSettings (/admin/system) | Page actions and filters, saved state, reports and calculated totals as applicable | Match supported baseline behavior | Not exercised against a seeded API in Chromium | NOT RUN |
| BrokerLedger (/broker-ledger) | Broker selection, range, entries, balance and PDF | Match supported baseline behavior | Not exercised against a seeded API in Chromium | NOT RUN |
| Brokers (/brokers) | Broker list, search, CRUD and stored commission behavior | Match supported baseline behavior | Not exercised against a seeded API in Chromium | NOT RUN |
| Counter (/counter) | Loading, rendering, navigation, responsive layout and enabled actions | Match supported baseline behavior | Not exercised against a seeded API in Chromium | NOT RUN |
| CustomerDashboard (/customer-dashboard) | Catalog, links, credit statement, customer visibility and account data | Match supported baseline behavior | Not exercised against a seeded API in Chromium | NOT RUN |
| EmployeeDashboard (/employee-dashboard) | Loading, rendering, navigation, responsive layout and enabled actions | Match supported baseline behavior | Not exercised against a seeded API in Chromium | NOT RUN |
| EntityProfiles (/profiles, /customers) | Loading, rendering, navigation, responsive layout and enabled actions | Match supported baseline behavior | Not exercised against a seeded API in Chromium | NOT RUN |
| Error (/Error) | Loading, rendering, navigation, responsive layout and enabled actions | Match supported baseline behavior | Not exercised against a seeded API in Chromium | NOT RUN |
| GodownDashboard (/godown-dashboard) | Stock, rates, quantity and units, purchase details and actions; isolated persistence where applicable | Match supported baseline behavior | Not exercised against a seeded API in Chromium | NOT RUN |
| PurchaseEntryForm (/purchases/new) | Stock, rates, quantity and units, purchase details and actions; isolated persistence where applicable | Match supported baseline behavior | Not exercised against a seeded API in Chromium | NOT RUN |
| PurchaseEntryView (/purchases/view/{Id:guid}) | Stock, rates, quantity and units, purchase details and actions; isolated persistence where applicable | Match supported baseline behavior | Not exercised against a seeded API in Chromium | NOT RUN |
| RateMaster (/rate-master) | Stock, rates, quantity and units, purchase details and actions; isolated persistence where applicable | Match supported baseline behavior | Not exercised against a seeded API in Chromium | NOT RUN |
| Ledger (/ledger) | Ledger history, balances, range filters and PDF | Match supported baseline behavior | Not exercised against a seeded API in Chromium | NOT RUN |
| ManagerDashboard (not a standalone route) | Loading, rendering, navigation, responsive layout and enabled actions | Match supported baseline behavior | Not exercised against a seeded API in Chromium | NOT RUN |
| Profile (/profile) | Profile update, image selection/cropping/upload and timezone | Match supported baseline behavior | Not exercised against a seeded API in Chromium | NOT RUN |
| CreateSalesInvoice (/sales/create) | Customer selection, search, invoice date and customer profiles | Matching customers; correct draft prefill/default freight; no backdated save; working profile destination | Actual API and Chromium confirmed prefill, search, default freight ₹23, backdate rejection without writes, and the existing New Customer action | PASS |
| CreateSalesInvoice (/sales/create) | New and Retail navigation, optional retail fields and mobile | Keep signed-in tab; blank new invoice; prefill existing retail customer; fields toggle and fit at 360 px | Confirmed same-tab navigation, existing retail prefill, GST/address toggle and contained panel | PASS |
| CreateSalesInvoice (/sales/create) | Cash and A/C prefill, quick-fill, decimal mixed payment | ₹250 total; initial cash ₹50 and A/C ₹25 leave ₹175; edited ₹60.25 and ₹29.75 leave ₹160 | Verified against a seeded draft in Chromium with the actual isolated API | PASS |
| CreateSalesInvoice (/sales/create) | Pending dues Cancel, Escape and 360 px display | Stay in editor with no API write; actions remain accessible | Verified no sales writes for Cancel and Escape; dialog stayed within viewport | PASS |
| CreateSalesInvoice (/sales/create) | Register dues and write-off while archiving | Persist ₹160 registered dues or ₹0 after writing off; retain the cash and A/C values | Both writes and reloads retained payment values; write-off saved ₹90 total. These checks cover collection values only. | PASS |
| CreateSalesInvoice (/sales/create) | Invoice line persistence after draft archive | A single line remains after editing only collection amounts | Initially returned two lines. After the backend fix, two updates left one live line in list/detail and preserved archived rows. | PASS |
| CreateSalesInvoice (/sales/create) | Commit when API rejects approval | Show approval error; invoice stays Draft | Actual API returned HTTP 500 in a disposable environment without a godown. Web showed draft saved but approval unconfirmed; no success toast. | PASS |
| Sales API | Approve an edited draft and preserve exact stock, ledger and PDF | One current line; one stock movement of −5 PCS/−10 KG; total ₹250, paid ₹75, due ₹175 | Actual API approved the draft after two edits, generated the PDF, and recorded one correct movement and exact ledger debit/credit in disposable PostgreSQL | PASS |
| CreateSalesInvoice (/sales/create) | Product and variant selection, KG/PCS, rate, line insert/remove, remarks, 360 px | Both quantity units and rate changes work; empty invoice rejected; rows and controls fit | Verified in Chromium connected to the actual isolated API | PASS |
| CreateSalesInvoice (/sales/create) | Create mixed-unit draft, GST, freight, rounding, reload and approve | ₹447.50 subtotal + ₹23 freight + ₹2.50 loading + ₹85.14 GST − ₹0.14 rounding = ₹558; ₹100 paid, ₹458 due | Browser saved and reopened exact fixture; approval and stock posting verified in PostgreSQL with two current lines | PASS |
| CreateSalesInvoice (/sales/create) | Post-approval payment adjustment | Stored invoice and ledger agree after an adjustment | Not verified in this UI pass; previously documented ledger ordering issue remains separate | NOT RUN |
| SalesInvoiceList (/sales) | Load records and totals | 12 invoices in the default date range; daily and monthly sales each ₹1,950 | Exact totals and status counts verified with Chromium, the actual API and a disposable PostgreSQL fixture | PASS |
| SalesInvoiceList (/sales) | Search, amount sorting, status and date filters, pagination, no results | Matching records only; invalid date range explained; unchanged amount formatting | Customer and invoice search, numeric ascending/descending sort, draft/cancelled filters, paging and date clearing verified | PASS |
| SalesInvoiceList (/sales) | Refresh/network recovery and 360 px layout | Error is shown and refresh retries; only the table can scroll horizontally | Simulated network interruption recovered against the actual API; no page-width overflow | PASS |
| SalesInvoiceList (/sales) | New/Edit and View/Print | New and draft links open the editor; View and Print load the correct PDF within the current session | Correct destinations, draft-only edit visibility and API-backed PDF verified; editor mutations not exercised here | PASS |
| SuperAdminDashboard (not a standalone route) | Loading, rendering, navigation, responsive layout and enabled actions | Match supported baseline behavior | Not exercised against a seeded API in Chromium | NOT RUN |
| Suppliers (/suppliers) | Supplier list, search, CRUD and payment history | Match supported baseline behavior | Not exercised against a seeded API in Chromium | NOT RUN |
| Sales visual pass | Status tabs, pagination reset, date range, search and print | Filters keep their behaviors; only the invoice table scrolls on narrow screens | Verified at 360 px with actual API: 13 dated rows, three drafts, one cancelled, 14 after clearing dates, and the correct printable invoice | PASS |
| Invoice visual pass | Exact summary, draft queue refresh/edit, save confirmation and mobile | ₹250 total and ₹175 due; edit the selected draft; refresh via API; dialog retains existing flow | Verified in Chromium on isolated PostgreSQL. No viewport overflow at 360 px. | PASS |

## Before sign-off

- Finish removing MudBlazor from remaining pages and shared theme, snackbar, dialogs and tables.
- Run each route and supported action as the correct role using a seeded isolated API and database. Compare purchase, sales, GST, rounding, balances, stock, commission and payroll against baseline data.
- Verify image upload, invoice and statement PDFs, Excel output, and trimmed Release publish without the cloud workaround.
- See BUSINESS_LOGIC_ISSUES.md for confirmed baseline gaps.
