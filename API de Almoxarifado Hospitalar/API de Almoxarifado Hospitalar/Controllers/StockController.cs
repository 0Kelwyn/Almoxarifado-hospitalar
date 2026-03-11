using HospitalWarehouse.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace HospitalWarehouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StockController : ControllerBase
{
    private static List<StockItem> stock = new List<StockItem>();

    [HttpPost]
    public IActionResult AddItem([FromBody] AddItemRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Description))
        {
            return BadRequest("A descrição do item é obrigatória.");
        }

        if (request.Quantity < 0)
        {
            return BadRequest("Não pode adicionar item com quantidade negativa.");
        }

        var item = new StockItem
        {
            Description = request.Description,
            Quantity = request.Quantity
        };

        stock.Add(item);
        return Ok(item);
    }

    [HttpPatch("{id}/remove")]
    public IActionResult RemoveItem(Guid id, [FromBody] RemoveItemRequest request)
    {
        var item = stock.FirstOrDefault(x => x.Id == id);

        if (item == null)
        {
            return NotFound("Item não encontrado.");
        }

        if (request.Quantity < 0)
        {
            return BadRequest("Não pode remover quantidade negativa.");
        }

        if (item.Quantity - request.Quantity < 0)
        {
            return BadRequest("Não é possível remover essa quantidade, pois o estoque ficaria negativo.");
        }

        item.Quantity -= request.Quantity;
        return Ok(item);
    }

    [HttpGet]
    public IActionResult GetAll([FromQuery] string? description)
    {
        var result = stock.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(description))
        {
            result = result.Where(x => x.Description.Contains(description, StringComparison.OrdinalIgnoreCase));
        }

        return Ok(result);
    }
}