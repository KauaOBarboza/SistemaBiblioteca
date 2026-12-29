using SitemaBiblioteca.Modelos;
using SitemaBiblioteca.Menus;
using SitemaBiblioteca.Servicos;

Biblioteca biblioteca = new();

biblioteca.CadastrarLivro(new Livro("Pequeno Principe", "dchj", "hds", 2026, "bsdubdsb", biblioteca),
    new Admin("rdc", "fdc", "fd", biblioteca));
biblioteca.CadastrarLivro(new Livro("The witcher", "dchj", "hds", 2026, "bsdubdsb", biblioteca),
    new Admin("rdc", "fdc", "fd", biblioteca));
biblioteca.CadastrarLivro(new Livro("Diario de um banana", "dchj", "hds", 2026, "bsdubdsb", biblioteca),
    new Admin("rdc", "fdc", "fd", biblioteca));
biblioteca.CadastrarLivro(new Livro("Autentic Games", "dchj", "hds", 2026, "bsdubdsb", biblioteca),
    new Admin("rdc", "fdc", "fd", biblioteca));


Cliente c = new Cliente("kaua", "kaua", "081102", "gbhnj", "ftgyh", biblioteca);
biblioteca.AdicionarUsuario(c);

MenuCliente.Executar(biblioteca, c);

//Livro l1 = new Livro("Harry Potter", "dchj", "hds", 2026, "bsdubdsb", biblioteca);
//biblioteca.CadastrarLivro(l1, new Admin("rdc", "fdc", "fd", biblioteca));


//Cliente c2 = new("Jorge", "email@gmail.com", "123", "11 1234-567", "Rua ficticia 123", biblioteca);
//MenuCliente.Executar(biblioteca, c2);


//Emprestimo e = new(new Livro("hp", "saxs", "vbh", 2026, "tvgb", biblioteca), new Usuario("g", "h", "d", biblioteca), biblioteca);
//Console.WriteLine(e.DataEmprestimo);
//Console.ReadLine();
//e.RegistrarDataDevolucao();
//Console.WriteLine(e.DataDevolucao);

//biblioteca.AdicionarUsuario(new Cliente("kaua", "ksdncj sd", "jhxs", "bdch", "hbdh", biblioteca));
//biblioteca.AdicionarUsuario(new Cliente("kaua", "ksdncj sd", "jhxs", "bdch", "hbdh", biblioteca));
//biblioteca.AdicionarUsuario(new Cliente("kaua", "ksdncj sd", "jhxs", "bdch", "hbdh", biblioteca));

//foreach (var usuario in biblioteca.Usuarios)
//{
//    Console.WriteLine($"Nome: {usuario.Nome}");
//    Console.WriteLine($"Id: {usuario.IdentificadorUsuario}");
//}

//Cliente c1 = new("Kauã", "email@gmail.com", "123", "11 1234-567", "Rua ficticia 123", biblioteca);

//biblioteca.CadastrarLivro(new Livro("Pequeno Principe", "dchj", "hds", 2026, "bsdubdsb", biblioteca));
//biblioteca.CadastrarLivro(new Livro("H.P", "dchj", "hds", 2026, "bsdubdsb", biblioteca));

//foreach (var livro in biblioteca.Livros)
//{
//    Console.WriteLine($"Nome: {livro.Nome}");
//    Console.WriteLine($"Id: {livro.IdentificadorLivro}");
//}

//biblioteca.AdicionarUsuario(new Admin("Admin", "admin@gmail.com", "adm123"));
//biblioteca.LivroDoUsuario.Add(new Admin("Admin", "odmin@gmail.com", "odm123"), null);

//MenuEntrada.Executar(biblioteca);

//Livro l1 = new("Harry potter", "J.K Rolling", "Um jovem descobre que é bruxo", 1990, "Rocco");



//Emprestimo e1 = new(l1, c1, 1);
//Emprestimo e2 = new(l1, c2, 2);
