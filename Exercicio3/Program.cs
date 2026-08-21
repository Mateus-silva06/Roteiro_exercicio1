using System.Net;

public class Produtos
{
    public string nome;
    public double preco;
    public int quantidade;

    public void ExibirDados()
    {
        Console.WriteLine($"{nome} = valor: R${preco}, disponivel no estoque: {quantidade}");
    }
    public void CalcularValorTotal(double valortotal)
    {
        Console.WriteLine($"o valor total de todos os {nome} é de R${valortotal}");
    }
}
public class Produtos2
{
    public string nome;
    public double preco;
    public int quantidade;

    public void ExibirDados()
    {
        Console.WriteLine($"{nome} = valor: {preco}, disponivel no estoque: {quantidade}");
    }
    public void CalcularValorTotal(double valortotal)
    {
        Console.WriteLine($"o valor total de todos os {nome} é de R${valortotal}");
    }
}
public class Produtos3
{
    public string nome;
    public double preco;
    public int quantidade;

    public void ExibirDados()
    {
        Console.WriteLine($"{nome} = valor: {preco}, disponivel no estoque: {quantidade}");
    }
    public void CalcularValorTotal(double valortotal)
    {
        Console.WriteLine($"o valor total de todos os {nome} é de R${valortotal}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        
        Produtos p1 = new Produtos();
        p1.nome = "shape Element";
        p1.preco = 369.90;
        p1.quantidade = 5; 
        p1.ExibirDados();
        p1.CalcularValorTotal(p1.preco * p1.quantidade);

        Produtos2 p2 = new Produtos2();
        p2.nome = "shape DGK";
        p2.preco = 400.00;
        p2.quantidade = 3;
        p2.ExibirDados();
        p2.CalcularValorTotal(p2.preco * p2.quantidade);

        Produtos3 p3= new Produtos3();
        p3.nome = "shape Santa Cruz";
        p3.preco = 179.90;
        p3.quantidade = 7;
        p3.ExibirDados();
        p3.CalcularValorTotal(p3.preco * p3.quantidade);

    }
}