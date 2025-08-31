using Ganss.Xss;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using uppgift.Data;
using uppgift.Entity;
using uppgift.ViewModels;

namespace uppgift.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ItemsController(DataContext context, UserManager<User> userManager) : ControllerBase
{
    private readonly HtmlSanitizer _htmlSanitizer = new();
    private readonly DataContext _context = context;
    private readonly UserManager<User> _userManager = userManager;



    [HttpGet]
    public async Task<ActionResult<IEnumerable<Todo>>> Get()
    {
        var userId = _userManager.GetUserId(User);
        var todos = await _context.Todos.Where(t => t.UserId == userId).ToListAsync();

        if (todos.Count == 0) return Ok(new { success = true, data = new List<Todo>() });

        return Ok(new { success = true, data = todos });

    }

    [HttpPost("create")]
    public async Task<ActionResult> New([FromBody] EntryPostViewModel model)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        model.Object = _htmlSanitizer.Sanitize(model.Object);

        ModelState.Clear();
        TryValidateModel(model);

        if (!ModelState.IsValid) return ValidationProblem();

        var userId = _userManager.GetUserId(User);
        if (userId == null)
            return Unauthorized();

        var todo = new Todo
        {
            Object = model.Object,
            UserId = userId
        };

        _context.Todos.Add(todo);
        await _context.SaveChangesAsync();

        return Ok(new { success = true, data = todo });

    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(string id, [FromBody] EntryPostViewModel model)
    {
        if (!ModelState.IsValid) return ValidationProblem();
        var sanitizer = new HtmlSanitizer();
        model.Object = sanitizer.Sanitize(model.Object);

        var todo = await _context.Todos.FindAsync(id);
        if (todo == null) return NotFound();

        if (todo.UserId != _userManager.GetUserId(User)) return Forbid();

        todo.Object = model.Object;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(string id)
    {
        var todo = await _context.Todos.FindAsync(id);
        if (todo == null) return NotFound();

        if (todo.UserId != _userManager.GetUserId(User))
            return Forbid();

        _context.Todos.Remove(todo);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}

