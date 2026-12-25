#:property TargetFramework=net11.0
#:property PublishAot=false

namespace SimpleLibrarySystem
{
    // 1. Simple models for various types of library items
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }

        public override string ToString() => $"Book: {Title} | Author: {Author}";
    }

    public class Magazine
    {
        public string Title { get; set; }
        public int IssueNumber { get; set; }

        public override string ToString() => $"Magazine: {Title} | Number: {IssueNumber}";
    }

    public class DVD
    {
        public string Title { get; set; }
        public int DurationMinutes { get; set; }

        public override string ToString() => $"DVD: {Title} | Duration: {DurationMinutes} minutes";
    }

    // 2. Generic class LibraryItem<T>
    // This class can hold any type of item (book, magazine, DVD, etc.) 
    public class LibraryItem<T>
    {
        public int Id { get; set; }
        public T Item { get; set; }

        public LibraryItem(int id, T item)
        {
            Id = id;
            Item = item;
        }

        public override string ToString()
        {
            return $"[Code: {Id}] {Item}";
        }
    }

    // 3. Library class with a generic method for adding items
    public class Library
    {
       // Using the generic List collection to store various types of items
        private List<object> _items = new List<object>();

       // Generic method for adding any type of LibraryItem<T> to the list
        public void AddItem<T>(LibraryItem<T> libraryItem)
        {
            _items.Add(libraryItem);
            Console.WriteLine($"Added Successfully -> {libraryItem}");
        }

       // Display all items available in the library
        public void DisplayAllItems()
        {
            Console.WriteLine("\n--- All items in library --");
            foreach (var item in _items)
            {
                Console.WriteLine(item);
            }
        }
    }

    // 4. The main class, LibraryManager, for managing and executing the program
    public class LibraryManager
    {
        static void Main(string[] args)
        {
           // Setting the encoding to display Persian characters correctly in the console
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Library myLibrary = new Library();

           // Creating items using the generic class LibraryItem<T>
            var bookItem = new LibraryItem<Book>(1, new Book { Title = "The Little Prince", Author = "Antoine de Saint-Exupéry" });
            var magazineItem = new LibraryItem<Magazine>(2, new Magazine { Title = "Fashion Show", IssueNumber = 245 });
            var dvdItem = new LibraryItem<DVD>(3, new DVD { Title = "The Planet Earth Documentary", DurationMinutes = 120 });

           // Adding items to the library using the generic method AddItem<T>
            myLibrary.AddItem(bookItem);
            myLibrary.AddItem(magazineItem);
            myLibrary.AddItem(dvdItem);

           // Show all items
            myLibrary.DisplayAllItems();

            Console.ReadKey();
        }
    }
}

