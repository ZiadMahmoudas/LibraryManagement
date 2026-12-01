module LibraryManagement.Dialogs

open System
open System.Drawing
open System.Windows.Forms
open LibraryManagement.Domain
open LibraryManagement.Theme

let private dialog title height =
    new Form(Text = title, ClientSize = Size(470, height), BackColor = white,
             Font = font 10.0f FontStyle.Regular, FormBorderStyle = FormBorderStyle.FixedDialog,
             MaximizeBox = false, MinimizeBox = false, ShowInTaskbar = false,
             StartPosition = FormStartPosition.CenterParent)

let private addLabel (f: Form) text x y size bold =
    let l = label text size ink bold
    l.Location <- Point(x, y)
    f.Controls.Add(l)

let private input (f: Form) caption value y maxLength =
    addLabel f caption 28 y 10.0f true
    let t = new TextBox(Text = value, Location = Point(28, y + 26), Width = 414,
                        Font = font 12.0f FontStyle.Regular, MaxLength = maxLength)
    f.Controls.Add(t)
    t

let private dateInput (f: Form) caption (date: DateTime) x y width =
    addLabel f caption x y 10.0f true
    let d = new DateTimePicker(Location = Point(x, y + 26), Width = width,
                               Format = DateTimePickerFormat.Custom, CustomFormat = "dd MMM yyyy", Value = date)
    f.Controls.Add(d)
    d

let private footer (f: Form) action y =
    let cancel = secondary "Cancel"
    cancel.Location <- Point(194, y)
    cancel.DialogResult <- DialogResult.Cancel
    let ok = button action teal white
    ok.Width <- 126
    ok.Location <- Point(316, y)
    f.Controls.Add(cancel)
    f.Controls.Add(ok)
    f.AcceptButton <- ok
    f.CancelButton <- cancel
    ok

let bookDialog (owner: IWin32Window) (existing: Book option) =
    let title = if Option.isSome existing then "Edit book" else "Add new book"
    use f = dialog title 365
    addLabel f title 28 20 19.0f true
    let old get = existing |> Option.map get |> Option.defaultValue ""
    let name = input f "Book title" (old (fun b -> b.Title)) 78 150
    let author = input f "Author" (old (fun b -> b.Author)) 151 120
    let genre = input f "Genre" (old (fun b -> b.Genre)) 224 80
    let ok = footer f "Save book" 306
    let mutable result = None
    ok.Click.Add(fun _ ->
        if [name.Text; author.Text; genre.Text] |> List.exists String.IsNullOrWhiteSpace then
            showError f "Please complete all three fields."
        else
            result <- Some (name.Text, author.Text, genre.Text)
            f.DialogResult <- DialogResult.OK)
    if f.ShowDialog(owner) = DialogResult.OK then result else None

let borrowDialog (owner: IWin32Window) (book: Book) =
    use f = dialog "Borrow book" 320
    addLabel f "Borrow book" 28 20 19.0f true
    let name = label book.Title 10.0f muted false
    name.Location <- Point(28, 56)
    name.MaximumSize <- Size(414, 32)
    f.Controls.Add(name)
    let borrower = input f "Borrower name" "" 97 120
    let start = dateInput f "Borrow date" DateTime.Today 28 174 196
    let due = dateInput f "Due date" (DateTime.Today.AddDays(7.0)) 246 174 196
    start.MaxDate <- DateTime.Today
    start.ValueChanged.Add(fun _ -> due.Value <- start.Value.Date.AddDays(7.0))
    let ok = footer f "Confirm loan" 260
    let mutable result = None
    ok.Click.Add(fun _ ->
        if String.IsNullOrWhiteSpace(borrower.Text) then showError f "Enter the borrower's name."
        elif due.Value.Date < start.Value.Date then showError f "Due date must be on or after borrow date."
        else
            result <- Some (borrower.Text, start.Value.Date, due.Value.Date)
            f.DialogResult <- DialogResult.OK)
    if f.ShowDialog(owner) = DialogResult.OK then result else None

let returnDialog (owner: IWin32Window) (book: Book) (loan: Loan) =
    use f = dialog "Return book" 260
    addLabel f "Return book" 28 20 19.0f true
    let details = label (book.Title + "  /  " + loan.Borrower) 10.0f muted false
    details.Location <- Point(28, 57)
    details.MaximumSize <- Size(414, 42)
    f.Controls.Add(details)
    let date = dateInput f "Actual return date" DateTime.Today 28 119 414
    // Domain validation also checks the borrow date.
    date.MaxDate <- DateTime.Today
    let ok = footer f "Confirm return" 199
    let mutable result = None
    ok.Click.Add(fun _ ->
        if date.Value.Date < loan.BorrowedOn.Date then showError f "Return date cannot be before borrow date."
        else
            result <- Some date.Value.Date
            f.DialogResult <- DialogResult.OK)
    if f.ShowDialog(owner) = DialogResult.OK then result else None
