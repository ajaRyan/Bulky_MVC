using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BulkyBook.Models
{
    public class ApplicationIdentityUser : IdentityUser
    {
        [Required]
        public string FullName { get; set; }

        public string? Alamat { get; set; }
        public string? Kota { get; set; }
        public string? Provinsi { get; set; }
        public string? Kodepos { get; set; }

        public int? CompanyID { get; set; }
        [ForeignKey("CompanyID")]
        [ValidateNever]
        public Company? Company { get; set; }
        [NotMapped]
        public string? Role { get; set; }

    }
}
