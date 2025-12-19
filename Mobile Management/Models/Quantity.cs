using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Mobile_Management.Models
{
    public class Quantity
    {
        [Key]
        public int QId {  get; set; }     
        public int QuantityTotal { get; set; }
        public int ModelId { get; set; }
    }
}