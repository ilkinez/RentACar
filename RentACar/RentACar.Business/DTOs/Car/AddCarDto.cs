using RentACar.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace RentACar.Business.DTOs.Car
{
    public class AddCarDto
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public decimal DailyPrice { get; set; }
        public FuelType Fuel { get; set; }
    }
}
