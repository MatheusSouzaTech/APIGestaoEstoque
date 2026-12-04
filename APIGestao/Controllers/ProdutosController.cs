using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController : BaseController
{
    public ProdutosController(HandlerFactory handlerFactory) : base(handlerFactory)
    {
    }
    [HttpGet]
    public async Task<IActionResult> GetProdutos()
    {
        var produtos = await HandlerFactory.ProdutosHandler.ListarProdutos();
        return Ok(produtos);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetProduto(int id)
    {
        var produto = await HandlerFactory.ProdutosHandler.ObterProduto(id);
        if (produto == null)
        {
            return NotFound();
        }
        return Ok(produto);
    }
    [HttpPost]
    public async Task<IActionResult> CreateProduto([FromBody] Models.Models.Produtos produto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        var createdProduto = await HandlerFactory.ProdutosHandler.AdicionarProduto(produto);
        return CreatedAtAction(nameof(GetProduto), new { id = createdProduto.Id }, createdProduto);
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduto(int id, [FromBody] Models.Models.Produtos produto)
    {
        if (id != produto.Id)
        {
            return BadRequest("ID mismatch");
        }
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        var updatedProduto = await HandlerFactory.ProdutosHandler.AtualizarProduto(produto);
        if (updatedProduto == null)
        {
            return NotFound();
        }
        return Ok(updatedProduto);
    }
}
