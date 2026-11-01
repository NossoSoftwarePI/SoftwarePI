namespace WindowsFormsApp1
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.btnFechar = new Guna.UI2.WinForms.Guna2Button();
            this.btnSair = new Guna.UI2.WinForms.Guna2Button();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlNovaNota = new Guna.UI2.WinForms.Guna2Panel();
            this.btnPublicar = new Guna.UI2.WinForms.Guna2Button();
            this.txtTexto = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtTitulo = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblNovaNota = new System.Windows.Forms.Label();
            this.lblMural = new System.Windows.Forms.Label();
            this.lblContagem = new System.Windows.Forms.Label();
            this.flowNotas = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlHeader.SuspendLayout();
            this.pnlNovaNota.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlHeader
            //
            this.pnlHeader.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.pnlHeader.Controls.Add(this.btnFechar);
            this.pnlHeader.Controls.Add(this.btnSair);
            this.pnlHeader.Controls.Add(this.lblUsuario);
            this.pnlHeader.Controls.Add(this.lblTitulo);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1410, 78);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Header_MouseDown);
            //
            // btnFechar
            //
            this.btnFechar.BorderRadius = 10;
            this.btnFechar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFechar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnFechar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnFechar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnFechar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnFechar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnFechar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnFechar.ForeColor = System.Drawing.Color.White;
            this.btnFechar.Location = new System.Drawing.Point(1327, 19);
            this.btnFechar.Name = "btnFechar";
            this.btnFechar.Size = new System.Drawing.Size(53, 39);
            this.btnFechar.TabIndex = 3;
            this.btnFechar.Text = "x";
            this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);
            //
            // btnSair
            //
            this.btnSair.BorderRadius = 10;
            this.btnSair.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSair.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSair.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSair.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSair.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSair.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnSair.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSair.ForeColor = System.Drawing.Color.White;
            this.btnSair.Location = new System.Drawing.Point(1225, 19);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(90, 39);
            this.btnSair.TabIndex = 2;
            this.btnSair.Text = "Sair";
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            //
            // lblUsuario
            //
            this.lblUsuario.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblUsuario.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.lblUsuario.Location = new System.Drawing.Point(507, 19);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(700, 39);
            this.lblUsuario.TabIndex = 1;
            this.lblUsuario.Text = "Olá";
            this.lblUsuario.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblUsuario.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Header_MouseDown);
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(30, 20);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(231, 38);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Notas Empresariais";
            this.lblTitulo.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Header_MouseDown);
            //
            // pnlNovaNota
            //
            this.pnlNovaNota.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.pnlNovaNota.BorderRadius = 10;
            this.pnlNovaNota.Controls.Add(this.btnPublicar);
            this.pnlNovaNota.Controls.Add(this.txtTexto);
            this.pnlNovaNota.Controls.Add(this.txtTitulo);
            this.pnlNovaNota.Controls.Add(this.lblNovaNota);
            this.pnlNovaNota.FillColor = System.Drawing.Color.White;
            this.pnlNovaNota.Location = new System.Drawing.Point(30, 108);
            this.pnlNovaNota.Name = "pnlNovaNota";
            this.pnlNovaNota.Size = new System.Drawing.Size(435, 762);
            this.pnlNovaNota.TabIndex = 1;
            //
            // btnPublicar
            //
            this.btnPublicar.BorderRadius = 10;
            this.btnPublicar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPublicar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnPublicar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnPublicar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnPublicar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnPublicar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(121)))), ((int)(((byte)(159)))));
            this.btnPublicar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPublicar.ForeColor = System.Drawing.Color.White;
            this.btnPublicar.Location = new System.Drawing.Point(30, 666);
            this.btnPublicar.Name = "btnPublicar";
            this.btnPublicar.Size = new System.Drawing.Size(375, 66);
            this.btnPublicar.TabIndex = 3;
            this.btnPublicar.Text = "Publicar nota";
            this.btnPublicar.Click += new System.EventHandler(this.btnPublicar_Click);
            //
            // txtTexto
            //
            this.txtTexto.BackColor = System.Drawing.Color.White;
            this.txtTexto.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.txtTexto.BorderRadius = 10;
            this.txtTexto.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTexto.DefaultText = "";
            this.txtTexto.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtTexto.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtTexto.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtTexto.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtTexto.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtTexto.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTexto.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtTexto.Location = new System.Drawing.Point(30, 162);
            this.txtTexto.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTexto.Multiline = true;
            this.txtTexto.Name = "txtTexto";
            this.txtTexto.PlaceholderText = "Escreva sua nota aqui...";
            this.txtTexto.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtTexto.SelectedText = "";
            this.txtTexto.Size = new System.Drawing.Size(375, 480);
            this.txtTexto.TabIndex = 2;
            //
            // txtTitulo
            //
            this.txtTitulo.BackColor = System.Drawing.Color.White;
            this.txtTitulo.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.txtTitulo.BorderRadius = 10;
            this.txtTitulo.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTitulo.DefaultText = "";
            this.txtTitulo.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtTitulo.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtTitulo.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtTitulo.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtTitulo.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtTitulo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTitulo.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtTitulo.Location = new System.Drawing.Point(30, 84);
            this.txtTitulo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTitulo.Name = "txtTitulo";
            this.txtTitulo.PlaceholderText = "Título da nota";
            this.txtTitulo.SelectedText = "";
            this.txtTitulo.Size = new System.Drawing.Size(375, 60);
            this.txtTitulo.TabIndex = 1;
            //
            // lblNovaNota
            //
            this.lblNovaNota.AutoSize = true;
            this.lblNovaNota.BackColor = System.Drawing.Color.White;
            this.lblNovaNota.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblNovaNota.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblNovaNota.Location = new System.Drawing.Point(30, 27);
            this.lblNovaNota.Name = "lblNovaNota";
            this.lblNovaNota.Size = new System.Drawing.Size(116, 32);
            this.lblNovaNota.TabIndex = 0;
            this.lblNovaNota.Text = "Nova nota";
            //
            // lblMural
            //
            this.lblMural.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.lblMural.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblMural.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblMural.Location = new System.Drawing.Point(495, 108);
            this.lblMural.Name = "lblMural";
            this.lblMural.Size = new System.Drawing.Size(500, 36);
            this.lblMural.TabIndex = 2;
            this.lblMural.Text = "Mural de notas";
            this.lblMural.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblContagem
            //
            this.lblContagem.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.lblContagem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblContagem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblContagem.Location = new System.Drawing.Point(1005, 108);
            this.lblContagem.Name = "lblContagem";
            this.lblContagem.Size = new System.Drawing.Size(375, 36);
            this.lblContagem.TabIndex = 3;
            this.lblContagem.Text = "0 notas";
            this.lblContagem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // flowNotas
            //
            this.flowNotas.AutoScroll = true;
            this.flowNotas.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.flowNotas.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowNotas.Location = new System.Drawing.Point(495, 153);
            this.flowNotas.Name = "flowNotas";
            this.flowNotas.Size = new System.Drawing.Size(885, 717);
            this.flowNotas.TabIndex = 4;
            this.flowNotas.WrapContents = false;
            this.flowNotas.MouseEnter += new System.EventHandler(this.flowNotas_MouseEnter);
            //
            // Form2
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.ClientSize = new System.Drawing.Size(1410, 900);
            this.Controls.Add(this.flowNotas);
            this.Controls.Add(this.lblContagem);
            this.Controls.Add(this.lblMural);
            this.Controls.Add(this.pnlNovaNota);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Notas Empresariais";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlNovaNota.ResumeLayout(false);
            this.pnlNovaNota.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnlHeader;
        private Guna.UI2.WinForms.Guna2Button btnFechar;
        private Guna.UI2.WinForms.Guna2Button btnSair;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.Label lblTitulo;
        private Guna.UI2.WinForms.Guna2Panel pnlNovaNota;
        private Guna.UI2.WinForms.Guna2Button btnPublicar;
        private Guna.UI2.WinForms.Guna2TextBox txtTexto;
        private Guna.UI2.WinForms.Guna2TextBox txtTitulo;
        private System.Windows.Forms.Label lblNovaNota;
        private System.Windows.Forms.Label lblMural;
        private System.Windows.Forms.Label lblContagem;
        private System.Windows.Forms.FlowLayoutPanel flowNotas;
    }
}
