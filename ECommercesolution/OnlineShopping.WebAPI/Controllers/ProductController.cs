using Microsoft.AspNetCore.Mvc;

namespace OnlineShopping.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<string>> Get()
        {
            // TODO: Replace with actual product data
            return new string[] { "Product1", "Product2" };
        }

        [HttpGet("{id}")]
        public ActionResult<string> Get(int id)
        {
            // TODO: Replace with actual product lookup
            return $"Product {id}";
        }

        [HttpPost]
        public ActionResult<string> Post([FromBody] string value)
        {
            // TODO: Implement product creation
            return CreatedAtAction(nameof(Get), new { id = 1 }, value);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] string value)
        {
            // TODO: Implement product update
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            // TODO: Implement product deletion
            return NoContent();
        }
    }
}
