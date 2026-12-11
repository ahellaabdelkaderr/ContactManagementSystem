module ContactUI

open System
open System.Drawing
open System.Windows.Forms
open Contact
open Search
open ContactOperations
open FileStorage
open AsyncOperations
open ErrorHandling

let private isLetterOrSpace (key: char) =
    Char.IsLetter(key) || Char.IsControl(key) || key = ' '

let private isDigit (key: char) =
    Char.IsDigit(key) || Char.IsControl(key)

let private styleButton (button: Button) (backColor: Color) (foreColor: Color) =
    button.BackColor <- backColor
    button.ForeColor <- foreColor
    button.FlatStyle <- FlatStyle.Flat
    button.FlatAppearance.BorderSize <- 0
    button.Font <- new Font("Aptos", 9.0f, FontStyle.Bold)
    button.Cursor <- Cursors.Hand

let private createLabel (text: string) (font: Font) (location: Point) (foreColor: Color) =
    let label = new Label()
    label.Text <- text
    label.Font <- font
    label.Location <- location
    label.ForeColor <- foreColor
    label.AutoSize <- true
    label

let private createTextBox (location: Point) (size: Size) =
    let textBox = new TextBox()
    textBox.Location <- location
    textBox.Size <- size
    textBox.Font <- new Font("Aptos", 11.0f)
    textBox.BorderStyle <- BorderStyle.FixedSingle
    textBox

let private getSelectedId (contactsList: ListBox) =
    if contactsList.SelectedIndex < 0 then
        None
    else
        let selectedText = contactsList.SelectedItem.ToString()
        match Int32.TryParse(selectedText.Split([| '-' |]).[0].Trim()) with
        | true, id -> Some id
        | false, _ -> None
let private clearFields
    (nameTextBox: TextBox)
    (phoneTextBox: TextBox)
    (emailTextBox: TextBox) =

    nameTextBox.Clear()
    phoneTextBox.Clear()
    emailTextBox.Clear()

