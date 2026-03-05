using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using System.Xml.Serialization;

namespace Assignment_OOP01.classes
{
    internal class Workers
    {
        // props
        public string?  Name { get; set; }
        public int ID { get; set; }
        public string NationalID { get; set; }
        public double HourWage { get; set; }

        // constructors


        public Workers(int id , string name , string nationalID , double hourWage)
        {
            ID = id;
            Name = name;
            NationalID = nationalID;
            HourWage = hourWage;
        }

        public static void MahirWelcome()
        {
            Console.WriteLine("Mahir System For more reliability\n");
        }
        internal void WorkerInfo()
        {
            MahirWelcome();
            Console.WriteLine($"Welcome {Name} in our System");
            Console.WriteLine($"ID : {ID}");
            Console.WriteLine($"National Id : {NationalID}");
            Console.WriteLine($"total Wage : {HourWage}");
        }
    }
}
