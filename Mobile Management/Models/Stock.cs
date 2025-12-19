using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Mobile_Management.Models
{
    public class Stock
    {
        [Key]
        public int Id { get; set; }
       
        public int ModelId { get; set; }
        public string CompanyName { get; set; }
        public string ModelName { get; set; }
        public int QuantityTotal { get; set; }
    }
}
