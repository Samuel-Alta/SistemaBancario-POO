Console.WriteLine("---Testando conta bancária---");
ContaBancaria minhaConta = new ContaBancaria(500m);
Console.WriteLine($"Saldo inicial: {minhaConta.Saldo}");
minhaConta.Sacar(200m);
minhaConta.Sacar(1000m);
minhaConta.Sacar(-50m);

Console.WriteLine("---Testando conta corrente---");
ContaCorrente minhaContaCorrente = new ContaCorrente(500m);
minhaContaCorrente.Sacar(200m);

Console.WriteLine("---Testando Tributação (Polimorfismo com interface)---");
SeguroDeVida meuSeguro = new SeguroDeVida();

List<ITributavel> itensTributaveis = new List<ITributavel>();
itensTributaveis.Add(minhaContaCorrente);
itensTributaveis.Add(meuSeguro);

foreach (ITributavel item in itensTributaveis)
{
    Console.WriteLine($"Valor a ser tributado: R${item.CalcularTributo()}");
    Console.WriteLine($"Tributo calculado: {item.CalcularTributo()}");
}

public interface ITributavel
{
    decimal CalcularTributo();
}
public class ContaBancaria
{
    public decimal Saldo { get; protected set; }


    public ContaBancaria(decimal depositoInicial)
    {
        if (depositoInicial < 0)
        {
            Saldo = 0;
        }
        else
        {
            Saldo = depositoInicial;
        }
    }
    public virtual void Sacar(decimal valor)
    {
        if (valor <= 0)
        {
            Console.WriteLine("Digite um valor válido para saque.");
        }
        else if (valor > Saldo)
        {
            Console.WriteLine("Saldo insuficiente para realizar o saque.");
        }
        else
        {
            Saldo -= valor;
            Console.WriteLine($"Saque de {valor} realizado com sucesso. Saldo atual: {Saldo}");
        }
    }
}
public class ContaCorrente : ContaBancaria, ITributavel
{
    public ContaCorrente(decimal depositoInicial) : base(depositoInicial)
    { }
    public override void Sacar(decimal valor)
    {
        decimal taxaSaque = 5m;

        if (valor <= 0)
        {
            Console.WriteLine("Digite um valor válido para saque.");
        }
        else if (valor + taxaSaque > Saldo)
        {
            Console.WriteLine("Saldo insuficiente para realizar o saque com a taxa.");
        }
        else
        {
            Saldo -= (valor + taxaSaque);
            Console.WriteLine($"Saque de {valor} realizado com sucesso. Taxa de saque: {taxaSaque}. Saldo atual: {Saldo}");
        }
    }
    public decimal CalcularTributo()
    {
        return Saldo * 0.02m;
    }
}
public class SeguroDeVida : ITributavel
{
    public decimal CalcularTributo()
    {
        return 42m;
    }
}