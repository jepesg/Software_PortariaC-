using System; // Importa tipos básicos
using System.Collections.Generic; // Importa coleções genéricas (List<T>)
using System.Data.SQLite; // Importa biblioteca do SQLite
using SoftwarePortaria.Models; // Importa os modelos (Person)

namespace SoftwarePortaria.Repositories // Namespace para Repositórios (Acesso a Dados)
{
    // Classe responsável por todas as operações de banco de dados relacionadas a Pessoas
    public class PersonRepository
    {
        // Método para adicionar uma nova pessoa ao banco de dados
        public void Add(Person person)
        {
            // Obtém uma conexão com o banco usando o Helper
            using (var conn = DatabaseHelper.GetConnection())
            {
                // Abre a conexão
                conn.Open();
                
                // Define o SQL de inserção com parâmetros (prática segura contra SQL Injection)
                string sql = "INSERT INTO Person (Name, Type, Document, Plate, PhotoPath, CreatedAt) VALUES (@Name, @Type, @Document, @Plate, @PhotoPath, @CreatedAt)";
                
                // Cria o comando SQLite com a query e a conexão
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    // Adiciona os valores aos parâmetros definidos na query
                    cmd.Parameters.AddWithValue("@Name", person.Name);
                    cmd.Parameters.AddWithValue("@Type", person.Type);
                    // Usa DBNull.Value se o documento for nulo
                    cmd.Parameters.AddWithValue("@Document", person.Document ?? (object)DBNull.Value);
                    // Usa DBNull.Value se a placa for nula
                    cmd.Parameters.AddWithValue("@Plate", person.Plate ?? (object)DBNull.Value);
                    // Usa DBNull.Value se o caminho da foto for nulo
                    cmd.Parameters.AddWithValue("@PhotoPath", person.PhotoPath ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@CreatedAt", DateTime.Now);
                    
                    // Executa a inserção no banco
                    cmd.ExecuteNonQuery();
                }
            } // Conexão fecha automaticamente aqui
        }

        // Método para buscar pessoas pelo nome (parcial ou completo)
        public List<Person> SearchByName(string namePart)
        {
            // Cria uma lista vazia para armazenar os resultados
            var list = new List<Person>();
            
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                
                // Consulta SQL usando LIKE para busca parcial, ordenado por nome, limitado a 50 resultados
                string sql = "SELECT * FROM Person WHERE Name LIKE @NamePart ORDER BY Name LIMIT 50";
                
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    // Adiciona os wildcards (%) ao redor do nome para buscar em qualquer parte da string
                    cmd.Parameters.AddWithValue("@NamePart", "%" + namePart + "%");
                    
                    // Executa a leitura dos dados
                    using (var reader = cmd.ExecuteReader())
                    {
                        // Enquanto houver linhas no resultado
                        while (reader.Read())
                        {
                            // Adiciona um novo objeto Person à lista, mapeando os dados do banco
                            list.Add(new Person
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Name = reader["Name"].ToString() ?? "",
                                Type = reader["Type"].ToString() ?? "",
                                Document = reader["Document"]?.ToString(),
                                Plate = reader["Plate"]?.ToString(),
                                PhotoPath = reader["PhotoPath"]?.ToString(),
                                CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                            });
                        }
                    }
                }
            }
            // Retorna a lista preenchida
            return list;
        }

        // Método para obter uma pessoa específica pelo ID (caso necessário futuramente)
        public Person? GetById(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM Person WHERE Id = @Id";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        // Se encontrar um registro
                        if (reader.Read())
                        {
                            // Retorna o objeto Person preenchido
                            return new Person
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Name = reader["Name"].ToString() ?? "",
                                Type = reader["Type"].ToString() ?? "",
                                Document = reader["Document"]?.ToString(),
                                Plate = reader["Plate"]?.ToString(),
                                PhotoPath = reader["PhotoPath"]?.ToString(),
                                CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                            };
                        }
                    }
                }
            }
            // Retorna nulo se não encontrar
            return null;
        }
    }
}
