namespace PrimeiraAPI.NET8.NovaPasta2
{
    public class Pessoa
    {
        public Guid Id { get; set; }
        public string Nome { get; set; }

        public Pessoa(Guid id, string nome)
        {
            Id = id;
            Nome = nome;

        }



    }
}
