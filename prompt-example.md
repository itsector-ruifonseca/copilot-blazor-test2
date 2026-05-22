prompt/spec/pan
# QuizMaster — Build Plan
 
> Stack: .NET 10 · Blazor Web App · Blazor Blueprint · EF Core + SQLite · Playwright · GitHub Actions
> Skill: `plan-dotnet-app` v1.3.0
 
---
 
## Execution Model
 
**Orchestrator**: delegate each phase to sub-agent. Plan is source of truth at `tasks/current/quizmaster/plan.md`.
 
**Every sub-agent must start with**:
```
⚠️ RULES:
1. Do NOT run `git push`. Only `git add` + `git commit`.
2. After finishing, run `dotnet build`. Report pass/fail.
```
 
### Plan Persistence (first action)
 
```bash
mkdir -p tasks/current/quizmaster
```
 
1. Copy this plan → `tasks/current/quizmaster/plan.md`
2. Create `tasks/current/quizmaster/progress.md` with status table (8 phases, all ⏳ Pending)
3. `git add tasks/ && git commit -m "chore: persist build plan"`
 
---
 
## Solution Overview
 
| Project | Path | Purpose |
|---|---|---|
| QuizMaster.Web | `src/QuizMaster.Web/` | Blazor Web App (UI) |
| QuizMaster.Core | `src/QuizMaster.Core/` | Services + EF Core |
| QuizMaster.UnitTests | `tests/QuizMaster.UnitTests/` | xUnit |
| QuizMaster.E2ETests | `tests/QuizMaster.E2ETests/` | Playwright + WebAppFactory |
 
---
 
## Entity Model
 
**Entities** (4):
- **Quiz**: Id, Title, Description, Category, IsPublished, CreatedAt, Questions[], Scores[]
- **Question**: Id, Text, Type (MultipleChoice/TrueFalse), Points, Order, QuizId
- **Answer**: Id, Text, IsCorrect, Order, QuestionId
- **PlayerScore**: Id, PlayerName, Score, TimeTaken (sec), CompletedAt, QuizId
 
**Seed Data**: 3 quizzes (General Knowledge, History 101, Math Challenge), 8 questions total, 21 answers, 5 player scores.
 
---
 
## Page Inventory
 
| Route | Mode | Purpose |
|---|---|---|
| `/` | Static | Quiz list (published), search by category |
| `/quiz/{id}` | Static | Quiz detail + "Start" button |
| `/quiz/edit/{id?}` | InteractiveServer | Create/edit quiz + questions |
| `/quiz/play/{id}` | InteractiveServer | 1 question at a time, submit answers |
| `/quiz/{id}/leaderboard` | Static | Top 10 scores ranked |
 
---
 
## ⚠️ Gotchas
 
1. **🚫 `git push` FORBIDDEN** — only `git add` + `git commit`.
2. **`dotnet new sln`** creates `.slnx` in .NET 10. Use `dotnet sln add`, not `dotnet slnx add`.
3. **`dotnet-ef`**: install globally → `dotnet tool install --global dotnet-ef`.
4. **Three Playwright packages**: `@playwright/cli` (npm), `Microsoft.Playwright` (NuGet), `playwright` (npm for demo script).
5. **Port 5177**: use `--urls http://localhost:5177`. Health-check: `until curl -sf http://localhost:5177; do sleep 1; done`
6. **Blazor Blueprint**: pre-built CSS, no Tailwind. Remove Bootstrap. Add `<BbPortalHost />` + `<BbToastProvider />` to root layout.
 
---
 
## Phase 1: Environment Setup
 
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
 
**Files**: `copilot-setup-steps.yml` (.github/workflows/), `scripts/setup-dev.sh` (chmod +x).
 
**Dirs**: `docs/screenshots/`, `docs/demo/`, `scripts/`, `.github/agents/`, `.github/hooks/scripts/`, `.github/instructions/`, `.github/skills/playwright-e2e/`, `tasks/`.
 
**Checkpoint**: dotnet 10.x ✓, dotnet-ef ✓, playwright-cli ✓, supply chain files ✓
 
---
 
## Phase 2: Solution Scaffold
 
