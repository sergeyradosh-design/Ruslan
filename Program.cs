// See https://aka.ms/new-console-template for more information


//1)

//using System;
//class Journal
//{
//    public string Name { get; set; }
//    public int EmployeesCount { get; set; }
//    public Journal(string name, int employees)
//    {
//        Name = name;
//        EmployeesCount = employees;
//    }
//    public static Journal operator +(Journal j, int value)
//    {
//        j.EmployeesCount += value;
//        return j;
//    }
//    public static Journal operator -(Journal j, int value)
//    {
//        j.EmployeesCount -= value;
//        if (j.EmployeesCount < 0)
//            j.EmployeesCount = 0;
//        return j;
//    }
//    public static bool operator ==(Journal a, Journal b)
//    {
//        return a.EmployeesCount == b.EmployeesCount;
//    }
//    public static bool operator !=(Journal a, Journal b)
//    {
//        return !(a == b);
//    }
//    public static bool operator <(Journal a, Journal b)
//    {
//        return a.EmployeesCount < b.EmployeesCount;
//    }
//    public static bool operator >(Journal a, Journal b)
//    {
//        return a.EmployeesCount > b.EmployeesCount;
//    }
//    public override bool Equals(object obj)
//    {
//        if (obj is Journal j)
//            return EmployeesCount == j.EmployeesCount;
//        return false;
//    }

//    public override int GetHashCode()
//    {
//        return EmployeesCount.GetHashCode();
//    }
//}
//class Program
//{
//    static void Main()
//    {
//        Journal j1 = new Journal("Tech", 10);
//        Journal j2 = new Journal("News", 15);
//        j1 += 5;
//        j2 -= 3;
//        Console.WriteLine(j1 > j2);
//    }
//}


//2)

//using System;
//class Shop
//{
//    public string Name { get; set; }
//    public double Area { get; set; }
//    public Shop(string name, double area)
//    {
//        Name = name;
//        Area = area;
//    }
//    public static Shop operator +(Shop s, double value)
//    {
//        s.Area += value;
//        return s;
//    }
//    public static Shop operator -(Shop s, double value)
//    {
//        s.Area -= value;
//        if (s.Area < 0)
//            s.Area = 0;
//        return s;
//    }
//    public static bool operator ==(Shop a, Shop b)
//    {
//        return a.Area == b.Area;
//    }
//    public static bool operator !=(Shop a, Shop b)
//    {
//        return !(a == b);
//    }
//    public static bool operator <(Shop a, Shop b)
//    {
//        return a.Area < b.Area;
//    }
//    public static bool operator >(Shop a, Shop b)
//    {
//        return a.Area > b.Area;
//    }
//    public override bool Equals(object obj)
//    {
//        if (obj is Shop s)
//            return Area == s.Area;
//        return false;
//    }
//    public override int GetHashCode()
//    {
//        return Area.GetHashCode();
//    }
//}
//class Program
//{
//    static void Main()
//    {
//        Shop s1 = new Shop("Market", 120);
//        Shop s2 = new Shop("Store", 150);
//        Console.WriteLine(s1 < s2);
//    }
//}


//3)

//using System;
//class Book
//{
//    public string Title { get; set; }
//    public Book(string title)
//    {
//        Title = title;
//    }
//    public override string ToString()
//    {
//        return Title;
//    }
//}
//class ReadingList
//{
//    private Book[] books = new Book[10];
//    private int count = 0;
//    public Book this[int index]
//    {
//        get { return books[index]; }
//        set { books[index] = value; }
//    }
//    public static ReadingList operator +(ReadingList list, Book book)
//    {
//        list.books[list.count++] = book;
//        return list;
//    }
//    public static ReadingList operator -(ReadingList list, Book book)
//    {
//        for (int i = 0; i < list.count; i++)
//        {
//            if (list.books[i].Title == book.Title)
//            {
//                for (int j = i; j < list.count - 1; j++)
//                    list.books[j] = list.books[j + 1];
//                list.count--;
//                break;
//            }
//        }
//        return list;
//    }
//    public bool Contains(string title)
//    {
//        for (int i = 0; i < count; i++)
//            if (books[i].Title == title)
//                return true;
//        return false;
//    }
//    public void Show()
//    {
//        for (int i = 0; i < count; i++)
//            Console.WriteLine(books[i]);
//    }
//}
//class Program
//{
//    static void Main()
//    {
//        ReadingList list = new ReadingList();
//        list += new Book("C#");
//        list += new Book("Algorithms");
//        list.Show();
//        Console.WriteLine(list.Contains("C#"));
//        list -= new Book("C#");
//        list.Show();
//    }
//}


//4)

using System;
class TemperatureArray
{
    public double[] Temperatures { get; set; } = new double[7];
    public double this[int index]
    {
        get { return Temperatures[index]; }
        set { Temperatures[index] = value; }
    }
    public double Average()
    {
        double sum = 0;
        foreach (double t in Temperatures)
            sum += t;
        return sum / Temperatures.Length;
    }
}
class Program
{
    static void Main()
    {
        TemperatureArray week = new TemperatureArray();

        week[0] = 10;
        week[1] = 12;
        week[2] = 14;
        week[3] = 15;
        week[4] = 13;
        week[5] = 11;
        week[6] = 9;
        Console.WriteLine("Середня температура: " + week.Average());
    }
}


