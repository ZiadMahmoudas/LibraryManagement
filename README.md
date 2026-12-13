# Library Desk — Library Management

A university desktop project implemented in **F# + .NET 10 + Windows Forms**. The core data structures are F# Records and immutable Maps. JSON is optional in the assignment, but implemented here as local persistence. No SQL Server, external packages, web server, or login is required. One librarian uses one running desktop instance.

## Run on Windows

Install the .NET 10 **SDK** and use Windows 10/11. Visual Studio or VS Code with Ionide is optional.

```cmd
dotnet --list-sdks
dotnet restore LibraryManagement.fsproj
dotnet build LibraryManagement.fsproj
dotnet run --project LibraryManagement.fsproj
```

Open `LibraryManagement.slnx` in an IDE that supports the newer solution format. If your existing repo already contains the solution, keep one solution file and make sure its project path is correct. The first run starts with an empty library. Click **Load demo data** in the footer to add eight example books and four loan records (only offered for an empty library). The sample names are fictional. Add real books instead if preferred.

## Features

| Assignment | Implementation |
|---|---|
| Add book (2) | Add dialog + validation + `Map.add` |
| Search by title (2) | Case-insensitive live search |
| Borrow book (2) | Select book, name, dates, loan Record |
| Return book (1) | Record actual date, release book |
| Display available and borrowed (2) | Dashboard table and filters |
| No double borrowing (1) | Rule checks active loan before updating state |

Extra features: edit book, overdue filter, borrowing history, statistics, local save/restore, demo data and backup. Due date defaults to seven days but can be changed. Overdue is a subset of borrowed; books due today are not overdue. No separate status field is stored: status is derived from active borrowing records, avoiding contradictory values.

## Where the data lives

`%LOCALAPPDATA%\LibraryManagement\library.json` (use **Data folder** to open it). The last previous saved snapshot is `library.json.bak`. All successful changes are saved immediately, before replacing the application state. Loading errors are reported without overwriting the data. Back up the file before experimenting. The application guards against running two instances in the same Windows session; it is not designed for multi-user shared data or multiple computers. GitHub shares source code, not the librarian's local data.

## Files / compilation order

1. `Models/Domain.fs` — Book, Loan, status union, state Maps, views.
2. `Services/Library.fs` — pure business functions returning new states.
3. `Data/JsonStorage.fs` — convert to/from JSON DTO, persist and validate.
4. `UI/Theme.fs` — colors, fonts, buttons and table styling.
5. `UI/Dialogs.fs` — Add/Edit, Borrow, Return modal forms.
6. `UI/MainForm.fs` — dashboard, navigation, events, filters and persistence integration.
7. `Program.fs` — entry point, startup data load and Windows message loop.

F# compiles in the order listed in the `.fsproj`. `Tests/LibraryTests.fsx` is separate and runnable without WinForms:

```cmd
dotnet fsi Tests/LibraryTests.fsx
```

Manual acceptance: load demo or add a book; search its title; borrow it; verify it is no longer available and cannot be borrowed again; return it; verify history; borrow again; close and reopen to confirm saved state. Test narrow window size and Windows scaling. This project was authored and statically inspected in a Linux environment without a .NET SDK; actual compilation, tests and WinForms rendering must be verified on Windows.

## Team workflow

Preserve your existing `.git` folder. Copy these source files into your repository root, retaining only one `.fsproj` and one `.slnx`. Run build and tests before committing. Establish shared models and function signatures on `main` first. Assign branches `feature/core-storage`, `feature/library-rules`, `feature/ui`. Avoid committing personal data or replacing each other's files. Review changes with pull requests.
