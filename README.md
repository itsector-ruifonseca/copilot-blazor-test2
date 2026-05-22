# 🃏 StickerVault

[![CI](https://github.com/rquintino/copilot-blazor-template/actions/workflows/ci.yml/badge.svg)](https://github.com/rquintino/copilot-blazor-template/actions/workflows/ci.yml)

A sticker collection management app: collect, trade, and complete your album. Built with .NET 10, Blazor, and EF Core.

## Architecture

| Project | Purpose |
|---------|---------|
| `StickerVault.Web` | Blazor Server app with Identity auth and UI |
| `StickerVault.Core` | Domain entities, services, EF Core DbContext |
| `StickerVault.UnitTests` | xUnit unit tests (19 tests) |
| `StickerVault.E2ETests` | Playwright end-to-end tests |

## Features

- 📋 **Collection Management** — Track 200 stickers, mark owned copies, see completion progress
- 🔄 **Trading System** — Propose trades with other users, accept/reject offers
- 🔍 **Smart Filters** — Filter by name, rarity, owned/missing status, and "only stickers I need"
- 📊 **Dashboard** — Real-time stats on owned, missing, and duplicate stickers
- 🛡️ **Admin Catalog** — Manage the sticker catalog (edit names, pictures, rarity)

## Quick Start

```bash
# Clone and run
git clone https://github.com/rquintino/copilot-blazor-template.git
cd copilot-blazor-template
dotnet run --project src/StickerVault.Web
```

Open https://localhost:5001 (or the URL shown in console).

## Seeded Credentials

| Email | Password | Role |
|-------|----------|------|
| admin@template.local | Admin123! | Admin |
| user@template.local | User123! | User |

## Screenshots

| Landing | Dashboard |
|---------|-----------|
| ![Landing](docs/screenshots/landing.png) | ![Dashboard](docs/screenshots/dashboard.png) |

| Collection | Trade Board |
|------------|-------------|
| ![Collection](docs/screenshots/collection.png) | ![Trade Board](docs/screenshots/trade-board.png) |

| Proposals | Admin Catalog |
|-----------|---------------|
| ![Proposals](docs/screenshots/proposals.png) | ![Admin](docs/screenshots/admin-catalog.png) |

## Domain Model

| Entity | Purpose |
|--------|---------|
| **Sticker** | Catalog of 200 collectible stickers (name, number, rarity, picture, series) |
| **UserStickerEntry** | Per-user sticker ownership: owned count + for-trade count |
| **TradeProposal** | Trade offers between users (Pending/Accepted/Rejected/Cancelled) |
| **TradeProposalItem** | Individual stickers in a trade (offering or requesting, with quantity) |

**Rarity distribution**: Common (1–120), Uncommon (121–170), Rare (171–190), UltraRare (191–200)

## Tech Stack

- .NET 10 · Blazor Server · ASP.NET Identity
- EF Core · SQLite
- xUnit · Playwright
- GitHub Actions

---

> Scaffolded by [plan-dotnet-app](https://github.com/rquintino/skills) v1.3.0