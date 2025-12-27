#nullable disable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Books
{
    public class Book
    {
        public string title;
        public string genre;
        public int word_count;
        Dictionary<string, string> bookDict = new Dictionary<string, string>();
        public void MyBook(string title, string genre, int word_count)
        {
            /* I couldn't find the best way to store multiple values in
             a key-value pair so I stored them as variables in a string.
             It works but that's pretty much it. */
            bookDict.Add(title, $"{title}\n{genre}\n{word_count}\n");
            Console.WriteLine(bookDict[title]);
        }

        public void GetBook()
        {
            /* Searches dictionary. For now formatting has to match 
               key formatting exactly. I might fix it but my goal here was 
               to practice OOP and collecting data so it wasn't my focus */
            Console.WriteLine("\nSearch Books: \n");
            string res = Console.ReadLine();

            if (bookDict.ContainsKey(res))
                {
                Console.WriteLine(bookDict[res]);
                }
            else
                Console.WriteLine("Book not found.");
        }
    }
}
