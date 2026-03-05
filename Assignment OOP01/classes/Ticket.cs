using Assignment_OOP01.Structs;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Assignment_OOP01.classes
{
    internal class Ticket
    {
        //public string _MovieName;
        //public int _Type;
        //public string _SeatClass;
        //private double _Price;
        //public double _DiscountedPrice;
        //public SeatLocation _Location;


        //public Ticket(string movieName , int type , string seatclass ,double pricing)
        //{
        //    _MovieName = movieName;
        //    _Type = type;
        //    _SeatClass = seatclass;
        //    _Price = pricing;
        //}
        


        //public Ticket(string name): this(name , 0 , "A1" , 50)
        //{
        //    _MovieName = name;
        //}

        //// OK --------
        //public double CalcTotal(double taxAmount = 0.14)
        //{
        //    double total = _Price + (_Price * taxAmount);
        //    return total;
        //}



        //public double ApplyDiscount(double discountAmount)
        //{
           
        //    if (discountAmount > 0 && discountAmount <= _Price)
        //    {
                
        //        _DiscountedPrice = _Price - (CalcTotal() * discountAmount);
        //        return _DiscountedPrice;
        //    }
        //    return _Price;
        //}

        //public void TicketInfo()
        //{
        //    Console.WriteLine($"===== Ticket Info =====");
        //    Console.WriteLine($"Movie Name    : {_MovieName}");
        //    Console.WriteLine($"Type    : {_Type}");
        //    Console.WriteLine($"Seat    : {_Location.SeatRow}"+$"{_Location.SeatNumber}");
        //    Console.WriteLine($"original Price   : {_Price}");
        //    Console.WriteLine($"price After (14% tax):   {CalcTotal()}");
        //}
        
        //public void DiscountedTicketInfo()
        //{
        //    bool haveDiscount = true ;
        //    while (haveDiscount)
        //    {
        //        Console.WriteLine($"===== After Discount =====");
        //        Console.WriteLine($"Price before discount:    {CalcTotal()}");
        //        Console.WriteLine($"Price After Discount:   {_DiscountedPrice}");
        //    break;
        //    }
        //}
    }
}
