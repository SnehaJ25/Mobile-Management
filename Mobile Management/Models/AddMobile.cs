using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Mobile_Management.Models
{
    public class AddMobile
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Company { get; set; }
        [Required]

        public string ModelName { get; set; }
        [Required]
        public string Ram { get; set; }
        [Required]

        public string InternalStorage { get; set; }
        [Required]
        public string ExapandableMemory { get; set; }
        [Required]

        public string Display { get; set; }
        [Required]
        public string RearCamera { get; set; }
        [Required]

        public string FrontCamera { get; set; }
        [Required]
        public string SimType { get; set; }
        [Required]
        public string NetworkType { get; set; }
        [Required]
        public string Fingerprint { get; set; }
        [Required]
        public string Price { get; set; }
    }
}