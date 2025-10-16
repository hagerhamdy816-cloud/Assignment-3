using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_3
{
    enum MembershipType
    {
        Regular,
        Premium,
        VIP
    }
    public struct Date
    {
        public int Day { get; set; } 
        public int Month {  get; set; } 
        public int Year { get; set; }

        public Date (int day, int month, int year)
        {
            Day = day;
            Month = month;
            Year = year;
        }
        public override string ToString()
        {
            return $"{Day:D2}/{Month:D2}/{Year}";
        }
    }
    internal class Member
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public MembershipType Membership { get; set; }
        public Date JoinDate { get; set; }




        public Member(int id, string name, MembershipType membership, Date date)
        {
            Id = id;
            Name = name;
            Membership = membership;
            JoinDate = date;
        }

        public override string ToString()
        {
            return $"ID: {Id}, Name: {Name}, Membership: {Membership}, Date: {JoinDate}";
        }
    }
}