let createMainForm () =
    let accentColor = Color.FromArgb(35, 35, 35)
    let lightColor = Color.FromArgb(235, 235, 235)
    let textColor = Color.Black
    let mutedColor = Color.FromArgb(100, 100, 100)
    let whiteColor = Color.White

    let form = new Form()
    form.Text <- "Contact Management System"
    form.Size <- new Size(1200, 760)
    form.StartPosition <- FormStartPosition.CenterScreen
    form.BackColor <- whiteColor
    form.Font <- new Font("Segoe UI", 10.0f)
    form.MinimumSize <- new Size(1000, 700)

    let mainPanel = new Panel(Dock = DockStyle.Fill, BackColor = whiteColor, Padding = new Padding(20))
    form.Controls.Add(mainPanel)

    mainPanel.Controls.Add(createLabel "Contacts" (new Font("Aptos Display", 24.0f, FontStyle.Bold)) (new Point(30, 25)) textColor)

    let detailsPanel = new Panel(Location = new Point(30, 125), Size = new Size(380, 550), BackColor = whiteColor, BorderStyle = BorderStyle.FixedSingle)
    mainPanel.Controls.Add(detailsPanel)
    detailsPanel.Controls.Add(createLabel "Contact Details" (new Font("Aptos Display", 16.0f, FontStyle.Bold)) (new Point(22, 22)) textColor)
    detailsPanel.Controls.Add(createLabel "Enter the contact information below." (new Font("Segoe UI", 10.0f)) (new Point(24, 57)) mutedColor)

    let nameLabel = createLabel "Full Name" (new Font("Segoe UI", 10.0f)) (new Point(24, 105)) textColor
    let nameTextBox = createTextBox (new Point(24, 132)) (new Size(320, 32))
    let phoneLabel = createLabel "Phone Number" (new Font("Segoe UI", 10.0f)) (new Point(24, 190)) textColor
    let phoneTextBox = createTextBox (new Point(24, 217)) (new Size(320, 32))
    let emailLabel = createLabel "Email Address" (new Font("Segoe UI", 10.0f)) (new Point(24, 275)) textColor
    let emailTextBox = createTextBox (new Point(24, 302)) (new Size(320, 32))

    [ nameLabel :> Control; nameTextBox; phoneLabel; phoneTextBox; emailLabel; emailTextBox ]
    |> List.iter detailsPanel.Controls.Add

    let addButton = new Button(Text = "Add Contact", Location = new Point(24, 380), Size = new Size(150, 40))
    styleButton addButton accentColor whiteColor
    let updateButton = new Button(Text = "Update", Location = new Point(190, 380), Size = new Size(154, 40))
    styleButton updateButton lightColor textColor
    let deleteButton = new Button(Text = "Delete Contact", Location = new Point(24, 440), Size = new Size(320, 40))
    styleButton deleteButton (Color.FromArgb(250, 235, 238)) (Color.FromArgb(180, 55, 75))
    [ addButton :> Control; updateButton; deleteButton ] |> List.iter detailsPanel.Controls.Add

    let contactsPanel = new Panel(Location = new Point(430, 125), Size = new Size(700, 550), BackColor = whiteColor, BorderStyle = BorderStyle.FixedSingle)
    mainPanel.Controls.Add(contactsPanel)
    contactsPanel.Controls.Add(createLabel "Your Contacts" (new Font("Aptos", 16.0f, FontStyle.Bold)) (new Point(22, 22)) textColor)
    contactsPanel.Controls.Add(createLabel "Search and manage your saved contacts." (new Font("Segoe UI", 10.0f)) (new Point(24, 57)) mutedColor)

    let searchNameLabel = createLabel "Name" (new Font("Segoe UI", 10.0f)) (new Point(24, 105)) textColor
    let searchNameTextBox = new TextBox(Location = new Point(24, 132), Size = new Size(200, 30))
    let searchNameButton = new Button(Text = "Search Name", Location = new Point(235, 130), Size = new Size(125, 32))
    styleButton searchNameButton accentColor whiteColor

    let searchPhoneLabel = createLabel "Phone Number" (new Font("Segoe UI", 10.0f)) (new Point(380, 105)) textColor
    let searchPhoneTextBox = new TextBox(Location = new Point(380, 132), Size = new Size(175, 30))
    let searchPhoneButton = new Button(Text = "Search Phone", Location = new Point(565, 130), Size = new Size(110, 32))
    styleButton searchPhoneButton lightColor textColor

    [ searchNameLabel :> Control; searchNameTextBox; searchNameButton; searchPhoneLabel; searchPhoneTextBox; searchPhoneButton ]
    |> List.iter contactsPanel.Controls.Add

    contactsPanel.Controls.Add(createLabel "Saved Contacts" (new Font("Aptos", 12.0f, FontStyle.Bold)) (new Point(24, 195)) textColor)
    let contactsList = new ListBox()
    contactsList.Location <- new Point(24, 230)
    contactsList.Size <- new Size(650, 290)
    contactsList.Font <- new Font("Aptos", 10.0f)
    contactsList.BackColor <- whiteColor
    contactsList.ForeColor <- textColor
    contactsList.BorderStyle <- BorderStyle.FixedSingle
    contactsList.IntegralHeight <- false
    contactsPanel.Controls.Add(contactsList)

    nameTextBox.KeyPress.Add(fun event -> if not (isLetterOrSpace event.KeyChar) then event.Handled <- true)
    phoneTextBox.KeyPress.Add(fun event -> if not (isDigit event.KeyChar) then event.Handled <- true)
    searchNameTextBox.KeyPress.Add(fun event -> if not (isLetterOrSpace event.KeyChar) then event.Handled <- true)
    searchPhoneTextBox.KeyPress.Add(fun event -> if not (isDigit event.KeyChar) then event.Handled <- true)

    let displayContacts (items: Map<int, Contact.Contact>) =
        contactsList.Items.Clear()
        items |> Map.iter (fun id contact ->
            contactsList.Items.Add(sprintf "%d - %s | %s | %s" id contact.Name contact.Phone contact.Email) |> ignore)

    displayContacts Contact.contacts

    addButton.Click.Add(fun _ ->
        let name = nameTextBox.Text.Trim()
        let phone = phoneTextBox.Text.Trim()
        let email = emailTextBox.Text.Trim()
        if name = "" || phone = "" || email = "" then
            MessageBox.Show("Please fill in all fields.") |> ignore
        else
            let newId = if Map.isEmpty contacts then 1 else (contacts |> Map.toSeq |> Seq.map fst |> Seq.max) + 1
            let newContact = { Name = name; Phone = phone; Email = email }
            let previousContacts = contacts
            contacts <- Map.add newId newContact contacts
            addButton.Enabled <- false
            Async.StartImmediate(async {
                let! saveResult = saveContactsAsync () |> Async.AwaitTask
                let ceOutcome =
                    result {
                        let! _ = saveResult
                        return "Contact added successfully!"
                    }

                match ceOutcome with
                | Ok message ->
                    displayContacts contacts
                    clearFields nameTextBox phoneTextBox emailTextBox
                    MessageBox.Show(message) |> ignore
                | Error error ->
                    contacts <- previousContacts
                    displayContacts contacts
                    MessageBox.Show("Failed to save contact: " + error) |> ignore
                addButton.Enabled <- true
            }))

    searchNameButton.Click.Add(fun _ ->
        let searchName = searchNameTextBox.Text.Trim()
        if searchName = "" then
            MessageBox.Show("Please enter a name to search.") |> ignore
        else
            displayContacts (searchByName searchName))

    searchPhoneButton.Click.Add(fun _ ->
        let searchPhone = searchPhoneTextBox.Text.Trim()
        if searchPhone = "" then
            MessageBox.Show("Please enter a phone number to search.") |> ignore
        else
            displayContacts (searchByPhone searchPhone))

    contactsList.SelectedIndexChanged.Add(fun _ ->
        match getSelectedId contactsList with
        | Some selectedId ->
            match Map.tryFind selectedId contacts with
            | Some contact ->
                nameTextBox.Text <- contact.Name
                phoneTextBox.Text <- contact.Phone
                emailTextBox.Text <- contact.Email
            | None -> ()
        | None -> ())

    updateButton.Click.Add(fun _ ->
        match getSelectedId contactsList with
        | None -> MessageBox.Show("Please select a contact first.") |> ignore
        | Some selectedId ->
            let name = nameTextBox.Text.Trim()
            let phone = phoneTextBox.Text.Trim()
            let email = emailTextBox.Text.Trim()
            if name = "" || phone = "" || email = "" then
                MessageBox.Show("Please fill in all fields.") |> ignore
            else
                let updatedContact = { Name = name; Phone = phone; Email = email }
                let previousContacts = contacts
                match updateContact selectedId updatedContact with
                | Error error -> MessageBox.Show(error) |> ignore
                | Ok message ->
                    updateButton.Enabled <- false
                    Async.StartImmediate(async {
                        let! saveResult = saveContactsAsync () |> Async.AwaitTask
                        match saveResult with
                        | Ok () ->
                            displayContacts contacts
                            clearFields nameTextBox phoneTextBox emailTextBox
                            MessageBox.Show(message) |> ignore
                        | Error error ->
                            contacts <- previousContacts
                            displayContacts contacts
                            MessageBox.Show("Failed to save changes: " + error) |> ignore
                        updateButton.Enabled <- true
                    }))

    deleteButton.Click.Add(fun _ ->
        match getSelectedId contactsList with
        | None -> MessageBox.Show("Please select a contact to delete.") |> ignore
        | Some selectedId ->
            let confirmation = MessageBox.Show("Are you sure you want to delete this contact?", "Confirm Delete", MessageBoxButtons.YesNo)
            if confirmation = DialogResult.Yes then
                let previousContacts = contacts
                match deleteContact selectedId with
                | Error error -> MessageBox.Show(error) |> ignore
                | Ok message ->
                    contacts <- contacts |> Map.toList |> List.map snd |> List.mapi (fun index contact -> (index + 1, contact)) |> Map.ofList
                    deleteButton.Enabled <- false
                    Async.StartImmediate(async {
                        let! saveResult = saveContactsAsync () |> Async.AwaitTask
                        match saveResult with
                        | Ok () ->
                            displayContacts contacts
                            clearFields nameTextBox phoneTextBox emailTextBox
                            MessageBox.Show(message) |> ignore
                        | Error error ->
                            contacts <- previousContacts
                            displayContacts contacts
                            MessageBox.Show("Failed to delete contact: " + error) |> ignore
                        deleteButton.Enabled <- true
                    }))

    form