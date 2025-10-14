using System;
using BookModel;
using BookLogic;

class Program
{
    static void Main()
    {
        BookLogic.BookLogic logic = new BookLogic.BookLogic(new InMemoryBookRepository());
        while (true)
        {
            Console.WriteLine("Команды: list | add | remove | update | find | year | exit");
            Console.Write("Введите команду: ");
            string cmd = Console.ReadLine();
            //if (cmd == null) continue;
            //cmd = cmd.Trim().ToLower();
            if (cmd == "exit") break;

            switch (cmd)
            {
                case "list":
                    foreach (Book b in logic.GetAllBooks())
                        Console.WriteLine(b.Id + ": " + b.Title + " — " + b.Author + " (" + b.Year + ")");
                    break;

                case "add":
                    Book newBook = ReadBookFromConsole();
                    logic.AddBook(newBook);
                    Console.WriteLine("добавлено");
                    break;

                case "remove":
                    Console.Write("Id для удаления: ");
                    int idR;
                    if (int.TryParse(Console.ReadLine(), out idR))
                        Console.WriteLine(logic.RemoveBook(idR) ? "Удалено" : "Не найдено");
                    break;

                case "update":
                    Console.Write("Id для изменения: ");
                    int idU;
                    if (int.TryParse(Console.ReadLine(), out idU))
                    {
                        Book existing = logic.GetBookById(idU);
                        if (existing == null)
                        {
                            Console.WriteLine("Не найдено");
                            break;
                        }
                        Book updated = ReadBookFromConsole();
                        updated.Id = idU;
                        logic.UpdateBook(updated);
                        Console.WriteLine("Изменено");
                    }
                    break;

                case "find":
                    Console.Write("Автор: ");
                    string author = Console.ReadLine();
                    if (author == null) author = "";
                    foreach (Book b in logic.GetBooksByAuthor(author))
                        Console.WriteLine(b.Id + ": " + b.Title + " — " + b.Author + " (" + b.Year + ")");
                    break;

                case "year":
                    var counts = logic.GetBooksGroupedByYear();
                    Console.WriteLine("Количество книг по годам:");
                    foreach (var item in counts)
                    {
                        var yearProp = item.GetType().GetProperty("Year");
                        var countProp = item.GetType().GetProperty("Count");
                        int year = (int)yearProp.GetValue(item, null);
                        int count = (int)countProp.GetValue(item, null);
                        Console.WriteLine(year + ": " + count);
                    } break;
                default:
                    Console.WriteLine("Не понял");
                    break;
            }
        }
    }

    static Book ReadBookFromConsole()
    {
        Console.Write("Название: ");
        string title = Console.ReadLine();
        Console.Write("Автор: ");
        string author = Console.ReadLine();
        Console.Write("Год: ");
        int year;
        int.TryParse(Console.ReadLine(), out year);
        if (title == null) title = "";
        if (author == null) author = "";
        return new Book { Title = title, Author = author, Year = year };
    }
}
