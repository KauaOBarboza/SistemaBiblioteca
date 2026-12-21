using SitemaBiblioteca.Servicos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SitemaBiblioteca.Modelos;

internal class Emprestimo
{
    public Emprestimo(Livro livro, Usuario usuario, Biblioteca biblioteca)
    {
        Livro = livro;
        Usuario = usuario;
        IdentificadorEmprestimo = biblioteca.Emprestimos.Count + 1;
    }

    public Livro Livro { get; }
    public Usuario Usuario { get; }
    public int IdentificadorEmprestimo { get; }

}
