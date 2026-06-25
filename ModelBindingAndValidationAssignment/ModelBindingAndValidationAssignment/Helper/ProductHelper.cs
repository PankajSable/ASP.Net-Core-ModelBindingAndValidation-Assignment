using Microsoft.AspNetCore.Mvc.ModelBinding;
using ModelBindingAndValidationAssignment.Model;
using System.ComponentModel.DataAnnotations;

namespace ModelBindingAndValidationAssignment.Helper
{
    public class ProductHelper
    {

        public static List<Product> GetProductList(ModelBindingContext bindingContext) 
        {
            var products = new List<Product>();
            for (int i = 0; ; i++)
            {
                var code = bindingContext.ValueProvider
                    .GetValue($"Products[{i}].ProductCode")
                    .FirstValue;

                if (string.IsNullOrEmpty(code))
                    break;

                products.Add(new Product
                {
                    ProductCode = int.Parse(code),
                    Price = double.Parse(
                        bindingContext.ValueProvider
                            .GetValue($"Products[{i}].Price")
                            .FirstValue),
                    Quantity = int.Parse(
                        bindingContext.ValueProvider
                            .GetValue($"Products[{i}].Quantity")
                            .FirstValue)
                });
            }

            return products;

        }

        
    }
}

                   