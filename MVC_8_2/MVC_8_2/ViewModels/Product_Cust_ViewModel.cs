using MVC_8_2.Models;

namespace MVC_8_2.ViewModels
{
    public class Product_Cust_ViewModel
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public IEnumerable<Product> Products { get; set; }
    }
}
