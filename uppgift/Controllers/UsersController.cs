using Ganss.Xss;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Services;
using uppgift.Entity;
using uppgift.ViewModels;

namespace uppgift.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(SignInManager<User> signInManager) : ControllerBase
{
    private readonly HtmlSanitizer _htmlSanitizer = new();

    [HttpPost("register")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Register([FromBody] UserRegisterViewModel model)
    {
        if (!ModelState.IsValid) return ValidationProblem();

        model.FirstName = _htmlSanitizer.Sanitize(model.FirstName);
        model.LastName = _htmlSanitizer.Sanitize(model.LastName);
        model.UserName = _htmlSanitizer.Sanitize(model.UserName);
        model.Password = _htmlSanitizer.Sanitize(model.Password);
        model.Email = _htmlSanitizer.Sanitize(model.Email);

        ModelState.Clear();
        TryValidateModel(model);

        if (!ModelState.IsValid) return ValidationProblem();

        var user = new User
        {
            FirstName = model.FirstName,
            LastName = model.LastName,
            UserName = model.UserName,
            Email = model.Email
        };

        var result = await signInManager.UserManager.CreateAsync(user, model.Password);

        if (result.Succeeded) return Ok();

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(error.Code, error.Description);
        }

        return ValidationProblem();
    }

    [HttpPost("login")]

    public async Task<ActionResult> Login([FromBody] UserLoginViewModel model, [FromServices] TokenService tokenService)
    {
        // Först kontrollera så att data är med på korrekt sätt...
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Städa bort icke godkända tecken...
        model.UserName = _htmlSanitizer.Sanitize(model.UserName);
        model.Password = _htmlSanitizer.Sanitize(model.Password);

        if (model.UserName.Trim().Length == 0 || model.Password.Trim().Length == 0)
        {
            return BadRequest("Användarnamn eller lösenord saknas!");
        }

        var user = await signInManager.UserManager.FindByNameAsync(model.UserName);
        if (user == null)
            return Unauthorized("Fel användarnamn eller lösenord!");

        var result = await signInManager.CheckPasswordSignInAsync(user, model.Password, false);
        if (!result.Succeeded)
            return Unauthorized("Fel användarnamn eller lösenord!");

        var token = await tokenService.CreateToken(user);

        Response.Cookies.Append("jwt", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Expires = DateTimeOffset.UtcNow.AddDays(5),
        });

        return Ok(new { success = true, data = new { user = model, token = token } });
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult> Me([FromServices] UserManager<User> userManager)
    {
        var user = await userManager.GetUserAsync(User);
        if (user == null) return Unauthorized();

        var roles = await userManager.GetRolesAsync(user);
        return Ok(new
        {
            success = true,
            data = new
            {
                userName = user.UserName,
                email = user.Email,
                roles
            }
        });
    }

    [HttpPost("logout")]
    public async Task<ActionResult> Logout()
    {
        Response.Cookies.Delete("jwt");
        await signInManager.SignOutAsync();
        return NoContent();
    }
}
