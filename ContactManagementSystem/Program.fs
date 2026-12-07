open System
open System.Windows.Forms
open System.Drawing
open System.IO
open System.Text.Json
open System.Threading.Tasks


let isLetterOrSpace (key: char) =
    Char.IsLetter(key) || Char.IsControl(key) || key = ' '


let isDigit (key: char) =
    Char.IsDigit(key) || Char.IsControl(key)

type Contact =
    {
        Name: string
        Phone: string
        Email: string
    }

let mutable contacts: Map<int, Contact> = Map.empty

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

let filePath = "contacts.json"

let saveContacts () : Result<unit, string> =
    try
        let rows: string[][] =
            contacts
            |> Map.toArray
            |> Array.map (fun (id, contact) ->
                [| string id; contact.Name; contact.Phone; contact.Email |])

        let json = JsonSerializer.Serialize<string[][]>(rows)
        File.WriteAllText(filePath, json)

        Ok ()
    with
    | ex -> Error ex.Message

let saveContactsWithCE () =
    result {
        let! _ = saveContacts ()
        return "Contacts saved successfully!"
    }

let testResultCE () =
    match saveContactsWithCE () with
    | Ok message -> printfn "%s" message
    | Error error -> printfn "Error: %s" error

let saveContactsAsync () : Task<Result<unit, string>> =
    task {
        try
            let rows: string[][] =
                contacts
                |> Map.toArray
                |> Array.map (fun (id, contact) ->
                    [| string id; contact.Name; contact.Phone; contact.Email |])

            let json = JsonSerializer.Serialize<string[][]>(rows)

            do! File.WriteAllTextAsync(filePath, json)

            return Ok ()

        with
        | ex -> return Error ex.Message
    }

let loadContacts () =
    if File.Exists(filePath) then
        let json = File.ReadAllText(filePath)
        let rows = JsonSerializer.Deserialize<string[][]>(json)

        if not (isNull rows) then
            contacts <-
                rows
                |> Array.choose (fun row ->
                    if isNull row || row.Length <> 4 then
                        None
                    else
                        match Int32.TryParse(row.[0]) with
                        | true, id ->
                            Some(
                                id,
                                {
                                    Name = row.[1]
                                    Phone = row.[2]
                                    Email = row.[3]
                                }
                            )
                        | false, _ -> None
                )
                |> Map.ofArray

