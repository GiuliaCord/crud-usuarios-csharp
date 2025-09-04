using System;
using System.Collections.Generic;

class Program
{
    static List<Usuario> usuarios = new List<Usuario>();

    static void Main(string[] args)
    {
        int opcao = 0;
        do
        {
            Console.WriteLine("\n--- MENU CRUD DE USUÁRIOS ---");
            Console.WriteLine("1 - Cadastrar usuário");
            Console.WriteLine("2 - Listar usuários");
            Console.WriteLine("3 - Editar usuário");
            Console.WriteLine("4 - Excluir usuário");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma opção: ");
            
            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1: Cadastrar(); break;
                case 2: Listar(); break;
                case 3: Editar(); break;
                case 4: Excluir(); break;
                case 0: Console.WriteLine("Encerrando..."); break;
                default: Console.WriteLine("Opção inválida!"); break;
            }

        } while (opcao != 0);
    }

    static void Cadastrar()
    {
        Console.Write("Digite o nome: ");
        string nome = Console.ReadLine();

        Console.Write("Digite o email: ");
        string email = Console.ReadLine();

        usuarios.Add(new Usuario { Nome = nome, Email = email });
        Console.WriteLine("Usuário cadastrado com sucesso!");
    }

    static void Listar()
    {
        Console.WriteLine("\n--- Lista de Usuários ---");
        if (usuarios.Count == 0)
        {
            Console.WriteLine("Nenhum usuário cadastrado.");
        }
        else
        {
            for (int i = 0; i < usuarios.Count; i++)
            {
                Console.WriteLine($"{i} - Nome: {usuarios[i].Nome}, Email: {usuarios[i].Email}");
            }
        }
    }

    static void Editar()
    {
        Listar();
        Console.Write("Digite o índice do usuário que deseja editar: ");
        int indice = int.Parse(Console.ReadLine());

        if (indice >= 0 && indice < usuarios.Count)
        {
            Console.Write("Novo nome: ");
            usuarios[indice].Nome = Console.ReadLine();

            Console.Write("Novo email: ");
            usuarios[indice].Email = Console.ReadLine();

            Console.WriteLine("Usuário atualizado com sucesso!");
        }
        else
        {
            Console.WriteLine("Índice inválido!");
        }
    }

    static void Excluir()
    {
        Listar();
        Console.Write("Digite o índice do usuário que deseja excluir: ");
        int indice = int.Parse(Console.ReadLine());

        if (indice >= 0 && indice < usuarios.Count)
        {
            usuarios.RemoveAt(indice);
            Console.WriteLine("Usuário excluído com sucesso!");
        }
        else
        {
            Console.WriteLine("Índice inválido!");
        }
    }
}
