namespace WindowsFormsApp1.Forms
{
    partial class LoginForm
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
            this.timerBloqueio = new System.Windows.Forms.Timer(this.components);
            this.pnlCartao = new Guna.UI2.WinForms.Guna2Panel();
            this.btnFechar = new Guna.UI2.WinForms.Guna2ControlBox();
            this.lblMarca = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.txtEmail = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtSenha = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblBloqueio = new System.Windows.Forms.Label();
            this.btnEntrar = new Guna.UI2.WinForms.Guna2Button();
            this.pnlCartao.SuspendLayout();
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
            this.arrastar.TargetControl = this.pnlCartao;
            this.arrastar.UseTransparentDrag = true;
            //
            // timerBloqueio
            //
            this.timerBloqueio.Interval = 250;
            this.timerBloqueio.Tick += new System.EventHandler(this.timerBloqueio_Tick);
            //
            // pnlCartao
            //
            this.pnlCartao.Controls.Add(this.btnFechar);
            this.pnlCartao.Controls.Add(this.lblMarca);
            this.pnlCartao.Controls.Add(this.lblSubtitulo);
            this.pnlCartao.Controls.Add(this.txtEmail);
            this.pnlCartao.Controls.Add(this.txtSenha);
            this.pnlCartao.Controls.Add(this.lblBloqueio);
            this.pnlCartao.Controls.Add(this.btnEntrar);
            this.pnlCartao.Location = new System.Drawing.Point(18, 18);
            this.pnlCartao.Name = "pnlCartao";
            this.pnlCartao.Size = new System.Drawing.Size(420, 390);
            this.pnlCartao.TabIndex = 0;
            this.pnlCartao.Tag = "superficie";
            //
            // btnFechar
            //
            this.btnFechar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnFechar.Location = new System.Drawing.Point(376, 8);
            this.btnFechar.Name = "btnFechar";
            this.btnFechar.Size = new System.Drawing.Size(36, 30);
            this.btnFechar.TabIndex = 4;
            //
            // lblMarca
            //
            this.lblMarca.AutoSize = true;
            this.lblMarca.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblMarca.Location = new System.Drawing.Point(40, 40);
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.TabIndex = 5;
            this.lblMarca.Tag = "destaque";
            this.lblMarca.Text = "Expedite";
            //
            // lblSubtitulo
            //
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitulo.Location = new System.Drawing.Point(44, 88);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.TabIndex = 6;
            this.lblSubtitulo.Tag = "secundario";
            this.lblSubtitulo.Text = "Central de demandas";
            //
            // txtEmail
            //
            this.txtEmail.AccessibleName = "E-mail";
            this.txtEmail.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEmail.DefaultText = "";
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.Location = new System.Drawing.Point(40, 134);
            this.txtEmail.MaxLength = 150;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.PlaceholderText = "E-mail";
            this.txtEmail.SelectedText = "";
            this.txtEmail.Size = new System.Drawing.Size(340, 46);
            this.txtEmail.TabIndex = 0;
            //
            // txtSenha
            //
            this.txtSenha.AccessibleName = "Senha";
            this.txtSenha.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSenha.DefaultText = "";
            this.txtSenha.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSenha.Location = new System.Drawing.Point(40, 194);
            this.txtSenha.Name = "txtSenha";
            this.txtSenha.PlaceholderText = "Senha";
            this.txtSenha.SelectedText = "";
            this.txtSenha.Size = new System.Drawing.Size(340, 46);
            this.txtSenha.TabIndex = 1;
            this.txtSenha.UseSystemPasswordChar = true;
            //
            // lblBloqueio
            //
            this.lblBloqueio.AutoSize = true;
            this.lblBloqueio.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblBloqueio.Location = new System.Drawing.Point(40, 252);
            this.lblBloqueio.Name = "lblBloqueio";
            this.lblBloqueio.TabIndex = 7;
            this.lblBloqueio.Tag = "destaque";
            this.lblBloqueio.Text = "Bloqueio";
            this.lblBloqueio.Visible = false;
            //
            // btnEntrar
            //
            this.btnEntrar.AccessibleName = "Entrar";
            this.btnEntrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEntrar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnEntrar.Location = new System.Drawing.Point(40, 288);
            this.btnEntrar.Name = "btnEntrar";
            this.btnEntrar.Size = new System.Drawing.Size(340, 48);
            this.btnEntrar.TabIndex = 2;
            this.btnEntrar.Text = "Entrar";
            this.btnEntrar.Click += new System.EventHandler(this.btnEntrar_Click);
            //
            // LoginForm
            //
            this.AcceptButton = this.btnEntrar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(456, 426);
            this.Controls.Add(this.pnlCartao);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Expedite - Entrar";
            this.pnlCartao.ResumeLayout(false);
            this.pnlCartao.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm bordas;
        private Guna.UI2.WinForms.Guna2DragControl arrastar;
        private System.Windows.Forms.Timer timerBloqueio;
        private Guna.UI2.WinForms.Guna2Panel pnlCartao;
        private Guna.UI2.WinForms.Guna2ControlBox btnFechar;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Label lblSubtitulo;
        private Guna.UI2.WinForms.Guna2TextBox txtEmail;
        private Guna.UI2.WinForms.Guna2TextBox txtSenha;
        private System.Windows.Forms.Label lblBloqueio;
        private Guna.UI2.WinForms.Guna2Button btnEntrar;
    }
}
