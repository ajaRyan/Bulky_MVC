using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BulkyWebRazor_Temp.Models
{
    public class Category
    {
        [Key]
        public int ID { get; set; }
        [Required]
        //Membantu Tag helper asp validation untuk menampilkan pesan error  dan validasi panjang karakter
        [MaxLength(30)]
        [DisplayName("Category Name")]
        public string Name { get; set; }
        [DisplayName("Display Order")]
        //Membantu Tag helper asp validation untuk menampilkan pesan error dan validasi range angka
        [Range(1, 100, ErrorMessage = "Display Order Must been Between 1 - 100")]
        public int DisplayOrder { get; set; }
    }
}
