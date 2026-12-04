
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class UsuariosController : BaseController
{
    public UsuariosController(HandlerFactory handlerFactory) : base(handlerFactory)
    {
    }
    [HttpGet]
    public async Task<IActionResult> GetUsuarios()
    {
        var usuarios = await HandlerFactory.UsuariosHandler.ListarUsuarios();
        return Ok(usuarios);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetUsuario(int id)
    {
        var usuario = await HandlerFactory.UsuariosHandler.ObterUsuario(id);
        if (usuario == null)
        {
            return NotFound();
        }
        return Ok(usuario);
    }
    [HttpPost]
    public async Task<IActionResult> CreateUsuario([FromBody] Models.Models.Usuarios usuario)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        var createdUsuario = await HandlerFactory.UsuariosHandler.AdicionarUsuario(usuario);
        return CreatedAtAction(nameof(GetUsuario), new { id = createdUsuario.Id }, createdUsuario);
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUsuario(int id, [FromBody] Models.Models.Usuarios usuario)
    {
        if (id != usuario.Id)
        {
            return BadRequest("ID mismatch");
        }
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        var updatedUsuario = await HandlerFactory.UsuariosHandler.AtualizarUsuario(usuario);
        if (updatedUsuario == null)
        {
            return NotFound();
        }
        return Ok(updatedUsuario);
    }
}
