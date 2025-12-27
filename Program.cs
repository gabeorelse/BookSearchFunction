using System.Runtime.InteropServices.Marshalling;

namespace Books
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declare object from Book class
            Book mybook = new Book();
            //declare flags to stop/start do while loops
            bool store = true;
            bool search = true;
            do
            {
                //get book data entered by user
                Console.WriteLine("Enter Book Title: \n");
                string title = Console.ReadLine();
                Console.WriteLine("\nEnter Book Genre: \n");
                string genre = Console.ReadLine();
                Console.WriteLine("\nEnter Word Count: \n");
                int word_count = Convert.ToInt32(Console.ReadLine());
                
                //call method to store book data in dictionary
                mybook.MyBook(title, genre, word_count);

                //check if to continue loop
                Console.WriteLine("Enter Another Book? Y/N\n");
                string ans = Console.ReadLine().ToLower();
                if (ans != "y")
                {
                    Console.WriteLine("Your Books Are Stored.");
                    store = false;
                }
            } while (store == true);
            
            //if the program is not /or is done storing book data, employ search function
            if (store == false)
            {
                do
                {
                    //call method to search stored books
                    mybook.GetBook();
                    //check if to continue searching
                    Console.WriteLine("Search Another Book? Y/N\n");
                    string ans1 = Console.ReadLine().ToLower();
                    if (ans1 != "y")
                    {
                        Console.WriteLine("See you soon!");
                        search = false;
                    }
                } while (search == true);
                
            }

        }
    }
}
