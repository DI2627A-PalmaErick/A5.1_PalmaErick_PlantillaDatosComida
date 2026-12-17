using CommunityToolkit.Mvvm.ComponentModel;

namespace Comida.Models
{
    public partial class Plato : ObservableObject
    {
        [ObservableProperty]
        private string nombre = string.Empty;

        [ObservableProperty]
        private string imagen = string.Empty;

        [ObservableProperty]
        private string tipo = string.Empty; 

        [ObservableProperty]
        private bool gluten;

        [ObservableProperty]
        private bool soja;

        [ObservableProperty]
        private bool leche;

        [ObservableProperty]
        private bool sulfitos;

        public Plato() { }

        public Plato(string nombre, string imagen, string tipo, bool gluten, bool soja, bool leche, bool sulfitos)
        {
            Nombre = nombre;
            Imagen = imagen;
            Tipo = tipo;
            Gluten = gluten;
            Soja = soja;
            Leche = leche;
            Sulfitos = sulfitos;
        }
    }
}