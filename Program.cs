using System;
using static Assignment_3.Program;
using static System.Formats.Asn1.AsnWriter;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Collections.Generic;
using System.Diagnostics;
using System.Collections;

namespace Assignment_3
{
    internal class Program
    {
        //1. Create a struct called Book
        //    This struct should represent a simple book with: 
        //    o Title(string)
        //    o Author(string)
        //    o Price(double)
        //public struct Book
        //{
        //    public string Title { get; set; }
        //    public string Author { get; set; }
        //    public double Price { get; set; }
        //}


        static void Main(string[] args)
        {
            //o Ask the user to enter details for 3 books(title, author, price).
            //o Store them in an array or List of Book.
            //List<Book> books = new List<Book>();
            //Console.WriteLine("enter your book: ");
            //for (int i = 0; i < 3; i++)
            //{
            //    Console.WriteLine("Enter Title: ");
            //    string t = Console.ReadLine();
            //    Console.WriteLine("Enter Author: ");
            //    string a = Console.ReadLine();
            //    Console.WriteLine("Enter Price: ");
            //    double p = double.Parse (Console.ReadLine());
            //    books.Add(new Book { Title = t, Author = a, Price = p });
            //}
            //Console.WriteLine("You Entered: ");
            //foreach (Book book in books)
            //{
            //    Console.WriteLine($"Title: {book.Title}, Author: {book.Author}, Price: {book.Price}");
            //}

            ////o Display all book titles and the average price of the books.

            //Console.WriteLine("Display all book titles: ");
            //foreach(Book book in books)
            //{
            //    Console.WriteLine($"{book.Title}");
            //}
            //double TotalPrice = 0;
            //foreach (Book book in books)
            //{
            //    TotalPrice += book.Price;
            //}
            //double averagePrice = TotalPrice / books.Count;
            //Console.WriteLine($"Average Price: {averagePrice:F2}");

            //o Create an array or List of 3 members with different membership types.
            // o Display all members. 
            List<Member> Members = new List<Member>()
            {
                new Member(1, "Hager", MembershipType.VIP, new Date(10 , 02 , 2016)),
                new Member(1, "Fatma", MembershipType.Premium, new Date(20 , 10 , 2020)),
                new Member(1, "Omar", MembershipType.Regular, new Date(10 , 12 , 2022))
            };
            Console.WriteLine("Members Information (All Members): ");
            foreach (Member member in Members)
            {
                Console.WriteLine(member.ToString());
            }


            //    o Display only the names of members who have VIP membership.
            Console.Write("VIP Members: ");
            foreach (Member member in Members)
            {
                if (member.Membership == MembershipType.VIP)
                {
                    Console.WriteLine(member.Name);
                }
            }
        }
    }
}
