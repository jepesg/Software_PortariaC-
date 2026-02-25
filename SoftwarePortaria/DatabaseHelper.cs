using System; // Importa funcionalidades básicas do sistema
using System.IO; // Importa funcionalidades de manipulação de arquivos (File, Directory)
using System.Data.SQLite; // Importa a biblioteca para conexão com o banco de dados SQLite

namespace SoftwarePortaria // Define o namespace do projeto
{
    // Classe estática auxiliar para gerenciar a criação e conexão com o Banco de Dados
    public static class DatabaseHelper
    {
        // Define o nome do arquivo do banco de dados (versão 2 para incluir novas colunas)
        private static string DbFile = "portaria_v2.db";
        
        // Define a string de conexão usada pelo SQLite para abrir o arquivo
        public static string ConnectionString = $"Data Source={DbFile};Version=3;";

        // Método para inicializar o banco de dados (criar arquivo e tabelas se não existirem)
        public static void InitializeDatabase()
        {
            // Verifica se o arquivo do banco de dados já existe
            if (!File.Exists(DbFile))
            {
                // Se não existir, cria um arquivo de banco de dados SQLite vazio
                SQLiteConnection.CreateFile(DbFile);
            }

            // Cria uma conexão com o banco usando a string de conexão definida
            // O uso de 'using' garante que a conexão seja fechada corretamente ao final do bloco
            using (var connection = new SQLiteConnection(ConnectionString))
            {
                // Abre a conexão com o banco de dados
                connection.Open();

                // Define o comando SQL para criar a tabela de Pessoas (Person)
                // IF NOT EXISTS garante que não dê erro se a tabela já existir
                string createPersonTable = @"
                    CREATE TABLE IF NOT EXISTS Person (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT, -- Identificador único auto-incrementado
                        Name TEXT NOT NULL, -- Nome da pessoa (Obrigatório)
                        Type TEXT NOT NULL, -- Tipo: Colaborador, Visitante, etc.
                        Document TEXT, -- Documento de identificação (RG/CPF)
                        Plate TEXT, -- Placa do veículo (Opcional, novo campo)
                        PhotoPath TEXT, -- Caminho onde a foto foi salva no disco
                        CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP -- Data de criação do registro
                    );";

                // Define o comando SQL para criar a tabela de Logs de Movimentação (MovementLog)
                string createLogTable = @"
                    CREATE TABLE IF NOT EXISTS MovementLog (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT, -- ID do log
                        PersonId INTEGER NOT NULL, -- ID da pessoa (Chave estrangeira)
                        Type TEXT NOT NULL, -- Tipo do movimento: 'Entrada' ou 'Saida'
                        Doorman TEXT, -- Nome do porteiro que registrou (Novo campo)
                        Timestamp DATETIME DEFAULT CURRENT_TIMESTAMP, -- Data e hora do movimento
                        FOREIGN KEY(PersonId) REFERENCES Person(Id) -- Cria a relação com a tabela Person
                    );";

                // Cria o comando SQLite para executar o script de criação da tabela Person
                using (var command = new SQLiteCommand(createPersonTable, connection))
                {
                    // Executa o comando no banco (não retorna linhas, pois é um CREATE)
                    command.ExecuteNonQuery();
                }

                // Cria o comando SQLite para executar o script de criação da tabela MovementLog
                using (var command = new SQLiteCommand(createLogTable, connection))
                {
                    // Executa o comando no banco
                    command.ExecuteNonQuery();
                }
            } // A conexão é fechada automaticamente aqui
        }
        
        // Método auxiliar para obter uma nova conexão pronta para uso
        public static SQLiteConnection GetConnection()
        {
            // Retorna uma nova instância de conexão SQLite com a string de configuração
            return new SQLiteConnection(ConnectionString);
        }
    }
}
