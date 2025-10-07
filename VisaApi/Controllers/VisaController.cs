using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VisaApi.Data;
using VisaApi.Models;

namespace VisaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VisaController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VisaController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> AddVisaRule(VisaRule rule)
        {
            _context.VisaRules.Add(rule);
            await _context.SaveChangesAsync();
            return Ok(rule);
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.VisaRules.ToList());
        }
    }
}
