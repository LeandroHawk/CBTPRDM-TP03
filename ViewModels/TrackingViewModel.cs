using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using PackageTrackerApp.Models;

namespace PackageTrackerApp.ViewModels
{
    public class TrackingViewModel : INotifyPropertyChanged
    {
        private string _trackingCode;
        public string TrackingCode
        {
            get => _trackingCode;
            set
            {
                _trackingCode = value;
                OnPropertyChanged();
            }
        }

        private Package _package;
        public Package Package
        {
            get => _package;
            set
            {
                _package = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        // Simula a busca de dados do pacote com dados fictícios
        public async Task FetchPackageInfoAsync()
        {
            // Simulação de delay para "busca em tempo real"
            await Task.Delay(1000);

            // Dados fictícios baseados no código de rastreamento
            Package = new Package
            {
                Id = TrackingCode,
                Status = "Em trânsito",
                ShipmentDate = DateTime.Now.AddDays(-3),
                EstimatedDeliveryDate = DateTime.Now.AddDays(2),
                CurrentLocation = "Centro de Distribuição - São Paulo",
                EventHistory = new List<string>
                {
                    "Pacote recebido em 24/10/2025",
                    "Enviado para distribuição em 25/10/2025",
                    "Em trânsito para o destino em 26/10/2025",
                    "Atualização: Chegou ao centro regional em 27/10/2025"
                }
            };
        }
    }
}