using Microsoft.AspNetCore.Mvc.ModelBinding;
using ModelBindingAndValidationAssignment.Model;
using ModelBindingAndValidationAssignment.Helper;

namespace ModelBindingAndValidationAssignment.CustomModelBinder
{
    public class OrderModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            Order order = new Order();
            order.OrderNumber = new Random().Next(1, 99999);
            SetPersonModel(bindingContext, "OrderDate", order);
            SetPersonModel(bindingContext, "InvoicePrice", order);
            
            order.Products = ProductHelper.GetProductList(bindingContext);
            bindingContext.Result = ModelBindingResult.Success(order);
            return Task.CompletedTask;

        }

        public void SetPersonModel(ModelBindingContext bindingContext, string fieldName, Order order)
        {
            var value = bindingContext.ValueProvider.GetValue(fieldName);

            if (value.Length > 0 && !string.IsNullOrWhiteSpace(value.FirstValue))
            {
                var property = typeof(Order).GetProperty(fieldName);

                if (property != null && property.CanWrite)
                {
                    Type targetType =Nullable.GetUnderlyingType(property.PropertyType)?? property.PropertyType;

                    object convertedValue = Convert.ChangeType(
                        value.FirstValue,
                        targetType);

                    property.SetValue(order, convertedValue);
                }
            }
        }
    }
}
