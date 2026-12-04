using Microsoft.EntityFrameworkCore;
using Models.Models;

public class MovimentacoesHandler
{
    public HandlerFactory _handlerFactory;

    public MovimentacoesHandler(HandlerFactory handlerFactory)
    {
        _handlerFactory = handlerFactory;
    }


    public async Task<List<HistoricoMovimentacoes>> ListarMovimentacoes()
    {
        return await _handlerFactory.Context.HistoricoMovimentacoes.ToListAsync();
    }

    public async Task<HistoricoMovimentacoes> ObterHistoricoMovimentacaoPorId(int id)
    {
        return await _handlerFactory.Context.HistoricoMovimentacoes.FindAsync(id);
    }

    public async Task<HistoricoMovimentacoes> AdicionarMovimentacao(HistoricoMovimentacoes movimentacao)
    {
        _handlerFactory.Context.HistoricoMovimentacoes.Add(movimentacao);
        await _handlerFactory.Context.SaveChangesAsync();
        return movimentacao;
    }

    public async Task<HistoricoMovimentacoes> ListarHistoricoMovimentacoesPorProdutoId(int produtoId)
    {
        return await _handlerFactory.Context.HistoricoMovimentacoes
            .FirstOrDefaultAsync(p => p.ProdutoId == produtoId);
    }

    public async Task<List<HistoricoMovimentacoes>> ListarHistoricoMovimentacoesPorUsuario(int idUsuarioResponsavel)
    {
        return await _handlerFactory.Context.HistoricoMovimentacoes
            .Where(m => m.IdUsuarioResponsavel == idUsuarioResponsavel)
            .ToListAsync();
    }

}