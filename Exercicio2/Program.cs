using System.Net.NetworkInformation;

public class Fantasminhas
{
    string Habilidade = "Comer", Nick = "ant-pacman", Cor = "vermelho";

    public void GerarFantasma()
    {
        Console.WriteLine($"{Nick}, {Cor}, {Habilidade}");
    }

    public void Mover(string direçao)
    {

        Console.WriteLine($"{Nick} se moveu para {direçao}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Fantasminhas F = new Fantasminhas();
        F.GerarFantasma();
        F.Mover("direita");

    }
}