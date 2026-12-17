using System;
using System.Collections.Generic;
using System.Text;
using SitemaBiblioteca.Modelos;

namespace SitemaBiblioteca.Servicos;

internal class Biblioteca
{
    public Dictionary<Usuario, Livro> LivroDoUsuario { get; set; } = new();
}
