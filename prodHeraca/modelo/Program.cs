using prodHeraca.Modelo; // Deve corresponder ao namespace definido em Funcionario e Vendedor

public class Program
{
    public static void Main(string[] args)
    {
        Funcionario f1 = new Funcionario("nikolas", 12500.00);
        f1.ExibirDadosBasicos();

        Vendedor v = new Vendedor("Tobias", 2200, 7800.00);
        v.ExibirDadosBasicos();
    }
}