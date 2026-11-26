using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjetoFinalPortfolio.Api.Data;
using ProjetoFinalPortfolio.Api.Models.DTOs;
using Microsoft.EntityFrameworkCore;
using ProjetoFinalPortfolio.Api.Models;


namespace ProjetoFinalPortfolio.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            var novoUsuario = new Usuario
            {
                Email = registerDto.Email,
                Senha = registerDto.Senha
              
            };
            _context.Usuario.Add(novoUsuario);
            await _context.SaveChangesAsync();

            return Ok("Usuário registrado com sucesso!");
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            var usuario = await _context.Usuario.FirstOrDefaultAsync(u => u.Email == loginDto.Email && u.Senha == loginDto.Senha);
            if (usuario == null)
            {
                return NotFound("Login inválido.");
            }

            return Ok(new { Email = usuario.Email });
        }

    }

}
