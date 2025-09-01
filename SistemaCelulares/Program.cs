class Program
{
    static void Main(string[] args)
    {
        List<Celular> celulares = new List<Celular>
        {
            new Samsung("Galaxy S23"),
            new Iphone("iPhone 14 Pro"),
            new Motorola("Moto G100")
        };

        foreach (var celular in celulares)
        {
            celular.ExibirInformacoes();
            celular.Ligar();
            celular.EnviarMensagem("Olá, mundo!");
            Console.WriteLine();
        }
    }
}
