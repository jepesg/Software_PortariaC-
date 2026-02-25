using System; // Importa tipos básicos do sistema (DateTime, String, etc.)

namespace SoftwarePortaria.Models // Define o namespace para organizar os Modelos (Objetos de Dados)
{
    // Classe que representa uma Pessoa no sistema
    public class Person
    {
        // Identificador único da pessoa no Banco de Dados
        public int Id { get; set; }
        
        // Nome da pessoa. Inicializa vazio para evitar nulo.
        public string Name { get; set; } = string.Empty;
        
        // Tipo de pessoa (Visitante, Terceiro, Colaborador). Padrão é Visitante.
        public string Type { get; set; } = "Visitante"; 
        
        // Documento da pessoa (RG, CPF). Pode ser nulo (marcado com ?).
        public string? Document { get; set; }
        
        // Placa do veículo. Pode ser nulo.
        public string? Plate { get; set; }
        
        // Caminho do arquivo da foto salva. Pode ser nulo se não tirou foto.
        public string? PhotoPath { get; set; }
        
        // Data e hora em que a pessoa foi cadastrada
        public DateTime CreatedAt { get; set; }

        // Sobrescreve o método ToString para facilitar exibição (ex: em listas de depuração)
        public override string ToString()
        {
            // Retorna o Nome e o Tipo formatados
            return $"{Name} ({Type})";
        }
    }
}
