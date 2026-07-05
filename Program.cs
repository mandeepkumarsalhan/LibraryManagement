public class LibraryManager
{
    public static Dictionary<string, bool> books = new Dictionary<string, bool>();
    public static int borrowedCount = 0;
    public static void Main()
    {
        while(true)
        {
            Console.WriteLine("1. Add Book\n2. View Books\n3. Search Book\n4. Remove Book\n5. Borrow Book\n6. Return Book\n7. Check Out/In Book\n8. Exit");
            int choice = int.Parse(Console.ReadLine() ?? "0");
            if(choice == 1)
            {
                Console.WriteLine("Enter the tile of a book to add: ");
                string newBook = Console.ReadLine() ?? "";
                books[newBook] = false;
            }
            if(choice == 2)
            {
                Console.WriteLine("Books in the library: ");
                foreach(var book in books)
                {
                    Console.WriteLine($"{book.Key} {(book.Value ? "[Checked Out]" : "[Available]" )}");
                }
            }
            if(choice == 3)
            {
              Console.WriteLine("Enter the title of book to search: ");
              string bookSearch = Console.ReadLine()?? "";
              if(books.ContainsKey(bookSearch))
              {
                string status = books[bookSearch] ? "[Checked Out]" : "[Available]";
                Console.WriteLine($"Book is in the library — {status}");
              }
              else
              {
                Console.WriteLine("Book is not available in the library");
              }
            }
            if(choice == 4)
            {
                Console.WriteLine("Enter the title of book to remove: ");
                string bookRemove = Console.ReadLine() ?? "";
                books.Remove(bookRemove);
            }
            if(choice == 5)
            {
                if(borrowedCount >= 3)
                {
                    Console.WriteLine("Borrow limit reached. Return a book before borrowing another.");
                }
                else
                {
                    Console.WriteLine("Enter the title of the book to borrow: ");
                    string borrowBook = Console.ReadLine() ?? "";
                    if(books.ContainsKey(borrowBook))
                    {
                        borrowedCount++;
                        Console.WriteLine($"You have borrowed '{borrowBook}'. Borrowed: {borrowedCount}/3");
                    }
                    else
                    {
                        Console.WriteLine("Book not found in the library.");
                    }
                }
            }
            if(choice == 6)
            {
                if(borrowedCount == 0)
                {
                    Console.WriteLine("You have no borrowed books to return.");
                }
                else
                {
                    borrowedCount--;
                    Console.WriteLine($"Book returned. Borrowed: {borrowedCount}/3");
                }
            }
            if(choice == 7)
            {
                Console.WriteLine("Enter the title of the book to check out/in: ");
                string checkBook = Console.ReadLine() ?? "";
                if(books.ContainsKey(checkBook))
                {
                    books[checkBook] = !books[checkBook];
                    Console.WriteLine(books[checkBook] ? $"'{checkBook}' is now checked out." : $"'{checkBook}' is now checked in.");
                }
                else
                {
                    Console.WriteLine("Book not found in the library.");
                }
            }
            if(choice == 8)
            {
                break;
            }
            Console.WriteLine();
        }
    }
}
