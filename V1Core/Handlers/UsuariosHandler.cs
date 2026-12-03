using Microsoft.EntityFrameworkCore;
using Models.Models;
public class UsuariosHandler
{

    public HandlerFactory _handlerFactory;
    public UsuariosHandler(HandlerFactory handlerFactory)
    {
        _handlerFactory = handlerFactory;
    }


    public async Task<List<Usuarios>> ListarUsuarios()
    {
        try {
            return await _handlerFactory.Context.Usuarios.ToListAsync();
        }catch(Exception ex)
        {
            throw new Exception($"Erro ao listar usuários: {ex.Message}");
        }

    }

    public async Task<Usuarios?> ListarUsuario(int id)
    {
        try
        {
            return await _handlerFactory.Context.Usuarios.FindAsync(id);
        }
        catch (Exception ex)
        {
            throw new Exception($"Erro ao listar usuário: {ex.Message}");
        }
    }

    public async Task<Usuarios> AdicionarUsuario(Usuarios usuario)
    {
        try
        {
            _handlerFactory.Context.Usuarios.Add(usuario);
            await _handlerFactory.Context.SaveChangesAsync();
            return usuario;
        }
        catch (Exception ex)
        {
            throw new Exception($"Erro ao adicionar usuário: {ex.Message}");
        }
    }

    public async Task<Usuarios> AtualizarUsuario(Usuarios usuario)
    {
        try
        {
            _handlerFactory.Context.Usuarios.Update(usuario);
            await _handlerFactory.Context.SaveChangesAsync();
            return usuario;
        }
        catch (Exception ex)
        {
            throw new Exception($"Erro ao atualizar usuário: {ex.Message}");
        }
    }

    public async Task<bool> InativarUsuario(int id)
    {
        try
        {
            var usuario = await _handlerFactory.Context.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return false;
            }
            usuario.Ativo = false;
            _handlerFactory.Context.Usuarios.Update(usuario);
            await _handlerFactory.Context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception($"Erro ao inativar usuário: {ex.Message}");
        }
    }
}