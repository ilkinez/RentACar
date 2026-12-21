using System;
using System.Collections.Generic;
using System.Text;

namespace RentACar.Core.Entities
{
    public class Customer : BaseEntity
    {
        private static int _count = 1;
        public Customer()
        {
            Id = _count++;
        }
        public string FullName { get; set; } = null!;
        public DateTime BirthDay { get; set; }

    }
}
