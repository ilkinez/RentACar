using RentACar.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace RentACar.Core.Entities
{
    public class Rental : BaseEntity
    {
        private static int _count = 1;
        public Rental()
        {
            Id = _count++;
        }
        public int CarId { get; set; }
        public int CustomerId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal TotalPrice { get; set; }
        public RentalStatus Status { get; set; }
    }
}
