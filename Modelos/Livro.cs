using SitemaBiblioteca.Servicos;
using System;
using System.Collections.Generic;
using System.Text;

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
        IdentificadorLivro = biblioteca.LivrosDisponiveis.Count + 1;

    }

    public string Nome { get; }
    public string Autor { get; }
    public string Descricao { get; }
    public int AnoLancamento { get; }
    public string Editora { get; }
    public bool Disponivel { get; private set; }
    public int IdentificadorLivro { get; set; }

    public void EmprestarLivro()
    {
        if(!Disponivel)
        {
            Console.WriteLine("Esse livro não esta disponivel no momento. Tente novamente mais tarde!");
        }
        else
        {
            Disponivel = false;
            Console.WriteLine("O livro foi emprestado com sucesso. Boa leitura!");
        } 
    }

    public void DevolverLivro()
    {
        if(Disponivel)
        {
            Console.WriteLine("O livro já estava conosco, não será possivel devolver!");

        }
        else
        {
            Disponivel = true;
            Console.WriteLine("O livro foi devolvido com sucesso. Muito Obrigado!");
        }
    }
}
