using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BulkyBook.Models
{
    public class ApplicationIdentityUser: IdentityUser
    {
        [Required]
        public string FullName { get; set; }

        public string? Alamat { get; set; }
        public string? Kota { get; set; }
        public string? Provinsi { get; set; }
        public string? Kodepos { get; set; }



    }
}
