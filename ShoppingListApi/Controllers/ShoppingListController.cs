using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("lists")]
public class ShoppingListController : ControllerBase
{
    private readonly AppDbContext _context;

    public ShoppingListController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public ActionResult<List<ShoppingListItem>> GetAll()
    {
        return Ok(_context.ShoppingListItems.ToList());
    }

    [HttpGet("{id}")]
    public ActionResult<ShoppingListItem> GetById(int id)
    {
        var item = _context.ShoppingListItems.FirstOrDefault(x => x.Id == id);

        if (item == null)
        {
            return NotFound();
        }

        return Ok(item);
    }

    [HttpPost]
    public ActionResult<ShoppingListItem> Create(ShoppingListItem item)
    {
        _context.ShoppingListItems.Add(item);
        _context.SaveChanges();

        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, ShoppingListItem updatedItem)
    {
        var item = _context.ShoppingListItems.FirstOrDefault(x => x.Id == id);

        if (item == null)
        {
            return NotFound();
        }

        item.Name = updatedItem.Name;
        item.Quantity = updatedItem.Quantity;
        item.IsPurchased = updatedItem.IsPurchased;

        _context.SaveChanges();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var item = _context.ShoppingListItems.FirstOrDefault(x => x.Id == id);

        if (item == null)
        {
            return NotFound();
        }

        _context.ShoppingListItems.Remove(item);
        _context.SaveChanges();

        return NoContent();
    }
}