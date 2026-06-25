using Microsoft.AspNetCore.Mvc;
using ModelBindingAndValidationAssignment.CustomModelBinder;
using ModelBindingAndValidationAssignment.Model;
using System.Reflection.Metadata.Ecma335;

namespace ModelBindingAndValidationAssignment.Controllers
{
    public class OrderController : Controller
    {
        [Route("/order")]
        public IActionResult Index([ModelBinder(BinderType = typeof(OrderModelBinder))] Order order)
        {
            if (!ModelState.IsValid)
            {
                List<string> errors = new List<string>();
                foreach (var state in ModelState.Values)
                {
                    foreach (var error in state.Errors)
                    {
                        errors.Add(error.ErrorMessage);
                    }
                }
                string errorMessage = string.Join(",\n", errors);
                return BadRequest(errorMessage);
                
            }

            return Json(new  { OrderNumber = order.OrderNumber});
        }
    }
}
