using System; // Importa tipos básicos (DateTime, etc.)

namespace SoftwarePortaria.Models // Namespace dos Modelos
{
    // Classe que representa um registro de Entrada ou Saída (Log)
    public class MovementLog
    {
        // Identificador único do Log
        public int Id { get; set; }
        
        // ID da pessoa vinculada a este movimento
        public int PersonId { get; set; }
        
        // Nome da pessoa (não salvo na tabela de Log, mas útil para exibição na Grid via JOIN)
        public string PersonName { get; set; } = string.Empty;
        
        // Documento e Placa (trazidos via JOIN para exibição)
        public string? PersonDocument { get; set; }
        public string? PersonPlate { get; set; }
        public string? PersonType { get; set; }
        public string? PersonPhotoPath { get; set; }
        
        // Tipo do movimento: "Entrada" ou "Saida"
        public string Type { get; set; } = "Entrada";
        
        // Nome do porteiro responsável pelo registro
        public string? Doorman { get; set; }
        
        // Data e hora exata do movimento
        public DateTime Timestamp { get; set; }
    }
}
