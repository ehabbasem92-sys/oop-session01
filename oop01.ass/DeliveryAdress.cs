using System;
using System.Collections.Generic;
using System.Text;

namespace oop01.ass
{
    internal struct DeliveryAdress
    {
        public string City;
        public string Street;
        public int BuillidingNumber;

        public DeliveryAdress(string city, string street, int buillidingNumber)
        {
            City = city;
            Street = street;
            BuillidingNumber = buillidingNumber;
        }

        public string GetfullAdress()
        {
            return $"City {City} , street{Street} , number{BuillidingNumber}";
        }

    }
}
