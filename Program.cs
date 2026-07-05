public class LibraryManager
{
    public static List<string> books = new List<string>();
    public static void Main()
    {
        while(true)
        {
            Console.WriteLine("1. Add Book\n2. View Books\n3. Search Book\n4. Remove Book\n5. Exit");
            int choice = int.Parse(Console.ReadLine() ?? "0");
            if(choice == 1)
            {
                Console.WriteLine("Enter the tile of a book to add: ");
                string newBook = Console.ReadLine() ?? "";
                books.Add(newBook);
            }
            if(choice == 2)
            {
                Console.WriteLine("Books in the library: ");
                foreach(var book in books)
                {
                    Console.WriteLine(book);
                }
            }
            if(choice == 3)
            {
              Console.WriteLine("Enter the title of book to search: ");
              string bookSearch = Console.ReadLine()?? "";
              if(books.Contains(bookSearch))
              {
                Console.WriteLine("Book is available in the library");
              }
              else
              {
                Console.WriteLine("Book is not available in the library");
              }
            }
            if(choice == 4)
            {
                Console.WriteLine("Enter the title of book to remove: ");
                string bookRemove = Console.ReadLine()?? "";
                books.Remove(bookRemove);
            }
            if(choice == 5)
            {
                break;
            }
            Console.WriteLine();
        }
    }
}
