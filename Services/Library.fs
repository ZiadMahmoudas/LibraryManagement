module LibraryManagement.Library

open System
open LibraryManagement.Domain

let private clean (value: string) =
    if isNull value then "" else value.Trim()

let private nextId (items: Map<int, 'T>) =
    items |> Map.fold (fun highest id _ -> max highest id) 0 |> (+) 1

let activeLoan bookId (state: LibraryState) =
    state.Loans
    |> Map.toSeq
    |> Seq.tryPick (fun (_, loan) ->
        if loan.BookId = bookId && Option.isNone loan.ReturnedOn then Some loan
        else None)

let statusOn (today: DateTime) (loan: Loan option) =
    match loan with
    | None -> Available
    | Some item when item.DueOn.Date < today.Date -> Overdue
    | Some _ -> Borrowed

let views today (state: LibraryState) : BookView list =
    state.Books |> Map.toList |> List.map (fun (_, book) ->
        let loan = activeLoan book.Id state
        { Book = book; ActiveLoan = loan; Status = statusOn today loan })

let private contains (query: string) (text: string) =
    text.Contains(query, StringComparison.OrdinalIgnoreCase)

let search today query view state =
    let query = clean query
    views today state
    |> List.filter (fun item -> contains query item.Book.Title)
    |> List.filter (fun item ->
        match view with
        | AvailableBooks -> item.Status = Available
        | BorrowedBooks -> item.Status <> Available
        | OverdueBooks -> item.Status = Overdue
        | _ -> true)

let statistics today state =
    let items = views today state
    let count predicate = items |> List.filter predicate |> List.length
    { Total = List.length items
      AvailableCount = count (fun item -> item.Status = Available)
      BorrowedCount = count (fun item -> item.Status <> Available)
      OverdueCount = count (fun item -> item.Status = Overdue) }

let private validateBook title author genre =
    let title, author, genre = clean title, clean author, clean genre
    if title = "" || author = "" || genre = "" then
        Error "Please fill in title, author and genre."
    elif title.Length > 150 || author.Length > 120 || genre.Length > 80 then
        Error "Title, author or genre is too long."
    else Ok (title, author, genre)

let addBook title author genre (state: LibraryState) =
    match validateBook title author genre with
    | Error message -> Error message
    | Ok (title, author, genre) ->
        let book = { Id = nextId state.Books; Title = title; Author = author; Genre = genre }
        Ok { state with Books = Map.add book.Id book state.Books }

let editBook id title author genre (state: LibraryState) =
    match Map.tryFind id state.Books, validateBook title author genre with
    | None, _ -> Error "Book not found."
    | _, Error message -> Error message
    | Some book, Ok (title, author, genre) ->
        let updated = { book with Title = title; Author = author; Genre = genre }
        Ok { state with Books = Map.add id updated state.Books }

let borrowBook bookId borrower (borrowedOn: DateTime) (dueOn: DateTime) (today: DateTime) (state: LibraryState) =
    let borrower = clean borrower
    if not (Map.containsKey bookId state.Books) then Error "Book not found."
    elif Option.isSome (activeLoan bookId state) then Error "This book is already borrowed."
    elif borrower = "" || borrower.Length > 120 then Error "Enter a valid borrower name."
    elif borrowedOn.Date > today.Date then Error "Borrow date cannot be in the future."
    elif dueOn.Date < borrowedOn.Date then Error "Due date cannot be before borrow date."
    else
        let loan = { Id = nextId state.Loans; BookId = bookId; Borrower = borrower
                     BorrowedOn = borrowedOn.Date; DueOn = dueOn.Date; ReturnedOn = None }
        Ok { state with Loans = Map.add loan.Id loan state.Loans }

let returnBook bookId (returnedOn: DateTime) (today: DateTime) (state: LibraryState) =
    match activeLoan bookId state with
    | None -> Error "This book has no active borrowing."
    | Some loan when returnedOn.Date < loan.BorrowedOn.Date -> Error "Return date cannot be before borrow date."
    | Some _ when returnedOn.Date > today.Date -> Error "Return date cannot be in the future."
    | Some loan ->
        let updated = { loan with ReturnedOn = Some returnedOn.Date }
        Ok { state with Loans = Map.add loan.Id updated state.Loans }

let history query (state: LibraryState) =
    let query = clean query
    state.Loans |> Map.toList |> List.map snd
    |> List.choose (fun loan ->
        Map.tryFind loan.BookId state.Books
        |> Option.map (fun book -> book, loan))
    |> List.filter (fun (book, _) -> contains query book.Title)
    |> List.sortByDescending (fun (_, loan) -> loan.BorrowedOn, loan.Id)

// Optional demonstration data; never replaces a non-empty library.
let demo (today: DateTime) =
    let books =
        [ "Clean Code", "Robert C. Martin", "Programming"
          "Atomic Habits", "James Clear", "Self-development"
          "The Hobbit", "J.R.R. Tolkien", "Fantasy"
          "The Pragmatic Programmer", "David Thomas & Andrew Hunt", "Programming"
          "The Alchemist", "Paulo Coelho", "Fiction"
          "F# in Action", "Isaac Abraham", "Programming"
          "Deep Work", "Cal Newport", "Productivity"
          "Dune", "Frank Herbert", "Science fiction" ]
        |> List.mapi (fun i (title, author, genre) ->
            let id = i + 1
            id, { Id = id; Title = title; Author = author; Genre = genre })
        |> Map.ofList
    let loan id bookId name startOffset dueOffset returned =
        id, { Id = id; BookId = bookId; Borrower = name
              BorrowedOn = today.Date.AddDays(startOffset); DueOn = today.Date.AddDays(dueOffset)
              ReturnedOn = returned }
    let loans =
        [ loan 1 1 "Ahmed Ali" -3.0 4.0 None
          loan 2 3 "Mariam Hassan" -12.0 -5.0 None
          loan 3 6 "Omar Adel" -1.0 6.0 None
          loan 4 2 "Nour Samir" -15.0 -8.0 (Some (today.Date.AddDays(-10.0))) ] |> Map.ofList
    { Books = books; Loans = loans }
