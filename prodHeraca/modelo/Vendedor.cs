using System;
using System.Collections.Generic;
using System.Text;

namespace prodHeraca.Modelo;

internal class Vendedor : Funcionario
{
    public double Comissao{get; set;}
    public Vendedor(string nome, double salarioBase) : base(nome, salarioBase)
    {
        this.Comissao = comissao;
    }
    public override void ExibirDadosBasicos()
    {
        Console.WriteLine($"Nome: {this.Nome}, Salário Base: R${this.SalarioBase} Comissão: R${this.Comissao}");
    }
}