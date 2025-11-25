namespace BulkyBook.Models.ViewModels
{
    public class ShoppingCartVM
    {
        public IEnumerable<ShopingCart> CartList { get; set; }
        public OrderHeader OrderHeader { get; set; }
    }
}
