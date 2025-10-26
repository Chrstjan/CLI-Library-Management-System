using Spectre.Console;
using CLI_Library_Management_System.Src.Controllers;
using CLI_Library_Management_System.Src.Defs;
namespace CLI_Library_Management_System.Src;

internal class UserInterface
{
    private readonly BooksController _booksController = new();
    //To-Do, Newspaper & Magazine controllers


    internal void MainMenu()
    {
        while (true)
        {
            Console.Clear();

            var actionChoice = AnsiConsole.Prompt(
                new SelectionPrompt<Enums.MenuAction>()
                .Title("Enter a valid choice.")
                .AddChoices(Enum.GetValues<Enums.MenuAction>())
            );
            var itemTypeChoice = AnsiConsole.Prompt(
                new SelectionPrompt<Enums.ItemType>()
                .Title("Select the type of item.")
                .AddChoices(Enum.GetValues<Enums.ItemType>())
            );

            switch (actionChoice)
            {
                case Enums.MenuAction.ViewItem:
                    ViewItems(itemTypeChoice);
                    break;

                case Enums.MenuAction.AddItem:
                    AddItem(itemTypeChoice);
                    break;

                case Enums.MenuAction.DeleteItem:
                    DeleteItem(itemTypeChoice);
                    break;
            }
        }
    }

    private void ViewItems(Enums.ItemType itemType)
    {
        //To-Do, Newspaper & Magazine controllers
        switch (itemType)
        {
            case Enums.ItemType.Book:
                _booksController.ViewItems();
                break;
        }
    }

    private void AddItem(Enums.ItemType itemType)
    {
        //To-Do, Newspaper & Magazine controllers
        switch (itemType)
        {
            case Enums.ItemType.Book:
                _booksController.AddItem();
                break;
        }
    }

    private void DeleteItem(Enums.ItemType itemType)
    {
        //To-Do, Newspaper & Magazine controllers
        switch (itemType)
        {
            case Enums.ItemType.Book:
                _booksController.DeleteItem();
                break;
        }
    }
}