# StickerVault — Build Plan

> Stack: .NET 10 · Blazor Web App · Blazor Blueprint · EF Core + SQLite · Playwright · GitHub Actions
> Skill: `plan-dotnet-app` v1.3.0

---

## Execution Model

**Orchestrator**: delegate each phase to sub-agent. Plan is source of truth at `tasks/current/stickervault/plan.md`.

**Every sub-agent must start with**:
```
⚠️ RULES:
1. Do NOT run `git push`. Only `git add` + `git commit`.
2. After finishing, run `dotnet build`. Report pass/fail.
```

### Plan Persistence (first action)

```bash
mkdir -p tasks/current/stickervault
```

1. Copy this plan → `tasks/current/stickervault/plan.md`
2. Create `tasks/current/stickervault/progress.md` with status table (8 phases, all ⏳ Pending)
3. `git add tasks/ && git commit -m "chore: persist build plan"`

---

## Solution Overview

| Project | Path | Purpose |
|---|---|---|
| StickerVault.Web | `src/StickerVault.Web/` | Blazor Web App (UI + Identity) |
| StickerVault.Core | `src/StickerVault.Core/` | Domain entities, DbContext, services |
| StickerVault.UnitTests | `tests/StickerVault.UnitTests/` | xUnit unit tests |
| StickerVault.E2ETests | `tests/StickerVault.E2ETests/` | Playwright E2E tests |

---

## Entity Model

**Entities** (4):
- **Sticker** (catalog): `Id`, `Name`, `Number` (1–200), `PictureUrl`, `Rarity` (enum: Common/Uncommon/Rare/UltraRare), `SeriesName`
- **UserStickerEntry**: `Id`, `UserId`, `StickerId`, `OwnedCount` (≥0), `ForTradeCount` (≤OwnedCount)
- **TradeProposal**: `Id`, `OffererId`, `ReceiverId`, `Status` (enum: Pending/Accepted/Rejected/Cancelled), `Message`, `CreatedAt`, `UpdatedAt`
- **TradeProposalItem**: `Id`, `TradeProposalId`, `StickerId`, `Quantity`, `Direction` (enum: Offering/Requesting)

