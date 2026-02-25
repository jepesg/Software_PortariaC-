using System; // Importa tipos do sistema base
using System.Drawing; // Importa manipulação de imagens (Bitmap)
using System.Drawing.Imaging; // Importa formatos de imagem (JPEG, etc.)
using System.IO; // Importa manipulação de arquivos (Path, Directory, File)
using System.Windows.Forms; // Importa classes do Windows Forms (Form, Button, etc.)
using AForge.Video; // Importa biblioteca base de vídeo do AForge
using AForge.Video.DirectShow; // Importa captura de vídeo DirectShow
using SoftwarePortaria.Models; // Importa os modelos
using SoftwarePortaria.Repositories; // Importa os repositórios
using System.Linq; // Importa Linq para agrupamento
using System.Collections.Generic; // Importa listas
using System.Text; // Importa StringBuilder para CSV

namespace SoftwarePortaria
{
    // Classe principal do formulário (janela) da aplicação
    public partial class MainForm : Form
    {
        // Coleção de dispositivos de vídeo encontrados (câmeras)
        private FilterInfoCollection? videoDevices;
        
        // Objeto que controla a fonte de captura de vídeo atual
        private VideoCaptureDevice? videoSource;
        
        // Repositórios para acesso ao banco de dados
        private PersonRepository personRepo;
        private LogRepository logRepo;
        
        // Objeto para armazenar a pessoa sendo cadastrada ou editada no momento
        private Person? currentPerson;
        
        // Imagem capturada pela câmera (snapshot)
        private Bitmap? capturedImage;

        // Construtor do Formulário
        public MainForm()
        {
            InitializeComponent(); // Inicializa os componentes visuais criados pelo Designer
            
            // Instancia os repositórios para comunicação com o banco
            personRepo = new PersonRepository();
            logRepo = new LogRepository();
        }

        // Evento disparado quando o formulário termina de carregar
        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                ApplyDraculaTheme(); // Aplica tema escuro
                LoadCameras(); // Carrega a lista de câmeras disponíveis
                LoadAutoComplete(); // Configura o auto-complete (placeholder)
                LoadHistoryGrid(); // Já carrega o histórico vazias ou cheias
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar janela principal: {ex.Message}", "Erro de Carregamento", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Método para listar câmeras conectadas ao computador
        private void LoadCameras()
        {
            try
            {
                // Busca dispositivos de entrada de vídeo
                videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
                cmbCameras.Items.Clear(); // Limpa a combobox
                
                if (videoDevices.Count == 0)
                {
                    // Se não encontrar nenhuma câmera
                    cmbCameras.Items.Add("Nenhuma câmera encontrada");
                    cmbCameras.Enabled = false; // Desabilita seleção
                    btnStartCam.Enabled = false; // Desabilita botão de iniciar
                }
                else
                {
                    // Adiciona o nome de cada câmera encontrada na combobox
                    foreach (FilterInfo device in videoDevices)
                    {
                        cmbCameras.Items.Add(device.Name);
                    }
                    cmbCameras.SelectedIndex = 0; // Seleciona a primeira por padrão
                }
            }
            catch (Exception ex)
            {
                // Mostra erro caso falhe ao acessar drivers de vídeo
                MessageBox.Show("Erro ao listar câmeras: " + ex.Message);
            }
        }

        private void LoadAutoComplete()
        {
            // Poderia carregar sugestões de nomes aqui. 
            // Atualmente o carregamento é feito sob demanda na busca.
        }

        // Botão para iniciar ou parar a câmera
        private void btnStartCam_Click(object sender, EventArgs e)
        {
            // Se a câmera já está rodando
            if (videoSource != null && videoSource.IsRunning)
            {
                StopCamera(); // Para a câmera
                btnStartCam.Text = "Iniciar Câmera"; // Muda o texto do botão
                picCamera.Image = null; // Limpa a imagem
            }
            else // Se a câmera está parada
            {
                // Verifica se existem câmeras
                if (videoDevices != null && videoDevices.Count > 0)
                {
                    // Inicializa o dispositivo usando o "MonikerString" (ID único) da câmera selecionada
                    videoSource = new VideoCaptureDevice(videoDevices[cmbCameras.SelectedIndex].MonikerString);
                    
                    // Assina o evento NewFrame, que é chamado toda vez que a câmera recebe uma nova imagem
                    videoSource.NewFrame += VideoSource_NewFrame;
                    
                    videoSource.Start(); // Inicia a captura
                    btnStartCam.Text = "Parar Câmera"; // Muda texto do botão
                }
            }
        }

