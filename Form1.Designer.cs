namespace CalculadoraDeMediasEE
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
            label1 = new Label();
            txtNP1 = new TextBox();
            label2 = new Label();
            label3 = new Label();
            txtNP2 = new TextBox();
            txtPIM = new TextBox();
            label4 = new Label();
            txtExame = new TextBox();
            label5 = new Label();
            iblMS = new Label();
            label6 = new Label();
            IblMF = new Label();
            label7 = new Label();
            iblStatus = new Label();
            btnSemestral = new Button();
            btnFinal = new Button();
            btnLimpar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(50, 88);
            label1.Name = "label1";
            label1.Size = new Size(29, 15);
            label1.TabIndex = 0;
            label1.Text = "NP1";
            label1.Click += label1_Click;
            // 
            // txtNP1
            // 
            txtNP1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtNP1.Location = new Point(203, 80);
            txtNP1.Multiline = true;
            txtNP1.Name = "txtNP1";
            txtNP1.Size = new Size(100, 23);
            txtNP1.TabIndex = 2;
            txtNP1.TextChanged += textBox2_TextChanged;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Location = new Point(51, 117);
            label2.Name = "label2";
            label2.Size = new Size(29, 15);
            label2.TabIndex = 3;
            label2.Text = "NP2";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Location = new Point(51, 146);
            label3.Name = "label3";
            label3.Size = new Size(28, 15);
            label3.TabIndex = 4;
            label3.Text = "PIM";
            label3.Click += label3_Click;
            // 
            // txtNP2
            // 
            txtNP2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtNP2.Location = new Point(203, 109);
            txtNP2.Multiline = true;
            txtNP2.Name = "txtNP2";
            txtNP2.Size = new Size(100, 23);
            txtNP2.TabIndex = 5;
            txtNP2.TextChanged += textBox3_TextChanged;
            // 
            // txtPIM
            // 
            txtPIM.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtPIM.Location = new Point(203, 138);
            txtPIM.Multiline = true;
            txtPIM.Name = "txtPIM";
            txtPIM.Size = new Size(100, 23);
            txtPIM.TabIndex = 6;
            txtPIM.TextChanged += textBox4_TextChanged;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.Location = new Point(51, 175);
            label4.Name = "label4";
            label4.Size = new Size(41, 15);
            label4.TabIndex = 7;
            label4.Text = "Exame";
            label4.Click += label4_Click;
            // 
            // txtExame
            // 
            txtExame.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtExame.Location = new Point(203, 167);
            txtExame.Multiline = true;
            txtExame.Name = "txtExame";
            txtExame.Size = new Size(100, 23);
            txtExame.TabIndex = 8;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label5.AutoSize = true;
            label5.Location = new Point(50, 202);
            label5.Name = "label5";
            label5.Size = new Size(97, 15);
            label5.TabIndex = 9;
            label5.Text = "Média Semestral:";
            label5.Click += label5_Click;
            // 
            // iblMS
            // 
            iblMS.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            iblMS.AutoSize = true;
            iblMS.Location = new Point(203, 202);
            iblMS.Name = "iblMS";
            iblMS.Size = new Size(22, 15);
            iblMS.TabIndex = 10;
            iblMS.Text = "0,0";
            iblMS.Click += label6_Click;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label6.AutoSize = true;
            label6.Location = new Point(50, 231);
            label6.Name = "label6";
            label6.Size = new Size(71, 15);
            label6.TabIndex = 11;
            label6.Text = "Média Final:";
            // 
            // IblMF
            // 
            IblMF.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            IblMF.AutoSize = true;
            IblMF.Location = new Point(203, 231);
            IblMF.Name = "IblMF";
            IblMF.Size = new Size(22, 15);
            IblMF.TabIndex = 12;
            IblMF.Text = "0,0";
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label7.AutoSize = true;
            label7.Location = new Point(51, 258);
            label7.Name = "label7";
            label7.Size = new Size(42, 15);
            label7.TabIndex = 13;
            label7.Text = "Status:";
            // 
            // iblStatus
            // 
            iblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            iblStatus.AutoSize = true;
            iblStatus.Location = new Point(203, 258);
            iblStatus.Name = "iblStatus";
            iblStatus.Size = new Size(88, 15);
            iblStatus.TabIndex = 14;
            iblStatus.Text = "Em andamento";
            // 
            // btnSemestral
            // 
            btnSemestral.Location = new Point(51, 289);
            btnSemestral.Name = "btnSemestral";
            btnSemestral.Size = new Size(75, 23);
            btnSemestral.TabIndex = 15;
            btnSemestral.Text = "Semestral";
            btnSemestral.UseVisualStyleBackColor = true;
            btnSemestral.Click += btnSemestral_Click;
            // 
            // btnFinal
            // 
            btnFinal.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnFinal.Enabled = false;
            btnFinal.Location = new Point(132, 289);
            btnFinal.Name = "btnFinal";
            btnFinal.Size = new Size(75, 23);
            btnFinal.TabIndex = 16;
            btnFinal.Text = "Final";
            btnFinal.UseVisualStyleBackColor = true;
            btnFinal.Click += btnFinal_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnLimpar.Location = new Point(216, 289);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(75, 23);
            btnLimpar.TabIndex = 17;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLimpar);
            Controls.Add(btnFinal);
            Controls.Add(btnSemestral);
            Controls.Add(iblStatus);
            Controls.Add(label7);
            Controls.Add(IblMF);
            Controls.Add(label6);
            Controls.Add(iblMS);
            Controls.Add(label5);
            Controls.Add(txtExame);
            Controls.Add(label4);
            Controls.Add(txtPIM);
            Controls.Add(txtNP2);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtNP1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Calculadora Medias";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNP1;
        private Label label2;
        private Label label3;
        private TextBox txtNP2;
        private TextBox txtPIM;
        private Label label4;
        private TextBox txtExame;
        private Label label5;
        private Label iblMS;
        private Label label6;
        private Label IblMF;
        private Label label7;
        private Label iblStatus;
        private Button btnSemestral;
        private Button btnFinal;
        private Button btnLimpar;
    }
}
