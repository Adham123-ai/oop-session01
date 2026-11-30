using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace oop_session01
{
    internal struct DeliveryAddress
    {
        private string City;
        private string Street;
        private int BuildingNumber;
        public DeliveryAddress(string City, string Street, int BuildingNumber)
        {
            this.City = City;
            this.Street = Street;
            this.BuildingNumber = BuildingNumber;
        }
        public string? GetFullAddress()
        {
            return $"{City}, {Street}, Building Number: {BuildingNumber}";
        }


    }
}
