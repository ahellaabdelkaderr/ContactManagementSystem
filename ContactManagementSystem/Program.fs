open System.Windows.Forms
open ContactUI
open FileStorage

[<EntryPoint>]
let main _ =
    match loadContacts () with
    | Ok () -> ()
    | Error error ->
        MessageBox.Show("Error loading contacts: " + error) |> ignore

    Application.Run(createMainForm ())
    0