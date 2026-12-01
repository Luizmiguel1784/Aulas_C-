using System;

public class Program
{
    public static void Main()
    {
        // List<string> produtos = new List<string>();
         List<int> numeros = new List<int>();
        // for (int i = 0; i < 5; i++)
        // {
        //     Console.WriteLine("Digite um produto");
        //     produtos.Add(Console.ReadLine());
        // }
        // Console.WriteLine(produtos.Count);
        // foreach(var prod in produtos)
        // Console.WriteLine(prod);
        
         for (int i = 0; i < 10; i++)
        {
            Console.WriteLine("Digite um produto");
            numeros.Add(int.Parse(Console.ReadLine()));
        }
        Console.WriteLine("=================================================");
        foreach (var num in numeros)
        {
            Console.WriteLine(num);
        }
       
        var listaDecrescente = numeros.OrderDescending();
        var listaCrescente = numeros.Order();

        
        Console.WriteLine("=================================================");
        foreach (var num in listaDecrescente)
        {
            Console.WriteLine(num);
        }
        Console.WriteLine("=================================================");
        foreach (var num in listaCrescente)
        {
            Console.WriteLine(num);
        }

    }
}