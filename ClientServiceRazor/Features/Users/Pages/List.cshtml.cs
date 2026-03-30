using ClientServiceRazor.Features.Users.Models;
using ClientServiceRazor.Features.Users.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ClientServiceRazor.Features.Users.Pages;

public class List : PageModel
{
    private readonly UserService _userService;
    public List(UserService userService)
    {
        _userService = userService;
    }

    public IList<User>? Users { get; set; }

    public async Task OnGetAsync()
    {
        Users = await _userService.GetAllUsersAsync();
    }
}
