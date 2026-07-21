using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecommercetask.model
{
    public class Customer
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } 

        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ShippingAddress ShippingAddress { get; set; }

    }
}