```bash
dotnet new sln -n QuizMaster
dotnet new blazor -n QuizMaster.Web -o src/QuizMaster.Web --interactivity Auto --empty
dotnet new classlib -n QuizMaster.Core -o src/QuizMaster.Core
dotnet new xunit -n QuizMaster.UnitTests -o tests/QuizMaster.UnitTests
dotnet new xunit -n QuizMaster.E2ETests -o tests/QuizMaster.E2ETests
dotnet sln add src/QuizMaster.Web src/QuizMaster.Core tests/QuizMaster.UnitTests tests/QuizMaster.E2ETests
dotnet add src/QuizMaster.Web reference src/QuizMaster.Core
dotnet add tests/QuizMaster.UnitTests reference src/QuizMaster.Core
dotnet add tests/QuizMaster.E2ETests reference src/QuizMaster.Web
dotnet add src/QuizMaster.Core package Microsoft.EntityFrameworkCore.Sqlite
dotnet add src/QuizMaster.Core package Microsoft.EntityFrameworkCore.Design
dotnet add src/QuizMaster.Web package BlazorBlueprint.Components
dotnet add src/QuizMaster.Web package BlazorBlueprint.Icons.Lucide
dotnet add tests/QuizMaster.E2ETests package Microsoft.Playwright
dotnet add tests/QuizMaster.E2ETests package Microsoft.Playwright.Xunit
```
 
