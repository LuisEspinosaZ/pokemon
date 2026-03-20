namespace EjemploOnlineMVC.Models
{
    public class PokemonAPIResponse
    {
        public List<PokemonResult> Results { get; set; }
    }

    public class PokemonResult
    {
        public string Name { get; set; }
        public string Url { get; set; }
    }
}