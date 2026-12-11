module Contact

type Contact = {
    Name: string
    Phone: string
    Email: string
}

let mutable contacts: Map<int, Contact> = Map.empty