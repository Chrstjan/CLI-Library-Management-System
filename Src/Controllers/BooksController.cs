using Spectre.Console;
using CLI_Library_Management_System.Src.Defs;
using CLI_Library_Management_System.Src.Models;
namespace CLI_Library_Management_System.Src.Controllers;

internal class BooksController : BaseController, IBaseController
{

    public void ViewItems()
    {
        //Using Spectre's Table class for layout
        var table = new Table();
        table.Border(TableBorder.Rounded);

        table.AddColumn("[yellow]ID[/]");
        table.AddColumn("[yellow]Title[/]");
        table.AddColumn("[yellow]Author[/]");
        table.AddColumn("[yellow]Category[/]");
        table.AddColumn("[yellow]Location[/]");
        table.AddColumn("[yellow]Pages[/]");

        //Filtering for book item types
        var books = MockDatabase.LibraryItems.OfType<Book>();

        foreach (var book in books)
        {
            table.AddRow(
                book.ID.ToString(),
                $"[cyan]{book.Name}[/]",
                $"[cyan]{book.Author}[/]",
                $"[green]{book.Category}[/]",
                $"[blue]{book.Location}[/]",
                book.Pages.ToString()
            );
        }

        AnsiConsole.Write(table);
        DisplayMessage("Press any Key to continue", "white");
        Console.ReadKey();
    }

    public void AddItem()
    {
        //Using Spectre's Ask method for user input and storing it

        var title = AnsiConsole.Ask<string>("Enter the [green]title[/] of the book to add:");
        if (MockDatabase.LibraryItems.OfType<Book>().Any(b => b.Name.Equals(title, StringComparison.OrdinalIgnoreCase)))
        {
            DisplayMessage($"Book with title {title} already exists.", "red");
            DisplayMessage("Press any Key to continue", "white");
            Console.ReadKey();
            return;
        }

        var author = AnsiConsole.Ask<string>("Enter the [green]author[/] of the book:");
        var category = AnsiConsole.Ask<string>("Enter the [green]category[/] of the book:");
        var location = AnsiConsole.Ask<string>("Enter the [green]location[/] of the book:");
        var pages = AnsiConsole.Ask<int>("Enter the [green]number of pages[/] in the book:");

        var newBook = new Book(MockDatabase.LibraryItems.Count + 1, title, author, category, location, pages);
        MockDatabase.LibraryItems.Add(newBook);
        DisplayMessage($"{title} successfully added!", "green");

        DisplayMessage("Press any Key to continue", "white");
        Console.ReadKey();
    }

    public void DeleteItem()
    {
        var books = MockDatabase.LibraryItems.OfType<Book>().ToList();
        if (books.Count == 0)
        {
            DisplayMessage("No books available.", "red");
            Console.ReadKey();
            return;
        }

        var bookToDelete = AnsiConsole.Prompt(
            new SelectionPrompt<Book>()
            .Title("Select a [red]book[/] to delete:")
            .UseConverter(b => $"{b.Name}")
            .AddChoices(books)
        );

        //Using a bool to measure if the book was successfully deleted from the list
        if (MockDatabase.LibraryItems.Remove(bookToDelete))
        {
            DisplayMessage($"{bookToDelete.Name} successfully deleted!", "green");
        }
        else
        {
            DisplayMessage($"{bookToDelete} not found.", "red");
        }

        DisplayMessage("Press any Key to continue", "white");
        Console.ReadKey();
    }
}
