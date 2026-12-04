namespace C50_GSat_Basics05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            /*Add a private string password = "secret"; field to a Book class. Try to print it from Main 
            (outside the class). What happens, and why?*/

            //Console.WriteLine(Book.password);

            /*private members can't be accessed outside its declaration scope
             Compilation Error - Syntax Error*/
            #endregion

            #region Question 2
            /*Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile? Why?*/

            //Console.WriteLine(Book.copiesInStock);

            /*internal members can be accessed within the project, so it will compile*/
            #endregion

            #region Question 3
            /*Add a public string Title; field to Book. Set it and print it from Main.*/

            //Book.Title = "Clean Code";
            //Console.WriteLine(Book.Title);
            #endregion

            #region Question 4
            /*Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book, assign it Genre.Science, and print it.*/

            //Book.genre = Genre.Science;

            //Console.WriteLine(Book.genre);
            #endregion

            #region Question 5
            /*Using the Genre enum above, print the underlying int value of 
            Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.*/

            //Console.WriteLine((int)Genre.Fiction);
            //Console.WriteLine((int)Genre.NonFiction);
            //Console.WriteLine((int)Genre.Science);
            #endregion

            #region Question 6
            /*Given int genreNumber = 1;, cast it into a Genre value and print the result.*/

            //int genreNumber = 1;

            //Console.WriteLine((Genre)genreNumber);
            #endregion

            #region Question 7
            /*Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.*/

            //Genre genre = Genre.Fiction;

            //Console.WriteLine(genre.ToString());
            #endregion

            #region Question 8
            /*Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and 
            print the result.*/

            //string genreText = "Science";

            //Console.WriteLine(Enum.Parse<Genre>(genreText));
            #endregion

            #region Question 9
            /*Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to attempt the conversion.
            Print "Unknown genre" if it fails.*/

            string genreText = "Mystery";

            Console.WriteLine(Enum.TryParse<Genre>(genreText, out Genre genre) ? genre : "Unknown genre");
            #endregion
        }
    }

    #region Question 1
    //internal class Book
    //{
    //    private string password = "secret";
    //}
    #endregion

    #region Question 2
    //internal class Book
    //{
    //    private string password = "secret";
    //    static internal int copiesInStock = 5;
    //}
    #endregion

    #region Question 3
    //internal class Book
    //{
    //    private string password = "secret";
    //    static internal int copiesInStock = 5;
    //    static public string Title;
    //}
    #endregion

    #region Question 4
    //internal class Book
    //{
    //    static public Genre genre;
    //}

    //enum Genre { Fiction, NonFiction, Science }
    #endregion

    #region Question 5
    //enum Genre { Fiction, NonFiction, Science }
    #endregion

    #region Question 6, 7, 8, 9
    enum Genre { Fiction, NonFiction, Science }
    #endregion
}
