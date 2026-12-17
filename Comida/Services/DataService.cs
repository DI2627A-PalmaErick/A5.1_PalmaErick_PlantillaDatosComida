using System.Collections.ObjectModel;
using Comida.Models;

namespace Comida.Services
{
    public static class DataService
    {
        public static ObservableCollection<Plato> GetSamples()
        {
            return new ObservableCollection<Plato>
            {
                new Plato("Hamburguesa", "/Assets/burguer.jpg", "Americana", true, false, true, true),
                new Plato("Tacos", "/Assets/tacos.jpg", "Mexicana", true, false, false, true),
                new Plato("Cerdo agridulce", "/Assets/cerdoagridulce.jpg", "China", true, true, false, true),
                new Plato("Hot dogs", "/Assets/hotdog.jpg", "Americana", true, true, true, true),
                new Plato("Fajitas", "/Assets/fajitas.jpg", "Mexicana", true, false, false, true),
                new Plato("Dumplings", "/Assets/dumplings.jpg", "China", true, true, false, false)
            };
        }

        public static ObservableCollection<string> GetTiposComida()
        {
            return new ObservableCollection<string>
            {
                "China",
                "Americana",
                "Mexicana"
            };
        }
    }
}