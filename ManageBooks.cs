using Spectre.Console;

namespace ReadingLog;

public class ManageBooks
{

  public List<BookEntry> Books = [];

  public void AddBook()
  {
    BookEntry book = new(
  AnsiConsole.Ask<string>($"Enter book [{ColorPalete.green}]title[/]"),
  AnsiConsole.Ask<string>($"Enter book [{ColorPalete.green}]author[/]")
  );

    Books.Add(book);
  }



  public void ListBooks()
  {
    var table = new Table();

    table.AddColumn("Title");
    table.AddColumn("Author");
    table.AddColumn("Status");

    foreach (BookEntry book in Books)
    {
      table.AddRow(Markup.Escape(book.Title ?? ""), Markup.Escape(book.Author ?? ""), Markup.Escape(book.Status ?? "Unread"));
    }

    AnsiConsole.Write(table);

  }

  static string FormatBookChoice(BookEntry input)
  {
    string ouput = $"{Markup.Escape(input.Title ?? "")} - {Markup.Escape(input.Author ?? "")}";
    return ouput;
  }



  public void RemoveBook()
  {

    if (Books.Count == 0) return;



    var prompt = new SelectionPrompt<string>()
      .Title("Which book would you like to remove?");

    foreach (var book in Books)
    {
      prompt.AddChoice(FormatBookChoice(book));
    }

    string target = AnsiConsole.Prompt(prompt);



    foreach (BookEntry book in Books)
    {
      if (target == FormatBookChoice(book))
      {
        Books.Remove(book);
        break;
      }
    }

  }

  public void EditBook()
  {

    if (Books.Count == 0) return;


    var prompt = new SelectionPrompt<string>()
       .Title("Which book would you like to edit?");

    foreach (var book in Books)
    {
      prompt.AddChoice(FormatBookChoice(book));
    }

    string target = AnsiConsole.Prompt(prompt);


    foreach (BookEntry book in Books)
    {

      if (target == FormatBookChoice(book))
      {

        var field = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
            .Title("Which field would you like to edit?")
            .AddChoices("Title", "Author", "Status"));

        switch (field)
        {
          case "Author":
            book.Author = AnsiConsole.Ask<string>($"Enter book [{ColorPalete.green}]author[/]");
            break;

          case "Title":
            book.Title = AnsiConsole.Ask<string>($"Enter book [{ColorPalete.green}]title[/]");
            break;

          case "Status":

            var status = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                .Title($"Select new [{ColorPalete.green}]status[/]")
                .AddChoices("Read", "Unread", "In Progress")
                );
            book.Status = status;

            break;
        }
        break;

      }



    }





  }
}
