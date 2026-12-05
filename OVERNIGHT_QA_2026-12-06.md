# VikashERP Web QA | 6 December 2026

**Core workflows passed, but two finance defects remain. This is not a release sign-off.**

Tested the standalone .NET 10 WebAssembly feature branch at d5032a3 using the actual Web app, ASP.NET API and disposable PostgreSQL 17.12 databases. All records were synthetic. No staging or production deployment, production DB access, real email, real financial transaction or physical print was performed. MAUI was not tested.

- **API/database:** 24 pass, 1 repeatable fail and 1 intermittent fail across 6 clean databases. Assertions are counted once, not once per rerun.
- **Signed-in browser:** 18 workflow checks passed, 0 failed and 0 blocked. 5 fixture API roles signed in; this is not a full permissions test.
- **Browser route entry only:** 41 pass, 0 fail, 0 blocked out of 41 recorded. Route entry is not action-level coverage.
- **Previous release evidence:** API Release build, trimmed WebAssembly publish, seven anonymous browser checks, and nine isolated auth harness assertions passed.

## Finance defects

1. **Supplier outstanding stays ₹0 after a ₹483 purchase approval.** Approval and inventory both succeeded. This repeated on fresh databases. The existing approval flow records the supplier ledger entry but the separate supplier balance read stays ₹0.
2. **Payment adjustment can put the wrong running balance in the customer ledger.** A ₹250 invoice initially had ₹50 paid, then revised cash/bank amounts brought total paid to ₹75. The invoice due was ₹175, but one ledger run returned ₹225; another returned ₹175. Ordering ledger rows solely by their creation time when rows share a timestamp is a likely cause from source review, not a confirmed fix.

## Clean database setup

The unmodified EF-created schema failed on a filtered index using IsDeleted instead of the actual is_deleted column. Only the disposable fixture DDL was adapted; the sales invoice sequence was provisioned from the existing invoice SQL. No production schema, formula or backend business logic was changed. This does not verify a clean install with the shipped migrations.

## Expected vs actual

