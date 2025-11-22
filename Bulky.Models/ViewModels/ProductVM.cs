using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BulkyBook.Models.ViewModels
{
    /// <summary>
    /// Membuat tipe data khusus untuk menampung properti yang memiliki sumber berbeda
    /// </summary>
    public class ProductVM
    {
        public Product Product { get; set; }
        //Item Untuk ComboBox / DropdownBox
        [ValidateNever]
        public IEnumerable<SelectListItem> ListItem { get; set; }
    }
    //Implementasi di lihat pada View MVC Dan controller yang menyertakan nya
}
