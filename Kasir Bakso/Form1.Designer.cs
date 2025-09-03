namespace Kasir_Bakso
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            Menu = new GroupBox();
            label2 = new Label();
            label1 = new Label();
            menuminum = new ComboBox();
            menumakan = new ComboBox();
            groupBox2 = new GroupBox();
            hrgminum = new TextBox();
            hrgmakan = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            boxtotal = new TextBox();
            boxbayar = new TextBox();
            boxkembali = new TextBox();
            pictureBox1 = new PictureBox();
            btnproses = new Button();
            Menu.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // Menu
            // 
            Menu.Controls.Add(label2);
            Menu.Controls.Add(label1);
            Menu.Controls.Add(menuminum);
            Menu.Controls.Add(menumakan);
            Menu.Location = new Point(68, 34);
            Menu.Name = "Menu";
            Menu.Size = new Size(200, 100);
            Menu.TabIndex = 0;
            Menu.TabStop = false;
            Menu.Text = "Menu";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 63);
            label2.Name = "label2";
            label2.Size = new Size(59, 15);
            label2.TabIndex = 3;
            label2.Text = "Minuman";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 25);
            label1.Name = "label1";
            label1.Size = new Size(56, 15);
            label1.TabIndex = 2;
            label1.Text = "Makanan";
            label1.Click += label1_Click;
            // 
            // menuminum
            // 
            menuminum.FormattingEnabled = true;
            menuminum.Items.AddRange(new object[] { "Es Teh Manis", "Teh Manis Anget", "Es Teh Tawar", "Teh Tawar Anget", "Es Jeruk", "Jeruk Anget", "Coca Cola" });
            menuminum.Location = new Point(73, 60);
            menuminum.Name = "menuminum";
            menuminum.Size = new Size(121, 23);
            menuminum.TabIndex = 1;
            menuminum.SelectedIndexChanged += menuminum_SelectedIndexChanged;
            // 
            // menumakan
            // 
            menumakan.FormattingEnabled = true;
            menumakan.Items.AddRange(new object[] { "Bakso Biasa", "Bakso Telor", "Bakso Urat", "Bakso Mercon", "Bakso Mozzarela", "Bakso Jeroan", "Bakso Spesial" });
            menumakan.Location = new Point(73, 22);
            menumakan.Name = "menumakan";
            menumakan.Size = new Size(121, 23);
            menumakan.TabIndex = 0;
            menumakan.SelectedIndexChanged += menumakan_SelectedIndexChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(hrgminum);
            groupBox2.Controls.Add(hrgmakan);
            groupBox2.Location = new Point(301, 34);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(200, 100);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Harga";
            // 
            // hrgminum
            // 
            hrgminum.Location = new Point(24, 60);
            hrgminum.Name = "hrgminum";
            hrgminum.ReadOnly = true;
            hrgminum.Size = new Size(156, 23);
            hrgminum.TabIndex = 1;
            // 
            // hrgmakan
            // 
            hrgmakan.Location = new Point(24, 25);
            hrgmakan.Name = "hrgmakan";
            hrgmakan.ReadOnly = true;
            hrgmakan.Size = new Size(156, 23);
            hrgmakan.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(141, 169);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 4;
            label3.Text = "TOTAL";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(141, 207);
            label4.Name = "label4";
            label4.Size = new Size(42, 15);
            label4.TabIndex = 5;
            label4.Text = "BAYAR";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(141, 241);
            label5.Name = "label5";
            label5.Size = new Size(55, 15);
            label5.TabIndex = 6;
            label5.Text = "KEMBALI";
            // 
            // boxtotal
            // 
            boxtotal.Location = new Point(216, 166);
            boxtotal.Name = "boxtotal";
            boxtotal.ReadOnly = true;
            boxtotal.Size = new Size(156, 23);
            boxtotal.TabIndex = 2;
            // 
            // boxbayar
            // 
            boxbayar.Location = new Point(216, 207);
            boxbayar.Name = "boxbayar";
            boxbayar.Size = new Size(156, 23);
            boxbayar.TabIndex = 7;
            boxbayar.TextChanged += boxbayar_TextChanged;
            // 
            // boxkembali
            // 
            boxkembali.ForeColor = Color.WhiteSmoke;
            boxkembali.Location = new Point(216, 241);
            boxkembali.Name = "boxkembali";
            boxkembali.ReadOnly = true;
            boxkembali.Size = new Size(156, 23);
            boxkembali.TabIndex = 8;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(532, 34);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(243, 296);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // btnproses
            // 
            btnproses.Location = new Point(256, 297);
            btnproses.Name = "btnproses";
            btnproses.Size = new Size(75, 23);
            btnproses.TabIndex = 11;
            btnproses.Text = "PROSES";
            btnproses.UseVisualStyleBackColor = true;
            btnproses.Click += btnproses_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnproses);
            Controls.Add(pictureBox1);
            Controls.Add(boxkembali);
            Controls.Add(boxbayar);
            Controls.Add(boxtotal);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(groupBox2);
            Controls.Add(Menu);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            Menu.ResumeLayout(false);
            Menu.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox Menu;
        private Label label1;
        private ComboBox menuminum;
        private ComboBox menumakan;
        private GroupBox groupBox2;
        private TextBox hrgminum;
        private TextBox hrgmakan;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox boxtotal;
        private TextBox boxbayar;
        private TextBox boxkembali;
        private PictureBox pictureBox1;
        private Button btnproses;
    }
}
