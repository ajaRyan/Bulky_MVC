using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BulkyBook.Models.ViewModels
{
    //ViewModel Adalah membuat model khusus yang digunakan untuk View Only
    //Seperti 1 paket yang berisikan beberapa item, ada item yang full ada yang di filter untuk kebutuhan
    public class ProductVM
    {
        public Product Product { get; set; }
        //Item Untuk ComboBox / DropdownBox
        [ValidateNever]
        public IEnumerable<SelectListItem> ListItem { get; set; }
    }
    //Implementasi di lihat pada View MVC Dan controller yang menyertakan nya
}