**Seed Data**:
- 200 Stickers generated in `OnModelCreating` loop: `Name="Sticker #{n}"`, `Number=n`, `SeriesName="World Cup 2026"`, `PictureUrl="/images/stickers/placeholder.png"`. Rarity: n 1–120 → Common, 121–170 → Uncommon, 171–190 → Rare, 191–200 → UltraRare
- `admin@template.local`: UserStickerEntries for stickers 1–40 (OwnedCount 1–3), ForTradeCount=1 on stickers 5, 10, 15, 20
- `user@template.local`: UserStickerEntries for stickers 20–70 (OwnedCount 1–2), ForTradeCount=1 on stickers 25, 30, 35, 40
- 2 TradeProposals: Pending (admin offers #5×1, requests #25 from user), Rejected (user offered #35×1, requested #10 from admin)

---

## Page Inventory

| Route | Auth | Mode | Purpose |
|---|---|---|---|
| `/` | None | Static | Landing: feature highlights, "Sign In" CTA |
| `/dashboard` | User | InteractiveServer | Stats: owned/missing/duplicate counts + completion progress bar |
| `/collection` | User | InteractiveServer | 200-sticker grid: view/update owned qty, set for-trade count, filter |
| `/trade` | User | InteractiveServer | Trade Board: browse for-trade stickers from other users; filter + propose |
| `/trade/proposals` | User | InteractiveServer | Incoming proposals (accept/reject) + outgoing (cancel), tabbed |
| `/trade/propose/{userId}` | User | InteractiveServer | Build trade offer: select stickers to give + receive, add message |
| `/admin/catalog` | Admin | InteractiveServer | Sticker catalog CRUD (name, picture, rarity, series) |

---

## ⚠️ Gotchas

1. **🚫 `git push` FORBIDDEN** — only `git add` + `git commit`.
2. **Template rename first**: run `./scripts/init-app.sh StickerVault` before any code. Verify zero remaining `CopilotBlazorTemplate` strings.
3. **`dotnet new sln`** creates `.slnx` in .NET 10. Use `dotnet sln add`, not `dotnet slnx add`.
4. **`dotnet-ef`**: install globally → `dotnet tool install --global dotnet-ef`.
5. **Three Playwright packages**: `@playwright/cli` (npm), `Microsoft.Playwright` (NuGet), `playwright` (npm for demo script).
6. **Port 5177**: use `--urls http://localhost:5177`. Health-check: `until curl -sf http://localhost:5177; do sleep 1; done`
7. **Blazor Blueprint**: pre-built CSS, no Tailwind. Remove Bootstrap. Add `<BbPortalHost />` + `<BbToastProvider />` to root layout.
8. **ForTradeCount constraint**: validate `ForTradeCount ≤ OwnedCount` in service layer on every write; auto-clamp if OwnedCount decreases below ForTradeCount.
9. **Trade acceptance is transactional**: wrap both users' `UserStickerEntry` updates in a single DB transaction to prevent partial swaps.
10. **200-sticker seed**: generate programmatically in `OnModelCreating` HasData() loop — do NOT hand-author 200 records.

---

## Phase 1: Environment Setup

**Sub-agent instructions:**

⚠️ RULES — read before doing anything:
1. Do NOT run `git push`. It will fail. Only `git add` + `git commit`.
2. After finishing, run `dotnet build` to verify. Report pass/fail.

**Template bootstrap** (very first action):
```bash
./scripts/init-app.sh StickerVault
```
Gate before continuing: `grep -rIlq CopilotBlazorTemplate . --exclude-dir={.git,bin,obj,node_modules}` must return no matches, and `dotnet build` must be green. Commit: `chore: initialize app as StickerVault`.

**Supply chain hardening**:
- `.npmrc`: `min-release-age=15`
- `Directory.Build.props`: NuGetAudit true, NuGetAuditMode all, NuGetAuditLevel low, RestorePackagesWithLockFile true
- `.github/dependabot.yml`: nuget + npm with 15-day cooldown

**Runtimes**:
```bash
dotnet tool install --global dotnet-ef
npm install -g @playwright/cli@latest --minimum-release-age=0
playwright-cli install && playwright-cli install --skills
playwright install --with-deps chromium
```

**Files**: `copilot-setup-steps.yml` (`.github/workflows/`), `scripts/setup-dev.sh` (chmod +x).

**Checkpoint**: template renamed ✓, `dotnet build` ✓, dotnet-ef ✓, playwright-cli ✓, supply chain files ✓

---

## Phase 2: Solution Scaffold

**Sub-agent instructions:**

⚠️ RULES — read before doing anything:
1. Do NOT run `git push`. It will fail. Only `git add` + `git commit`.
2. After finishing, run `dotnet build` to verify. Report pass/fail.

The solution already exists from the renamed template. Add domain packages:

```bash
dotnet add src/StickerVault.Core package Microsoft.EntityFrameworkCore.Sqlite
dotnet add src/StickerVault.Core package Microsoft.EntityFrameworkCore.Design
dotnet add src/StickerVault.Web package BlazorBlueprint.Components
dotnet add src/StickerVault.Web package BlazorBlueprint.Icons.Lucide
dotnet add tests/StickerVault.E2ETests package Microsoft.Playwright
dotnet add tests/StickerVault.E2ETests package Microsoft.Playwright.Xunit
```

**Blazor Blueprint setup** (in `src/StickerVault.Web/`):
- `Program.cs`: add `builder.Services.AddBlazorBlueprintComponents();`
- `_Imports.razor`: add `@using BlazorBlueprint.Components` and `@using BlazorBlueprint.Icons.Lucide.Components`
- `App.razor` `<head>`: add `<link href="css/theme.css" rel="stylesheet" />` and `<link href="_content/BlazorBlueprint.Components/blazorblueprint.css" rel="stylesheet" />`
- `wwwroot/css/theme.css`: OKLCH CSS variables from https://blazorblueprintui.com/docs/installation
- Root layout: add `<BbPortalHost />` and `<BbToastProvider />` after `@Body`
- Remove all Bootstrap CSS/JS references; add `wwwroot/images/stickers/placeholder.png` (solid gray 120×160 PNG)

**Checkpoint**: `dotnet build` passes, Blazor Blueprint renders, no Bootstrap references.

---

## Phase 3: Data Layer

**Sub-agent instructions:**

⚠️ RULES — read before doing anything:
1. Do NOT run `git push`. It will fail. Only `git add` + `git commit`.
2. After finishing, run `dotnet build` to verify. Report pass/fail.

**Entities** in `src/StickerVault.Core/Entities/`:
- `Rarity.cs` enum: `Common, Uncommon, Rare, UltraRare`
- `TradeStatus.cs` enum: `Pending, Accepted, Rejected, Cancelled`
- `TradeDirection.cs` enum: `Offering, Requesting`
- `Sticker.cs`: `int Id`, `string Name`, `int Number`, `string PictureUrl`, `Rarity Rarity`, `string SeriesName`
- `UserStickerEntry.cs`: `int Id`, `string UserId`, `ApplicationUser User`, `int StickerId`, `Sticker Sticker`, `int OwnedCount`, `int ForTradeCount`
- `TradeProposal.cs`: `int Id`, `string OffererId`, `ApplicationUser Offerer`, `string ReceiverId`, `ApplicationUser Receiver`, `TradeStatus Status`, `string? Message`, `DateTime CreatedAt`, `DateTime UpdatedAt`, `ICollection<TradeProposalItem> Items`
- `TradeProposalItem.cs`: `int Id`, `int TradeProposalId`, `TradeProposal Proposal`, `int StickerId`, `Sticker Sticker`, `int Quantity`, `TradeDirection Direction`

**`AppDbContext.cs`** additions: `DbSet<Sticker> Stickers`, `DbSet<UserStickerEntry> UserStickerEntries`, `DbSet<TradeProposal> TradeProposals`, `DbSet<TradeProposalItem> TradeProposalItems`. In `OnModelCreating`:
- `UserStickerEntry`: unique index on `(UserId, StickerId)`; `DeleteBehavior.Cascade` on Sticker FK
- `TradeProposal`: FK to `ApplicationUser` with `DeleteBehavior.Restrict` for both offerer and receiver
- Seed 200 stickers: `modelBuilder.Entity<Sticker>().HasData(Enumerable.Range(1,200).Select(n => new Sticker { Id=n, Name=$"Sticker #{n}", Number=n, SeriesName="World Cup 2026", PictureUrl="/images/stickers/placeholder.png", Rarity=n<=120?Rarity.Common:n<=170?Rarity.Uncommon:n<=190?Rarity.Rare:Rarity.UltraRare }).ToArray())`

**Service interfaces** in `src/StickerVault.Core/Services/`:

`ICollectionService`:
- `GetCollectionAsync(string userId)` → `IReadOnlyList<UserStickerEntry>` (include Sticker navigation)
- `GetCollectionStatsAsync(string userId)` → `CollectionStats` record (int Owned, int Missing, int Duplicates, int Total=200)
- `UpsertStickerEntryAsync(string userId, int stickerId, int ownedCount)` → validates `ownedCount ≥ 0`; if new ownedCount < existing ForTradeCount, auto-clamp ForTradeCount; creates or updates entry
- `SetForTradeAsync(string userId, int stickerId, int forTradeCount)` → throws `ArgumentException` if `forTradeCount > OwnedCount`

`ITradeService`:
- `GetTradeableStickerListAsync(string currentUserId, TradeFilter filter)` → `IReadOnlyList<TradeStickerDto>` (StickerId, StickerName, Number, Rarity, OwnerUserId, OwnerEmail, ForTradeCount); excludes current user; applies NameSearch, Rarity, and OnlyNeeded (stickers currentUser's OwnedCount=0)
- `CreateProposalAsync(string offererId, string receiverId, IList<(int stickerId, int qty)> offered, IList<(int stickerId, int qty)> requested, string? message)` → validates offerer ForTradeCount ≥ qty for each offered sticker; saves `TradeProposal` + `TradeProposalItem` records; returns `int` proposalId
- `GetProposalsForUserAsync(string userId)` → `ProposalsDto` with `Incoming` and `Outgoing` lists, each including full item + sticker details
- `AcceptProposalAsync(int proposalId, string userId)` → validates `Status==Pending` and `ReceiverId==userId`; in a DB transaction: decrement ForTradeCount and OwnedCount for items each user is giving, increment OwnedCount for items each user is receiving; mark `Status=Accepted`, set `UpdatedAt=DateTime.UtcNow`
- `RejectProposalAsync(int proposalId, string userId)` → validates `ReceiverId==userId` and `Status==Pending`; marks `Status=Rejected`
- `CancelProposalAsync(int proposalId, string userId)` → validates `OffererId==userId` and `Status==Pending`; marks `Status=Cancelled`

`TradeFilter` record: `string? NameSearch`, `Rarity? Rarity`, `bool OnlyNeeded`

**`Program.cs`** additions:
```csharp
builder.Services.AddScoped<ICollectionService, CollectionService>();
builder.Services.AddScoped<ITradeService, TradeService>();
```

**Migration**:
```bash
dotnet ef migrations add AddStickerDomain --project src/StickerVault.Core --startup-project src/StickerVault.Web
dotnet ef database update --project src/StickerVault.Core --startup-project src/StickerVault.Web
```

**Checkpoint**: `dotnet build` passes, migration file includes HasData() for 200 stickers.

---

## Phase 4: UI Layer

**Sub-agent instructions:**

⚠️ RULES — read before doing anything:
1. Do NOT run `git push`. It will fail. Only `git add` + `git commit`.
2. After finishing, run `dotnet build` to verify. Report pass/fail.

Use Blazor Blueprint components throughout. No Bootstrap. Apply `[Authorize]` / `[Authorize(Roles="Admin")]` attributes. Get the component API from `https://blazorblueprintui.com/llms.txt`.

**`Pages/Home.razor`** (Static, no auth):
Hero section with app name "StickerVault" and tagline "Collect. Trade. Complete.". Three feature BbCards: "My Collection" (track 200 stickers), "Trade Board" (swap duplicates), "Progress" (completion stats). BbButton "Sign In" → `/Account/Login`.

**`Pages/Dashboard.razor`** (`@attribute [Authorize]`, InteractiveServer):
Load `GetCollectionStatsAsync(userId)`. Three BbCards: "Owned {n}/200", "Missing {n}", "Duplicates {n}" with Lucide icons. Horizontal progress bar (CSS) showing completion %. BbAlert if any incoming Pending proposals (with count badge and link to `/trade/proposals`). Quick-access BbButtons to `/collection` and `/trade`.

**`Pages/Collection.razor`** (`@attribute [Authorize]`, InteractiveServer):
Load all 200 stickers merged with user's UserStickerEntry data. Filter bar: BbFormFieldInput text search (name or number), BbSelect rarity (`All/Common/Uncommon/Rare/UltraRare`), toggle buttons "Only Owned" / "Only Missing". Responsive CSS grid of `StickerCard` components (file: `Components/StickerCard.razor`). `StickerCard` shows: sticker number, name, rarity BbBadge (color-coded), owned count with "–"/"+" BbButton controls (call `UpsertStickerEntryAsync` on click), numeric BbFormFieldInput for ForTrade count (validates ≤ owned, calls `SetForTradeAsync` on change). Cards: green tint if owned, grey if missing, gold border for UltraRare.

**`Pages/Trade/TradeBoardPage.razor`** (route: `/trade`, `@attribute [Authorize]`, InteractiveServer):
Filter bar: BbFormFieldInput name/number search, BbSelect rarity, BbToggle "Only stickers I need". Calls `GetTradeableStickerListAsync(userId, filter)` on change. BbDataTable columns: #, Name, Rarity (BbBadge), Owner, For Trade. "Propose Trade" BbButton per row navigates to `/trade/propose/{ownerId}?stickerNumber={n}`. Empty state: BbAlert "No stickers match your filters."

**`Pages/Trade/ProposalsPage.razor`** (route: `/trade/proposals`, `@attribute [Authorize]`, InteractiveServer):
BbTabs: "Incoming" and "Outgoing" tabs with count BbBadge. Each proposal card shows: counterpart user email, offered stickers (BbBadge list), requested stickers (BbBadge list), message (if any), Status BbBadge, CreatedAt. Incoming Pending: "Accept" (BbButton primary) and "Reject" (BbButton secondary). Outgoing Pending: "Cancel" BbButton. All actions call ITradeService then show BbToast success/error. Reload list after each action.

**`Pages/Trade/ProposeTradePage.razor`** (route: `/trade/propose/{userId}`, `@attribute [Authorize]`, InteractiveServer):
Show target user's email. Two-column layout: left panel "Stickers you offer" (current user's entries where ForTradeCount > 0), right panel "Stickers you request" (target user's entries where ForTradeCount > 0). Each side: checkbox list with sticker mini-card (number, name, rarity badge, available count). Quantity selector per selected sticker (1..ForTradeCount). BbFormFieldTextarea for optional message. "Send Proposal" BbButton calls `CreateProposalAsync`; on success navigate to `/trade/proposals` + BbToast "Proposal sent!". BbAlert if nothing selected on either side.

**`Pages/Admin/CatalogPage.razor`** (route: `/admin/catalog`, `@attribute [Authorize(Roles="Admin")]`, InteractiveServer):
BbDataTable of all 200 stickers (Number, Name, Rarity BbBadge, SeriesName, PictureUrl, Actions). "Edit" opens BbDialog with EditForm fields: Name (required), PictureUrl, SeriesName, Rarity BbSelect. "Delete" BbButton opens BbDialog confirmation (disabled if any UserStickerEntry references the sticker).

**`Layout/NavMenu.razor`**: links — Home, Dashboard (auth), My Collection (auth), Trade Board (auth), My Proposals with pending-count BbBadge (auth), Admin Catalog (admin-only). Show logged-in user email.

**Checkpoint**: `dotnet build` passes, all pages render, auth gates work, no Bootstrap references.

---

## Phase 5: Testing + Screenshots

**Sub-agent instructions:**

⚠️ RULES — read before doing anything:
1. Do NOT run `git push`. It will fail. Only `git add` + `git commit`.
2. After finishing, run `dotnet build` to verify. Report pass/fail.

### Unit tests (`tests/StickerVault.UnitTests/`)
Use `SqliteConnection(":memory:")` + `AppDbContext` with migrations applied. Seed minimal data inline per test.

```csharp
// CollectionServiceTests.cs
[Fact] UpsertStickerEntry_CreateNew_SetsOwnedCount()
[Fact] UpsertStickerEntry_UpdateExisting_UpdatesCount()
[Fact] UpsertStickerEntry_DecreasesBelowForTrade_ClampsForTradeCount()
[Fact] SetForTrade_ExceedsOwned_ThrowsArgumentException()
[Fact] GetCollectionStats_CorrectOwnedMissingDuplicateCounts()

// TradeServiceTests.cs
[Fact] CreateProposal_ValidOffer_PersistsProposalAndItems()
[Fact] CreateProposal_OffererLacksForTradeCount_ThrowsInvalidOperation()
[Fact] AcceptProposal_SwapsOwnedAndForTradeCounts_BothUsers()
[Fact] AcceptProposal_WrongUser_ThrowsUnauthorizedAccess()
[Fact] RejectProposal_SetsStatusRejected()
[Fact] CancelProposal_SetsStatusCancelled()
[Fact] GetTradeableStickers_ExcludesCurrentUser()
[Fact] GetTradeableStickers_FilterByRarity_ReturnsOnlyMatching()
[Fact] GetTradeableStickers_OnlyNeeded_ExcludesAlreadyOwned()
```

Run: `dotnet test tests/StickerVault.UnitTests/`

### E2E tests (`tests/StickerVault.E2ETests/`)
WebApplicationFactory + Playwright. Seed test users and entries in fixture.

```csharp
// CollectionTests.cs
[Fact] CollectionPage_ShowsAllStickers_PaginatedGrid()
[Fact] CollectionPage_IncrementCount_UpdatesEntry()
[Fact] CollectionPage_FilterByRarity_ShowsOnlyMatching()
[Fact] CollectionPage_OnlyMissingFilter_HidesOwned()

// TradeTests.cs
[Fact] TradeBoard_ShowsForTradeStickers_FromOtherUsers()
[Fact] TradeBoard_FilterByName_FiltersTable()
[Fact] TradeBoard_OnlyNeeded_HidesAlreadyOwned()
[Fact] ProposeTradeFlow_SubmitsProposal_AppearsInIncomingForReceiver()
[Fact] AcceptProposal_UpdatesBothUsersCollections()
```

**Screenshots**:
```bash
dotnet run --project src/StickerVault.Web --urls "http://localhost:5177" &
until curl -sf http://localhost:5177 > /dev/null 2>&1; do sleep 1; done
playwright-cli screenshot http://localhost:5177 docs/screenshots/home.png --full-page
playwright-cli screenshot http://localhost:5177/dashboard docs/screenshots/dashboard.png --full-page
playwright-cli screenshot http://localhost:5177/collection docs/screenshots/collection.png --full-page
playwright-cli screenshot http://localhost:5177/trade docs/screenshots/trade-board.png --full-page
playwright-cli screenshot http://localhost:5177/trade/proposals docs/screenshots/proposals.png --full-page
git add docs/screenshots/ && git commit -m "chore: add screenshots"
```

**Checkpoint**: `dotnet test` all pass, 5 screenshots committed.

---

## Phase 6: CI Workflow

**Sub-agent instructions:**

⚠️ RULES — read before doing anything:
1. Do NOT run `git push`. It will fail. Only `git add` + `git commit`.
2. After finishing, run `dotnet build` to verify. Report pass/fail.

Create `.github/workflows/ci.yml`:

```yaml
name: CI

on: [push, pull_request]

jobs:
  build-and-test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '10.x'
      - uses: actions/setup-node@v4
        with:
          node-version: '22'
      - run: dotnet tool install --global dotnet-ef
      - run: npm install -g @playwright/cli@latest --minimum-release-age=0
      - run: playwright-cli install && playwright-cli install --skills
      - run: playwright install --with-deps chromium
      - run: dotnet build -c Release
      - run: dotnet test tests/StickerVault.UnitTests/ -c Release
      - run: dotnet test tests/StickerVault.E2ETests/ -c Release
      - uses: actions/upload-artifact@v4
        if: always()
        with:
          name: screenshots
          path: docs/screenshots/
          retention-days: 7
```

**Checkpoint**: YAML valid, `dotnet test` passes.

---

## Phase 7: Customization

**`AGENTS.md`**: Project overview, entity model, seeded credentials (`admin@template.local / Admin123!`, `user@template.local / User123!`), commands table.
**`README.md`**: Title "StickerVault", badges, architecture table, quick start, **Screenshots** section (markdown images: home, dashboard, collection, trade-board, proposals), footer: `> Scaffolded by [plan-dotnet-app](https://github.com/rquintino/skills) v1.3.0`
**`.github/instructions/blazor.instructions.md`**: Blazor Blueprint only, no Bootstrap. `applyTo: **/*.razor`
**`.github/instructions/efcore.instructions.md`**: EF Core patterns, always async, constructor injection. `applyTo: **/Data/**,**/Entities/**`
**`.github/instructions/playwright-tests.instructions.md`**: WebApplicationFactory fixture patterns. `applyTo: **/E2ETests/**`
**`.github/skills/playwright-e2e/SKILL.md`**: StickerVault-specific E2E patterns (seeded users, collection page selectors).
**`.github/hooks/format-on-edit.json`**: `postToolUse: dotnet format --verbosity quiet`
**`.github/agents/dev.agent.md`** + **`test.agent.md`**: Agent configs referencing StickerVault paths.
**`docs/screenshots.config.json`**: Update pages list (home, dashboard, collection, trade, proposals).

**Checkpoint**: `dotnet test` passes, all files reference StickerVault paths (not CopilotBlazorTemplate).

---

## Phase 8: Demo Video

**`scripts/record-demo.mjs`** (Playwright `recordVideo`):
- Launch chromium: `recordVideo: { dir: 'docs/demo/', size: { width: 1280, height: 720 } }`
- Add DOM banner `🃏 StickerVault — Demo` before each step
- Flow: home → login as `user@template.local` → dashboard (shows stats) → collection page (increment sticker #35 to 2, set ForTrade=1) → trade board (filter by "Rare") → propose trade page (select one sticker to offer, one to request) → proposals page → logout → login as `admin@template.local` → accept an incoming proposal → dashboard (updated counts)
- Save and rename output → `docs/demo/stickervault-demo.webm`
- `git add docs/demo/ && git commit -m "chore: add demo video"`

**Checkpoint**: video file exists at `docs/demo/stickervault-demo.webm`, `dotnet test` passes.

---

## Final Verification

**Verify**: `dotnet build` ✓ · `dotnet test` all pass ✓ · screenshots (5) ✓ · demo video ✓ · ci.yml ✓ · AGENTS.md accurate ✓ · no `CopilotBlazorTemplate` strings ✓

**PR body**: Create `docs/PR_BODY.md` with screenshots table. Apply: `gh pr edit $PR --body-file docs/PR_BODY.md`

**Archive**:
```bash
mkdir -p tasks/done/stickervault-20260522
mv tasks/current/stickervault/* tasks/done/stickervault-20260522/
rmdir tasks/current/stickervault 2>/dev/null || true
```

---

## Time Budget: ~80m total (10m+8m+15m+20m+12m+3m+5m+5m+2m)
