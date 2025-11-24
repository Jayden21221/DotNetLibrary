namespace Assignment2.Filter;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

public class LoginRequiredAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var userId = context.HttpContext.Session.GetString("UserId");

        if (string.IsNullOrEmpty(userId))
        {
            // If user is not logged in, redirect to the Login action
            context.Result = new RedirectToActionResult("Login", "Auth", null);
        }
        base.OnActionExecuting(context);
    }
}
