using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Mobile_Management.Models
{
    public class Model
    {
        [Key]
        public int ModelId { get; set; }

        public string ModelName { get; set; }

        public int CId { get; set; }
    }
}