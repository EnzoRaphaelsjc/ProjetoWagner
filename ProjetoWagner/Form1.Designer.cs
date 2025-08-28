namespace ProjetoWagner
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            trackBarRotacao = new TrackBar();
            trackBarEscala = new TrackBar();
            trackBarY = new TrackBar();
            trackBarX = new TrackBar();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            panelCores = new Panel();
            btnDesenhar = new Button();
            ((System.ComponentModel.ISupportInitialize)trackBarRotacao).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBarEscala).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBarY).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBarX).BeginInit();
            SuspendLayout();
            // 
            // trackBarRotacao
            // 
            trackBarRotacao.Location = new Point(1015, 623);
            trackBarRotacao.Name = "trackBarRotacao";
            trackBarRotacao.Size = new Size(352, 45);
            trackBarRotacao.TabIndex = 0;
            // 
            // trackBarEscala
            // 
            trackBarEscala.Location = new Point(1015, 547);
            trackBarEscala.Name = "trackBarEscala";
            trackBarEscala.Size = new Size(352, 45);
            trackBarEscala.TabIndex = 1;
            // 
            // trackBarY
            // 
            trackBarY.Location = new Point(1015, 772);
            trackBarY.Name = "trackBarY";
            trackBarY.Size = new Size(352, 45);
            trackBarY.TabIndex = 2;
            // 
            // trackBarX
            // 
            trackBarX.Location = new Point(1015, 696);
            trackBarX.Name = "trackBarX";
            trackBarX.Size = new Size(352, 45);
            trackBarX.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25F);
            label1.Location = new Point(788, 546);
            label1.Name = "label1";
            label1.Size = new Size(116, 46);
            label1.TabIndex = 4;
            label1.Text = "Escala:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 25F);
            label2.Location = new Point(788, 622);
            label2.Name = "label2";
            label2.Size = new Size(148, 46);
            label2.TabIndex = 5;
            label2.Text = "Rotação:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 25F);
            label3.Location = new Point(788, 696);
            label3.Name = "label3";
            label3.Size = new Size(182, 46);
            label3.TabIndex = 6;
            label3.Text = "Horizontal:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 25F);
            label4.Location = new Point(788, 772);
            label4.Name = "label4";
            label4.Size = new Size(137, 46);
            label4.TabIndex = 7;
            label4.Text = "Vertical:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 25F);
            label5.Location = new Point(788, 456);
            label5.Name = "label5";
            label5.Size = new Size(446, 46);
            label5.TabIndex = 8;
            label5.Text = "Controles de Transformação:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 25F);
            label6.Location = new Point(36, 456);
            label6.Name = "label6";
            label6.Size = new Size(173, 46);
            label6.TabIndex = 9;
            label6.Text = "Icosaedro:";
            // 
            // panelCores
            // 
            panelCores.Location = new Point(36, 568);
            panelCores.Name = "panelCores";
            panelCores.Size = new Size(297, 100);
            panelCores.TabIndex = 10;
            panelCores.Paint += panelCores_Paint;
            panelCores.MouseClick += panelCores_MouseClick;
            // 
            // btnDesenhar
            // 
            btnDesenhar.Font = new Font("Segoe UI", 25F);
            btnDesenhar.Location = new Point(36, 722);
            btnDesenhar.Name = "btnDesenhar";
            btnDesenhar.Size = new Size(297, 61);
            btnDesenhar.TabIndex = 11;
            btnDesenhar.Text = "Formar Icosaedro";
            btnDesenhar.UseVisualStyleBackColor = true;
            btnDesenhar.Click += btnDesenhar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1466, 847);
            Controls.Add(btnDesenhar);
            Controls.Add(panelCores);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(trackBarX);
            Controls.Add(trackBarY);
            Controls.Add(trackBarEscala);
            Controls.Add(trackBarRotacao);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)trackBarRotacao).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBarEscala).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBarY).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBarX).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TrackBar trackBarRotacao;
        private TrackBar trackBarEscala;
        private TrackBar trackBarY;
        private TrackBar trackBarX;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Panel panelCores;
        private Button btnDesenhar;
    }
}
