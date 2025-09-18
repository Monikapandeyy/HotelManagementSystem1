using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Model
{
    internal class Customer
    {
        public int Id { get; set; }

        required
        public string Name { get; set; } = string.Empty;

        public int Age { get; set; }

        public long PhoneNum { get; set; }

        public string RoomType { get; set; } = string.Empty;


    }
}