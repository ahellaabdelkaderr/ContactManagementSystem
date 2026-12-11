module ErrorHandling

open FileStorage

type ResultBuilder() =
    member _.Bind(result, next) =
        match result with
        | Ok value -> next value
        | Error error -> Error error

    member _.Return(value) =
        Ok value

    member _.ReturnFrom(result) =
        result

let result = ResultBuilder()

let saveContactsWithCE () =
    result {
        let! _ = FileStorage.saveContacts ()
        return "Contacts saved successfully!"
    }