[<EntryPoint>]
let main argv =

    
    let form = new Form()
    loadContacts ()
    form.Text <- "Contact Management System"
    form.Size <- new Size(1200, 760)
    form.StartPosition <- FormStartPosition.CenterScreen
    form.BackColor <- Color.White
    form.Font <- new Font("Segoe UI", 10.0f)
    form.MinimumSize <- new Size(1000, 700)

    
    let accentColor = Color.FromArgb(35, 35, 35)
    let lightColor = Color.FromArgb(235, 235, 235)
    let backgroundColor = Color.White
    let textColor = Color.Black
    let mutedColor = Color.FromArgb(100, 100, 100)
    let whiteColor = Color.White

    
    let mainPanel = new Panel()
    mainPanel.Dock <- DockStyle.Fill
    mainPanel.BackColor <- backgroundColor
    mainPanel.Padding <- new Padding(20)

    form.Controls.Add(mainPanel)

    
    let pageTitle = new Label()
    pageTitle.Text <- "Contacts"
    pageTitle.Font <- new Font("Aptos Display", 24.0f, FontStyle.Bold)
    pageTitle.ForeColor <- textColor
    pageTitle.Location <- new Point(30, 25)
    pageTitle.AutoSize <- true

    mainPanel.Controls.Add(pageTitle)

    
    let detailsPanel = new Panel()
    detailsPanel.Location <- new Point(30, 125)
    detailsPanel.Size <- new Size(380, 550)
    detailsPanel.BackColor <- whiteColor
    detailsPanel.BorderStyle <- BorderStyle.FixedSingle

    mainPanel.Controls.Add(detailsPanel)

    let detailsTitle = new Label()
    detailsTitle.Text <- "Contact Details"
    detailsTitle.Font <- new Font("Aptos Display", 16.0f, FontStyle.Bold)
    detailsTitle.ForeColor <- textColor
    detailsTitle.Location <- new Point(22, 22)
    detailsTitle.AutoSize <- true

    let detailsSubtitle = new Label()
    detailsSubtitle.Text <- "Enter the contact information below."
    detailsSubtitle.ForeColor <- mutedColor
    detailsSubtitle.Location <- new Point(24, 57)
    detailsSubtitle.AutoSize <- true

    detailsPanel.Controls.Add(detailsTitle)
    detailsPanel.Controls.Add(detailsSubtitle)

    
    let nameLabel = new Label()
    nameLabel.Text <- "Full Name"
    nameLabel.Location <- new Point(24, 105)
    nameLabel.ForeColor <- textColor
    nameLabel.AutoSize <- true

    let nameTextBox = new TextBox()
    nameTextBox.Location <- new Point(24, 132)
    nameTextBox.Size <- new Size(320, 32)
    nameTextBox.Font <- new Font("Aptos", 11.0f)
    nameTextBox.BorderStyle <- BorderStyle.FixedSingle

    
    let phoneLabel = new Label()
    phoneLabel.Text <- "Phone Number"
    phoneLabel.Location <- new Point(24, 190)
    phoneLabel.ForeColor <- textColor
    phoneLabel.AutoSize <- true

    let phoneTextBox = new TextBox()
    phoneTextBox.Location <- new Point(24, 217)
    phoneTextBox.Size <- new Size(320, 32)
    phoneTextBox.Font <- new Font("Aptos", 11.0f)
    phoneTextBox.BorderStyle <- BorderStyle.FixedSingle

    
    let emailLabel = new Label()
    emailLabel.Text <- "Email Address"
    emailLabel.Location <- new Point(24, 275)
    emailLabel.ForeColor <- textColor
    emailLabel.AutoSize <- true

    let emailTextBox = new TextBox()
    emailTextBox.Location <- new Point(24, 302)
    emailTextBox.Size <- new Size(320, 32)
    emailTextBox.Font <- new Font("Aptos", 11.0f)
    emailTextBox.BorderStyle <- BorderStyle.FixedSingle

    detailsPanel.Controls.Add(nameLabel)
    detailsPanel.Controls.Add(nameTextBox)
    detailsPanel.Controls.Add(phoneLabel)
    detailsPanel.Controls.Add(phoneTextBox)
    detailsPanel.Controls.Add(emailLabel)
    detailsPanel.Controls.Add(emailTextBox)



    
    let styleButton (button: Button) (backColor: Color) (foreColor: Color) =
        button.BackColor <- backColor
        button.ForeColor <- foreColor
        button.FlatStyle <- FlatStyle.Flat
        button.FlatAppearance.BorderSize <- 0
        button.Font <- new Font("Aptos", 9.0f, FontStyle.Bold)
        button.Cursor <- Cursors.Hand

    
    let addButton = new Button()
    addButton.Text <- "Add Contact"
    addButton.Location <- new Point(24, 380)
    addButton.Size <- new Size(150, 40)
    styleButton addButton accentColor whiteColor

    
    let updateButton = new Button()
    updateButton.Text <- "Update"
    updateButton.Location <- new Point(190, 380)
    updateButton.Size <- new Size(154, 40)
    styleButton updateButton lightColor textColor

    
    let deleteButton = new Button()
    deleteButton.Text <- "Delete Contact"
    deleteButton.Location <- new Point(24, 440)
    deleteButton.Size <- new Size(320, 40)
    styleButton deleteButton
        (Color.FromArgb(250, 235, 238))
        (Color.FromArgb(180, 55, 75))

    detailsPanel.Controls.Add(addButton)
    detailsPanel.Controls.Add(updateButton)
    detailsPanel.Controls.Add(deleteButton)

    
    let contactsPanel = new Panel()
    contactsPanel.Location <- new Point(430, 125)
    contactsPanel.Size <- new Size(700, 550)
    contactsPanel.BackColor <- whiteColor
    contactsPanel.BorderStyle <- BorderStyle.FixedSingle

    mainPanel.Controls.Add(contactsPanel)

    let contactsTitle = new Label()
    contactsTitle.Text <- "Your Contacts"
    contactsTitle.Font <- new Font("Aptos", 16.0f, FontStyle.Bold)
    contactsTitle.ForeColor <- textColor
    contactsTitle.Location <- new Point(22, 22)
    contactsTitle.AutoSize <- true

    let contactsSubtitle = new Label()
    contactsSubtitle.Text <- "Search and manage your saved contacts."
    contactsSubtitle.ForeColor <- mutedColor
    contactsSubtitle.Location <- new Point(24, 57)
    contactsSubtitle.AutoSize <- true

    contactsPanel.Controls.Add(contactsTitle)
    contactsPanel.Controls.Add(contactsSubtitle)

    
    let searchNameLabel = new Label()
    searchNameLabel.Text <- "Name"
    searchNameLabel.Location <- new Point(24, 105)
    searchNameLabel.AutoSize <- true
    searchNameLabel.ForeColor <- textColor

    let searchNameTextBox = new TextBox()
    searchNameTextBox.Location <- new Point(24, 132)
    searchNameTextBox.Size <- new Size(200, 30)

    let searchNameButton = new Button()
    searchNameButton.Text <- "Search Name"
    searchNameButton.Location <- new Point(235, 130)
    searchNameButton.Size <- new Size(125, 32)
    styleButton searchNameButton accentColor whiteColor

   


    
    let searchPhoneLabel = new Label()
    searchPhoneLabel.Text <- "Phone Number"
    searchPhoneLabel.Location <- new Point(380, 105)
    searchPhoneLabel.AutoSize <- true
    searchPhoneLabel.ForeColor <- textColor

    let searchPhoneTextBox = new TextBox()
    searchPhoneTextBox.Location <- new Point(380, 132)
    searchPhoneTextBox.Size <- new Size(175, 30)

    let searchPhoneButton = new Button()
    searchPhoneButton.Text <- "Search Phone"
    searchPhoneButton.Location <- new Point(565, 130)
    searchPhoneButton.Size <- new Size(110, 32)
    styleButton searchPhoneButton lightColor textColor

    contactsPanel.Controls.Add(searchNameLabel)
    contactsPanel.Controls.Add(searchNameTextBox)
    contactsPanel.Controls.Add(searchNameButton)
    contactsPanel.Controls.Add(searchPhoneLabel)
    contactsPanel.Controls.Add(searchPhoneTextBox)
    contactsPanel.Controls.Add(searchPhoneButton)

    
    let listLabel = new Label()
    listLabel.Text <- "Saved Contacts"
    listLabel.Font <- new Font("Aptos", 12.0f, FontStyle.Bold)
    listLabel.ForeColor <- textColor
    listLabel.Location <- new Point(24, 195)
    listLabel.AutoSize <- true

    let contactsList = new ListBox()
    contactsList.Location <- new Point(24, 230)
    contactsList.Size <- new Size(650, 290)
    contactsList.Font <- new Font("Aptos", 10.0f)
    contactsList.BackColor <- Color.White
    contactsList.ForeColor <- textColor
    contactsList.BorderStyle <- BorderStyle.FixedSingle
    contactsList.IntegralHeight <- false

    contactsPanel.Controls.Add(listLabel)
    contactsPanel.Controls.Add(contactsList)

     
    nameTextBox.KeyPress.Add(fun e ->
        if not (isLetterOrSpace e.KeyChar) then
            e.Handled <- true
    )

    
    phoneTextBox.KeyPress.Add(fun e ->
        if not (isDigit e.KeyChar) then
            e.Handled <- true
    )

    
    searchNameTextBox.KeyPress.Add(fun e ->
        if not (isLetterOrSpace e.KeyChar) then
            e.Handled <- true
    )
    
    
    searchPhoneTextBox.KeyPress.Add(fun e ->
        if not (isDigit e.KeyChar) then
            e.Handled <- true
    )

    
    let displayContacts (items: Map<int, Contact>) =
        contactsList.Items.Clear()


        items
        |> Map.iter (fun id contact ->
            contactsList.Items.Add(
                sprintf "%d - %s | %s | %s"
                    id contact.Name contact.Phone contact.Email
            ) |> ignore
        )
    displayContacts contacts

    
    addButton.Click.Add(fun _ ->
        let name = nameTextBox.Text.Trim()
        let phone = phoneTextBox.Text.Trim()
        let email = emailTextBox.Text.Trim()

        if name = "" || phone = "" || email = "" then
            MessageBox.Show("Please fill in all fields.") |> ignore
        else
            let newContact =
                {
                    Name = name
                    Phone = phone
                    Email = email
                }

            let newId =
                if Map.isEmpty contacts then 1
                else (contacts |> Map.toSeq |> Seq.map fst |> Seq.max) + 1

            let previousContacts = contacts
            contacts <- Map.add newId newContact contacts

            addButton.Enabled <- false

            Async.StartImmediate(
                async {
                    let! saveOutcome =
                        saveContactsAsync() |> Async.AwaitTask

                    let ceOutcome =
                        result {
                            let! _ = saveOutcome
                            return "Contact added successfully!"
                        }

                    match ceOutcome with
                    | Ok message ->
                        displayContacts contacts

                        nameTextBox.Clear()
                        phoneTextBox.Clear()
                        emailTextBox.Clear()

                        MessageBox.Show(message) |> ignore

                    | Error message ->
                        contacts <- previousContacts
                        displayContacts contacts

                        MessageBox.Show(
                            "Failed to save contact: " + message
                        ) |> ignore

                    addButton.Enabled <- true
                }
            )
    )

    
    searchNameButton.Click.Add(fun _ ->
        let searchName = searchNameTextBox.Text.Trim().ToLower()

        if searchName = "" then
            MessageBox.Show("Please enter a name to search.") |> ignore
        else
            let results =
                contacts
                |> Map.filter (fun id contact ->
                    contact.Name.ToLower().Contains(searchName)
                )

            displayContacts results
    )

    
    searchPhoneButton.Click.Add(fun _ ->
        let searchPhone = searchPhoneTextBox.Text.Trim()

        if searchPhone = "" then
            MessageBox.Show("Please enter a phone number to search.") |> ignore
        else
            let results =
                contacts
                |> Map.filter (fun id contact ->
                    contact.Phone.Contains(searchPhone)
                )

            displayContacts results
    )

     
    contactsList.SelectedIndexChanged.Add(fun _ ->
        if contactsList.SelectedIndex >= 0 then
            let selectedText = contactsList.SelectedItem.ToString()
            let selectedId = selectedText.Split([|'-'|]).[0].Trim() |> int

            match Map.tryFind selectedId contacts with
            | Some contact ->
                nameTextBox.Text <- contact.Name
                phoneTextBox.Text <- contact.Phone
                emailTextBox.Text <- contact.Email
            | None -> ()
    )

    
    updateButton.Click.Add(fun _ ->
        if contactsList.SelectedIndex < 0 then
            MessageBox.Show("Please select a contact first.") |> ignore

        elif nameTextBox.Text.Trim() = "" ||
             phoneTextBox.Text.Trim() = "" ||
             emailTextBox.Text.Trim() = "" then

            MessageBox.Show("Please fill in all fields.") |> ignore

        else
            let selectedText = contactsList.SelectedItem.ToString()
            let selectedId = selectedText.Split([|'-'|]).[0].Trim() |> int

            let updatedContact =
                {
                    Name = nameTextBox.Text.Trim()
                    Phone = phoneTextBox.Text.Trim()
                    Email = emailTextBox.Text.Trim()
                }

            let previousContacts = contacts
            contacts <- Map.add selectedId updatedContact contacts

            updateButton.Enabled <- false

            Async.StartImmediate(
                async {
                    let! result = saveContactsAsync() |> Async.AwaitTask

                    match result with
                    | Ok () ->
                        displayContacts contacts
                        nameTextBox.Clear()
                        phoneTextBox.Clear()
                        emailTextBox.Clear()

                        MessageBox.Show("Contact updated successfully!") |> ignore

                    | Error message ->
                        contacts <- previousContacts
                        displayContacts contacts

                        MessageBox.Show("Failed to save changes: " + message) |> ignore

                    updateButton.Enabled <- true
                }
            )
    )

    
    
    deleteButton.Click.Add(fun _ ->
        if contactsList.SelectedIndex < 0 then
            MessageBox.Show("Please select a contact to delete.") |> ignore

        else
            let selectedText = contactsList.SelectedItem.ToString()
            let selectedId = selectedText.Split([|'-'|]).[0].Trim() |> int

            let confirmation =
                MessageBox.Show(
                    "Are you sure you want to delete this contact?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo
                )

            if confirmation = DialogResult.Yes then

                let previousContacts = contacts

                contacts <- Map.remove selectedId contacts

                contacts <-
                    contacts
                    |> Map.toList
                    |> List.map snd
                    |> List.mapi (fun index contact -> (index + 1, contact))
                    |> Map.ofList

                deleteButton.Enabled <- false

                Async.StartImmediate(
                    async {
                        let! result = saveContactsAsync() |> Async.AwaitTask

                        match result with
                        | Ok () ->
                            displayContacts contacts
                            nameTextBox.Clear()
                            phoneTextBox.Clear()
                            emailTextBox.Clear()

                            MessageBox.Show("Contact deleted successfully!") |> ignore

                        | Error message ->
                            contacts <- previousContacts
                            displayContacts contacts

                            MessageBox.Show("Failed to delete contact: " + message) |> ignore

                        deleteButton.Enabled <- true
                    }
                )
    )
    
    Application.Run(form)
    0