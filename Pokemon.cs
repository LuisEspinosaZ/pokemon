namespace EjemploOnlineMVC.Models
{
    public class Pokemon
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int? Base_experience { get; set; }
        public Sprites? Sprites { get; set; }
    }

    public class Sprites
    {
        public string? front_default { get; set; }
        public string? back_default { get; set; }
        public string? front_female { get; set; }
        public string? back_female { get; set; }
        public string? front_shiny { get; set; }
        public string? back_shiny { get; set; }
        public string? front_shiny_female { get; set; }
        public string? back_shiny_female { get; set; }
    }
}