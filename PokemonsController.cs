using EjemploOnlineMVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace EjemploOnlineMVC.Controllers
{
    public class PokemonsController : Controller
    {
        private readonly PokemonService _pokemonService;

        public PokemonsController(PokemonService pokemonService)
        {
            _pokemonService = pokemonService;
        }

        public async Task<IActionResult> Index(int offset = 0, int limit = 20)
        {
            if (offset < 0) offset = 0;
            if (limit <= 0) limit = 20;

            ViewBag.Offset = offset;
            ViewBag.Limit = limit;

            var pokemons = await _pokemonService.GetPokemonsAsync(offset, limit);

            return View(pokemons);
        }
    }
}