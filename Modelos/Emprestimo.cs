using System;
using System.Collections.Generic;
using System.Text;

namespace SitemaBiblioteca.Modelos;

internal class Emprestimo
{
    public Emprestimo(Livro livro, Usuario usuario, int idEmprestimo)
    {
        Livro = livro;
        Usuario = usuario;
        IdEmprestimo = idEmprestimo;

        if(Usuario.PossuiLivro)
        {
            Console.WriteLine("Voce já possui um livro, não é possivel ter mais de uma vez!");
        }
        else
        {
            Livro.EmprestarLivro();
            Usuario.PossuiLivro = true;
        }
    }

    public Livro Livro { get; }
    public Usuario Usuario { get; }
    public int IdEmprestimo { get; }

}
