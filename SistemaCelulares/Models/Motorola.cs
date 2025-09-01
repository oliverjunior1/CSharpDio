public class Motorola : Celular
{
    public Motorola(string modelo) : base("Motorola", modelo) { }

    public override void Ligar()
    {
        Console.WriteLine("Motorola ligando com Hello Moto!");
    }

    public override void EnviarMensagem(string mensagem)
    {
        Console.WriteLine($"Motorola enviando SMS: {mensagem}");
    }
}