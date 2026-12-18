using System;
using System.Collections.Generic;
using System.Text;
using SitemaBiblioteca.Modelos;

namespace SitemaBiblioteca.Servicos;

internal class Biblioteca
{

    public Dictionary<Usuario, Livro> LivroDoUsuario { get; } = new()
    {
        { new Admin ("Admin", "admin@gmail.com", "adm123"), null }
    };

    public void AdicionarUsuario(Usuario usuario)
    {
        LivroDoUsuario.Add(usuario, null);
    }

}
