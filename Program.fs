module LibraryManagement.Program

open System
open System.Threading
open System.Windows.Forms

[<EntryPoint; STAThread>]
let main _ =
    Application.SetHighDpiMode(HighDpiMode.SystemAware) |> ignore
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault(false)
    // Prevent two instances on the same Windows session from overwriting local data.
    use mutex = new Mutex(false, @"Local\LibraryManagement.RecordMap.v1")
    let acquired =
        try mutex.WaitOne(0)
        with :? AbandonedMutexException -> true
    if not acquired then
        MessageBox.Show("Library Desk is already open.", "Library Desk", MessageBoxButtons.OK, MessageBoxIcon.Information) |> ignore
        0
    else
        try
            match JsonStorage.load () with
            | Error message ->
                MessageBox.Show(message, "Data error", MessageBoxButtons.OK, MessageBoxIcon.Error) |> ignore
                1
            | Ok state ->
                use form = MainForm.create state
                Application.Run(form)
                0
        finally mutex.ReleaseMutex()
