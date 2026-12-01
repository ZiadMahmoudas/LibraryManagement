module LibraryManagement.Theme

open System.Drawing
open System.Windows.Forms

let color hex = ColorTranslator.FromHtml(hex)
let navy = color "#14263A"
let navyActive = color "#26435B"
let mutedLight = color "#A5B8CA"
let canvas = color "#F1F5F6"
let white = Color.White
let ink = color "#172B3C"
let muted = color "#607485"
let line = color "#E2E9ED"
let teal = color "#087F79"
let green = color "#16734B"
let amber = color "#A76212"
let red = color "#BA4353"

let font (size: float32) (style: FontStyle) = new Font("Segoe UI", size, style)
let label text size fg bold =
    new Label(Text = text, Font = font size (if bold then FontStyle.Bold else FontStyle.Regular),
              ForeColor = fg, AutoSize = true, BackColor = Color.Transparent)

let button text bg fg =
    let b = new Button(Text = text, BackColor = bg, ForeColor = fg,
                       Font = font 10.0f FontStyle.Bold, FlatStyle = FlatStyle.Flat,
                       Cursor = Cursors.Hand, UseVisualStyleBackColor = false,
                       Height = 38, Width = 118, Margin = Padding(4, 0, 4, 0))
    b.FlatAppearance.BorderSize <- 0
    b.FlatAppearance.MouseOverBackColor <- ControlPaint.Light(bg, 0.13f)
    b

let secondary text =
    let b = button text white ink
    b.FlatAppearance.BorderSize <- 1
    b.FlatAppearance.BorderColor <- line
    b

let panel bg = new Panel(BackColor = bg, Margin = Padding(0))

let grid () =
    let g = new DataGridView(Dock = DockStyle.Fill, BackgroundColor = white,
                             BorderStyle = BorderStyle.None, AllowUserToAddRows = false,
                             AllowUserToDeleteRows = false, AllowUserToResizeRows = false,
                             ReadOnly = true, MultiSelect = false, RowHeadersVisible = false,
                             SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                             AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                             ColumnHeadersHeight = 44, RowTemplate = new DataGridViewRow(Height = 43),
                             EnableHeadersVisualStyles = false, CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                             ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                             GridColor = line)
    g.ColumnHeadersDefaultCellStyle.BackColor <- color "#F5F8F9"
    g.ColumnHeadersDefaultCellStyle.ForeColor <- muted
    g.ColumnHeadersDefaultCellStyle.Font <- font 9.0f FontStyle.Bold
    g.ColumnHeadersDefaultCellStyle.Padding <- Padding(8, 0, 4, 0)
    g.DefaultCellStyle.Font <- font 10.0f FontStyle.Regular
    g.DefaultCellStyle.ForeColor <- ink
    g.DefaultCellStyle.BackColor <- white
    g.DefaultCellStyle.Padding <- Padding(8, 0, 4, 0)
    g.DefaultCellStyle.SelectionBackColor <- color "#DCEFED"
    g.DefaultCellStyle.SelectionForeColor <- ink
    g.AlternatingRowsDefaultCellStyle.BackColor <- color "#FBFCFD"
    g

let addColumn (g: DataGridView) key title weight =
    let c = new DataGridViewTextBoxColumn(Name = key, HeaderText = title, FillWeight = weight,
                                         SortMode = DataGridViewColumnSortMode.NotSortable)
    g.Columns.Add(c) |> ignore

let showError (owner: IWin32Window) message =
    MessageBox.Show(owner, message, "Library desk", MessageBoxButtons.OK, MessageBoxIcon.Warning) |> ignore

let confirm (owner: IWin32Window) title message =
    MessageBox.Show(owner, message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes
