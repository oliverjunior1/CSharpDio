public class Samsung : Celular
{
    public Samsung(string modelo) : base("Samsung", modelo) { }

    public override void Ligar()
    {
        Console.WriteLine("Samsung ligando com animação Galaxy...");
    }

    public override void EnviarMensagem(string mensagem)
    {
        Console.WriteLine($"Samsung enviando mensagem: {mensagem}");
    }
}