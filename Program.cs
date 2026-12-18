void ExibirMenuDeOpcoes()
{
    Console.WriteLine("=== COMEX ===");
    Console.WriteLine("Digite 1 para Cadastrar cliente");
    Console.WriteLine("Digite -1 para Sair");
    Console.Write("\nDigite a sua opção: ");

    string opcaoEscolhida = Console.ReadLine()!;
    int opcao = int.Parse(opcaoEscolhida);

    Console.WriteLine($"Você escolheu a opção {opcao}");

    if (opcao == -1)
    {
        Console.WriteLine("COMEX FINALIZADO!");
    }
}

ExibirMenuDeOpcoes();
