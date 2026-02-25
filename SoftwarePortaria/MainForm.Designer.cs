
namespace SoftwarePortaria
{
    partial class MainForm
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            if (disposing && (videoSource != null))
            {
                if (videoSource.IsRunning)
                {
                    videoSource.SignalToStop();
                    videoSource.WaitForStop();
                }
                videoSource = null;
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabRegistro = new System.Windows.Forms.TabPage();
            this.tabHistorico = new System.Windows.Forms.TabPage();
            
            // Controls for Registro
            this.grpCadastro = new System.Windows.Forms.GroupBox();
            this.lblNome = new System.Windows.Forms.Label();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.lblTipo = new System.Windows.Forms.Label();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.lblDoc = new System.Windows.Forms.Label();
            this.txtDoc = new System.Windows.Forms.TextBox();
            this.lblPlaca = new System.Windows.Forms.Label();
            this.txtPlaca = new System.Windows.Forms.TextBox();
            this.lblPorteiro = new System.Windows.Forms.Label();
            this.txtPorteiro = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            
            this.grpFoto = new System.Windows.Forms.GroupBox();
            this.picCamera = new System.Windows.Forms.PictureBox();
            this.cmbCameras = new System.Windows.Forms.ComboBox();
            this.btnStartCam = new System.Windows.Forms.Button();
            this.btnCapture = new System.Windows.Forms.Button();
            this.btnClearFoto = new System.Windows.Forms.Button();
            
            this.btnEntrada = new System.Windows.Forms.Button();
            this.btnSaida = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();

            // Controls for Historico
            this.gridLog = new System.Windows.Forms.DataGridView();
            this.btnRefreshLog = new System.Windows.Forms.Button();
            this.btnExportCsv = new System.Windows.Forms.Button();
            this.lblFooter = new System.Windows.Forms.Label();

            this.tabControlMain.SuspendLayout();
            this.tabRegistro.SuspendLayout();
            this.tabHistorico.SuspendLayout();
            this.grpCadastro.SuspendLayout();
            this.grpFoto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCamera)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridLog)).BeginInit();
            this.SuspendLayout();
            
            // lblFooter
            this.lblFooter.AutoSize = true;
            this.lblFooter.Location = new System.Drawing.Point(350, 575); // Posição aproximada no rodapé
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(200, 15);
            this.lblFooter.TabIndex = 99;
            this.lblFooter.Text = "Desenvolvido por LunaTech @2026";
            this.lblFooter.ForeColor = System.Drawing.Color.Gray;
            this.lblFooter.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;

            // 
            // tabControlMain
            // 
            this.tabControlMain.Controls.Add(this.tabRegistro);
            this.tabControlMain.Controls.Add(this.tabHistorico);
            this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Top; // Mudando para Top para deixar espaço pro rodapé
            this.tabControlMain.Location = new System.Drawing.Point(0, 0);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(900, 550); // Diminuir altura para caber rodapé
            this.tabControlMain.TabIndex = 0;

            // 
            // tabRegistro
            // 
            this.tabRegistro.Controls.Add(this.lblStatus);
            this.tabRegistro.Controls.Add(this.btnSaida);
            this.tabRegistro.Controls.Add(this.btnEntrada);
            this.tabRegistro.Controls.Add(this.grpFoto);
            this.tabRegistro.Controls.Add(this.grpCadastro);
            this.tabRegistro.Location = new System.Drawing.Point(4, 24);
            this.tabRegistro.Name = "tabRegistro";
            this.tabRegistro.Padding = new System.Windows.Forms.Padding(3);
            this.tabRegistro.Size = new System.Drawing.Size(892, 572);
            this.tabRegistro.TabIndex = 0;
            this.tabRegistro.Text = "Registro";
            this.tabRegistro.UseVisualStyleBackColor = true;

            // 
            // grpCadastro
            // 
            this.grpCadastro.Controls.Add(this.btnSearch);
            this.grpCadastro.Controls.Add(this.txtPorteiro);
            this.grpCadastro.Controls.Add(this.lblPorteiro);
            this.grpCadastro.Controls.Add(this.txtPlaca);
            this.grpCadastro.Controls.Add(this.lblPlaca);
            this.grpCadastro.Controls.Add(this.txtDoc);
            this.grpCadastro.Controls.Add(this.lblDoc);
            this.grpCadastro.Controls.Add(this.cmbTipo);
            this.grpCadastro.Controls.Add(this.lblTipo);
            this.grpCadastro.Controls.Add(this.txtNome);
            this.grpCadastro.Controls.Add(this.lblNome);
            this.grpCadastro.Location = new System.Drawing.Point(20, 20);
            this.grpCadastro.Name = "grpCadastro";
            this.grpCadastro.Size = new System.Drawing.Size(400, 340);
            this.grpCadastro.TabIndex = 0;
            this.grpCadastro.TabStop = false;
            this.grpCadastro.Text = "Dados da Pessoa";

            // lblNome
            this.lblNome.Location = new System.Drawing.Point(20, 30);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(200, 23);
            this.lblNome.Text = "Nome* (Obrigatório):";
            // txtNome
            this.txtNome.Location = new System.Drawing.Point(20, 50);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(250, 23);
            this.txtNome.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtNome.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            // btnSearch
            this.btnSearch.Location = new System.Drawing.Point(280, 49);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(100, 25);
            this.btnSearch.Text = "Buscar/Novo";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // lblTipo
            this.lblTipo.Location = new System.Drawing.Point(20, 90);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(100, 23);
            this.lblTipo.Text = "Tipo:";
            // cmbTipo
            this.cmbTipo.Location = new System.Drawing.Point(20, 110);
            this.cmbTipo.Name = "cmbTipo";
            this.cmbTipo.Size = new System.Drawing.Size(250, 23);
            this.cmbTipo.Items.AddRange(new object[] { "Colaborador", "Terceiro", "Visitante" });
            this.cmbTipo.SelectedIndex = 2;

            // lblDoc
            this.lblDoc.Location = new System.Drawing.Point(20, 150);
            this.lblDoc.Name = "lblDoc";
            this.lblDoc.Size = new System.Drawing.Size(200, 23);
            this.lblDoc.Text = "Documento* (Obrigatório):";
            // txtDoc
            this.txtDoc.Location = new System.Drawing.Point(20, 170);
            this.txtDoc.Name = "txtDoc";
            this.txtDoc.Size = new System.Drawing.Size(250, 23);

            // lblPlaca
            this.lblPlaca.Location = new System.Drawing.Point(20, 210);
            this.lblPlaca.Name = "lblPlaca";
            this.lblPlaca.Size = new System.Drawing.Size(200, 23);
            this.lblPlaca.Text = "Placa do Veículo (Opcional):";
            // txtPlaca
            this.txtPlaca.Location = new System.Drawing.Point(20, 230);
            this.txtPlaca.Name = "txtPlaca";
            this.txtPlaca.Size = new System.Drawing.Size(250, 23);

            // lblPorteiro
            this.lblPorteiro.Location = new System.Drawing.Point(20, 270);
            this.lblPorteiro.Name = "lblPorteiro";
            this.lblPorteiro.Size = new System.Drawing.Size(200, 23);
            this.lblPorteiro.Text = "Porteiro* (Obrigatório):";
            // txtPorteiro
            this.txtPorteiro.Location = new System.Drawing.Point(20, 290);
            this.txtPorteiro.Name = "txtPorteiro";
            this.txtPorteiro.Size = new System.Drawing.Size(250, 23);

            // 
            // grpFoto
            // 
            this.grpFoto.Controls.Add(this.btnClearFoto);
            this.grpFoto.Controls.Add(this.btnCapture);
            this.grpFoto.Controls.Add(this.btnStartCam);
            this.grpFoto.Controls.Add(this.cmbCameras);
            this.grpFoto.Controls.Add(this.picCamera);
            this.grpFoto.Location = new System.Drawing.Point(440, 20);
            this.grpFoto.Name = "grpFoto";
            this.grpFoto.Size = new System.Drawing.Size(430, 400);
            this.grpFoto.TabIndex = 1;
            this.grpFoto.TabStop = false;
            this.grpFoto.Text = "Foto (Opcional)";

            // picCamera
            this.picCamera.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picCamera.Location = new System.Drawing.Point(15, 60);
            this.picCamera.Name = "picCamera";
            this.picCamera.Size = new System.Drawing.Size(400, 300);
            this.picCamera.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCamera.TabIndex = 0;
            this.picCamera.TabStop = false;

            // cmbCameras
            this.cmbCameras.Location = new System.Drawing.Point(15, 30);
            this.cmbCameras.Name = "cmbCameras";
            this.cmbCameras.Size = new System.Drawing.Size(250, 23);
            
            // btnStartCam
            this.btnStartCam.Location = new System.Drawing.Point(280, 29);
            this.btnStartCam.Name = "btnStartCam";
            this.btnStartCam.Size = new System.Drawing.Size(135, 25);
            this.btnStartCam.Text = "Iniciar Câmera";
            this.btnStartCam.Click += new System.EventHandler(this.btnStartCam_Click);

            // btnCapture
            this.btnCapture.Location = new System.Drawing.Point(15, 370);
            this.btnCapture.Name = "btnCapture";
            this.btnCapture.Size = new System.Drawing.Size(190, 30);
            this.btnCapture.Text = "Capturar Foto";
            this.btnCapture.Click += new System.EventHandler(this.btnCapture_Click);

            // btnClearFoto
            this.btnClearFoto.Location = new System.Drawing.Point(225, 370);
            this.btnClearFoto.Name = "btnClearFoto";
            this.btnClearFoto.Size = new System.Drawing.Size(190, 30);
            this.btnClearFoto.Text = "Limpar / Sem Foto";
            this.btnClearFoto.Click += new System.EventHandler(this.btnClearFoto_Click);

            // 
            // btnEntrada
            // 
            this.btnEntrada.BackColor = System.Drawing.Color.LightGreen;
            this.btnEntrada.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnEntrada.Location = new System.Drawing.Point(20, 380);
            this.btnEntrada.Name = "btnEntrada";
            this.btnEntrada.Size = new System.Drawing.Size(400, 50);
            this.btnEntrada.TabIndex = 2;
            this.btnEntrada.Text = "REGISTRAR ENTRADA";
            this.btnEntrada.UseVisualStyleBackColor = false;
            this.btnEntrada.Click += new System.EventHandler(this.btnEntrada_Click);

            // 
            // btnSaida
            // 
            this.btnSaida.BackColor = System.Drawing.Color.LightSalmon;
            this.btnSaida.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnSaida.Location = new System.Drawing.Point(20, 440);
            this.btnSaida.Name = "btnSaida";
            this.btnSaida.Size = new System.Drawing.Size(400, 50);
            this.btnSaida.TabIndex = 3;
            this.btnSaida.Text = "REGISTRAR SAÍDA";
            this.btnSaida.UseVisualStyleBackColor = false;
            this.btnSaida.Click += new System.EventHandler(this.btnSaida_Click);

            // lblStatus
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblStatus.ForeColor = System.Drawing.Color.Blue;
            this.lblStatus.Location = new System.Drawing.Point(20, 510);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(850, 30);
            this.lblStatus.Text = "Pronto.";

            // 
            // tabHistorico
            // 
            this.tabHistorico.Controls.Add(this.btnExportCsv);
            this.tabHistorico.Controls.Add(this.btnRefreshLog);
            this.tabHistorico.Controls.Add(this.gridLog);
            this.tabHistorico.Location = new System.Drawing.Point(4, 24);
            this.tabHistorico.Name = "tabHistorico";
            this.tabHistorico.Padding = new System.Windows.Forms.Padding(3);
            this.tabHistorico.Size = new System.Drawing.Size(892, 572);
            this.tabHistorico.TabIndex = 1;
            this.tabHistorico.Text = "Histórico";
            this.tabHistorico.UseVisualStyleBackColor = true;

            // btnRefreshLog
            this.btnRefreshLog.Location = new System.Drawing.Point(10, 10);
            this.btnRefreshLog.Name = "btnRefreshLog";
            this.btnRefreshLog.Size = new System.Drawing.Size(100, 30);
            this.btnRefreshLog.Text = "Atualizar";
            this.btnRefreshLog.Click += new System.EventHandler(this.btnRefreshLog_Click);

            // btnExportCsv
            this.btnExportCsv.Location = new System.Drawing.Point(120, 10);
            this.btnExportCsv.Name = "btnExportCsv";
            this.btnExportCsv.Size = new System.Drawing.Size(100, 30);
            this.btnExportCsv.Text = "Exportar CSV";
            this.btnExportCsv.Click += new System.EventHandler(this.btnExportCsv_Click);

            // gridLog
            this.gridLog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridLog.Location = new System.Drawing.Point(10, 50);
            this.gridLog.Name = "gridLog";
            this.gridLog.RowTemplate.Height = 25;
            this.gridLog.Size = new System.Drawing.Size(870, 510);
            this.gridLog.TabIndex = 1;
            this.gridLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));

            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.BackgroundImage = global::SoftwarePortaria.Properties.Resources.logo_lunatech;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.Controls.Add(this.lblFooter); // Adicionar Label
            this.Controls.Add(this.tabControlMain);
            this.Name = "MainForm";
            this.Text = "Software Portaria";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.tabControlMain.ResumeLayout(false);
            this.tabRegistro.ResumeLayout(false);
            this.tabHistorico.ResumeLayout(false);
            this.grpCadastro.ResumeLayout(false);
            this.grpCadastro.PerformLayout();
            this.grpFoto.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picCamera)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridLog)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabRegistro;
        private System.Windows.Forms.TabPage tabHistorico;
        
        private System.Windows.Forms.GroupBox grpCadastro;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.ComboBox cmbTipo;
        private System.Windows.Forms.Label lblDoc;
        private System.Windows.Forms.TextBox txtDoc;
        private System.Windows.Forms.Label lblPlaca;
        private System.Windows.Forms.TextBox txtPlaca;
        private System.Windows.Forms.Label lblPorteiro;
        private System.Windows.Forms.TextBox txtPorteiro;
        private System.Windows.Forms.Button btnSearch;

        private System.Windows.Forms.GroupBox grpFoto;
        private System.Windows.Forms.PictureBox picCamera;
        private System.Windows.Forms.ComboBox cmbCameras;
        private System.Windows.Forms.Button btnStartCam;
        private System.Windows.Forms.Button btnCapture;
        private System.Windows.Forms.Button btnClearFoto;

        private System.Windows.Forms.Button btnEntrada;
        private System.Windows.Forms.Button btnSaida;
        private System.Windows.Forms.Label lblStatus;

        private System.Windows.Forms.DataGridView gridLog;
        private System.Windows.Forms.Button btnRefreshLog;
        private System.Windows.Forms.Button btnExportCsv;
        private System.Windows.Forms.Label lblFooter;
    }
}
