using Microsoft.AspNetCore.Mvc;
using Models.Models;

[ApiController]
[Route("api/[controller]")]
public class MovimentacoesController : BaseController
{
    public MovimentacoesController(HandlerFactory handlerFactory) : base(handlerFactory)
    {
    }
    [HttpGet]
    public async Task<IActionResult> GetMovimentacoes()
    {
        var movimentacoes = await HandlerFactory.MovimentacoesHandler.ListarMovimentacoes();
        return Ok(movimentacoes);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetMovimentacao(int id)
    {
        var movimentacao = await HandlerFactory.MovimentacoesHandler.ObterHistoricoMovimentacaoPorId(id);
        if (movimentacao == null)
        {
            return NotFound();
        }
        return Ok(movimentacao);
    }

    [HttpGet("produto/{produtoId}")]
    public async Task<IActionResult> GetMovimentacoesPorProduto(int produtoId)
    {
        var movimentacoes = await HandlerFactory.MovimentacoesHandler.ListarHistoricoMovimentacoesPorProdutoId(produtoId);
        return Ok(movimentacoes);
    }

    [HttpGet("usuario/{idUsuarioResponsavel}")]
    public async Task<IActionResult> GetMovimentacoesPorUsuario(int idUsuarioResponsavel)
    {
        var movimentacoes = await HandlerFactory.MovimentacoesHandler.ListarHistoricoMovimentacoesPorUsuario(idUsuarioResponsavel);
        return Ok(movimentacoes);
    }

    [HttpPost]
    public async Task<IActionResult> PostMovimentacao(HistoricoMovimentacoes movimentacao)
    {
        var addedMovimentacao = await HandlerFactory.MovimentacoesHandler.AdicionarMovimentacao(movimentacao);
        return CreatedAtAction(nameof(GetMovimentacao), new { id = addedMovimentacao.Id }, addedMovimentacao);
    }
}
