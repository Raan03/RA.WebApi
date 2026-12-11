using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RA.WebApi.Models;
using RA.WebApi.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using RA.WebApi.Extensions;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class TaskerItemsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;
    private string? _userId => _userManager.GetUserId(User);
    public TaskerItemsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: api/TaskerItem
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskerItemDto>>> GetTaskerItemAsync(CancellationToken cancellationToken = default)
    {
        return await _context.TaskerItems
            .Where(d => d.UserId == _userId)
            .Select(d => d.ToDto())
            .ToListAsync(cancellationToken);
    }

    // GET: api/TaskerItem/5
    [HttpGet("{id}")]
    public async Task<ActionResult<TaskerItemDto>> GetTaskerItemAsync(int id, CancellationToken cancellationToken = default)
    {
        var taskeritem = await _context.TaskerItems.FirstOrDefaultAsync(d => d.UserId == _userId && d.Id == id, cancellationToken);

        if (taskeritem == null)
        {
            return NotFound();
        }

        return taskeritem.ToDto();
    }

    // PUT: api/TaskerItem/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutTaskerItemAsync(int? id, TaskerItemDto taskeritemDto, CancellationToken cancellationToken = default)
    {
        if (id != taskeritemDto.Id)
        {
            return BadRequest();
        }

        var taskerItem = await _context.TaskerItems.FirstOrDefaultAsync(d => d.UserId == _userId && d.Id == id, cancellationToken);

        if (taskerItem == null)
        {
            return NotFound();
        }
        else
        {
            taskerItem.Name = taskeritemDto.Name;
            taskerItem.IsCompleted = taskeritemDto.IsCompleted;
        }

        _context.Entry(taskerItem).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!TaskerItemExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/TaskerItem
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<TaskerItemDto>> PostTaskerItemAsync(TaskerItemDto taskeritemDto, CancellationToken cancellationToken = default)
    {
        var taskerItem = new TaskerItem
        {
            IsCompleted = taskeritemDto.IsCompleted,
            Name = taskeritemDto.Name,
            UserId = _userId
        };

        _context.TaskerItems.Add(taskerItem);
        await _context.SaveChangesAsync(cancellationToken);

        return CreatedAtAction("GetTaskerItem", new { id = taskerItem.Id }, taskerItem.ToDto());
    }

    // DELETE: api/TaskerItem/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTaskerItemAsync(int? id, CancellationToken cancellationToken = default)
    {
        var taskeritem = await _context.TaskerItems.FirstOrDefaultAsync(d => d.UserId == _userId && d.Id == id, cancellationToken);
        if (taskeritem == null)
        {
            return NotFound();
        }

        _context.TaskerItems.Remove(taskeritem);
        await _context.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    private bool TaskerItemExists(int? id)
    {
        return _context.TaskerItems.Any(e => e.Id == id && e.UserId == _userId);
    }
}
