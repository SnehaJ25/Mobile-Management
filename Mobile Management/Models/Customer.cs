using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Mobile_Management.Models
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Gender { get; set; }

        [Required]
        public string City { get; set; }

        [Required]

        public string MobileNo { get; set; }
       [ Required]
        public String Company { get; set; }

        [Required]
        public String ModelName { get; set; }

        [Required]
        public string Ram { get; set; }
        [Required]
       
        public string ExapandableMemory { get; set; }
        [Required]

        public string Display { get; set; }
        [Required]
              
        public string NetworkType { get; set; }

        [Required]
        public string Quantity { get; set; }
        [Required]
        public string PaymentMethod { get; set; }
        [Required]
        public string Price { get; set; }
    }
}
