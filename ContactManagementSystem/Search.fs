module Search

open Contact
open System

let searchByName (searchName: string) : Map<int, Contact.Contact> =
    Contact.contacts
    |> Map.filter (fun _ (contact: Contact.Contact) ->
        contact.Name.Contains(searchName, StringComparison.OrdinalIgnoreCase))

let searchByPhone (searchPhone: string) : Map<int, Contact.Contact> =
    Contact.contacts
    |> Map.filter (fun _ (contact: Contact.Contact) ->
        contact.Phone.Contains(searchPhone))
