using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using static tasktwo.Book;
namespace tasktwo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Library library = new Library();
            Book book1 = new Book("Clean Code","Robert Martin","1111111111");
            Book book2 = new Book("The Pragmatic Programmer","Andrew & David","2222222222");
            Book book3 = new Book("Introduction to algorithms", "Thomas Cormen", "3333333333");

            library.AddBooks(book1);   
            library.AddBooks(book2);
            library.AddBooks(book3);

            Member member1 = new Member("Abeer", 323567);
            Member member2 = new Member("Yamen", 678902);

            library.ShowAvailableBooks();
            member1.Borrowbook(book3);
            member2.Borrowbook(book1);
            library.ShowAvailableBooks();
            member2.ReturnBook(book1);
            library.ShowAvailableBooks();
            Console.ReadLine();
        }
    }

    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }

        public string ISBN { get; set; }
        public bool IsBorrowed { get; set; }

        public Book(string title,string author, string iSBN )
        {
        Title = title;
        Author = author;
        ISBN = iSBN;
        IsBorrowed = false;
        
        }
        public void Borrow() {

            if (!IsBorrowed)
            {
                IsBorrowed = true;
                Console.WriteLine("The book is available,you can borrow it!");

            }
            else
            {
                Console.WriteLine("Sorry the book is not available");
            }
        }

        public void Return()
        { if (IsBorrowed)
            {
                IsBorrowed = false;
                Console.WriteLine($"The book {Title} has been returned");
            }

            else { Console.WriteLine($"The book {Title} has not been returned yet"); }        
                    
                    
        }



        public class Member
        {
            public string Name { get; set; }
            public int MemberId { get; set; }


            public Member(string name, int memberId)
            { Name = name;
              MemberId = memberId; }
            public void Borrowbook(Book book)
            {
                Console.WriteLine($"{Name} wants to borrow {book.Title} book");

            }
            public void ReturnBook(Book book)

            { Console.WriteLine($"{Name} wants to return {book.Title}book "); }



        }

        public class Library
        {
            private List<Book> books= new List<Book>();

            public void AddBooks(Book book)
            {  
            books.Add( book );
                Console.WriteLine($"The book {book.Title} added successfully");
            }
           
            public void ShowAvailableBooks()
            { foreach (var book in books)
                { Console.WriteLine($"{book.Title} has written by {book.Author} and his ISBN {book.ISBN} "); }
                        
                        
                        
                        
            }
        }





    
    }






}
