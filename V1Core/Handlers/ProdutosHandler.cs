using Models.Models;
using Microsoft.EntityFrameworkCore;

public class ProdutosHandler
{

    public HandlerFactory _handlerFactory;

    public ProdutosHandler(HandlerFactory handlerFactory)
    {
        _handlerFactory = handlerFactory;
    }

    public async Task<List<Produtos>> ListarProdutos()
    {
        try
        {
            return await _handlerFactory.Context.Produtos.ToListAsync();

        }
        catch (Exception ex)
        {
            throw new Exception($"Erro ao listar produtos: {ex.Message}");
        }
    }

    public async Task<Produtos?> ListarProduto(int id)
    {
        try
        {
            return await _handlerFactory.Context.Produtos.FindAsync(id);
        }
        catch (Exception ex)
        {
            throw new Exception($"Erro ao listar produto: {ex.Message}");
        }
    }

    public async Task<Produtos> AdicionarProduto(Produtos produto)
    {
        try
        {
            _handlerFactory.Context.Produtos.Add(produto);
            await _handlerFactory.Context.SaveChangesAsync();
            return produto;
        }
        catch (Exception ex)
        {
            throw new Exception($"Erro ao adicionar produto: {ex.Message}");
        }
    }

    public async Task<Produtos> AtualizarProduto(Produtos produto)
    {
        try
        {
            _handlerFactory.Context.Produtos.Update(produto);
            await _handlerFactory.Context.SaveChangesAsync();
            return produto;
        }
        catch (Exception ex)
        {
            throw new Exception($"Erro ao atualizar produto: {ex.Message}");
        }
    }

    public async Task<bool> RemoverProduto(int id)
    {
        try
        {
            var produto = await _handlerFactory.Context.Produtos.FindAsync(id);
            if (produto == null)
            {
                return false;
            }
            _handlerFactory.Context.Produtos.Remove(produto);
            await _handlerFactory.Context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception($"Erro ao remover produto: {ex.Message}");
        }
    }

    public async Task<List<Produtos>> ListarProdutosPorCategoria(int categoriaId)
    {
        try
        {
            return await _handlerFactory.Context.Produtos
                .Where(p => p.CategoriaId == categoriaId)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            throw new Exception($"Erro ao listar produtos por categoria: {ex.Message}");
        }
    }


}
