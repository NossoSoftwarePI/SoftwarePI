namespace WindowsFormsApp1.Forms
{
    partial class CadastroFuncionarioForm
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
            this.lblNome = new System.Windows.Forms.Label();
            this.txtNome = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblCargo = new System.Windows.Forms.Label();
            this.txtCargo = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblSetor = new System.Windows.Forms.Label();
            this.cmbSetor = new Guna.UI2.WinForms.Guna2ComboBox();
            this.chkAdmin = new Guna.UI2.WinForms.Guna2CheckBox();
            this.lblSenha = new System.Windows.Forms.Label();
            this.txtSenha = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblConfirmar = new System.Windows.Forms.Label();
            this.txtConfirmar = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblRegraSenha = new System.Windows.Forms.Label();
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
            this.bordas.ResizeForm = false;
            this.bordas.TransparentWhileDrag = true;
            //
            // pnlDados
            //
            this.pnlDados.Controls.Add(this.btnFechar);
            this.pnlDados.Controls.Add(this.lblTitulo);
            this.pnlDados.Controls.Add(this.lblNome);
            this.pnlDados.Controls.Add(this.txtNome);
            this.pnlDados.Controls.Add(this.lblEmail);
            this.pnlDados.Controls.Add(this.txtEmail);
            this.pnlDados.Controls.Add(this.lblCargo);
            this.pnlDados.Controls.Add(this.txtCargo);
            this.pnlDados.Controls.Add(this.lblSetor);
            this.pnlDados.Controls.Add(this.cmbSetor);
            this.pnlDados.Controls.Add(this.chkAdmin);
            this.pnlDados.Controls.Add(this.lblSenha);
            this.pnlDados.Controls.Add(this.txtSenha);
            this.pnlDados.Controls.Add(this.lblConfirmar);
            this.pnlDados.Controls.Add(this.txtConfirmar);
            this.pnlDados.Controls.Add(this.lblRegraSenha);
            this.pnlDados.Location = new System.Drawing.Point(14, 14);
            this.pnlDados.Name = "pnlDados";
            this.pnlDados.Size = new System.Drawing.Size(520, 470);
            this.pnlDados.TabIndex = 0;
            this.pnlDados.Tag = "superficie";
            //
            // btnFechar
            //
            this.btnFechar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnFechar.CustomClick = true;
            this.btnFechar.Location = new System.Drawing.Point(476, 8);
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
            this.lblTitulo.Text = "Novo funcionário";
            //
            // lblNome
            //
            this.lblNome.AutoSize = true;
            this.lblNome.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblNome.Location = new System.Drawing.Point(20, 64);
            this.lblNome.Name = "lblNome";
            this.lblNome.TabIndex = 22;
            this.lblNome.Tag = "secundario";
            this.lblNome.Text = "Nome completo";
            //
            // txtNome
            //
            this.txtNome.AccessibleName = "Nome completo";
            this.txtNome.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNome.DefaultText = "";
            this.txtNome.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtNome.Location = new System.Drawing.Point(20, 88);
            this.txtNome.MaxLength = 120;
            this.txtNome.Name = "txtNome";
            this.txtNome.SelectedText = "";
            this.txtNome.Size = new System.Drawing.Size(480, 40);
            this.txtNome.TabIndex = 0;
            //
            // lblEmail
            //
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblEmail.Location = new System.Drawing.Point(20, 138);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.TabIndex = 23;
            this.lblEmail.Tag = "secundario";
            this.lblEmail.Text = "E-mail";
            //
            // txtEmail
            //
            this.txtEmail.AccessibleName = "E-mail";
            this.txtEmail.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEmail.DefaultText = "";
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtEmail.Location = new System.Drawing.Point(20, 162);
            this.txtEmail.MaxLength = 150;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.SelectedText = "";
            this.txtEmail.Size = new System.Drawing.Size(480, 40);
            this.txtEmail.TabIndex = 1;
            //
            // lblCargo
            //
            this.lblCargo.AutoSize = true;
            this.lblCargo.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblCargo.Location = new System.Drawing.Point(20, 212);
            this.lblCargo.Name = "lblCargo";
            this.lblCargo.TabIndex = 24;
            this.lblCargo.Tag = "secundario";
            this.lblCargo.Text = "Cargo";
            //
            // txtCargo
            //
            this.txtCargo.AccessibleName = "Cargo";
            this.txtCargo.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCargo.DefaultText = "";
            this.txtCargo.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtCargo.Location = new System.Drawing.Point(20, 236);
            this.txtCargo.MaxLength = 80;
            this.txtCargo.Name = "txtCargo";
            this.txtCargo.SelectedText = "";
            this.txtCargo.Size = new System.Drawing.Size(480, 40);
            this.txtCargo.TabIndex = 2;
            //
            // lblSetor
            //
            this.lblSetor.AutoSize = true;
            this.lblSetor.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblSetor.Location = new System.Drawing.Point(20, 286);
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
            this.cmbSetor.Location = new System.Drawing.Point(20, 310);
            this.cmbSetor.Name = "cmbSetor";
            this.cmbSetor.Size = new System.Drawing.Size(230, 40);
            this.cmbSetor.TabIndex = 3;
            //
            // chkAdmin
            //
            this.chkAdmin.AccessibleName = "Administrador";
            this.chkAdmin.AutoSize = true;
            this.chkAdmin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkAdmin.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.chkAdmin.Location = new System.Drawing.Point(270, 320);
            this.chkAdmin.Name = "chkAdmin";
            this.chkAdmin.TabIndex = 4;
            this.chkAdmin.Text = "Administrador";
            //
            // lblSenha
            //
            this.lblSenha.AutoSize = true;
            this.lblSenha.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblSenha.Location = new System.Drawing.Point(20, 360);
            this.lblSenha.Name = "lblSenha";
            this.lblSenha.TabIndex = 26;
            this.lblSenha.Tag = "secundario";
            this.lblSenha.Text = "Senha";
            //
            // txtSenha
            //
            this.txtSenha.AccessibleName = "Senha";
            this.txtSenha.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSenha.DefaultText = "";
            this.txtSenha.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtSenha.Location = new System.Drawing.Point(20, 384);
            this.txtSenha.MaxLength = 64;
            this.txtSenha.Name = "txtSenha";
            this.txtSenha.SelectedText = "";
            this.txtSenha.Size = new System.Drawing.Size(230, 40);
            this.txtSenha.TabIndex = 5;
            this.txtSenha.UseSystemPasswordChar = true;
            //
            // lblConfirmar
            //
            this.lblConfirmar.AutoSize = true;
            this.lblConfirmar.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblConfirmar.Location = new System.Drawing.Point(270, 360);
            this.lblConfirmar.Name = "lblConfirmar";
            this.lblConfirmar.TabIndex = 27;
            this.lblConfirmar.Tag = "secundario";
            this.lblConfirmar.Text = "Confirmar senha";
            //
            // txtConfirmar
            //
            this.txtConfirmar.AccessibleName = "Confirmar senha";
            this.txtConfirmar.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtConfirmar.DefaultText = "";
            this.txtConfirmar.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtConfirmar.Location = new System.Drawing.Point(270, 384);
            this.txtConfirmar.MaxLength = 64;
            this.txtConfirmar.Name = "txtConfirmar";
            this.txtConfirmar.SelectedText = "";
            this.txtConfirmar.Size = new System.Drawing.Size(230, 40);
            this.txtConfirmar.TabIndex = 6;
            this.txtConfirmar.UseSystemPasswordChar = true;
            //
            // lblRegraSenha
            //
            this.lblRegraSenha.AutoSize = true;
            this.lblRegraSenha.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRegraSenha.Location = new System.Drawing.Point(20, 434);
            this.lblRegraSenha.Name = "lblRegraSenha";
            this.lblRegraSenha.TabIndex = 28;
            this.lblRegraSenha.Tag = "secundario";
            this.lblRegraSenha.Text = "De 8 a 64 caracteres, com letras e números.";
            //
            // btnCancelar
            //
            this.btnCancelar.AccessibleName = "Cancelar";
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnCancelar.Location = new System.Drawing.Point(284, 498);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(120, 40);
            this.btnCancelar.TabIndex = 2;
            this.btnCancelar.Tag = "secundario";
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            //
            // btnSalvar
            //
            this.btnSalvar.AccessibleName = "Cadastrar";
            this.btnSalvar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSalvar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnSalvar.Location = new System.Drawing.Point(414, 498);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(120, 40);
            this.btnSalvar.TabIndex = 1;
            this.btnSalvar.Text = "Cadastrar";
            this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
            //
            // CadastroFuncionarioForm
            //
            this.AcceptButton = this.btnSalvar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.btnCancelar;
            this.ClientSize = new System.Drawing.Size(548, 552);
            this.Controls.Add(this.pnlDados);
            this.Controls.Add(this.btnSalvar);
            this.Controls.Add(this.btnCancelar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "CadastroFuncionarioForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Expedite - Novo funcionário";
            this.Load += new System.EventHandler(this.CadastroFuncionarioForm_Load);
            this.Shown += new System.EventHandler(this.CadastroFuncionarioForm_Shown);
            this.pnlDados.ResumeLayout(false);
            this.pnlDados.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm bordas;
        private Guna.UI2.WinForms.Guna2Panel pnlDados;
        private Guna.UI2.WinForms.Guna2ControlBox btnFechar;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblNome;
        private Guna.UI2.WinForms.Guna2TextBox txtNome;
        private System.Windows.Forms.Label lblEmail;
        private Guna.UI2.WinForms.Guna2TextBox txtEmail;
        private System.Windows.Forms.Label lblCargo;
        private Guna.UI2.WinForms.Guna2TextBox txtCargo;
        private System.Windows.Forms.Label lblSetor;
        private Guna.UI2.WinForms.Guna2ComboBox cmbSetor;
        private Guna.UI2.WinForms.Guna2CheckBox chkAdmin;
        private System.Windows.Forms.Label lblSenha;
        private Guna.UI2.WinForms.Guna2TextBox txtSenha;
        private System.Windows.Forms.Label lblConfirmar;
        private Guna.UI2.WinForms.Guna2TextBox txtConfirmar;
        private System.Windows.Forms.Label lblRegraSenha;
        private Guna.UI2.WinForms.Guna2Button btnCancelar;
        private Guna.UI2.WinForms.Guna2Button btnSalvar;
    }
}
