namespace C50_GSat_Basics05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            /*Add a private string password = "secret"; field to a Book class. Try to print it from Main 
            (outside the class). What happens, and why?*/

            Console.WriteLine(Book.password);

            /*private members can't be accessed outside its declaration scope
             Compilation Error - Syntax Error*/
            #endregion
        }
    }

    #region Question 1
    internal class Book
    {
        private string password = "secret";
    }
    #endregion
}
