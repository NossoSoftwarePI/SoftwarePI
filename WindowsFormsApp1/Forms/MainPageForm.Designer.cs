namespace WindowsFormsApp1.Forms
{
    partial class MainPageForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.bordas = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.arrastar = new Guna.UI2.WinForms.Guna2DragControl(this.components);
            this.pnlHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.lblNome = new System.Windows.Forms.Label();
            this.lblCargo = new System.Windows.Forms.Label();
            this.chipSetor = new Guna.UI2.WinForms.Guna2Chip();
            this.btnSair = new Guna.UI2.WinForms.Guna2Button();
            this.btnMinimizar = new Guna.UI2.WinForms.Guna2ControlBox();
            this.btnFechar = new Guna.UI2.WinForms.Guna2ControlBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblContagem = new System.Windows.Forms.Label();
            this.btnNovoFuncionario = new Guna.UI2.WinForms.Guna2Button();
            this.btnNova = new Guna.UI2.WinForms.Guna2Button();
            this.btnEditar = new Guna.UI2.WinForms.Guna2Button();
            this.btnAtualizar = new Guna.UI2.WinForms.Guna2Button();
            this.pnlTabela = new Guna.UI2.WinForms.Guna2Panel();
            this.gridDemandas = new Guna.UI2.WinForms.Guna2DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSetor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAssunto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrazo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAcoes = new System.Windows.Forms.DataGridViewLinkColumn();
            this.pnlHeader.SuspendLayout();
            this.pnlTabela.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDemandas)).BeginInit();
            this.SuspendLayout();
            //
            // bordas
            //
            this.bordas.BorderRadius = 6;
            this.bordas.ContainerControl = this;
            this.bordas.DockIndicatorTransparencyValue = 0.6D;
            this.bordas.TransparentWhileDrag = true;
            //
            // arrastar
            //
            this.arrastar.DockIndicatorTransparencyValue = 0.6D;
            this.arrastar.TargetControl = this.pnlHeader;
            this.arrastar.UseTransparentDrag = true;
            //
            // pnlHeader
            //
            this.pnlHeader.Controls.Add(this.lblNome);
            this.pnlHeader.Controls.Add(this.lblCargo);
            this.pnlHeader.Controls.Add(this.chipSetor);
            this.pnlHeader.Controls.Add(this.btnSair);
            this.pnlHeader.Controls.Add(this.btnMinimizar);
            this.pnlHeader.Controls.Add(this.btnFechar);
            this.pnlHeader.Location = new System.Drawing.Point(12, 12);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1136, 76);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Tag = "superficie";
            //
            // lblNome
            //
            this.lblNome.AutoSize = true;
            this.lblNome.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblNome.Location = new System.Drawing.Point(20, 12);
            this.lblNome.Name = "lblNome";
            this.lblNome.TabIndex = 0;
            this.lblNome.Text = "Nome";
            //
            // lblCargo
            //
            this.lblCargo.AutoSize = true;
            this.lblCargo.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblCargo.Location = new System.Drawing.Point(21, 40);
            this.lblCargo.Name = "lblCargo";
            this.lblCargo.TabIndex = 1;
            this.lblCargo.Tag = "secundario";
            this.lblCargo.Text = "Cargo";
            //
            // chipSetor
            //
            this.chipSetor.BorderRadius = 6;
            this.chipSetor.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.chipSetor.Location = new System.Drawing.Point(330, 24);
            this.chipSetor.Name = "chipSetor";
            this.chipSetor.Size = new System.Drawing.Size(170, 30);
            this.chipSetor.TabIndex = 2;
            this.chipSetor.Text = "Setor";
            this.chipSetor.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            //
            // btnSair
            //
            this.btnSair.AccessibleName = "Sair";
            this.btnSair.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnSair.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSair.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnSair.Location = new System.Drawing.Point(966, 22);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(70, 34);
            this.btnSair.TabIndex = 3;
            this.btnSair.Tag = "secundario";
            this.btnSair.Text = "Sair";
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            //
            // btnMinimizar
            //
            this.btnMinimizar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnMinimizar.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MinimizeBox;
            this.btnMinimizar.Location = new System.Drawing.Point(1052, 8);
            this.btnMinimizar.Name = "btnMinimizar";
            this.btnMinimizar.Size = new System.Drawing.Size(36, 30);
            this.btnMinimizar.TabIndex = 4;
            //
            // btnFechar
            //
            this.btnFechar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnFechar.Location = new System.Drawing.Point(1092, 8);
            this.btnFechar.Name = "btnFechar";
            this.btnFechar.Size = new System.Drawing.Size(36, 30);
            this.btnFechar.TabIndex = 5;
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(16, 102);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "Demandas do setor";
            //
            // lblContagem
            //
            this.lblContagem.AutoSize = true;
            this.lblContagem.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblContagem.Location = new System.Drawing.Point(19, 138);
            this.lblContagem.Name = "lblContagem";
            this.lblContagem.TabIndex = 2;
            this.lblContagem.Tag = "secundario";
            this.lblContagem.Text = "0 demandas";
            //
            // btnNovoFuncionario
            //
            this.btnNovoFuncionario.AccessibleName = "Novo Funcionário";
            this.btnNovoFuncionario.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnNovoFuncionario.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNovoFuncionario.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnNovoFuncionario.Location = new System.Drawing.Point(538, 106);
            this.btnNovoFuncionario.Name = "btnNovoFuncionario";
            this.btnNovoFuncionario.Size = new System.Drawing.Size(150, 42);
            this.btnNovoFuncionario.TabIndex = 6;
            this.btnNovoFuncionario.Tag = "secundario";
            this.btnNovoFuncionario.Text = "Novo Funcionário";
            this.btnNovoFuncionario.Visible = false;
            this.btnNovoFuncionario.Click += new System.EventHandler(this.btnNovoFuncionario_Click);
            //
            // btnNova
            //
            this.btnNova.AccessibleName = "Nova Demanda";
            this.btnNova.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnNova.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNova.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnNova.Location = new System.Drawing.Point(698, 106);
            this.btnNova.Name = "btnNova";
            this.btnNova.Size = new System.Drawing.Size(150, 42);
            this.btnNova.TabIndex = 3;
            this.btnNova.Text = "Nova Demanda";
            this.btnNova.Click += new System.EventHandler(this.btnNova_Click);
            //
            // btnEditar
            //
            this.btnEditar.AccessibleName = "Editar Demanda";
            this.btnEditar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnEditar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditar.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnEditar.Location = new System.Drawing.Point(858, 106);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(150, 42);
            this.btnEditar.TabIndex = 4;
            this.btnEditar.Tag = "secundario";
            this.btnEditar.Text = "Editar Demanda";
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            //
            // btnAtualizar
            //
            this.btnAtualizar.AccessibleName = "Atualizar";
            this.btnAtualizar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnAtualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAtualizar.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnAtualizar.Location = new System.Drawing.Point(1018, 106);
            this.btnAtualizar.Name = "btnAtualizar";
            this.btnAtualizar.Size = new System.Drawing.Size(130, 42);
            this.btnAtualizar.TabIndex = 5;
            this.btnAtualizar.Tag = "secundario";
            this.btnAtualizar.Text = "Atualizar";
            this.btnAtualizar.Click += new System.EventHandler(this.btnAtualizar_Click);
            //
            // pnlTabela
            //
            this.pnlTabela.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom
                | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pnlTabela.Controls.Add(this.gridDemandas);
            this.pnlTabela.Location = new System.Drawing.Point(12, 164);
            this.pnlTabela.Name = "pnlTabela";
            this.pnlTabela.Padding = new System.Windows.Forms.Padding(8);
            this.pnlTabela.Size = new System.Drawing.Size(1136, 524);
            this.pnlTabela.TabIndex = 6;
            this.pnlTabela.Tag = "superficie";
            //
            // gridDemandas
            //
            this.gridDemandas.AccessibleName = "Demandas";
            this.gridDemandas.AllowUserToAddRows = false;
            this.gridDemandas.AllowUserToDeleteRows = false;
            this.gridDemandas.AllowUserToResizeRows = false;
            this.gridDemandas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridDemandas.ColumnHeadersHeight = 40;
            this.gridDemandas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colId, this.colSetor, this.colCliente, this.colAssunto, this.colPrazo, this.colStatus, this.colAcoes });
            this.gridDemandas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridDemandas.Location = new System.Drawing.Point(8, 8);
            this.gridDemandas.MultiSelect = false;
            this.gridDemandas.Name = "gridDemandas";
            this.gridDemandas.ReadOnly = true;
            this.gridDemandas.RowHeadersVisible = false;
            this.gridDemandas.RowTemplate.Height = 38;
            this.gridDemandas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridDemandas.Size = new System.Drawing.Size(1120, 508);
            this.gridDemandas.TabIndex = 0;
            this.gridDemandas.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridDemandas_CellContentClick);
            this.gridDemandas.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.gridDemandas_DataError);
            this.gridDemandas.CellFormatting +=new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.gridDemandas_CellFormatting);
            //
            // colunas
            //
            this.colId.DataPropertyName = "Id";
            this.colId.FillWeight = 8F;
            this.colId.HeaderText = "ID";
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            this.colSetor.DataPropertyName = "SetorNome";
            this.colSetor.FillWeight = 14F;
            this.colSetor.HeaderText = "Setor";
            this.colSetor.Name = "colSetor";
            this.colSetor.ReadOnly = true;
            this.colSetor.Visible = false;
            this.colCliente.DataPropertyName = "Cliente";
            this.colCliente.FillWeight = 24F;
            this.colCliente.HeaderText = "Cliente";
            this.colCliente.Name = "colCliente";
            this.colCliente.ReadOnly = true;
            this.colAssunto.DataPropertyName = "Titulo";
            this.colAssunto.FillWeight = 34F;
            this.colAssunto.HeaderText = "Assunto";
            this.colAssunto.Name = "colAssunto";
            this.colAssunto.ReadOnly = true;
            this.colPrazo.DataPropertyName = "Prazo";
            this.colPrazo.FillWeight = 12F;
            this.colPrazo.HeaderText = "Prazo";
            this.colPrazo.Name = "colPrazo";
            this.colPrazo.ReadOnly = true;
            this.colStatus.DataPropertyName = "Status";
            this.colStatus.FillWeight = 14F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            this.colAcoes.DataPropertyName = "Acao";
            this.colAcoes.FillWeight = 8F;
            this.colAcoes.HeaderText = "Ações";
            this.colAcoes.Name = "colAcoes";
            this.colAcoes.ReadOnly = true;
            //
            // MainPageForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1160, 700);
            this.Controls.Add(this.pnlTabela);
            this.Controls.Add(this.btnAtualizar);
            this.Controls.Add(this.btnEditar);
            this.Controls.Add(this.btnNovoFuncionario);
            this.Controls.Add(this.btnNova);
            this.Controls.Add(this.lblContagem);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "MainPageForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Expedite - Demandas";
            this.Load += new System.EventHandler(this.MainPageForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlTabela.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridDemandas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm bordas;
        private Guna.UI2.WinForms.Guna2DragControl arrastar;
        private Guna.UI2.WinForms.Guna2Panel pnlHeader;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.Label lblCargo;
        private Guna.UI2.WinForms.Guna2Chip chipSetor;
        private Guna.UI2.WinForms.Guna2Button btnSair;
        private Guna.UI2.WinForms.Guna2ControlBox btnMinimizar;
        private Guna.UI2.WinForms.Guna2ControlBox btnFechar;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblContagem;
        private Guna.UI2.WinForms.Guna2Button btnNovoFuncionario;
        private Guna.UI2.WinForms.Guna2Button btnNova;
        private Guna.UI2.WinForms.Guna2Button btnEditar;
        private Guna.UI2.WinForms.Guna2Button btnAtualizar;
        private Guna.UI2.WinForms.Guna2Panel pnlTabela;
        private Guna.UI2.WinForms.Guna2DataGridView gridDemandas;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSetor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAssunto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrazo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewLinkColumn colAcoes;
    }
}
