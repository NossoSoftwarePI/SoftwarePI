namespace WindowsFormsApp1.Forms
{
    partial class DemandaModalForm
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
            this.pnlDados = new Guna.UI2.WinForms.Guna2Panel();
            this.btnFechar = new Guna.UI2.WinForms.Guna2ControlBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblAssunto = new System.Windows.Forms.Label();
            this.txtAssunto = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblDescricao = new System.Windows.Forms.Label();
            this.txtDescricao = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblSetor = new System.Windows.Forms.Label();
            this.cmbSetor = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblCliente = new System.Windows.Forms.Label();
            this.txtCliente = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblTelefone = new System.Windows.Forms.Label();
            this.txtTelefone = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblOrcamento = new System.Windows.Forms.Label();
            this.txtOrcamento = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblPrazo = new System.Windows.Forms.Label();
            this.dtpPrazo = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.btnExcluir = new Guna.UI2.WinForms.Guna2Button();
            this.btnCancelar = new Guna.UI2.WinForms.Guna2Button();
            this.btnSalvar = new Guna.UI2.WinForms.Guna2Button();
            this.pnlDados.SuspendLayout();
            this.SuspendLayout();
            //
            // bordas
            //
            this.bordas.BorderRadius = 6;
            this.bordas.ContainerControl = this;
            this.bordas.DockIndicatorTransparencyValue = 0.6D;
            this.bordas.TransparentWhileDrag = true;
            //
            // pnlDados
            //
            this.pnlDados.Controls.Add(this.btnFechar);
            this.pnlDados.Controls.Add(this.lblTitulo);
            this.pnlDados.Controls.Add(this.lblAssunto);
            this.pnlDados.Controls.Add(this.txtAssunto);
            this.pnlDados.Controls.Add(this.lblDescricao);
            this.pnlDados.Controls.Add(this.txtDescricao);
            this.pnlDados.Controls.Add(this.lblStatus);
            this.pnlDados.Controls.Add(this.cmbStatus);
            this.pnlDados.Controls.Add(this.lblSetor);
            this.pnlDados.Controls.Add(this.cmbSetor);
            this.pnlDados.Controls.Add(this.lblCliente);
            this.pnlDados.Controls.Add(this.txtCliente);
            this.pnlDados.Controls.Add(this.lblEmail);
            this.pnlDados.Controls.Add(this.txtEmail);
            this.pnlDados.Controls.Add(this.lblTelefone);
            this.pnlDados.Controls.Add(this.txtTelefone);
            this.pnlDados.Controls.Add(this.lblOrcamento);
            this.pnlDados.Controls.Add(this.txtOrcamento);
            this.pnlDados.Controls.Add(this.lblPrazo);
            this.pnlDados.Controls.Add(this.dtpPrazo);
            this.pnlDados.Location = new System.Drawing.Point(14, 14);
            this.pnlDados.Name = "pnlDados";
            this.pnlDados.Size = new System.Drawing.Size(900, 358);
            this.pnlDados.TabIndex = 0;
            this.pnlDados.Tag = "superficie";
            //
            // btnFechar
            //
            this.btnFechar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnFechar.CustomClick = true;
            this.btnFechar.Location = new System.Drawing.Point(856, 8);
            this.btnFechar.Name = "btnFechar";
            this.btnFechar.Size = new System.Drawing.Size(36, 30);
            this.btnFechar.TabIndex = 20;
            this.btnFechar.Click += new System.EventHandler(this.btnCancelar_Click);
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(18, 14);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.TabIndex = 21;
            this.lblTitulo.Text = "Demanda";
            //
            // lblAssunto
            //
            this.lblAssunto.AutoSize = true;
            this.lblAssunto.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblAssunto.Location = new System.Drawing.Point(20, 74);
            this.lblAssunto.Name = "lblAssunto";
            this.lblAssunto.TabIndex = 22;
            this.lblAssunto.Tag = "secundario";
            this.lblAssunto.Text = "Assunto";
            //
            // txtAssunto
            //
            this.txtAssunto.AccessibleName = "Assunto";
            this.txtAssunto.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtAssunto.DefaultText = "";
            this.txtAssunto.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtAssunto.Location = new System.Drawing.Point(20, 98);
            this.txtAssunto.MaxLength = 150;
            this.txtAssunto.Name = "txtAssunto";
            this.txtAssunto.SelectedText = "";
            this.txtAssunto.Size = new System.Drawing.Size(420, 40);
            this.txtAssunto.TabIndex = 0;
            //
            // lblDescricao
            //
            this.lblDescricao.AutoSize = true;
            this.lblDescricao.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblDescricao.Location = new System.Drawing.Point(20, 148);
            this.lblDescricao.Name = "lblDescricao";
            this.lblDescricao.TabIndex = 23;
            this.lblDescricao.Tag = "secundario";
            this.lblDescricao.Text = "Descrição";
            //
            // txtDescricao
            //
            this.txtDescricao.AccessibleName = "Descrição";
            this.txtDescricao.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDescricao.DefaultText = "";
            this.txtDescricao.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtDescricao.Location = new System.Drawing.Point(20, 172);
            this.txtDescricao.MaxLength = 5000;
            this.txtDescricao.Multiline = true;
            this.txtDescricao.Name = "txtDescricao";
            this.txtDescricao.SelectedText = "";
            this.txtDescricao.Size = new System.Drawing.Size(420, 88);
            this.txtDescricao.TabIndex = 1;
            //
            // lblStatus
            //
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblStatus.Location = new System.Drawing.Point(20, 270);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.TabIndex = 24;
            this.lblStatus.Tag = "secundario";
            this.lblStatus.Text = "Status";
            //
            // cmbStatus
            //
            this.cmbStatus.AccessibleName = "Status";
            this.cmbStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.cmbStatus.ItemHeight = 34;
            this.cmbStatus.Location = new System.Drawing.Point(20, 294);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(200, 40);
            this.cmbStatus.TabIndex = 2;
            //
            // lblSetor
            //
            this.lblSetor.AutoSize = true;
            this.lblSetor.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblSetor.Location = new System.Drawing.Point(240, 270);
            this.lblSetor.Name = "lblSetor";
            this.lblSetor.TabIndex = 25;
            this.lblSetor.Tag = "secundario";
            this.lblSetor.Text = "Setor";
            //
            // cmbSetor
            //
            this.cmbSetor.AccessibleName = "Setor";
            this.cmbSetor.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbSetor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSetor.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.cmbSetor.ItemHeight = 34;
            this.cmbSetor.Location = new System.Drawing.Point(240, 294);
            this.cmbSetor.Name = "cmbSetor";
            this.cmbSetor.Size = new System.Drawing.Size(200, 40);
            this.cmbSetor.TabIndex = 3;
            //
            // lblCliente
            //
            this.lblCliente.AutoSize = true;
            this.lblCliente.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblCliente.Location = new System.Drawing.Point(460, 74);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.TabIndex = 26;
            this.lblCliente.Tag = "secundario";
            this.lblCliente.Text = "Nome do cliente";
            //
            // txtCliente
            //
            this.txtCliente.AccessibleName = "Cliente";
            this.txtCliente.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCliente.DefaultText = "";
            this.txtCliente.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtCliente.Location = new System.Drawing.Point(460, 98);
            this.txtCliente.MaxLength = 120;
            this.txtCliente.Name = "txtCliente";
            this.txtCliente.SelectedText = "";
            this.txtCliente.Size = new System.Drawing.Size(420, 40);
            this.txtCliente.TabIndex = 4;
            //
            // lblEmail
            //
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblEmail.Location = new System.Drawing.Point(460, 148);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.TabIndex = 27;
            this.lblEmail.Tag = "secundario";
            this.lblEmail.Text = "E-mail do cliente";
            //
            // txtEmail
            //
            this.txtEmail.AccessibleName = "E-mail do cliente";
            this.txtEmail.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEmail.DefaultText = "";
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtEmail.Location = new System.Drawing.Point(460, 172);
            this.txtEmail.MaxLength = 150;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.SelectedText = "";
            this.txtEmail.Size = new System.Drawing.Size(200, 40);
            this.txtEmail.TabIndex = 5;
            //
            // lblTelefone
            //
            this.lblTelefone.AutoSize = true;
            this.lblTelefone.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblTelefone.Location = new System.Drawing.Point(680, 148);
            this.lblTelefone.Name = "lblTelefone";
            this.lblTelefone.TabIndex = 28;
            this.lblTelefone.Tag = "secundario";
            this.lblTelefone.Text = "Telefone (com DDD)";
            //
            // txtTelefone
            //
            this.txtTelefone.AccessibleName = "Telefone do cliente";
            this.txtTelefone.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTelefone.DefaultText = "";
            this.txtTelefone.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtTelefone.Location = new System.Drawing.Point(680, 172);
            this.txtTelefone.MaxLength = 20;
            this.txtTelefone.Name = "txtTelefone";
            this.txtTelefone.SelectedText = "";
            this.txtTelefone.Size = new System.Drawing.Size(200, 40);
            this.txtTelefone.TabIndex = 6;
            //
            // lblOrcamento
            //
            this.lblOrcamento.AutoSize = true;
            this.lblOrcamento.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblOrcamento.Location = new System.Drawing.Point(460, 222);
            this.lblOrcamento.Name = "lblOrcamento";
            this.lblOrcamento.TabIndex = 29;
            this.lblOrcamento.Tag = "secundario";
            this.lblOrcamento.Text = "Orçamento (R$)";
            //
            // txtOrcamento
            //
            this.txtOrcamento.AccessibleName = "Orçamento";
            this.txtOrcamento.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtOrcamento.DefaultText = "";
            this.txtOrcamento.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtOrcamento.Location = new System.Drawing.Point(460, 246);
            this.txtOrcamento.MaxLength = 18;
            this.txtOrcamento.Name = "txtOrcamento";
            this.txtOrcamento.SelectedText = "";
            this.txtOrcamento.Size = new System.Drawing.Size(200, 40);
            this.txtOrcamento.TabIndex = 7;
            //
            // lblPrazo
            //
            this.lblPrazo.AutoSize = true;
            this.lblPrazo.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblPrazo.Location = new System.Drawing.Point(680, 222);
            this.lblPrazo.Name = "lblPrazo";
            this.lblPrazo.TabIndex = 30;
            this.lblPrazo.Tag = "secundario";
            this.lblPrazo.Text = "Prazo";
            //
            // dtpPrazo
            //
            this.dtpPrazo.AccessibleName = "Prazo";
            this.dtpPrazo.Checked = true;
            this.dtpPrazo.CustomFormat = "dd/MM/yyyy";
            this.dtpPrazo.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.dtpPrazo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpPrazo.Location = new System.Drawing.Point(680, 246);
            this.dtpPrazo.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpPrazo.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
            this.dtpPrazo.Name = "dtpPrazo";
            this.dtpPrazo.Size = new System.Drawing.Size(200, 40);
            this.dtpPrazo.TabIndex = 8;
            this.dtpPrazo.Value = new System.DateTime(2026, 1, 1, 0, 0, 0, 0);
            //
            // btnExcluir
            //
            this.btnExcluir.AccessibleName = "Excluir";
            this.btnExcluir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExcluir.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnExcluir.Location = new System.Drawing.Point(14, 386);
            this.btnExcluir.Name = "btnExcluir";
            this.btnExcluir.Size = new System.Drawing.Size(120, 40);
            this.btnExcluir.TabIndex = 3;
            this.btnExcluir.Tag = "secundario";
            this.btnExcluir.Text = "Excluir";
            this.btnExcluir.Click += new System.EventHandler(this.btnExcluir_Click);
            //
            // btnCancelar
            //
            this.btnCancelar.AccessibleName = "Cancelar";
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnCancelar.Location = new System.Drawing.Point(664, 386);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(120, 40);
            this.btnCancelar.TabIndex = 2;
            this.btnCancelar.Tag = "secundario";
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            //
            // btnSalvar
            //
            this.btnSalvar.AccessibleName = "Salvar";
            this.btnSalvar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSalvar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnSalvar.Location = new System.Drawing.Point(794, 386);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(120, 40);
            this.btnSalvar.TabIndex = 1;
            this.btnSalvar.Text = "Salvar";
            this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
            //
            // DemandaModalForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(928, 442);
            this.Controls.Add(this.pnlDados);
            this.Controls.Add(this.btnSalvar);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnExcluir);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "DemandaModalForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Expedite - Demanda";
            this.Load += new System.EventHandler(this.DemandaModalForm_Load);
            this.Shown += new System.EventHandler(this.DemandaModalForm_Shown);
            this.pnlDados.ResumeLayout(false);
            this.pnlDados.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm bordas;
        private Guna.UI2.WinForms.Guna2Panel pnlDados;
        private Guna.UI2.WinForms.Guna2ControlBox btnFechar;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblAssunto;
        private Guna.UI2.WinForms.Guna2TextBox txtAssunto;
        private System.Windows.Forms.Label lblDescricao;
        private Guna.UI2.WinForms.Guna2TextBox txtDescricao;
        private System.Windows.Forms.Label lblStatus;
        private Guna.UI2.WinForms.Guna2ComboBox cmbStatus;
        private System.Windows.Forms.Label lblSetor;
        private Guna.UI2.WinForms.Guna2ComboBox cmbSetor;
        private System.Windows.Forms.Label lblCliente;
        private Guna.UI2.WinForms.Guna2TextBox txtCliente;
        private System.Windows.Forms.Label lblEmail;
        private Guna.UI2.WinForms.Guna2TextBox txtEmail;
        private System.Windows.Forms.Label lblTelefone;
        private Guna.UI2.WinForms.Guna2TextBox txtTelefone;
        private System.Windows.Forms.Label lblOrcamento;
        private Guna.UI2.WinForms.Guna2TextBox txtOrcamento;
        private System.Windows.Forms.Label lblPrazo;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpPrazo;
        private Guna.UI2.WinForms.Guna2Button btnExcluir;
        private Guna.UI2.WinForms.Guna2Button btnCancelar;
        private Guna.UI2.WinForms.Guna2Button btnSalvar;
    }
}
