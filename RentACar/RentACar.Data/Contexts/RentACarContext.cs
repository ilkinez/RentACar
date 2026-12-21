using RentACar.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RentACar.Data.Contexts
{
    public static class RentACarContext
    {
        public static List<Car> Cars { get; set; } = new List<Car>();
        public static List<Customer> Customers { get; set; } = new List<Customer>();
        public static List<Rental> Retnals { get; set; } = new List<Rental>();
    }
}
