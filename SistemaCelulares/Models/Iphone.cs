public class Iphone : Celular
{
    public Iphone(string modelo) : base("Apple", modelo) { }

    public override void Ligar()
    {
        Console.WriteLine("iPhone ligando com som clássico da Apple...");
    }

    public override void EnviarMensagem(string mensagem)
    {
        Console.WriteLine($"iMessage enviado: {mensagem}");
    }
}