**Blazor Blueprint setup** (in `src/QuizMaster.Web/`):
- `Program.cs`: add `builder.Services.AddBlazorBlueprintComponents();`
- `_Imports.razor`: add `@using BlazorBlueprint.Components` and `@using BlazorBlueprint.Icons.Lucide.Components`
- `App.razor` `<head>`: add `<link href="css/theme.css" rel="stylesheet" />` and `<link href="_content/BlazorBlueprint.Components/blazorblueprint.css" rel="stylesheet" />`
- Create `wwwroot/css/theme.css` with OKLCH CSS variables (from https://blazorblueprintui.com/docs/installation)
- Root layout: add `<BbPortalHost />` and `<BbToastProvider />` after `@Body`
- Remove all Bootstrap CSS/JS
 
**Checkpoint**: `dotnet build` passes, Blazor Blueprint renders.
 
---
 
## Phase 3: Data Layer
 
**`Entities/`**: Quiz.cs, Question.cs, Answer.cs, PlayerScore.cs (per Entity Model)
 
**`Data/AppDbContext.cs`**: DbSets, OnConfiguring (UseSqlite "Data Source=app.db"), OnModelCreating with HasData() for seed data (3 quizzes, 8 questions, 21 answers, 5 scores).
 
**`Services/IQuizService.cs`**:
- GetPublishedQuizzesAsync()
- GetQuizByIdAsync(id)
- CreateQuizAsync(quiz), UpdateQuizAsync(quiz), DeleteQuizAsync(id)
- GetQuestionsByQuizIdAsync(quizId)
- GetLeaderboardAsync(quizId, limit=10)
 
**`Services/IScoringService.cs`**:
- SubmitAnswersAsync(quizId, playerName, answers dict, timeTaken) → persists PlayerScore, returns it
- CalculateScore(answers dict, correctAnswerIds dict) → int
 
**`Program.cs`** (Web):
```csharp
builder.Services.AddScoped<AppDbContext>();
builder.Services.AddScoped<IQuizService, QuizService>();
builder.Services.AddScoped<IScoringService, ScoringService>();
 
var app = builder.Build();
using (var scope = app.Services.CreateScope())
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
```
 
**Migration**:
```bash
dotnet ef migrations add InitialCreate --project src/QuizMaster.Core --startup-project src/QuizMaster.Web
```
 
**Checkpoint**: `dotnet build` passes, migration includes seed data.
 
---
 
## Phase 4: UI Layer
 
**`Pages/Index.razor`** (Static): Quiz list (published only), BbCard per quiz, category filter, "Play Quiz" BbButton.
 
**`Pages/QuizDetail.razor`** (Static): Quiz info, question count, "Start Quiz" BbButton → `/quiz/play/{id}`, leaderboard link.
 
**`Pages/QuizEditor.razor`** (InteractiveServer): EditForm (title, description, category, publish toggle), inline question editor, "Save Quiz" BbButton.
 
**`Pages/QuizPlay.razor`** (InteractiveServer): Load quiz, show 1 question at a time, radio buttons for answers, "Next"/"Previous", "Submit" → IScoringService.SubmitAnswersAsync, show score result.
 
**`Pages/Leaderboard.razor`** (Static): BbDataTable (Rank, Player Name, Score, Time, Date), top 10, top 3 highlighted with BbBadge.
 
**`Shared/MainLayout.razor`**: Header "QuizMaster", nav links, `<BbPortalHost />` + `<BbToastProvider />` after `@Body`, dark theme.
 
**Checkpoint**: `dotnet build` passes, all pages render with Blazor Blueprint.
 
---
 
<!-- §phase-5 -->
## Phase 5: Testing + Screenshots
 
**Sub-agent instructions:**
 
⚠️ RULES — read before doing anything:
1. Do NOT run `git push`. It will fail. Only `git add` + `git commit`.
2. After finishing, run `dotnet build` to verify. Report pass/fail.
 
### Unit tests (`tests/QuizMaster.UnitTests/`)
Use in-memory SQLite. Test services: QuizService, ScoringService.
 
```csharp
public class QuizServiceTests
{
    private AppDbContext GetInMemoryDb()
        => new AppDbContext() { Database = ... }; // or SqliteConnection(":memory:")
 
    [Fact]
    public async Task GetPublishedQuizzesAsync_ReturnsOnlyPublished()
    {
        // Arrange: create in-memory DB, add published + unpublished quizzes
        // Act
        // Assert: only published returned
    }
 
    [Fact]
    public async Task GetQuizByIdAsync_IncludesQuestionsAndAnswers()
    {
        // Arrange: quiz with questions + answers
        // Act: GetQuizByIdAsync
        // Assert: full tree loaded
    }
 
    [Fact]
    public async Task CreateQuizAsync_PersistsAndReturnsId() { }
 
    [Fact]
    public async Task DeleteQuizAsync_RemovesQuiz() { }
}
 
public class ScoringServiceTests
{
    [Fact]
    public async Task SubmitAnswersAsync_CorrectAnswersOnly_MaxScore()
    {
        // Arrange: quiz with 2 questions (10pts each), answer dict with both correct
        // Act
        // Assert: score = 20
    }
 
    [Fact]
    public async Task SubmitAnswersAsync_PartialCorrect_PartialScore() { }
 
    [Fact]
    public async Task SubmitAnswersAsync_AllWrong_ZeroScore() { }
 
    [Fact]
    public async Task SubmitAnswersAsync_PersistsPlayerScore() { }
}
```
 
Run: `dotnet test tests/QuizMaster.UnitTests/`
 
### E2E tests (`tests/QuizMaster.E2ETests/`): WebApplicationFactory + Playwright. HomePage_Loads_ShowsPublishedQuizzes, QuizDetail_ShowsCorrectInfo, QuizPlay_SubmitAnswers_ShowsScore, Leaderboard_ShowsTopScores.
 
**Screenshots**:
```bash
dotnet run --project src/QuizMaster.Web --urls "http://localhost:5177" &
until curl -sf http://localhost:5177 > /dev/null 2>&1; do sleep 1; done
playwright-cli screenshot http://localhost:5177 docs/screenshots/home.png --full-page
git add docs/screenshots/ && git commit -m "chore: add screenshots"
```
 
**Checkpoint**: `dotnet test` all pass, screenshots committed.
 
---
 
## Phase 6: CI Workflow
 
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
      - run: dotnet test tests/QuizMaster.UnitTests/ -c Release
      - run: dotnet test tests/QuizMaster.E2ETests/ -c Release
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
 
**`AGENTS.md`**: Project overview, entity model, commands.
**`README.md`**: Title, badges, architecture, quick start, **Screenshots** section (markdown images), footer: `> Scaffolded by [plan-dotnet-app](https://github.com/rquintino/skills) v1.3.0`
**`.github/instructions/blazor.instructions.md`**: Use Blazor Blueprint only, no Bootstrap. applyTo: `**/*.razor`
**`.github/instructions/efcore.instructions.md`**: applyTo: `**/Data/**,**/Entities/**`
**`.github/instructions/playwright-tests.instructions.md`**: applyTo: `**/E2ETests/**`
**`.github/skills/playwright-e2e/SKILL.md`**: Project-specific E2E patterns.
**`.github/hooks/format-on-edit.json`**: postToolUse: `dotnet format --verbosity quiet`
**`.github/agents/dev.agent.md`** + **`test.agent.md`**: Agent configs.
 
**Checkpoint**: `dotnet test` passes, all files reference real paths.
 
---
 
## Phase 8: Demo Video
 
**`scripts/record-demo.mjs`** (Playwright `recordVideo`):
- Launch chromium with recordVideo: { dir: 'docs/demo/', size: {1280×720} }
- Navigate: home → quiz detail → start play → submit answers → leaderboard
- Add DOM banner "🚀 QuizMaster — Demo" before each action
- Save video → rename to `docs/demo/quizmaster-demo.webm`
- `git add docs/demo/ && git commit -m "chore: add demo video"`
 
**Checkpoint**: video exists, `dotnet test` passes.
 
---
 
## Final Verification
 
**Verify**: `dotnet build` ✓ · `dotnet test` all pass ✓ · screenshots ✓ · demo video ✓ · ci.yml ✓ · AGENTS.md accurate ✓
 
**PR body**: Create `docs/PR_BODY.md` with screenshots table. Apply: `gh pr edit $PR --body-file docs/PR_BODY.md`
 
**Archive**:
```bash
mkdir -p tasks/done/quizmaster-20260522
mv tasks/current/quizmaster/* tasks/done/quizmaster-20260522/
rmdir tasks/current/quizmaster 2>/dev/null || true
```
 
---
 
## Time Budget: ~68m total (5m+8m+10m+15m+12m+3m+5m+5m+5m)
 
 