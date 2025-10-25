using System;

namespace Atividade_Livro
{
    // Classe Livro (fora da class Program)
    public class Livro
    {
        // Propriedades públicas
        public string Titulo;
        public string Autor;

        // Método para exibir informações do livro
        public void ExibirInfo()
        {
            Console.WriteLine($"\n\tLivro: {Titulo}, Autor: {Autor}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\n\t Sistema de Cadastro de Livros\n");

            // Criando um objeto do tipo Livro
            Livro livro1 = new Livro();

            // Preenchendo as propriedades
            livro1.Titulo = "\n\tInvestidor Inteligente";
            livro1.Autor = "\n\tBenjamin GrahamBenjamin Graham";

            // Chamando o método ExibirInfo()
            livro1.ExibirInfo();

            Console.WriteLine("\n\t--- Testando com outro livro ---\n");

            // Criando e testando com outro livro
            Livro livro2 = new Livro();
            livro2.Titulo = "\n\tPsicologia Financeira";
            livro2.Autor = "\n\tMorgan housel";
            livro2.ExibirInfo();

            Console.WriteLine("\n\tPressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}