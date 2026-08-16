using System.ComponentModel.Design;

public class Pessoa
{
    public string Nome, Cargo;
    public int Idade;


    public void Apresentar()
    {
        Console.WriteLine($"ola meu nome é {Nome} e tenho {Idade} anos de idade, meu cargo é {Cargo} ");
    }
    public void Salario()
    {
        if (Cargo == "desenvolvedor")
        {
            Console.WriteLine("o salario de dev é 5000");
        }
        else if (Cargo == "estagiario")
        {
            Console.WriteLine("o salario de estagiario é de 100");
        }
        else
        {
            Console.WriteLine("o salario de gerente é de 10000");
        }
    }
}

public class Pessoa2
{
        public string Nome, Cargo;
        public int Idade;

        public void Apresentar()
        {
            Console.WriteLine($"ola meu nome é {Nome} e tenho {Idade} de idade, meu cargo é {Cargo} ");
        }
        public void Salario()
        {
            if (Cargo == "desenvolvedor")
            {
                Console.WriteLine("o salario de dev é 5000");
            }
            else if (Cargo == "estagiario")
            {
                Console.WriteLine("o salario de estagiario é de 100");
            }
            else
            {
                Console.WriteLine("o salario de gerente é de 10000");
            }
        }
}

public class Pessoa3
{
        public string Nome, Cargo;
        public int Idade;

        public void Apresentar()
        {
            Console.WriteLine($"ola meu nome é {Nome} e tenho {Idade} de idade, meu cargo é {Cargo} ");
        }
        public void Salario()
        {
            if (Cargo == "desenvolvedor")
            {
                Console.WriteLine("o salario de dev é 5000");
            }
            else if (Cargo == "estagiario")
            {
                Console.WriteLine("o salario de estagiario é de 100");
            }
            else
            {
                Console.WriteLine("o salario de gerente é de 10000");
            }
        }

}
    public class Program
    {
        public static void Main()
        {
            Pessoa p1 = new Pessoa();
            p1.Nome = "Mateus";
            p1.Idade = 19;
            p1.Cargo = "desenvolvedor";
            p1.Apresentar();
            p1.Salario();

            Pessoa2 p2 = new Pessoa2();
            p2.Nome = "Cleber";
            p2.Idade = 20;
            p2.Cargo = "estagiario"; 
            p2.Apresentar();
            p2.Salario();

            Pessoa3 p3 = new Pessoa3();
            p3.Nome = "Jucelindo";
            p3.Idade = 65;
            p3.Cargo = "gerente";
            p3.Apresentar();
            p3.Salario();

        }
    }
