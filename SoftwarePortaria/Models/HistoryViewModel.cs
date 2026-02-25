using System;

namespace SoftwarePortaria.Models
{
    // ViewModel para exibir o histórico agrupado na Grid
    public class HistoryViewModel
    {
        // Foto para exibir no grid
        public System.Drawing.Image? Foto { get; set; }

        public string Nome { get; set; } = string.Empty;
        public string Documento { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Placa { get; set; } = string.Empty;
        
        // Dados de Entrada
        public string DataEntrada { get; set; } = string.Empty;
        public string PorteiroEntrada { get; set; } = string.Empty;
        
        // Dados de Saída
        public string DataSaida { get; set; } = string.Empty;
        public string PorteiroSaida { get; set; } = string.Empty;

        // Tempo total
        public string Permanencia { get; set; } = string.Empty;
    }
}
