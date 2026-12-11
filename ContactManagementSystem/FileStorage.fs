module FileStorage

open System
open System.IO
open System.Text.Json
open Contact

let filePath = "contacts.json"

let saveContacts () : Result<unit, string> =
    try
        let rows: string[][] =
            Contact.contacts
            |> Map.toArray
            |> Array.map (fun (id, contact) ->
                [|
                    string id
                    contact.Name
                    contact.Phone
                    contact.Email
                |])

        let json = JsonSerializer.Serialize<string[][]>(rows)
        File.WriteAllText(filePath, json)

        Ok ()
    with
    | ex -> Error ex.Message


let loadContacts () : Result<unit, string> =
    try
        if File.Exists(filePath) then
            let json = File.ReadAllText(filePath)

            if String.IsNullOrWhiteSpace(json) then
                Contact.contacts <- Map.empty
            else
                let rows = JsonSerializer.Deserialize<string[][]>(json)

                if isNull rows then
                    Contact.contacts <- Map.empty
                else
                    Contact.contacts <-
                        rows
                        |> Array.choose (fun row ->
                            if isNull row || row.Length <> 4 ||
                               isNull row.[0] || isNull row.[1] ||
                               isNull row.[2] || isNull row.[3] then
                                None
                            else
                                match Int32.TryParse(row.[0]) with
                                | true, id ->
                                    Some (
                                        id,
                                        {
                                            Name = row.[1]
                                            Phone = row.[2]
                                            Email = row.[3]
                                        }
                                    )
                                | false, _ -> None)
                        |> Map.ofArray
        Ok ()
    with
    | ex -> Error ex.Message
