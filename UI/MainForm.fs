module LibraryManagement.MainForm

open System
open System.Drawing
open System.Windows.Forms
open LibraryManagement.Domain
open LibraryManagement.Theme

let private viewName = function
    | Dashboard -> "Dashboard"
    | AllBooks -> "All books"
    | AvailableBooks -> "Available books"
    | BorrowedBooks -> "Borrowed books"
    | OverdueBooks -> "Overdue books"
    | History -> "Borrowing history"

let private statusText = function Available -> "Available" | Borrowed -> "Borrowed" | Overdue -> "Overdue"
let private statusColor = function Available -> green | Borrowed -> amber | Overdue -> red
let private dateText (date: DateTime) = date.ToString("dd MMM yyyy")
let private optionDate (date: DateTime option) = date |> Option.map dateText |> Option.defaultValue "—"

let create (initial: LibraryState) =
    let f = new Form(Text = "Library Desk | Library Management", Size = Size(1340, 820),
                     MinimumSize = Size(1100, 700), StartPosition = FormStartPosition.CenterScreen,
                     BackColor = canvas, Font = font 10.0f FontStyle.Regular)
    let mutable state = initial
    let mutable currentView = Dashboard

    // Outer layout: left navigation and flexible content.
    let root = new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = Padding(0), Padding = Padding(0))
    root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 218.0f)) |> ignore
    root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100.0f)) |> ignore
    root.RowStyles.Add(new RowStyle(SizeType.Percent, 100.0f)) |> ignore
    f.Controls.Add(root)

    let sidebar = new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 10,
                                       BackColor = navy, Padding = Padding(16, 22, 16, 16), Margin = Padding(0))
    sidebar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100.0f)) |> ignore
    sidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 88.0f)) |> ignore
    sidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 35.0f)) |> ignore
    for _ in 1..6 do sidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 47.0f)) |> ignore
    sidebar.RowStyles.Add(new RowStyle(SizeType.Percent, 100.0f)) |> ignore
    sidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 76.0f)) |> ignore
    root.Controls.Add(sidebar, 0, 0)
    let brand = panel navy
    brand.Dock <- DockStyle.Fill
    let mark = label "L / D" 14.0f white true
    mark.BackColor <- teal
    mark.AutoSize <- false
    mark.Size <- Size(60, 34)
    mark.TextAlign <- ContentAlignment.MiddleCenter
    mark.Location <- Point(2, 0)
    let brandTitle = label "Library Desk" 17.0f white true
    brandTitle.Location <- Point(0, 39)
    let brandSub = label "LIBRARY MANAGEMENT" 8.0f mutedLight false
    brandSub.Location <- Point(2, 66)
    brand.Controls.AddRange([| mark :> Control; brandTitle :> Control; brandSub :> Control |])
    sidebar.Controls.Add(brand, 0, 0)
    let menu = label "WORKSPACE" 8.5f mutedLight true
    menu.Margin <- Padding(5, 9, 0, 0)
    sidebar.Controls.Add(menu, 0, 1)
    let nav =
        [ Dashboard, "01   Dashboard"; AllBooks, "02   All books"; AvailableBooks, "03   Available"
          BorrowedBooks, "04   Borrowed"; OverdueBooks, "05   Overdue"; History, "06   History" ]
        |> List.mapi (fun i (view, text) ->
            let b = button text navy mutedLight
            b.Dock <- DockStyle.Fill
            b.Margin <- Padding(0, 2, 0, 3)
            b.TextAlign <- ContentAlignment.MiddleLeft
            b.Padding <- Padding(9, 0, 0, 0)
            sidebar.Controls.Add(b, 0, i + 2)
            view, b)
    let profile = panel navyActive
    profile.Dock <- DockStyle.Fill
    let profileName = label "Librarian workspace" 10.0f white true
    profileName.Location <- Point(10, 12)
    let profileSub = label "Local data  •  F#" 9.0f mutedLight false
    profileSub.Location <- Point(10, 38)
    profile.Controls.AddRange([| profileName :> Control; profileSub :> Control |])
    sidebar.Controls.Add(profile, 0, 9)

    let content = new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6,
                                       Padding = Padding(26, 18, 26, 10), BackColor = canvas, Margin = Padding(0))
    content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100.0f)) |> ignore
    for h in [74.0f; 116.0f; 60.0f; 38.0f] do content.RowStyles.Add(new RowStyle(SizeType.Absolute, h)) |> ignore
    content.RowStyles.Add(new RowStyle(SizeType.Percent, 100.0f)) |> ignore
    content.RowStyles.Add(new RowStyle(SizeType.Absolute, 42.0f)) |> ignore
    root.Controls.Add(content, 1, 0)

    let header = panel canvas
    header.Dock <- DockStyle.Fill
    let title = label "Dashboard" 24.0f ink true
    title.Location <- Point(0, 0)
    let subtitle = label "Manage your collection and keep track of every loan." 10.0f muted false
    subtitle.Location <- Point(2, 43)
    let todayLabel = label (dateText DateTime.Today) 10.0f muted true
    todayLabel.Anchor <- AnchorStyles.Top ||| AnchorStyles.Right
    header.Controls.AddRange([| title :> Control; subtitle :> Control; todayLabel :> Control |])
    header.Resize.Add(fun _ -> todayLabel.Location <- Point(max 0 (header.Width - todayLabel.Width - 2), 12))
    content.Controls.Add(header, 0, 0)

    let cards = new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, Margin = Padding(0, 0, 0, 10))
    for _ in 1..4 do cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25.0f)) |> ignore
    cards.RowStyles.Add(new RowStyle(SizeType.Percent, 100.0f)) |> ignore
    content.Controls.Add(cards, 0, 1)
    let makeCard i heading detail accent =
        let p = panel white
        p.Dock <- DockStyle.Fill
        p.Margin <- Padding((if i = 0 then 0 else 5), 0, (if i = 3 then 0 else 5), 0)
        let stripe = new Panel(Dock = DockStyle.Top, Height = 4, BackColor = accent)
        let h = label heading 10.0f muted true
        h.Location <- Point(14, 13)
        let value = label "0" 25.0f accent true
        value.Location <- Point(12, 33)
        let d = label detail 8.5f muted false
        d.Location <- Point(14, 77)
        p.Controls.AddRange([| stripe :> Control; h :> Control; value :> Control; d :> Control |])
        cards.Controls.Add(p, i, 0)
        value
    let total = makeCard 0 "TOTAL BOOKS" "Entire collection" ink
    let available = makeCard 1 "AVAILABLE" "Ready to borrow" green
    let borrowed = makeCard 2 "BORROWED" "Includes overdue" teal
    let overdue = makeCard 3 "OVERDUE" "Past due date" red

    let toolbar = new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = Padding(0, 6, 0, 8))
    toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100.0f)) |> ignore
    toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)) |> ignore
    toolbar.RowStyles.Add(new RowStyle(SizeType.Percent, 100.0f)) |> ignore
    content.Controls.Add(toolbar, 0, 2)
    let searchBox = new TextBox(Font = font 12.0f FontStyle.Regular, PlaceholderText = "Search by book title...", Dock = DockStyle.Fill, Margin = Padding(0, 7, 12, 0))
    toolbar.Controls.Add(searchBox, 0, 0)
    let actions = new FlowLayoutPanel(AutoSize = true, WrapContents = false, FlowDirection = FlowDirection.LeftToRight,
                                      Dock = DockStyle.Fill, Margin = Padding(0), Padding = Padding(0, 2, 0, 0))
    let add = button "+ Add book" teal white
    let edit = secondary "Edit"
    let borrow = button "Borrow" navy white
    let returnBtn = secondary "Return"
    let deleteBtn = button "Delete" red white
    edit.Width <- 74
    borrow.Width <- 88
    returnBtn.Width <- 88
    deleteBtn.Width <- 80
    actions.Controls.AddRange([| add :> Control; edit :> Control; borrow :> Control; returnBtn :> Control; deleteBtn :> Control |])
    toolbar.Controls.Add(actions, 1, 0)

    let tableHeader = panel white
    tableHeader.Dock <- DockStyle.Fill
    let tableTitle = label "Book collection" 12.0f ink true
    tableTitle.Location <- Point(12, 8)
    let countLabel = label "" 9.0f muted false
    countLabel.Anchor <- AnchorStyles.Top ||| AnchorStyles.Right
    tableHeader.Controls.AddRange([| tableTitle :> Control; countLabel :> Control |])
    let alignCount () = countLabel.Location <- Point(max 0 (tableHeader.Width - countLabel.Width - 14), 10)
    tableHeader.Resize.Add(fun _ -> alignCount ())
    content.Controls.Add(tableHeader, 0, 3)

    let g = grid ()
    g.Margin <- Padding(0)
    content.Controls.Add(g, 0, 4)
    let footer = panel canvas
    footer.Dock <- DockStyle.Fill
    let status = label "Ready" 9.0f muted false
    status.Location <- Point(0, 12)
    let folderBtn = secondary "Data folder"
    folderBtn.Width <- 108
    folderBtn.Height <- 30
    footer.Controls.AddRange([| status :> Control; folderBtn :> Control |])
    footer.Resize.Add(fun _ ->
        folderBtn.Location <- Point(max 0 (footer.Width - folderBtn.Width), 7))
    content.Controls.Add(footer, 0, 5)

    let selectedId () =
        if currentView = History || isNull g.CurrentRow || isNull g.CurrentRow.Tag then None
        else
            match g.CurrentRow.Tag with
            | :? int as id -> Some id
            | _ -> None

    let updateActions () =
        let id = selectedId ()
        let active = id |> Option.bind (fun key -> Library.activeLoan key state) |> Option.isSome
        edit.Enabled <- Option.isSome id
        borrow.Enabled <- Option.isSome id && not active
        returnBtn.Enabled <- Option.isSome id && active
        deleteBtn.Enabled <- Option.isSome id

    let setupColumns () =
        g.Columns.Clear()
        if currentView = History then
            for key, text, weight in [ "id", "LOAN", 38.0f; "title", "BOOK", 135.0f; "borrower", "BORROWER", 100.0f; "start", "BORROWED", 82.0f; "due", "DUE", 82.0f; "returned", "RETURNED", 82.0f; "status", "STATUS", 78.0f ] do addColumn g key text weight
        else
            for key, text, weight in [ "id", "ID", 32.0f; "title", "BOOK TITLE", 142.0f; "author", "AUTHOR", 105.0f; "genre", "GENRE", 82.0f; "borrower", "BORROWER", 90.0f; "due", "DUE DATE", 78.0f; "status", "STATUS", 72.0f ] do addColumn g key text weight

    let styleStatus (row: DataGridViewRow) text color =
        let cell = row.Cells["status"]
        cell.Value <- text
        cell.Style.ForeColor <- color
        cell.Style.SelectionForeColor <- color
        // Font inherited from the grid to avoid allocating a font per refresh.

    let refresh () =
        let selected = selectedId ()
        let today = DateTime.Today
        todayLabel.Text <- dateText today
        let stats = Library.statistics today state
        total.Text <- string stats.Total
        available.Text <- string stats.AvailableCount
        borrowed.Text <- string stats.BorrowedCount
        overdue.Text <- string stats.OverdueCount
        title.Text <- viewName currentView
        subtitle.Text <- if currentView = History then "Review current and completed borrowing records." else "Manage your collection and keep track of every loan."
        for view, b in nav do
            b.BackColor <- if view = currentView then navyActive else navy
            b.ForeColor <- if view = currentView then white else mutedLight
        g.SuspendLayout()
        try
            g.Rows.Clear()
            setupColumns ()
            if currentView = History then
                tableTitle.Text <- "Loan records"
                let rows = Library.history searchBox.Text state
                for book, loan in rows do
                    let stateText, fg =
                        match loan.ReturnedOn with
                        | Some _ -> "Returned", green
                        | None -> let st = Library.statusOn today (Some loan) in statusText st, statusColor st
                    let idx = g.Rows.Add([| box loan.Id; box book.Title; box loan.Borrower; box (dateText loan.BorrowedOn); box (dateText loan.DueOn); box (optionDate loan.ReturnedOn); box stateText |])
                    styleStatus g.Rows[idx] stateText fg
                countLabel.Text <- sprintf "%d loan(s)" rows.Length
            else
                tableTitle.Text <- "Book collection"
                let rows = Library.search today searchBox.Text currentView state
                for entry in rows do
                    let person = entry.ActiveLoan |> Option.map (fun loan -> loan.Borrower) |> Option.defaultValue "—"
                    let due = entry.ActiveLoan |> Option.map (fun loan -> dateText loan.DueOn) |> Option.defaultValue "—"
                    let idx = g.Rows.Add([| box entry.Book.Id; box entry.Book.Title; box entry.Book.Author; box entry.Book.Genre; box person; box due; box (statusText entry.Status) |])
                    let row = g.Rows[idx]
                    row.Tag <- box entry.Book.Id
                    styleStatus row (statusText entry.Status) (statusColor entry.Status)
                countLabel.Text <- sprintf "%d book(s)" rows.Length
            match selected with
            | Some id ->
                g.Rows |> Seq.cast<DataGridViewRow> |> Seq.tryFind (fun r -> Object.Equals(r.Tag, box id))
                |> Option.iter (fun r -> g.CurrentCell <- r.Cells[0]; r.Selected <- true)
            | None -> ()
        finally g.ResumeLayout()
        alignCount ()
        updateActions ()

    let apply result message =
        match result with
        | Error error -> showError f error
        | Ok updated ->
            match JsonStorage.save updated with
            | Error error -> showError f error
            | Ok () ->
                state <- updated
                refresh ()
                status.Text <- message + "  •  Saved locally"

    let withBook action =
        match selectedId () |> Option.bind (fun id -> Map.tryFind id state.Books) with
        | Some book -> action book
        | None -> showError f "Select a book first."

    for view, b in nav do
        b.Click.Add(fun _ ->
            currentView <- view
            if searchBox.Text <> "" then searchBox.Clear() else refresh ())
    searchBox.TextChanged.Add(fun _ -> refresh ())
    g.SelectionChanged.Add(fun _ -> updateActions ())
    add.Click.Add(fun _ ->
        match Dialogs.bookDialog f None with
        | Some (name, author, genre) ->
            match Library.addBook name author genre state with
            | Error error -> showError f error
            | Ok updated ->
                currentView <- AllBooks
                searchBox.Clear()
                apply (Ok updated) "Book added"
        | None -> ())
    edit.Click.Add(fun _ -> withBook (fun book ->
        match Dialogs.bookDialog f (Some book) with
        | Some (name, author, genre) -> apply (Library.editBook book.Id name author genre state) "Book updated"
        | None -> ()))
    borrow.Click.Add(fun _ -> withBook (fun book ->
        match Dialogs.borrowDialog f book with
        | Some (name, date, due) -> apply (Library.borrowBook book.Id name date due DateTime.Today state) "Borrowing recorded"
        | None -> ()))
    returnBtn.Click.Add(fun _ -> withBook (fun book ->
        match Library.activeLoan book.Id state with
        | Some loan ->
            match Dialogs.returnDialog f book loan with
            | Some date -> apply (Library.returnBook book.Id date DateTime.Today state) "Return recorded"
            | None -> ()
        | None -> showError f "This book is not borrowed."))
    deleteBtn.Click.Add(fun _ -> withBook (fun book ->
        match Library.deleteBook book.Id state with
        | Error error -> showError f error
        | Ok updated ->
            let historyCount =
                state.Loans
                |> Map.toSeq
                |> Seq.filter (fun (_, loan) -> loan.BookId = book.Id)
                |> Seq.length
            let warning =
                if historyCount > 0 then
                    sprintf "Delete '%s' and its %d completed loan record(s)?\nThis cannot be undone in the app." book.Title historyCount
                else
                    sprintf "Delete '%s'?\nThis cannot be undone in the app." book.Title
            if MessageBox.Show(f, warning, "Delete book", MessageBoxButtons.YesNo,
                               MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.Yes then
                apply (Ok updated) "Book deleted"))
    folderBtn.Click.Add(fun _ ->
        try
            let folder = IO.Path.GetDirectoryName(JsonStorage.path)
            IO.Directory.CreateDirectory(folder) |> ignore
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(FileName = folder, UseShellExecute = true)) |> ignore
        with ex -> showError f ex.Message)
    let timer = new Timer(Interval = 60000)
    let mutable lastDay = DateTime.Today
    timer.Tick.Add(fun _ ->
        if lastDay <> DateTime.Today then
            lastDay <- DateTime.Today
            refresh ())
    f.FormClosed.Add(fun _ -> timer.Stop(); timer.Dispose())
    f.Shown.Add(fun _ -> refresh (); timer.Start())
    f
