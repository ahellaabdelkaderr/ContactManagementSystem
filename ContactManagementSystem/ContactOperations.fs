module ContactOperations

open Contact

let updateContact id updatedContact =
    match Map.tryFind id Contact.contacts with
    | Some _ ->
        Contact.contacts <-
            Map.add id updatedContact Contact.contacts
        Ok "Contact updated successfully."
    | None ->
        Error "Contact not found."

let deleteContact id =
    match Map.tryFind id Contact.contacts with
    | Some _ ->
        Contact.contacts <-
            Map.remove id Contact.contacts
        Ok "Contact deleted successfully."
    | None ->
        Error "Contact not found."