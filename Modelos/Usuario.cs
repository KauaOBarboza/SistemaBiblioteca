using SitemaBiblioteca.Servicos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SitemaBiblioteca.Modelos;

internal class Usuario
{
    public Usuario(string nome, string email, string senha, Biblioteca biblioteca)
    {
        Nome = nome;
        Email = email;
        Senha = senha;
        PossuiLivro = false;
        IdentificadorUsuario = biblioteca.Usuarios.Count + 1;
        LivrosUsuario = new();
    }


    public List<Livro> LivrosUsuario { get; set; }
    public string Nome { get; }
    public string Email { get; }
    public string Senha { get; }
    public int IdentificadorUsuario { get; }
    public bool PossuiLivro { get; set; }
}
