namespace SistemaLogin
{
    partial class FormLogin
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
            label1 = new Label();
            txtUsuario = new TextBox();
            txtSenha = new TextBox();
            label2 = new Label();
            btnCancelar = new Button();
            btnSenha = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Lato", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(243, 25);
            label1.Name = "label1";
            label1.Size = new Size(96, 28);
            label1.TabIndex = 0;
            label1.Text = "Usuário:";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtUsuario
            // 
            txtUsuario.Font = new Font("Lato", 15.7499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtUsuario.Location = new Point(42, 56);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(499, 33);
            txtUsuario.TabIndex = 1;
            // 
            // txtSenha
            // 
            txtSenha.Font = new Font("Lato", 15.7499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSenha.Location = new Point(42, 134);
            txtSenha.Name = "txtSenha";
            txtSenha.PasswordChar = '*';
            txtSenha.Size = new Size(499, 33);
            txtSenha.TabIndex = 3;
            // 
            // label2
            // 
            label2.Font = new Font("Lato", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(243, 103);
            label2.Name = "label2";
            label2.Size = new Size(96, 28);
            label2.TabIndex = 2;
            label2.Text = "Senha:";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Lato", 15.7499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.Location = new Point(333, 187);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(174, 56);
            btnCancelar.TabIndex = 4;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnSenha
            // 
            btnSenha.Font = new Font("Lato", 15.7499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSenha.Location = new Point(75, 187);
            btnSenha.Name = "btnSenha";
            btnSenha.Size = new Size(174, 56);
            btnSenha.TabIndex = 5;
            btnSenha.Text = "Entrar";
            btnSenha.UseVisualStyleBackColor = true;
            btnSenha.Click += btnSenha_Click;
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(582, 281);
            ControlBox = false;
            Controls.Add(btnSenha);
            Controls.Add(btnCancelar);
            Controls.Add(txtSenha);
            Controls.Add(label2);
            Controls.Add(txtUsuario);
            Controls.Add(label1);
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtUsuario;
        private TextBox txtSenha;
        private Label label2;
        private Button btnCancelar;
        private Button btnSenha;
    }
}