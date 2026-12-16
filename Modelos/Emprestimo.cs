using System;
using System.Collections.Generic;
using System.Text;

namespace SitemaBiblioteca.Modelos;

internal class Emprestimo
{
    public Emprestimo(Livro livro, Usuario usuario)
    {
        Livro = livro;
        Usuario = usuario;
    }

    public Livro Livro { get; }
    public Usuario Usuario { get; }

    public void RealizarEmprestimo()
    {

    }

}