        // Evento chamado a cada novo frame de vídeo recebido (ex: 30 vezes por segundo)
        private void VideoSource_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            try
            {
                // Clona o frame recebido (importante fazer clone pois o original é descartado pelo AForge)
                Bitmap bitmap = (Bitmap)eventArgs.Frame.Clone();
                
                // Como este evento roda em uma thread separada, precisamos usar Invoke para atualizar a UI
                picCamera.Invoke((MethodInvoker)delegate
                {
                    // Se já existir uma imagem sendo exibida e não for a imagem capturada (congelada), libera memória
                    if (picCamera.Image != null && picCamera.Image != capturedImage) 
                        picCamera.Image.Dispose();
                    
                    picCamera.Image = bitmap; // Atualiza o PictureBox com o novo frame
                });
            }
            catch { } // Ignora erros de thread/concorrência simples
        }

        // Para a execução da câmera com segurança
        private void StopCamera()
        {
            if (videoSource != null && videoSource.IsRunning)
            {
                videoSource.SignalToStop(); // Pede para parar
                videoSource.WaitForStop(); // Aguarda parar totalmente
                videoSource = null; // Limpa referência
            }
        }

        // Evento ao fechar o formulário
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopCamera(); // Garante que a câmera seja desligada ao sair
        }

        // Botão Capturar Foto (congela a imagem atual)
        private void btnCapture_Click(object sender, EventArgs e)
        {
            if (picCamera.Image != null)
            {
                StopCamera(); // Para o vídeo ao vivo
                btnStartCam.Text = "Iniciar Câmera";
                
                // Clona a imagem atual do PictureBox para a variável de memória
                capturedImage = (Bitmap)picCamera.Image.Clone();
                picCamera.Image = capturedImage; // Exibe a imagem estática
                lblStatus.Text = "Foto capturada."; // Atualiza status
            }
        }

        // Botão Limpar Foto (descarta a foto capturada)
        private void btnClearFoto_Click(object sender, EventArgs e)
        {
            capturedImage = null; // Limpa memória
            picCamera.Image = null; // Limpa visualização
            lblStatus.Text = "Foto limpa."; 
            StopCamera(); // Se estava rodando, para.
            btnStartCam.Text = "Iniciar Câmera";
        }

        // Botão de Busca (Buscar/Novo)
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string name = txtNome.Text.Trim(); // Pega o nome digitado removendo espaços
            if (string.IsNullOrEmpty(name)) return; // Se vazio, não faz nada

            // Busca no banco de dados
            var results = personRepo.SearchByName(name);
            
            if (results.Count > 0)
            {
                // Se encontrou alguém
                // Lógica simplificada: se tiver 1 resultado ou o primeiro for match exato
                if (results.Count == 1 || results[0].Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    LoadPerson(results[0]); // Carrega os dados nos campos
                    lblStatus.Text = "Pessoa encontrada: " + results[0].Name;
                }
                else
                {
                    // Se tiver múltiplos, avisa e carrega o primeiro
                    MessageBox.Show($"Encontrados {results.Count} resultados parecidos. Preencha o nome exato ou selecione da lista (não implementado lista visual aqui, usando o primeiro: {results[0].Name})");
                    LoadPerson(results[0]);
                }
            }
            else
            {
                // Se não encontrou ninguém
                lblStatus.Text = "Ninguém encontrado. Preencha para cadastrar novo.";
                currentPerson = null; // Reseta pessoa atual indicando novo cadastro
            }
        }

        // Preenche o formulário com dados de um objeto Person
        private void LoadPerson(Person p)
        {
            currentPerson = p; // Armazena a referência
            txtNome.Text = p.Name;
            cmbTipo.Text = p.Type;
            txtDoc.Text = p.Document;
            txtPlaca.Text = p.Plate;
            
            // Tenta carregar a foto se existir o caminho e o arquivo
            if (!string.IsNullOrEmpty(p.PhotoPath) && File.Exists(p.PhotoPath))
            {
                try
                {
                    capturedImage = new Bitmap(p.PhotoPath); // Carrega do disco
                    picCamera.Image = capturedImage;
                }
                catch { }
            }
            else
            {
                capturedImage = null;
                picCamera.Image = null;
            }
        }

        // Botão Registrar Entrada
        private void btnEntrada_Click(object sender, EventArgs e)
        {
            SaveAndRegister("Entrada");
        }

        // Botão Registrar Saída
        private void btnSaida_Click(object sender, EventArgs e)
        {
            SaveAndRegister("Saida");
        }

        // Lógica central de salvamento e registro
        private void SaveAndRegister(string type)
        {
            // Validação: Nome obrigatório
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Nome é obrigatório.");
                return;
            }
            // Validação: Documento obrigatório
            if (string.IsNullOrWhiteSpace(txtDoc.Text))
            {
                MessageBox.Show("Documento é obrigatório.");
                return;
            }
            // Validação: Porteiro obrigatório
            if (string.IsNullOrWhiteSpace(txtPorteiro.Text))
            {
                MessageBox.Show("Porteiro é obrigatório (quem está registrando?).");
                return;
            }

            try
            {
                // Se currentPerson é null, é um NOVO cadastro
                if (currentPerson == null)
                {
                    currentPerson = new Person(); // Cria nova instância
                    currentPerson.Name = txtNome.Text;
                    currentPerson.Type = cmbTipo.Text;
                    currentPerson.Document = txtDoc.Text;
                    currentPerson.Plate = txtPlaca.Text;
                    
                    // Salvar foto se houver
                    if (capturedImage != null)
                    {
                        // Define pasta de Fotos no diretório da aplicação
                        string photosDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fotos");
                        Directory.CreateDirectory(photosDir); // Garante que a pasta existe
                        
                        // Gera nome único para o arquivo
                        string fileName = $"{Guid.NewGuid()}.jpg";
                        string fullPath = Path.Combine(photosDir, fileName);
                        
                        // Salva o Bitmap como JPEG
                        capturedImage.Save(fullPath, ImageFormat.Jpeg);
                        
                        // Salva o caminho no objeto
                        currentPerson.PhotoPath = fullPath;
                    }

                    // Insere no banco de dados
                    personRepo.Add(currentPerson);
                    
                    // Recarrega do banco para obter o ID gerado (Autoincrement)
                    var savedList = personRepo.SearchByName(currentPerson.Name);
                    if (savedList.Count > 0) currentPerson = savedList[0]; 
                }
                
                // Registra o Log de Movimento (Entrada/Saída)
                logRepo.AddLog(currentPerson.Id, type, txtPorteiro.Text);
                
                lblStatus.Text = $"{type} registrada com sucesso para {currentPerson.Name}!";
                
                ClearForm(); // Limpa o formulário para o próximo
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar: " + ex.Message);
            }
        }

        // Limpa todos os campos do formulário
        private void ClearForm()
        {
            currentPerson = null; // Remove referência à pessoa anterior
            txtNome.Text = "";
            txtDoc.Text = "";
            txtPlaca.Text = "";
            // Nota: txtPorteiro não está sendo limpo por conveniência, mas poderia ser.
            
            cmbTipo.SelectedIndex = 2; // Volta para "Visitante"
            
            // Reseta câmera
            picCamera.Image = null;
            capturedImage = null;
            StopCamera();
            btnStartCam.Text = "Iniciar Câmera";
        }

        // Botão Atualizar Histórico
        private void btnRefreshLog_Click(object sender, EventArgs e)
        {
            LoadHistoryGrid();
        }

        private void LoadHistoryGrid()
        {
            var rawLogs = logRepo.GetAllLogs(); // Busca logs brutos do banco
            var processedHistory = ProcessLogsToHistory(rawLogs);
            
            gridLog.DataSource = processedHistory; // Vincula à Grid na tela
            
            // Configurar coluna de imagem
            if (gridLog.Columns["Foto"] != null)
            {
                if (gridLog.Columns["Foto"] is DataGridViewImageColumn imgCol)
                {
                    imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                    imgCol.Width = 60; // Largura pequena para miniatura
                }
            }
            
            gridLog.RowTemplate.Height = 60; // Aumentar altura da linha para caber a foto
            
            // Ajusta cabeçalhos (embora o ViewModel já tenha nomes PT-BR)
            // PersonId não existe no ViewModel, então não precisa ocultar
        }

        // Processa a lista bruta de logs para agrupar Entrada/Saída
        private List<HistoryViewModel> ProcessLogsToHistory(List<MovementLog> logs)
        {
            var historyList = new List<HistoryViewModel>();
            
            // Agrupa por pessoa
            var personGroups = logs.GroupBy(l => l.PersonId);
            
            foreach (var group in personGroups)
            {
                // Ordena por data (Antigo -> Recente) para processar cronologicamente
                var chronologicalEvents = group.OrderBy(x => x.Timestamp).ToList();
                
                HistoryViewModel? currentVisit = null;
                
                foreach (var log in chronologicalEvents)
                {
                    if (log.Type == "Entrada")
                    {
                        // Se já tinha uma visita aberta (sem saída), finaliza ela como "Sem Saída" e abre nova
                        if (currentVisit != null)
                        {
                            historyList.Add(currentVisit);
                        }
                        
                        currentVisit = new HistoryViewModel
                        {
                            Nome = log.PersonName,
                            Documento = log.PersonDocument ?? "",
                            Tipo = log.PersonType ?? log.Type, 
                            Placa = log.PersonPlate ?? "",
                            DataEntrada = log.Timestamp.ToString("dd/MM/yyyy HH:mm:ss"),
                            PorteiroEntrada = log.Doorman ?? ""
                        };

                        // Carrega foto se existir
                        if (!string.IsNullOrEmpty(log.PersonPhotoPath) && File.Exists(log.PersonPhotoPath))
                        {
                            try {
                                // Carrega em memória para não bloquear arquivo
                                using (var stream = new FileStream(log.PersonPhotoPath, FileMode.Open, FileAccess.Read))
                                {
                                    currentVisit.Foto = Image.FromStream(stream);
                                }
                            } catch {}
                        }
                    }
                    else if (log.Type == "Saida")
                    {
                        if (currentVisit != null)
                        {
                            // Fecha a visita atual
                            currentVisit.DataSaida = log.Timestamp.ToString("dd/MM/yyyy HH:mm:ss");
                            currentVisit.PorteiroSaida = log.Doorman ?? "";
                            
                            // Calcula permanência
                            var entrada = DateTime.Parse(currentVisit.DataEntrada);
                            var saida = log.Timestamp;
                            var diff = saida - entrada;
                            currentVisit.Permanencia = $"{diff.Hours:D2}:{diff.Minutes:D2}:{diff.Seconds:D2}";
                            
                            historyList.Add(currentVisit);
                            currentVisit = null; // Reseta
                        }
                        else
                        {
                            // Saída órfã (sem entrada correspondente no range carregado)
                            var orphan = new HistoryViewModel
                            {
                                Nome = log.PersonName,
                                Documento = log.PersonDocument ?? "",
                                Tipo = log.PersonType ?? "Saida", 
                                Placa = log.PersonPlate ?? "",
                                DataSaida = log.Timestamp.ToString("dd/MM/yyyy HH:mm:ss"),
                                PorteiroSaida = log.Doorman ?? "",
                                DataEntrada = "(Não encontrada)",
                                Permanencia = "?"
                            };
                            if (!string.IsNullOrEmpty(log.PersonPhotoPath) && File.Exists(log.PersonPhotoPath))
                            {
                                try {
                                    using (var stream = new FileStream(log.PersonPhotoPath, FileMode.Open, FileAccess.Read))
                                    {
                                        orphan.Foto = Image.FromStream(stream);
                                    }
                                } catch {}
                            }
                            historyList.Add(orphan);
                        }
                    }
                }
                
                // Se sobrou uma visita aberta (Pessoa ainda dentro), adiciona
                if (currentVisit != null)
                {
                    currentVisit.Permanencia = "Em andamento";
                    historyList.Add(currentVisit);
                }
            }
            
            // Retorna ordenado pelo mais recente (Data Entrada)
            return historyList.OrderByDescending(h => h.DataEntrada).ToList();
        }

        // Aplica o tema Dracula em todos os controles
        private void ApplyDraculaTheme()
        {
            // Paleta Dracula
            Color background = ColorTranslator.FromHtml("#282a36");
            Color currentLine = ColorTranslator.FromHtml("#44475a");
            Color foreground = ColorTranslator.FromHtml("#f8f8f2");
            Color comment = ColorTranslator.FromHtml("#6272a4");
            Color cyan = ColorTranslator.FromHtml("#8be9fd");
            Color green = ColorTranslator.FromHtml("#50fa7b");
            Color orange = ColorTranslator.FromHtml("#ffb86c");
            Color pink = ColorTranslator.FromHtml("#ff79c6");
            Color purple = ColorTranslator.FromHtml("#bd93f9");
            Color red = ColorTranslator.FromHtml("#ff5555");
            Color yellow = ColorTranslator.FromHtml("#f1fa8c");

            this.BackColor = background;
            this.ForeColor = foreground;

            // Percorre recursive controls
            UpdateControlsTheme(this.Controls, background, currentLine, foreground);
            
            // Ajustes específicos
            gridLog.BackgroundColor = background;
            gridLog.GridColor = comment;
            gridLog.DefaultCellStyle.BackColor = background;
            gridLog.DefaultCellStyle.ForeColor = foreground;
            gridLog.ColumnHeadersDefaultCellStyle.BackColor = currentLine;
            gridLog.ColumnHeadersDefaultCellStyle.ForeColor = cyan;
            gridLog.EnableHeadersVisualStyles = false;
            
            btnEntrada.BackColor = green;
            btnEntrada.ForeColor = background; // Contraste
            
            btnSaida.BackColor = red;
            btnSaida.ForeColor = background;
            
            lblStatus.ForeColor = cyan;
        }

        private void UpdateControlsTheme(Control.ControlCollection controls, Color bg, Color cl, Color fg)
        {
            foreach (Control c in controls)
            {
                if (c is GroupBox)
                {
                    c.ForeColor = ColorTranslator.FromHtml("#ff79c6"); // Pink tiles
                    UpdateControlsTheme(c.Controls, bg, cl, fg);
                }
                else if (c is TabControl)
                {
                    // TabControl é chato de estilizar em WinForms padrão, mas vamos tentar o básico
                    UpdateControlsTheme(c.Controls, bg, cl, fg);
                }
                else if (c is TabPage)
                {
                    c.BackColor = bg;
                    c.ForeColor = fg;
                    UpdateControlsTheme(c.Controls, bg, cl, fg);
                }
                else if (c is Button)
                {
                    if (c.Name != "btnEntrada" && c.Name != "btnSaida") // Não sobrescrever os botões principais
                    {
                        c.BackColor = cl;
                        c.ForeColor = fg;
                    }
                }
                else if (c is TextBox || c is ComboBox)
                {
                    c.BackColor = cl;
                    c.ForeColor = fg;
                }
                else if (c is Label)
                {
                    c.ForeColor = fg;
                }
                else if (c is DataGridView)
                {
                    // Já tratado separadamente
                }
            }
        }
        
        // Exportar CSV
        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            if (gridLog.Rows.Count == 0)
            {
                MessageBox.Show("Não há dados para exportar.");
                return;
            }

            try
            {
                var sb = new StringBuilder();

                // Cabeçalhos
                var headers = gridLog.Columns.Cast<DataGridViewColumn>();
                sb.AppendLine(string.Join(";", headers.Select(column => "\"" + column.HeaderText + "\"")));

                // Linhas
                foreach (DataGridViewRow row in gridLog.Rows)
                {
                    var cells = row.Cells.Cast<DataGridViewCell>();
                    sb.AppendLine(string.Join(";", cells.Select(cell => "\"" + (cell.Value?.ToString() ?? "") + "\"")));
                }

                // Salvar Arquivo
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "CSV (*.csv)|*.csv";
                sfd.FileName = "Historico_Portaria.csv";
                
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Exportado com sucesso!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao exportar: " + ex.Message);
            }
        }
    }
}
