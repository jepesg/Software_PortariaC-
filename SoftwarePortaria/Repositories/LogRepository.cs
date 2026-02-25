using System; // Importa tipos básicos
using System.Collections.Generic; // Importa listas
using System.Data.SQLite; // Importa conexão SQLite
using SoftwarePortaria.Models; // Importa Models

namespace SoftwarePortaria.Repositories // Namespace de Repositórios
{
    // Classe responsável por gerenciar os registros de entrada e saída (Logs)
    public class LogRepository
    {
        // Método para registrar um novo log de movimento (Entrada ou Saída)
        public void AddLog(int personId, string type, string doorman)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                
                // SQL para inserir o log com ID da pessoa, Tipo, Nome do Porteiro e Data/Hora
                string sql = "INSERT INTO MovementLog (PersonId, Type, Doorman, Timestamp) VALUES (@PersonId, @Type, @Doorman, @Timestamp)";
                
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@PersonId", personId);
                    cmd.Parameters.AddWithValue("@Type", type);
                    cmd.Parameters.AddWithValue("@Doorman", doorman);
                    cmd.Parameters.AddWithValue("@Timestamp", DateTime.Now); // Data atual
                    
                    cmd.ExecuteNonQuery(); // Executa o comando
                }
            }
        }

        // Método para buscar todos os logs (limitado aos últimos 100) para exibir na Grid
        public List<MovementLog> GetAllLogs()
        {
            var list = new List<MovementLog>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                
                // Query SQL fazendo JOIN com a tabela Person para pegar o nome da pessoa associada ao Log
                // Ordena por Timestamp DESC (mais recentes primeiro)
                // Ordena por Timestamp DESC (mais recentes primeiro)
                string sql = @"
                    SELECT L.Id, L.PersonId, L.Type, L.Doorman, L.Timestamp, 
                           P.Name, P.Document, P.Plate, P.Type as PersonType, P.PhotoPath 
                    FROM MovementLog L
                    JOIN Person P ON L.PersonId = P.Id
                    ORDER BY L.Timestamp DESC LIMIT 200"; // Aumentei limite para facilitar pares
                
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Cria objeto MovementLog com os dados retornados
                            list.Add(new MovementLog
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                PersonId = Convert.ToInt32(reader["PersonId"]),
                                // Obtém dados da tabela Person (via JOIN)
                                PersonName = reader["Name"].ToString() ?? "Unknown",
                                PersonDocument = reader["Document"]?.ToString(),
                                PersonPlate = reader["Plate"]?.ToString(),
                                PersonType = reader["PersonType"]?.ToString(),
                                PersonPhotoPath = reader["PhotoPath"]?.ToString(),
                                
                                Type = reader["Type"].ToString() ?? "",
                                Doorman = reader["Doorman"]?.ToString(),
                                Timestamp = Convert.ToDateTime(reader["Timestamp"])
                            });
                        }
                    }
                }
            }
            return list; // Retorna a lista de logs
        }
    }
}
