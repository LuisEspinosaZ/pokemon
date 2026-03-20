using EjemploOnlineMVC.Models;
using Newtonsoft.Json;

namespace EjemploOnlineMVC.Services
{
    public class PokemonService
    {
        private readonly HttpClient _httpClient;

        public PokemonService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Pokemon>> GetPokemonsAsync(int offset = 0, int limit = 20)
        {
            var response = await _httpClient.GetStringAsync(
                $"https://pokeapi.co/api/v2/pokemon?offset={offset}&limit={limit}");

            var pokemonResponse = JsonConvert.DeserializeObject<PokemonAPIResponse>(response);

            if (pokemonResponse?.Results == null)
                return new List<Pokemon>();

            var tasks = pokemonResponse.Results
                .Select(p => GetPokemon(p.Name));

            var pokemons = await Task.WhenAll(tasks);

            return pokemons.ToList();
        }

        public async Task<Pokemon> GetPokemon(string name)
        {
            var response = await _httpClient.GetStringAsync(
                $"https://pokeapi.co/api/v2/pokemon/{name}");

            return JsonConvert.DeserializeObject<Pokemon>(response) ?? new Pokemon();
        }
    }
}