| Layer | Page / functionality | Expected | Actual | Status |
|---|---|---|---|---|
| API sign-in | admin synthetic account | Issue access + refresh token | HTTP 200; tokens present=True | PASS |
| API sign-in | staff synthetic account | Issue access + refresh token | HTTP 200; tokens present=True | PASS |
| API sign-in | employee synthetic account | Issue access + refresh token | HTTP 200; tokens present=True | PASS |
| API sign-in | manager synthetic account | Issue access + refresh token | HTTP 200; tokens present=True | PASS |
| API sign-in | customer synthetic account | Issue access + refresh token | HTTP 200; tokens present=True | PASS |
| API/database | Login | Issue an access token | Disposable authenticated session obtained | PASS |
| API/database | Create category | Return persisted category ID | Category ID returned | PASS |
| API/database | Create product variant | Store a variant weighing 10 KG per PCS | Created real 10 kg/PCS variant | PASS |
| API/database | Create supplier | Return persisted supplier ID | Supplier ID returned | PASS |
| API/database | Create customer | Zero opening balance and no email sent | Customer starts with zero balance; no email supplied or sent | PASS |
| API/database | Starting stock | Zero starting stock | Initial quantity: 0 PCS / 0 KG | PASS |
| API/database | Create purchase draft | Persist a Draft purchase | Draft created through actual purchase API with KG-rate fallback | PASS |
| API/database | Purchase draft amounts | ₹400 base + ₹10 charges + ₹72 GST + ₹1 rounding = ₹483 | 100 KG × ₹4 = ₹400; + ₹10 charges + ₹72 GST + ₹1 rounding = ₹483 | PASS |
| API/database | Draft does not affect stock | Stock unchanged while Draft | Before approval: 0 PCS / 0 KG | PASS |
| API/database | Approve purchase | Accept approval request | Purchase approval accepted | PASS |
| API/database | Purchase approval persisted | Reload shows Approved | Approved state persisted | PASS |
| API/database | Purchase posts inbound stock | Stock becomes 10 PCS / 100 KG | After purchase approval: 10 PCS / 100 KG | PASS |
| API/database | Purchase last rate persisted | Last purchase rate ₹4 | Approved purchase sets last purchase rate to ₹4 | PASS |
| API/database | Supplier balance after approval | Supplier outstanding becomes ₹483 | currentBalance: expected 483, actual 0.00 | FAIL |
| API/database | Create invoice draft | Persist a Draft invoice | Draft invoice ID returned | PASS |
| API/database | Invoice GST and totals persisted | Store ₹200 subtotal, ₹36 GST, ₹14 charges and ₹250 total | Stored subtotal ₹200, GST ₹36, charges ₹14, paid ₹50, due ₹200; frontend calculation not exercised | PASS |
| API/database | Edit draft invoice | Persist draft edits | Draft edited and reloaded without changing invoice calculations | PASS |
| API/database | Approve invoice | Approve invoice | Invoice approval accepted | PASS |
| API/database | Invoice approval persisted | Approved invoice with ₹200 due | Stored subtotal ₹200, GST ₹36, charges ₹14, paid ₹50, due ₹200; frontend calculation not exercised | PASS |
| API/database | Invoice posts outbound stock | Sale leaves 8 PCS / 80 KG | After invoice approval: 8 PCS / 80 KG | PASS |
| API/database | Invoice PDF | Return valid invoice PDF | PDF MIME and file signatures valid (49280 bytes); visual design not tested | PASS |
| API/database | Approval posts customer ledger | ₹250 invoice debit less ₹50 paid = ₹200 ledger | Invoice debit, payment credit and customer balance ₹200 agree | PASS |
| API/database | Update invoice payment | Accept revised split payment | Cash ₹40 and bank ₹35 submitted | PASS |
| API/database | Payment and due persisted | ₹40 cash + ₹35 bank = ₹75 paid, ₹175 due | Cash ₹40 + bank ₹35 = paid ₹75, due ₹175 | PASS |
| API/database | Payment ledger adjustment | Ledger agrees with ₹175 invoice due on every run | 4/6 clean runs failed: runningBalance: expected 175, actual 225.00. Other runs recorded ₹175. | FAIL (intermittent) |
| API/database | Customer ledger PDF | Return valid ledger PDF | PDF MIME and file signatures valid (34503 bytes); visual design not tested | PASS |
| Browser workflow | auth.login | Sign in using the real API | Login API returned 2xx and the signed-in layout appeared. | PASS |
| Browser workflow | auth.reload-role | Role and remembered session survive reload | Remembered login and account role survived a full browser reload. | PASS |
| Browser workflow | categories.list | Category data renders | Category page rendered after a successful list response. | PASS |
| Browser workflow | categories.create-search | New category saves and appears in search | Created and found the unique fixture through the search box. | PASS |
| Browser workflow | categories.edit-prefill | Edit loads existing values and saves updates | Edit form prefilled; rename and active-state update appeared in the table. | PASS |
| Browser workflow | categories.reload-persistence | Updates survive reload | Updated fixture persisted through reload. | PASS |
| Browser workflow | categories.cancel-confirm-delete | Cancel preserves and Confirm removes | Cancel preserved the fixture; confirming delete removed it through reload. | PASS |
| Browser workflow | products.list-filter | Search filters and resets | Searching for a non-match cleared the visible rows; clearing search restored the products. | PASS |
| Browser workflow | products.fixture-search-sort-page-size | Existing product matches search; sort and page size function | Existing product matched search; sort toggle and page size worked. | PASS |
| Browser workflow | material-catalog.search-spec-reset | Real product specifications and filter reset work | Found an API-backed material, opened specifications, and reset an unmatched filter. | PASS |
| Browser workflow | purchases.register-filters | Register filters and reset function | Register API succeeded; search, status selection, reset and populated/empty state exercised. | PASS |
| Browser workflow | purchases.view-back | Purchase details link and Back work | Opened the selected API-backed invoice and returned to the register. | PASS |
| Browser workflow | purchases.new-back | Open and leave the create form | New purchase form opened and Back returned to the register without a write. | PASS |
| Browser workflow | sales.register-search | Sales register shows approved fixture and search works | Approved test invoice rendered from the API; unmatched and matching search verified. | PASS |
| Browser workflow | sales.invoice-pdf-preview | Actual invoice PDF opens in browser | Native invoice preview rendered an actual API PDF. No physical print executed. | PASS |
| Browser workflow | sales.invoice-pdf-download | Browser downloads PDF with matching invoice number and total | Downloaded a real PDF (50045 bytes); fixture invoice number and ₹250.00 total present. | PASS |
| Browser workflow | auth.logout-route-guard | Logout and direct protected navigation return to login | Log out cleared the account and a protected direct route displayed sign-in. | PASS |
| Browser workflow | browser.uncaught-errors | Zero uncaught browser exceptions | Uncaught browser exceptions: 0. | PASS |
| Browser route entry | / (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /Error (guest) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /admin/email-templates (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /admin/holidays (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /admin/salary-config (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /admin/staff (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /admin/system (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /analytics (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /audit (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /broker-ledger (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /broker-payments (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /brokers (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /categories (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /counter (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /customer-dashboard (customer) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /customers (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /employee-dashboard (employee) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /expenses (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /forgot-password (guest) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /godown-dashboard (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /ledger (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /login (guest) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /material-catalog (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /not-found (guest) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /notification-templates (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /products (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /products/add (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /products/edit/{Id:guid} (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /profile (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /profiles (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /purchases (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /purchases/new (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /purchases/view/{Id:guid} (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /quick-payments (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /rate-master (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /reset-password (guest) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /sales (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /sales/create (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /sales/print/{Id:guid} (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /suppliers (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |
| Browser route entry | /account/logout (admin) | Open expected route; actions excluded. | Route entry visible. Page actions not covered by this check. | PASS |

## Not yet verified end to end
- Every Admin action, full role/permission combinations, downloadable XLSX, phone-device layouts, profile image upload/crop, and real reset email.
- Browser invoice-entry GST calculator and all tax/rounding variants; the finance API test verified one set of supplied GST values persisted correctly.
- Physical printer, production hosting, remaining MudBlazor removal and full functional parity.
