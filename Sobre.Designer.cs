namespace MecanicaSistema_PNP
{
    partial class Sobre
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sobre));
            label1 = new Label();
            btnFechaSobre = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Comic Sans MS", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(125, 45);
            label1.Name = "label1";
            label1.Size = new Size(194, 29);
            label1.TabIndex = 0;
            label1.Text = "Mecânica Rotiuius";
            // 
            // btnFechaSobre
            // 
            btnFechaSobre.Font = new Font("Comic Sans MS", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnFechaSobre.Location = new Point(163, 369);
            btnFechaSobre.Name = "btnFechaSobre";
            btnFechaSobre.Size = new Size(110, 55);
            btnFechaSobre.TabIndex = 1;
            btnFechaSobre.Text = "OK";
            btnFechaSobre.UseVisualStyleBackColor = true;
            btnFechaSobre.Click += btnFechaSobre_Click;
            // 
            // Sobre
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(451, 450);
            Controls.Add(btnFechaSobre);
            Controls.Add(label1);
            Name = "Sobre";
            Text = "Sobre";
            Load += Sobre_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnFechaSobre;
    }
}