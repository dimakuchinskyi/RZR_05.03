using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClientServiceRazor.Features.Users.Pages;

public class Logout : PageModel
{
    public IActionResult OnGet()
    {
        HttpContext.Session.Clear();
        if (Request.Cookies.ContainsKey("auth"))
        {
            Response.Cookies.Delete("auth");
        }
        return Page();
    }
}
