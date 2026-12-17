using System;
using System.Collections.Generic;
using System.Text;

namespace SitemaBiblioteca.Modelos;

internal class Admin : Usuario
{
    public Admin(string nome, string email, string senha, int id) : base(nome, email, senha, id)
    {
    }
}
