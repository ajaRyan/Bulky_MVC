using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BulkyBook.Models
{
    public class Company
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public string Name { get; set; }
        public string? Alamat { get; set; }
        public string? Kota { get; set; }
        public string? Provinsi { get; set; }
        public string? KodePos { get; set; }
        public string? PhoneNumber { get; set; }

    }
}
