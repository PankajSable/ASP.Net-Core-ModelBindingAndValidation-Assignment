using ModelBindingAndValidationAssignment.CustomValidation;
using System.ComponentModel.DataAnnotations;

namespace ModelBindingAndValidationAssignment.Model
{
    public class Order
    {
        public int? OrderNumber { get; set; }

        [Required(ErrorMessage = "OrderDate can't be blank")]
        public DateTime? OrderDate { get; set; }

        [Required(ErrorMessage = "InvoicePrice can't be blank")]
        [ProductPriceValidation]
        public double? InvoicePrice { get; set; }

        [Required(ErrorMessage = "Products can't be blank")]
        public List<Product> Products { get; set; } = new List<Product>();


        public override string ToString()
        {
            return $"OrderNumber: {OrderNumber}";
        }
    }
}
