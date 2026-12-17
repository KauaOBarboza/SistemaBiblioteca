using System;
using System.Collections.Generic;
using System.Text;

namespace SitemaBiblioteca.Modelos;

internal class Cliente : Usuario
{
    public Cliente(string nome, string email, string senha, string telefone, string endereco, int id) : 
        base(nome, email, senha, id)
    {
        Telefone = telefone;
        Endereco = endereco;
    }

    public string Telefone { get; }
    public string Endereco { get; }
}
