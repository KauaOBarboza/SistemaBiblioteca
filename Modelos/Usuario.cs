using System;
using System.Collections.Generic;
using System.Text;

namespace SitemaBiblioteca.Modelos;

internal class Usuario
{
    public Usuario(string nome, string email, string senha, int id)
    {
        Nome = nome;
        Email = email;
        Senha = senha;
        Identificador = id;
        PossuiLivro = false;
    }

    public string Nome { get; }
    public string Email { get; }
    public string Senha { get; }
    public int Identificador { get; }
    public bool PossuiLivro { get; set; }
}
