using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FinanceWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        //add all product related apis here
        private readonly IConfiguration _configuration;
        public ProductsController()
        {

        }

        [Microsoft.AspNetCore.Authorization.AllowAnonymous]
        [HttpPut("auto-update-getepay-status")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
    }
}
