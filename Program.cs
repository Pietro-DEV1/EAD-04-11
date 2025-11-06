
        Console.Write("Digite a idade: ");
        int idade = int.Parse(Console.ReadLine());

        if (idade >= 0 && idade <= 11)
        {
            Console.WriteLine("Você está na classe de crianças");
        }
        else if (idade >= 12 && idade <= 17)
        {
            Console.WriteLine("Você está na classe de adolescentes");
        }
        else if (idade >= 18 && idade <= 59)
        {
            Console.WriteLine("Você está na classe de adultos");
        }
        else if (idade >= 60)
        {
            Console.WriteLine("Você está na classe de idosos");
        }
        else
        {
            Console.WriteLine("Insira outra idade");
        }
