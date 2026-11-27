using System;
namespace Assignment_4

{
    class Book
    {
        private string password = "Secret";
        internal int copiesInStock = 5;
        public string Title;
        public Genre Genre { get; set; }
    }
    enum Genre
    {
        Fiction,
        NonFiction,
        Science 
    }

    //Q1
    //class Program
    //{
    //    static void Main()
    //    {
    //        Book book = new Book();

    //        Console.WriteLine(book.password);  // Compilation error because password is private
    // and                                      //cannot be accessed outside the Book class.
    //}

    //----------------------------------------------------------------------------------------// 

    // Q2
    //class Program
    //{
    //    static void Main()
    //    {
    //        Book book = new Book();

    //        Console.WriteLine(book.copiesInStock);  // Compiles successfully because internal members
                                                     // can be accessed from any class in the same assembly.
    //    }
    //}

    //--------------------------------------------------------------------------------------//

    //Q3
    //class Program
    //{
    //  static void Main()
    //  {
    //      Book book = new Book();
    //      book.Title = ".NET";

    //      Console.WriteLine(book.Title);
    //  }



    //}

    //------------------------------------------------------------------------------//

    //Q4
    //class Program
    //{
    //    static void Main()
    //    {
    //        Book book = new Book();
    //        book.Genre = Genre.Science;
    //        Console.WriteLine(book.Genre);
    //    }
    //}
    //---------------------------------------------------------------//

    //Q5

    //class program
    //{
    //    static void Main()
    //    {
    //        Console.WriteLine((int)Genre.Fiction);
    //        Console.WriteLine((int)Genre.NonFiction);
    //        Console.WriteLine((int)Genre.Science);
    //    }



    //}
    //---------------------------------------------------------------//

    //Q6

    //class Program
    //{
    //    static void Main()
    //    {
    //        int genreNumber = 1;

    //        Genre genre = (Genre)genreNumber;

    //        Console.WriteLine(genre);
    //    }



    //}

    //----------------------------------------------------------------//

    //Q7

    //class Program
    //{
    //    static void Main()
    //    {
    //        Genre genre = Genre.Fiction;
    //        Console.WriteLine(genre.ToString());
    //    }



    //}
    //------------------------------------------------------------//

    //Q8

    //class Program
    //{
    //    static void Main()
    //    {
    //        string genreText = "Science";

    //       Genre genre = (Genre) Enum.Parse(typeof(Genre),genreText);

    //        Console.WriteLine(genre);
    //    }



    //}
    //----------------------------------------------------------//

    //Q9

    //class Program
    //{
    //    static void Main()
    //    {
    //        string genreText = "Mystery";

    //        string result = Enum.TryParse(genreText, out Genre genre) ? genre.ToString() : "Unknown genre";

    //        Console.WriteLine(result);
    //    }
    //}












}
