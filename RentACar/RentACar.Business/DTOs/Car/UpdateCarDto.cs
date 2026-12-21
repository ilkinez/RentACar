using System;
using System.Collections.Generic;
using System.Text;

namespace RentACar.Business.DTOs.Car
{
    public class UpdateCarDto
    {
        public decimal? DailyPrice { get; set; }
        public bool? IsInMaintance { get; set; }
    }
}
