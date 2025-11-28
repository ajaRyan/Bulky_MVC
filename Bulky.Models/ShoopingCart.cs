using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BulkyBook.Models
{
    public class ShopingCart
    {
        public int ID { get; set; }
        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
        [ValidateNever]
        public Product Product { get; set; }
        [Range(1, 100, ErrorMessage = "Please enter a value between 1 and 100")]
        public int Count { get; set; }
        public string ApplicationUserID { get; set; }
        [ForeignKey("ApplicationUserID")]
        [ValidateNever]
        public ApplicationIdentityUser ApplicationUser { get; set; }

        //Tidak akan disimpan di database
        //Properti digunakan seperti variable untuk menyimpan harga/nilai sementeara untuk membantu operasi CRUD
        [NotMapped]
        public double Price { get; set; }
    }
}
