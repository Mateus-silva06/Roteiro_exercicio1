public class ContaBancaria
{
    public string titular;
    public int numeroConta;
    public double saldo;
    
    public void DepositarValor(double valorDep)
    {
        if(valorDep <= 0)
        {
            Console.WriteLine("Não é possivel depositar valor negativo!"); 
        }
        else
        {
            Console.WriteLine($"o valor de R${valorDep} foi depositado com sucesso!! ");
            saldo += valorDep;
        }        
    }
    public void Sacar(double Saque)
    {
        if (Saque > saldo )
        {
            Console.WriteLine("Saldo insuficiente para saque!");
        }
        else if(Saque < 0)
        {
            Console.WriteLine("Não é possivel sacar valor negativo! ");
        }
        else
        {
            Console.WriteLine($"Saque de R${Saque} feito com sucesso!");
            saldo -= Saque;
        }
    }
    public void ExibirSaldo()
    {
        Console.WriteLine($"ola {titular} , conta: {numeroConta} , seu saldo é de: R${saldo} ");
        Console.WriteLine("Proxima conta: ");
    }
}
class Program
{
    static void Main(string[] args)
    {
        ContaBancaria cb = new ContaBancaria();
        cb.titular = "mateus";
        cb.numeroConta = 3011;
        cb.saldo = 5500.50;
        cb.DepositarValor(900.50);
        cb.Sacar(-500);
        cb.ExibirSaldo();

        ContaBancaria cb2 = new ContaBancaria();
        cb2.titular = "josefaldo";
        cb2.numeroConta = 5291;
        cb2.saldo = 10000;
        cb2.DepositarValor(500);
        cb2.Sacar(7000);
        cb2.ExibirSaldo();
    }
}