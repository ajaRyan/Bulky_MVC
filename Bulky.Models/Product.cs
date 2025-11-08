using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BulkyBook.Models
{
    public class Product
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public string ISBN { get; set; }
        [Required]
        public string Author { get; set; }
        [Required]
        [Display (Name = "List Price")]
        [Range(1,1000)]
        public Double ListPrice { get; set; }
        [Required]
        [Display(Name = "Price For 1-50")]
        [Range(1, 1000)]
        public Double price { get; set; }

        [Required]
        [Display(Name = "Price For 50+")]
        [Range(1, 1000)]
        public Double Price50 { get; set; }
        [Required]
        [Display(Name = "Price For 100+")]
        [Range(1, 1000)]
        public Double Price100 { get; set; }
        public int CategoryID { get; set; }
        [ForeignKey("CategoryID")]
        [ValidateNever]
        public Category Category { get; set; }
        [ValidateNever]
        public string ImgUrl { get; set; }

    }
}
