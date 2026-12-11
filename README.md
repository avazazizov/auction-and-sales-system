# AuctionHub — Auction & Sales System

A desktop auction platform built with C# (Windows Forms) and PostgreSQL. Users list items for auction, others place bids in real time, and when the timer runs out the highest bid wins automatically. Items can also be purchased instantly at an optional **Buy Now** price.

![Catalog](docs/screenshots/catalog.png)

---

## Features

**Users**
- Registration and login (passwords hashed with PBKDF2)
- List items: photo, description, category, starting price, minimum increment, Buy Now price, duration
- Catalog: search, category filter, sorting (ending soon / newest / lowest price / highest price), live countdown
- Lot page: place bids, Buy Now, bid history (bidder names are masked, e.g. `A***v`)
- My account: **My lots**, **My bids** (Leading / Outbid / Won / Lost), **Won items**

**Administrators**
- Dashboard: active and sold lots, total sales, user count, lots-per-category chart, latest bids
- Cancel and delete lots
- Grant or revoke admin rights
- Add and remove categories

**System**
- Expired auctions close automatically: the winner is determined and an order is created
- **Anti-sniping:** a bid placed in the last 2 minutes extends the auction by 2 minutes
- Concurrent bids are handled with a **transaction + `SELECT ... FOR UPDATE`** row lock
- High-DPI support (125% / 150% display scaling)

---

## Screenshots

| Login | Lot page |
|---|---|
| ![Login](docs/screenshots/login.png) | ![Lot](docs/screenshots/lot.png) |

| Create lot | Admin panel |
|---|---|
| ![Create lot](docs/screenshots/create-lot.png) | ![Admin](docs/screenshots/admin.png) |

---

## Tech stack

| | |
|---|---|
| Language / platform | C# 14, .NET 10, Windows Forms |
| Database | PostgreSQL 18 |
| ORM | Entity Framework Core 10 + Npgsql |
| IDE | Visual Studio 2026 |

No third-party UI libraries are used. All components (`Theme`, `RoundedButton`, `SidebarButton`, `ChipGroup`, `LotCard`, `Dialog`) are written from scratch within the project.

---

## Project structure

```
Auction_and_Sales System/
├── Data/         AppDbContext: EF Core configuration and relationships
├── Models/       User, Category, Lot, Bid, Order
├── Migrations/   EF Core migrations
├── Services/     AuthService, PasswordHasher, Session, AuctionService, DemoData
├── UI/           Design system: Theme, buttons, cards, dialogs, ImageHelper
├── Forms/        LoginForm, RegisterForm, MainForm
├── Views/        HomeView, CreateLotView, LotDetailsView, AccountView, AdminView
└── Program.cs
```

## Database schema

```
Users       (Id, Username, FullName, Email, PasswordHash, Role, CreatedAt)
Categories  (Id, Name)
Lots        (Id, Title, Description, ImageData, StartPrice, CurrentPrice, MinIncrement,
             BuyNowPrice, StartsAt, EndsAt, Status, CategoryId → Categories,
             SellerId → Users, WinnerId → Users)
Bids        (Id, LotId → Lots, BidderId → Users, Amount, CreatedAt)
Orders      (Id, LotId → Lots, BuyerId → Users, FinalPrice, IsBuyNow, CreatedAt)
```

Lot statuses: `Pending`, `Active`, `Sold`, `Unsold`, `Cancelled`.

---

## Getting started

**Requirements:** Windows 10/11, [.NET 10 SDK](https://dotnet.microsoft.com/download), [PostgreSQL](https://www.postgresql.org/download/windows/), Visual Studio 2026 with the ".NET desktop development" workload.

1. Clone the repository:
   ```bash
   git clone https://github.com/avazazizov/auction-and-sales-system.git
   ```
2. Open `Auction_and_Sales System.slnx` in Visual Studio.
3. In `Data/AppDbContext.cs`, update the connection string with your PostgreSQL password:
   ```
   Host=localhost;Port=5432;Database=auctiondb;Username=postgres;Password=YOUR_PASSWORD
   ```
4. Open **Tools → NuGet Package Manager → Package Manager Console** and create the database:
   ```
   Update-Database
   ```
5. Press **F5** to run. The admin account and 10 sample lots are created automatically on first launch.

### Demo accounts

| Username | Password | Role |
|---|---|---|
| `admin` | `admin123` | Administrator |
| `leyla`, `rashad`, `nigar`, `tural` | `demo123` | User |

> These accounts are for local testing only.

---

## Technical notes

**Concurrent bidding.** If two users bid at the same moment, both could read the old price and produce an inconsistent result. `AuctionService.PlaceBid` opens a transaction and locks the lot row with `SELECT ... FOR UPDATE`. The second request waits for the first to finish and is then validated against the updated price.

**Password storage.** Passwords are never stored in plain text. Each password gets a random 16-byte salt and is hashed with PBKDF2 (SHA-256, 100,000 iterations). Verification uses `CryptographicOperations.FixedTimeEquals` to protect against timing attacks.

**Closing auctions.** `AuctionService.CloseExpired` runs every 30 seconds and whenever a countdown reaches zero on a lot page. The highest bidder is declared the winner and a record is written to the `Orders` table. Lots without bids are marked `Unsold`.

**Time handling.** All timestamps are stored in the database as UTC (`timestamptz`) and converted to local time for display.

---

## Limitations

For real-world use, the application would need a server layer (Web API) between the client and the database, server-side auction closing based on server time, payment integration, and email verification.

---

**Author:** Əvəz Əzizov — [@avazazizov](https://github.com/avazazizov)
