using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecommercetask.model
{
    public class ShippingAddress
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Street is required")]
        public string Street { get; set; } = string.Empty;
        [Required(ErrorMessage = "City is required")]
        public string City { get; set; } = string.Empty;

        [ForeignKey ("Customer")]
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }


    }
}
