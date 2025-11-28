using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BulkyBook.Models
{
    public class OrderHeader
    {
        public int ID { get; set; }
        public string ApplicationUserID { get; set; }
        [ForeignKey("ApplicationUserID")]
        [ValidateNever]
        public ApplicationIdentityUser ApplicationUser { get; set; }

        public DateTime OrderTime { get; set; }
        public DateTime ShippingDate { get; set; }
        public double OrderTotal { get; set; }

        public string? OrderStatus { get; set; }
        public string? PaymentStatus { get; set; }
        public string? TrackingNumber { get; set; }
        public string? Carrier { get; set; }

        public DateTime PaymentDate { get; set; }
        public DateOnly paymentDateDue { get; set; }

        public string? PaymentIntentID { get; set; }

        [Required]
        public string PhoneNumber { get; set; }
        [Required]
        public string Alamat { get; set; }
        [Required]
        public string Kota { get; set; }
        [Required]
        public string Provinsi { get; set; }
        [Required]
        public string KodePos { get; set; }
        [Required]
        public string Name { get; set; }

        public string? SessionID { get; set; }
        public string? PaymentID { get; set; }
    }
}
