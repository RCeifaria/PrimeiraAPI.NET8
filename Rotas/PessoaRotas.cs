using PrimeiraAPI.NET8.NovaPasta2;

namespace PrimeiraAPI.NET8.Rotas
{
    public static class PessoaRotas

        
    {

        public static List<Pessoa> Pessoas = new ()
        {
            new Pessoa(id: Guid.NewGuid(),nome: "Michelângelo"),
            new Pessoa(id: Guid.NewGuid(),nome: "Monet"),
            new Pessoa(id: Guid.NewGuid(),nome: "Da Vince"),


        };
        public static void MapPessoaRotas(this WebApplication app)
        {
            app.MapGet( "/pessoas", () => Pessoas   );
            app.MapGet( "/pessoas/{nome}",
                 (string nome) => Pessoas.Find(x => x.Nome == nome));
        }
    }
}
