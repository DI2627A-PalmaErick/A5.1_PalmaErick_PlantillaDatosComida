using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Comida.Models;
using Comida.Services;

namespace Comida.ViewModels
{
    public partial class ComidaViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<Plato> listaPlatos;

        [ObservableProperty]
        private ObservableCollection<string> tiposDisponibles;

        [ObservableProperty]
        private Plato? platoActual;

        public ComidaViewModel()
        {
            ListaPlatos = DataService.GetSamples();
            TiposDisponibles = DataService.GetTiposComida();
        }

        [RelayCommand]
        private void ReiniciarSeleccion()
        {
            PlatoActual = null;
        }
    }
}