using SitemaBiblioteca.Servicos;

namespace SitemaBiblioteca.Modelos;

internal class Livro
{
    public Livro(string nome, string autor, string descricao, 
        int anoLancamento, string editora, Biblioteca biblioteca)
    {
        Nome = nome;
        Autor = autor;
        Descricao = descricao;
        AnoLancamento = anoLancamento;
        Editora = editora;
        Disponivel = true;
        IdentificadorLivro = biblioteca.Livros.Count + 1;

    }

    public string Nome { get; }
    public string Autor { get; }
    public string Descricao { get; }
    public int AnoLancamento { get; }
    public string Editora { get; }
    public bool Disponivel { get; private set; }
    public int IdentificadorLivro { get; }

    public void EmprestarLivro()
    {
        Disponivel = false;
    }

    public void DevolverLivro()
    {
        Disponivel = true;
    }
}
