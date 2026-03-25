using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SustentavelApi.Data; 
using SustentavelApi.Models;

namespace sustentavelapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SustentabilidadeController : ControllerBase
    {
        private readonly AppDbContext _context;
        
        public SustentabilidadeController(AppDbContext context)
        { 
        _context = context;
        }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AcaoSustentavel>>> GetAcoes()
    {
        return await _context.AcoesSustentaveis.ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<AcaoSustentavel>> PostAcao(AcaoSustentavel acao)
    {
        _context.AcoesSustentaveis.Add(acao);
        await _context.SaveChangesAsync();
        return Ok(acao);
    }
    }
}