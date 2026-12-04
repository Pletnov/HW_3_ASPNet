using HW_3.Models;
using HW_3.Models.Filters;
using Microsoft.AspNetCore.Mvc;

namespace HW_3.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MessagesController : ControllerBase
{
    private static List<Message> messages = new List<Message>();

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(messages);
    }
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var message = messages.FirstOrDefault(m => m.Id == id);
        if (message == null)
        {
            return NotFound();
        }
        return Ok(message);
    }
    [HttpGet("from/{from}")]
    public async Task<IActionResult> GetByFrom([FromRoute] string from)
    {
        var messages_from = messages.Where(m => m.From.Equals(from, StringComparison.OrdinalIgnoreCase)).ToList();
        return Ok(messages_from);
    }
    [HttpGet("to/{to}")]
    public async Task<IActionResult> GetByTo([FromRoute] string to)
    {
        var messages_to = messages.Where(m => m.To.Equals(to, StringComparison.OrdinalIgnoreCase));
        return Ok(messages_to);
    }
    [HttpGet("delivered/{delivered}")]
    public async Task<IActionResult> GetByDelivery([FromRoute] bool delivered)
    {
        var messages_del = messages.Where(m => m.Delivered.Equals(delivered));
        return Ok(messages_del);
    }



    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteById([FromRoute] int id)
    {
        var messageToDelete = messages.FirstOrDefault(m => m.Id == id);
        if(messageToDelete == null)
        {
            return NotFound();
        }
        messages.Remove(messageToDelete);
        return NoContent();
    }

    [HttpPost]
    public async Task<IActionResult> CreateMessage([FromBody] Message message) {
        Random random = new Random();
        message.Id = messages.Count() > 0 ? messages.Max(m => m.Id) + 1 : 1;
        message.Date = DateTime.Now;
        message.Delivered = random.Next(0, 2) == 1 ? true : false;
        messages.Add(message);
        return Ok(message);
    }





    [HttpGet("filter")]
    public async Task<IActionResult> FilterMessages([FromQuery] MessageFilter filter)
    {
        var filteredMessages = messages.AsQueryable();

        if(!string.IsNullOrEmpty(filter.From))
        {
            filteredMessages = filteredMessages.Where(f => f.From.Equals(filter.From, StringComparison.OrdinalIgnoreCase));
        }
        if(filter.Date.HasValue)
        {
            filteredMessages = filteredMessages.Where(f => f.Date.Date == filter.Date.Value.Date);
        }
        if(!string.IsNullOrEmpty(filter.Text))
        {
            filteredMessages = filteredMessages.Where(f => f.Text.Contains(filter.Text, StringComparison.OrdinalIgnoreCase));
        }
        if(!string.IsNullOrEmpty(filter.To))
        {
            filteredMessages = filteredMessages.Where(f => f.To.Equals(filter.To, StringComparison.OrdinalIgnoreCase));
        }
        if(filter.Delivered.HasValue)
        {
            filteredMessages = filteredMessages.Where(f => f.Delivered == filter.Delivered.Value);
        }
        return Ok(filteredMessages.ToList());
    }

}
