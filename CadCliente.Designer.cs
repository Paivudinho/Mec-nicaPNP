namespace MecanicaSistema_PNP
{
    partial class CadCliente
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CadCliente));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            dtpNasc = new DateTimePicker();
            rbHomi = new RadioButton();
            rbMuie = new RadioButton();
            rbOutros = new RadioButton();
            txtCodigo = new TextBox();
            txtNome = new TextBox();
            txtTel = new TextBox();
            txtEmail = new TextBox();
            txtCidade = new TextBox();
            txtBairro = new TextBox();
            txtRua = new TextBox();
            txtCep = new TextBox();
            txtNumeroCasa = new TextBox();
            pictureBox1 = new PictureBox();
            btnCadastrar = new Button();
            btnCancelar = new Button();
            btnLimpar = new Button();
            label13 = new Label();
            cbEstadoCliente = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 133);
            label1.Name = "label1";
            label1.Size = new Size(46, 15);
            label1.TabIndex = 0;
            label1.Text = "Código";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(32, 174);
            label2.Name = "label2";
            label2.Size = new Size(40, 15);
            label2.TabIndex = 1;
            label2.Text = "Nome";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(32, 213);
            label3.Name = "label3";
            label3.Size = new Size(114, 15);
            label3.TabIndex = 2;
            label3.Text = "Data de Nascimento";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(32, 249);
            label4.Name = "label4";
            label4.Size = new Size(45, 15);
            label4.TabIndex = 3;
            label4.Text = "Gênero";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(32, 288);
            label5.Name = "label5";
            label5.Size = new Size(52, 15);
            label5.TabIndex = 4;
            label5.Text = "Telefone";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(32, 332);
            label6.Name = "label6";
            label6.Size = new Size(41, 15);
            label6.TabIndex = 5;
            label6.Text = "E-mail";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(413, 291);
            label7.Name = "label7";
            label7.Size = new Size(44, 15);
            label7.TabIndex = 6;
            label7.Text = "Cidade";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(413, 174);
            label8.Name = "label8";
            label8.Size = new Size(21, 15);
            label8.TabIndex = 7;
            label8.Text = "N°";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(413, 133);
            label9.Name = "label9";
            label9.Size = new Size(28, 15);
            label9.TabIndex = 8;
            label9.Text = "CEP";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(413, 245);
            label10.Name = "label10";
            label10.Size = new Size(38, 15);
            label10.TabIndex = 9;
            label10.Text = "Bairro";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(413, 207);
            label11.Name = "label11";
            label11.Size = new Size(27, 15);
            label11.TabIndex = 10;
            label11.Text = "Rua";
            label11.Click += label11_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(413, 332);
            label12.Name = "label12";
            label12.Size = new Size(42, 15);
            label12.TabIndex = 11;
            label12.Text = "Estado";
            // 
            // dtpNasc
            // 
            dtpNasc.Location = new Point(168, 207);
            dtpNasc.Name = "dtpNasc";
            dtpNasc.Size = new Size(200, 23);
            dtpNasc.TabIndex = 13;
            // 
            // rbHomi
            // 
            rbHomi.AutoSize = true;
            rbHomi.Location = new Point(91, 245);
            rbHomi.Name = "rbHomi";
            rbHomi.Size = new Size(55, 19);
            rbHomi.TabIndex = 14;
            rbHomi.TabStop = true;
            rbHomi.Text = "Homi";
            rbHomi.UseVisualStyleBackColor = true;
            // 
            // rbMuie
            // 
            rbMuie.AutoSize = true;
            rbMuie.Location = new Point(200, 243);
            rbMuie.Name = "rbMuie";
            rbMuie.Size = new Size(52, 19);
            rbMuie.TabIndex = 15;
            rbMuie.TabStop = true;
            rbMuie.Text = "Muié";
            rbMuie.UseVisualStyleBackColor = true;
            // 
            // rbOutros
            // 
            rbOutros.AutoSize = true;
            rbOutros.Location = new Point(307, 243);
            rbOutros.Name = "rbOutros";
            rbOutros.Size = new Size(61, 19);
            rbOutros.TabIndex = 16;
            rbOutros.TabStop = true;
            rbOutros.Text = "Outros";
            rbOutros.UseVisualStyleBackColor = true;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(97, 125);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(271, 23);
            txtCodigo.TabIndex = 17;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(97, 166);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(271, 23);
            txtNome.TabIndex = 19;
            // 
            // txtTel
            // 
            txtTel.Location = new Point(97, 283);
            txtTel.Name = "txtTel";
            txtTel.Size = new Size(271, 23);
            txtTel.TabIndex = 20;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(97, 324);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(271, 23);
            txtEmail.TabIndex = 21;
            // 
            // txtCidade
            // 
            txtCidade.Location = new Point(479, 288);
            txtCidade.Name = "txtCidade";
            txtCidade.Size = new Size(271, 23);
            txtCidade.TabIndex = 23;
            // 
            // txtBairro
            // 
            txtBairro.Location = new Point(479, 244);
            txtBairro.Name = "txtBairro";
            txtBairro.Size = new Size(271, 23);
            txtBairro.TabIndex = 24;
            // 
            // txtRua
            // 
            txtRua.Location = new Point(479, 199);
            txtRua.Name = "txtRua";
            txtRua.Size = new Size(271, 23);
            txtRua.TabIndex = 25;
            // 
            // txtCep
            // 
            txtCep.Location = new Point(479, 125);
            txtCep.Name = "txtCep";
            txtCep.Size = new Size(271, 23);
            txtCep.TabIndex = 26;
            // 
            // txtNumeroCasa
            // 
            txtNumeroCasa.Location = new Point(479, 166);
            txtNumeroCasa.Name = "txtNumeroCasa";
            txtNumeroCasa.Size = new Size(271, 23);
            txtNumeroCasa.TabIndex = 27;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(12, 398);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(399, 236);
            pictureBox1.TabIndex = 28;
            pictureBox1.TabStop = false;
            // 
            // btnCadastrar
            // 
            btnCadastrar.BackColor = Color.FromArgb(128, 255, 128);
            btnCadastrar.Location = new Point(579, 414);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(75, 23);
            btnCadastrar.TabIndex = 29;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = false;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.LightCoral;
            btnCancelar.Location = new Point(579, 495);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 30;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += button2_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.BackColor = Color.FromArgb(255, 255, 192);
            btnLimpar.Location = new Point(579, 580);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(75, 23);
            btnLimpar.TabIndex = 31;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = false;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Tahoma", 21.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label13.Location = new Point(286, 43);
            label13.Name = "label13";
            label13.Size = new Size(255, 35);
            label13.TabIndex = 32;
            label13.Text = "Cadastro Cliente";
            // 
            // cbEstadoCliente
            // 
            cbEstadoCliente.FormattingEnabled = true;
            cbEstadoCliente.Location = new Point(479, 332);
            cbEstadoCliente.Name = "cbEstadoCliente";
            cbEstadoCliente.Size = new Size(271, 23);
            cbEstadoCliente.TabIndex = 33;
            // 
            // CadCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 646);
            Controls.Add(cbEstadoCliente);
            Controls.Add(label13);
            Controls.Add(btnLimpar);
            Controls.Add(btnCancelar);
            Controls.Add(btnCadastrar);
            Controls.Add(pictureBox1);
            Controls.Add(txtNumeroCasa);
            Controls.Add(txtCep);
            Controls.Add(txtRua);
            Controls.Add(txtBairro);
            Controls.Add(txtCidade);
            Controls.Add(txtEmail);
            Controls.Add(txtTel);
            Controls.Add(txtNome);
            Controls.Add(txtCodigo);
            Controls.Add(rbOutros);
            Controls.Add(rbMuie);
            Controls.Add(rbHomi);
            Controls.Add(dtpNasc);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "CadCliente";
            Text = "CadCliente";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private DateTimePicker dtpNasc;
        private RadioButton rbHomi;
        private RadioButton rbMuie;
        private RadioButton rbOutros;
        private TextBox txtCodigo;
        private TextBox txtNome;
        private TextBox txtTel;
        private TextBox txtEmail;
        private TextBox txtCidade;
        private TextBox txtBairro;
        private TextBox txtRua;
        private TextBox txtCep;
        private TextBox txtNumeroCasa;
        private PictureBox pictureBox1;
        private Button btnCadastrar;
        private Button btnCancelar;
        private Button btnLimpar;
        private Label label13;
        private ComboBox cbEstadoCliente;
    }
}