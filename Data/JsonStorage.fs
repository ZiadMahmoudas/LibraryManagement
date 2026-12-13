module LibraryManagement.JsonStorage

open System
open System.IO
open System.Text.Json
open LibraryManagement.Domain

// DTOs are used only for JSON. Nullable dates are easy for System.Text.Json.
[<CLIMutable>]
type LoanDto = {
    Id: int
    BookId: int
    Borrower: string
    BorrowedOn: DateTime
    DueOn: DateTime
    ReturnedOn: Nullable<DateTime>
}

[<CLIMutable>]
type Snapshot = {
    Version: int
    Books: Book array
    Loans: LoanDto array
}

let path =
    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LibraryManagement", "library.json")

let private options = JsonSerializerOptions(WriteIndented = true)

let private toDto (loan: Loan) : LoanDto =
    { Id = loan.Id; BookId = loan.BookId; Borrower = loan.Borrower
      BorrowedOn = loan.BorrowedOn; DueOn = loan.DueOn
      ReturnedOn = match loan.ReturnedOn with Some date -> Nullable<DateTime>(date) | None -> Nullable<DateTime>() }

let private fromDto (loan: LoanDto) : Loan =
    { Id = loan.Id; BookId = loan.BookId; Borrower = loan.Borrower
      BorrowedOn = loan.BorrowedOn; DueOn = loan.DueOn
      ReturnedOn = if loan.ReturnedOn.HasValue then Some loan.ReturnedOn.Value else None }

let saveAt (file: string) (state: LibraryState) =
    let temporary = file + ".tmp"
    try
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(file))) |> ignore
        let snapshot = { Version = 1; Books = state.Books |> Map.toArray |> Array.map snd
                         Loans = state.Loans |> Map.toArray |> Array.map (snd >> toDto) }
        File.WriteAllText(temporary, JsonSerializer.Serialize(snapshot, options))
        // Replace an existing snapshot only after the temporary file was written.
        if File.Exists(file) then File.Replace(temporary, file, file + ".bak")
        else File.Move(temporary, file)
        Ok ()
    with ex ->
        try if File.Exists(temporary) then File.Delete(temporary) with _ -> ()
        Error ("Could not save library: " + ex.Message)

let loadAt (file: string) : Result<LibraryState, string> =
    try
        if not (File.Exists(file)) then Ok empty
        else
            let snapshot = JsonSerializer.Deserialize<Snapshot>(File.ReadAllText(file), options)
            if obj.ReferenceEquals(snapshot, null) || snapshot.Version <> 1 || isNull snapshot.Books || isNull snapshot.Loans then
                failwith "Unsupported or incomplete data file."
            let books = snapshot.Books |> Array.map (fun book -> book.Id, book) |> Map.ofArray
            let loans = snapshot.Loans |> Array.map (fun item -> let loan = fromDto item in loan.Id, loan) |> Map.ofArray
            if books.Count <> snapshot.Books.Length || loans.Count <> snapshot.Loans.Length then failwith "Duplicate IDs."
            if books |> Map.exists (fun id book -> id <= 0 || String.IsNullOrWhiteSpace(book.Title) || String.IsNullOrWhiteSpace(book.Author) || String.IsNullOrWhiteSpace(book.Genre)) then failwith "Invalid book."
            if loans |> Map.exists (fun id loan -> id <= 0 || not (Map.containsKey loan.BookId books) || String.IsNullOrWhiteSpace(loan.Borrower) || loan.DueOn.Date < loan.BorrowedOn.Date || (loan.ReturnedOn |> Option.exists (fun date -> date.Date < loan.BorrowedOn.Date))) then failwith "Invalid loan."
            let duplicates = loans |> Map.toSeq |> Seq.map snd |> Seq.filter (fun loan -> Option.isNone loan.ReturnedOn) |> Seq.countBy (fun loan -> loan.BookId) |> Seq.exists (fun (_, count) -> count > 1)
            if duplicates then failwith "A book has multiple active loans."
            Ok { Books = books; Loans = loans }
    with ex -> Error ("Could not load library. Your file has not been overwritten.\n" + ex.Message)

let save state = saveAt path state
let load () = loadAt path
