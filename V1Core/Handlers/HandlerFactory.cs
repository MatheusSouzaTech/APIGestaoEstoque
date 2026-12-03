using System;
using System.Collections.Generic;
using System.Text;


public class HandlerFactory
{
    public AppDbContext Context;
    public HandlerFactory(AppDbContext context)
    {
        Context = context;
    }

    public ProdutosHandler _produtosHandler;
    public ProdutosHandler ProdutosHandler => _produtosHandler ?? (_produtosHandler = new ProdutosHandler(this));

    public UsuariosHandler _usuariosHandler;
    public UsuariosHandler UsuariosHandler => _usuariosHandler ?? (_usuariosHandler = new UsuariosHandler(this));

    public MovimentacoesHandler _MovimentacoesHandler;
    public MovimentacoesHandler MovimentacoesHandler => _MovimentacoesHandler ?? (_MovimentacoesHandler = new MovimentacoesHandler(this));
}
