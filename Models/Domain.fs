module LibraryManagement.Domain

open System

// A Record defines the fields of one book.
[<CLIMutable>]
type Book = {
    Id: int
    Title: string
    Author: string
    Genre: string
}

type Loan = {
    Id: int
    BookId: int
    Borrower: string
    BorrowedOn: DateTime
    DueOn: DateTime
    ReturnedOn: DateTime option
}

type BookStatus = Available | Borrowed | Overdue

// Maps are immutable; each operation returns a new LibraryState.
type LibraryState = {
    Books: Map<int, Book>
    Loans: Map<int, Loan>
}

type BookView = {
    Book: Book
    ActiveLoan: Loan option
    Status: BookStatus
}

type Statistics = {
    Total: int
    AvailableCount: int
    BorrowedCount: int
    OverdueCount: int
}

type View = Dashboard | AllBooks | AvailableBooks | BorrowedBooks | OverdueBooks | History

let empty = { Books = Map.empty; Loans = Map.empty }
