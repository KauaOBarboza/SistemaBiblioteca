using SitemaBiblioteca.Servicos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SitemaBiblioteca.Modelos;

internal class Emprestimo
{
    public Emprestimo(Livro livro, Usuario usuario, Biblioteca biblioteca)
    {
        Livro = livro;
        Usuario = usuario;
        IdentificadorEmprestimo = biblioteca.Emprestimos.Count + 1;
        DataEmprestimo = DateTime.Now;
        Ativo = true;
    }

    public Livro Livro { get; }
    public Usuario Usuario { get; }
    public int IdentificadorEmprestimo { get; }
    public DateTime DataEmprestimo { get; }
    public DateTime DataDevolucao { get; private set; }
    public bool Ativo { get; private set; }

    public void RegistrarDataDevolucao()
    {
        DataDevolucao = DateTime.Now;
        Ativo = false;
    }

}
