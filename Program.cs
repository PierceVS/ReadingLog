using Spectre.Console;
using ReadingLog;


ManageBooks manageBooks = new();
BookStorage bookStorage = new();

AnsiConsole.Clear();


var panel = new Panel("Reading Log")
.Border(BoxBorder.Heavy);



manageBooks.Books = bookStorage.Load();

while (true)
{
  AnsiConsole.Clear();
  AnsiConsole.Write(panel);
  var choice = AnsiConsole.Prompt(
      new SelectionPrompt<string>()
      .Title("What would you like to do?")
      .AddChoices("Add a Book", "List Books", "Remove a Book", "Edit a Book", "Quit")
      );
  //AnsiConsole.MarkupLine($"You selected: [{ColorPalete.green}]{choice}[/]");



  switch (choice)
  {

    case "Add a Book":
      manageBooks.AddBook();
      bookStorage.Save(manageBooks.Books);
      break;
    case "List Books":
      manageBooks.ListBooks();
      Console.ReadKey();
      break;

    case "Remove a Book":
      manageBooks.RemoveBook();
      bookStorage.Save(manageBooks.Books);
      break;

    case "Edit a Book":
      manageBooks.EditBook();
      bookStorage.Save(manageBooks.Books);
      break;

    case "Quit":
      bookStorage.Save(manageBooks.Books);
      return;

  }
}
