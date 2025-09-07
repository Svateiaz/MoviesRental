using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MoviesRental.Models;

public class AccountController : Controller
{
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly SignInManager<User> _signInManager;

    public AccountController(UserManager<User> userManager,
                             RoleManager<IdentityRole> roleManager,
                             SignInManager<User> signInManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _signInManager = signInManager;
    }


    public IActionResult UserManagement()
    {
        var users = _userManager.Users
            .OrderBy(u => u.UserName)  
            .ToList();
        return View("UserManagement", users);
    }


    [HttpPost]
    public async Task<IActionResult> MakeAdmin(string userId)
    {
        var currentUserId = _userManager.GetUserId(User);
        if (userId == currentUserId)
            return BadRequest("You cannot change your own role.");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        if (!await _userManager.IsInRoleAsync(user, "Admin"))
        {
            await _userManager.AddToRoleAsync(user, "Admin");
        }

        return RedirectToAction("UserManagement");
    }

    [HttpPost]
    public async Task<IActionResult> RemoveAdmin(string userId)
    {
        var currentUserId = _userManager.GetUserId(User);
        if (userId == currentUserId)
            return BadRequest("You cannot change your own role.");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        if (await _userManager.IsInRoleAsync(user, "Admin"))
            await _userManager.RemoveFromRoleAsync(user, "Admin");

        return RedirectToAction("UserManagement");
    }


}
