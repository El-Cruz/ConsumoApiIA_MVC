using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using ConsumoApiIA_MVC.Models;
using Newtonsoft.Json;

namespace ConsumoApiIA_MVC.Controllers
{
    public class PokemonController : Controller
    {
        public async Task<ActionResult> Index(string buscar = "pikachu")
        {
            Pokemon pokemonInfo = null;

            using (HttpClient client = new HttpClient())
            {
                string terminoBusqueda = buscar.Trim().ToLower();
                string url = $"https://pokeapi.co/api/v2/pokemon/{terminoBusqueda}";
                HttpResponseMessage response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    string jsonResponse = await response.Content.ReadAsStringAsync();
                    pokemonInfo = JsonConvert.DeserializeObject<Pokemon>(jsonResponse);
                }
                else
                {
                    ViewBag.ErrorMessage = "No se pudo obtener la información del Pokémon.";
                }
            }

            return View(pokemonInfo);
        }
    }
}