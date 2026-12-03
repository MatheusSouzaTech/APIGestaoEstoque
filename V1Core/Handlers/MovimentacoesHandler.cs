using Microsoft.EntityFrameworkCore;
using Models.Models;

public class MovimentacoesHandler
{
    public HandlerFactory _handlerFactory;

    public MovimentacoesHandler(HandlerFactory handlerFactory)
    {
        _handlerFactory = handlerFactory;
    }


    public async Task<List<HistoricoMovimentacoes>> ListarHistoricoMovimentacoes()
    {
        return await _handlerFactory.Context.HistoricoMovimentacoes.ToListAsync();
    }

    public async Task<HistoricoMovimentacoes> ObterHistoricoMovimentacaoPorId(int id)
    {
        return await _handlerFactory.Context.HistoricoMovimentacoes.FindAsync(id);
    }

    public async Task<HistoricoMovimentacoes> AdicionarHistoricoMovimentacao(HistoricoMovimentacoes movimentacao)
    {
        _handlerFactory.Context.HistoricoMovimentacoes.Add(movimentacao);
        await _handlerFactory.Context.SaveChangesAsync();
        return movimentacao;
    }

    public async Task<HistoricoMovimentacoes> AtualizarHistoricoMovimentacao(HistoricoMovimentacoes movimentacao)
    {
        _handlerFactory.Context.HistoricoMovimentacoes.Update(movimentacao);
        await _handlerFactory.Context.SaveChangesAsync();
        return movimentacao;
    }

    public async Task<bool> RemoverHistoricoMovimentacao(int id)
    {
        var movimentacao = await _handlerFactory.Context.HistoricoMovimentacoes.FindAsync(id);
        if (movimentacao == null)
        {
            return false;
        }
        _handlerFactory.Context.HistoricoMovimentacoes.Remove(movimentacao);
        await _handlerFactory.Context.SaveChangesAsync();
        return true;
    }

    public async Task<HistoricoMovimentacoes> ListarHistoricoMovimentacoesPorProdutoId(int produtoId)
    {
        return await _handlerFactory.Context.HistoricoMovimentacoes
            .FirstOrDefaultAsync(p => p.ProdutoId == produtoId);
    }

    public async Task<List<HistoricoMovimentacoes>> ListarHistoricoMovimentacoesPorUsuario(string usuarioResponsavel)
    {
        return await _handlerFactory.Context.HistoricoMovimentacoes
            .Where(m => m.UsuarioResponsavel == usuarioResponsavel)
            .ToListAsync();
    }

}