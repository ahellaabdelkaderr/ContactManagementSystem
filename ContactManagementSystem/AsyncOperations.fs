module AsyncOperations

open System.IO
open System.Threading.Tasks
open FileStorage
open Contact

let saveContactsAsync () : Task<Result<unit, string>> =
    task {
        try
            let rows =
                Contact.contacts
                |> Map.toArray
                |> Array.map (fun (id, contact) ->
                    [|
                        string id
                        contact.Name
                        contact.Phone
                        contact.Email
                    |])

            let json = System.Text.Json.JsonSerializer.Serialize<string[][]>(rows)

            do! File.WriteAllTextAsync(filePath, json)

            return Ok ()
        with
        | ex -> return Error ex.Message
    }