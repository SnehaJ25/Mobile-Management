using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Mobile_Management.Models
{
    public class Company
    {
        [Key]
        public int CId { get; set; }
        public string CompanyName { get; set; }
    }
}