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

    table.AddColumn("[bold]Title[/]");
    table.AddColumn("[bold]Author[/]");
    table.AddColumn("[bold]Status[/]");

    foreach (BookEntry book in Books)
    {

      string statusColor;

      switch (book.Status)
      {
        case "Read":
          statusColor = ColorPalete.green;
          break;

        case "Unread":
          statusColor = ColorPalete.grey;
          break;

        case "In Progress":
          statusColor = ColorPalete.violet;
          break;

        default:
          statusColor = ColorPalete.grey;
          break;

      }


      table.AddRow(
         $"[{ColorPalete.cyan}]{Markup.Escape(book.Title ?? "")}[/]",
          $"{Markup.Escape(book.Author ?? "")}",
          $"[{statusColor}]{Markup.Escape(book.Status ?? "Unread")}[/]"
          );
    }

    AnsiConsole.Write(table);

  }





  public void RemoveBook()
  {

    if (Books.Count == 0) return;


    BookEntry target = SelectBook("Select a book to Remove");

    if (target.Title == "Cancel" && target.Author == "") return;

    foreach (BookEntry book in Books)
    {

      if (target == book)
      {
        Books.Remove(book);
        break;
      }
    }

  }

  public void EditBook()
  {

    if (Books.Count == 0) return;


    BookEntry target = SelectBook($"Select a book to [{ColorPalete.green}]Edit[/]");

    if (target.Title == "Cancel" && target.Author == "") return;


    foreach (BookEntry book in Books)
    {

      if (target == book)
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


  public BookEntry SelectBook(string promptTitle)
  {

    BookEntry cancel = new("Cancel", "");
    BookEntry target = AnsiConsole.Prompt(
    new SelectionPrompt<BookEntry>()
      .Title(promptTitle)
      .AddChoices(cancel)
      .AddChoices(Books)
      .UseConverter(book =>
        book == cancel
        ? $"[{ColorPalete.pink}]Cancel[/]"
        : $"{Markup.Escape(book.Title ?? "")} - {Markup.Escape(book.Author ?? "")}"));

    return target;



  }





}
