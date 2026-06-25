using ModelBindingAndValidationAssignment.Helper;
using ModelBindingAndValidationAssignment.Model;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace ModelBindingAndValidationAssignment.CustomValidation
{
    public class ProductPriceValidation: ValidationAttribute
    {
        
        protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
        {
            if (value != null)
            {
                double totalPrice = GetPropertyValue(validationContext);
                if (totalPrice != Convert.ToInt32(value))
                {
                    return new ValidationResult($"InvoicePrice doesn't match with the total cost of the specified products in the order.", new[] { validationContext.MemberName });
                }
            }
            return ValidationResult.Success;
        }

        public double GetPropertyValue(ValidationContext validationContext)
        {
            var products = new List<Product>();
            products = GetProductList(validationContext);
             double totalPrice = 0;
            foreach (var product in products)
            {
                double productPrice  = product.Price;
                int productQuantity = product.Quantity;

                totalPrice += productPrice * productQuantity;
            }

            return totalPrice;
        }
        public static List<Product> GetProductList(ValidationContext validationContext)
        {
            
            PropertyInfo? ProductsProperty = validationContext.ObjectType.GetProperty("Products");
            List<Product> productsList = (List<Product>)ProductsProperty?.GetValue(validationContext.ObjectInstance);

            return productsList;
        }
    }
}

