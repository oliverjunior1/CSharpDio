public abstract class Celular
{
    public string Marca { get; set; }
    public string Modelo { get; set; }

    public Celular(string marca, string modelo)
    {
        Marca = marca;
        Modelo = modelo;
    }

    public abstract void Ligar();
    public abstract void EnviarMensagem(string mensagem);

    public virtual void ExibirInformacoes()
    {
        Console.WriteLine($"Marca: {Marca}, Modelo: {Modelo}");
    }
}