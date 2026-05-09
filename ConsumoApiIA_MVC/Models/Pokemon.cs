using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Newtonsoft.Json;

namespace ConsumoApiIA_MVC.Models
{
    public class Pokemon
    {
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("height")]
        public string Height { get; set; }
        [JsonProperty("weight")]
        public string Weight { get; set; }
        [JsonProperty("sprites")]
        public Sprites Imagenes { get; set; }
    }
    public class Sprites
    {
        [JsonProperty("front_default")]
        public string ImagenFrontal { get; set; }
    }
}