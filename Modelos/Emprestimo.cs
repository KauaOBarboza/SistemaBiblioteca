using SitemaBiblioteca.Servicos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SitemaBiblioteca.Modelos;

internal class Emprestimo
{
    public Emprestimo(Livro livro, Usuario usuario, Biblioteca biblioteca, string dataEmprestimo)
    {
        Livro = livro;
        Usuario = usuario;
        IdentificadorEmprestimo = biblioteca.Emprestimos.Count + 1;
        DataEmprestimo = dataEmprestimo;
        Ativo = true;
    }

    public Livro Livro { get; }
    public Usuario Usuario { get; }
    public int IdentificadorEmprestimo { get; }
    public string DataEmprestimo { get; }
    public string DataDevolucao { get; private set; }
    public bool Ativo { get; private set; }

    public void RegistrarDataDevolucao(string dataDevolucao)
    {
        DataDevolucao = dataDevolucao;
        Ativo = false;
    }

}
