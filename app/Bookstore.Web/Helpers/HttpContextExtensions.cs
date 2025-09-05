using System;
using Microsoft.AspNetCore.Owin;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Bookstore.Web.Helpers
{
    public static class HttpContextExtensions
    {
        public static string GetShoppingCartCorrelationId(this HttpContext context)
        {
            var CookieKey = "ShoppingCartId";

            var cookieOptions = new CookieOptions
            {
                Expires = DateTime.Now.AddYears(1),
                Path = "/"
            };

            // Get the cookie value directly from the Request.Cookies collection
            string shoppingCartClientId = context.Request.Cookies[CookieKey];

            if (string.IsNullOrWhiteSpace(shoppingCartClientId))
            {
                // Use ClaimsPrincipal.FindFirstValue to get user ID in ASP.NET Core
                shoppingCartClientId = context.User.Identity.IsAuthenticated ?
                    context.User.FindFirstValue(ClaimTypes.NameIdentifier) :
                    Guid.NewGuid().ToString();
            }

            // Use Append method to add cookies in ASP.NET Core
            context.Response.Cookies.Append(CookieKey, shoppingCartClientId, cookieOptions);

            return shoppingCartClientId;
        }
    }
}