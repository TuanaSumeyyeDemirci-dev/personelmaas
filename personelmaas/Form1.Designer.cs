namespace personelmaas
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnl1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cmbUnvan = new System.Windows.Forms.ComboBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.mst = new System.Windows.Forms.TextBox();
            this.ms = new System.Windows.Forms.Label();
            this.tct = new System.Windows.Forms.TextBox();
            this.sat = new System.Windows.Forms.TextBox();
            this.adt = new System.Windows.Forms.TextBox();
            this.un = new System.Windows.Forms.Label();
            this.tc = new System.Windows.Forms.Label();
            this.sa = new System.Windows.Forms.Label();
            this.ad = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.dm = new System.Windows.Forms.Label();
            this.gvt = new System.Windows.Forms.Label();
            this.sgkk = new System.Windows.Forms.Label();
            this.bmy = new System.Windows.Forms.Label();
            this.nm = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.BM = new System.Windows.Forms.Label();
            this.dgvPersonel = new System.Windows.Forms.DataGridView();
            this.pnl1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPersonel)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl1
            // 
            this.pnl1.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.pnl1.Controls.Add(this.label1);
            this.pnl1.Location = new System.Drawing.Point(-3, -1);
            this.pnl1.Margin = new System.Windows.Forms.Padding(4);
            this.pnl1.Name = "pnl1";
            this.pnl1.Size = new System.Drawing.Size(1993, 148);
            this.pnl1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Nirmala Text", 22.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(4, 24);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(658, 78);
            this.label1.TabIndex = 0;
            this.label1.Text = "Personel Maaş Sistemi";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.panel1.Controls.Add(this.cmbUnvan);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.mst);
            this.panel1.Controls.Add(this.ms);
            this.panel1.Controls.Add(this.tct);
            this.panel1.Controls.Add(this.sat);
            this.panel1.Controls.Add(this.adt);
            this.panel1.Controls.Add(this.un);
            this.panel1.Controls.Add(this.tc);
            this.panel1.Controls.Add(this.sa);
            this.panel1.Controls.Add(this.ad);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(13, 148);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(460, 433);
            this.panel1.TabIndex = 1;
            // 
            // cmbUnvan
            // 
            this.cmbUnvan.FormattingEnabled = true;
            this.cmbUnvan.Items.AddRange(new object[] {
            "Müdür",
            "",
            "Müdür Yardımcısı",
            "",
            "Memur",
            "",
            "Mühendis",
            "",
            "Teknisyen",
            "",
            "İşçi",
            "",
            "Sekreter",
            "",
            "Uzman"});
            this.cmbUnvan.Location = new System.Drawing.Point(121, 202);
            this.cmbUnvan.Name = "cmbUnvan";
            this.cmbUnvan.Size = new System.Drawing.Size(236, 39);
            this.cmbUnvan.TabIndex = 14;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.GridColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dataGridView1.Location = new System.Drawing.Point(6, 431);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 82;
            this.dataGridView1.RowTemplate.Height = 33;
            this.dataGridView1.Size = new System.Drawing.Size(1223, 432);
            this.dataGridView1.TabIndex = 13;
            // 
            // panel2
            // 
            this.panel2.Location = new System.Drawing.Point(482, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1051, 434);
            this.panel2.TabIndex = 2;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Location = new System.Drawing.Point(223, 350);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(152, 46);
            this.button2.TabIndex = 12;
            this.button2.Text = "TEMİZLE";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Location = new System.Drawing.Point(44, 350);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(152, 46);
            this.button1.TabIndex = 11;
            this.button1.Text = "HESAPLA";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // mst
            // 
            this.mst.Location = new System.Drawing.Point(121, 262);
            this.mst.Name = "mst";
            this.mst.Size = new System.Drawing.Size(239, 38);
            this.mst.TabIndex = 10;
            // 
            // ms
            // 
            this.ms.AutoSize = true;
            this.ms.Location = new System.Drawing.Point(7, 265);
            this.ms.Name = "ms";
            this.ms.Size = new System.Drawing.Size(80, 31);
            this.ms.TabIndex = 9;
            this.ms.Text = "Maaş";
            // 
            // tct
            // 
            this.tct.Location = new System.Drawing.Point(121, 148);
            this.tct.Name = "tct";
            this.tct.Size = new System.Drawing.Size(239, 38);
            this.tct.TabIndex = 7;
            // 
            // sat
            // 
            this.sat.Location = new System.Drawing.Point(121, 99);
            this.sat.Name = "sat";
            this.sat.Size = new System.Drawing.Size(239, 38);
            this.sat.TabIndex = 6;
            // 
            // adt
            // 
            this.adt.Location = new System.Drawing.Point(121, 50);
            this.adt.Name = "adt";
            this.adt.Size = new System.Drawing.Size(239, 38);
            this.adt.TabIndex = 5;
            // 
            // un
            // 
            this.un.AutoSize = true;
            this.un.Location = new System.Drawing.Point(5, 202);
            this.un.Name = "un";
            this.un.Size = new System.Drawing.Size(101, 31);
            this.un.TabIndex = 4;
            this.un.Text = "Unvan:";
            // 
            // tc
            // 
            this.tc.AutoSize = true;
            this.tc.Location = new System.Drawing.Point(7, 148);
            this.tc.Name = "tc";
            this.tc.Size = new System.Drawing.Size(109, 31);
            this.tc.TabIndex = 3;
            this.tc.Text = "T.C No:";
            // 
            // sa
            // 
            this.sa.AutoSize = true;
            this.sa.Location = new System.Drawing.Point(7, 99);
            this.sa.Name = "sa";
            this.sa.Size = new System.Drawing.Size(99, 31);
            this.sa.TabIndex = 2;
            this.sa.Text = "Soyad:";
            // 
            // ad
            // 
            this.ad.AutoSize = true;
            this.ad.Location = new System.Drawing.Point(7, 50);
            this.ad.Name = "ad";
            this.ad.Size = new System.Drawing.Size(72, 31);
            this.ad.TabIndex = 1;
            this.ad.Text = "İsim:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.label2.Font = new System.Drawing.Font("Nirmala Text", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(4, 0);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(471, 37);
            this.label2.TabIndex = 0;
            this.label2.Text = "Personel Bilgisi                                     ";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.panel3.Controls.Add(this.dm);
            this.panel3.Controls.Add(this.gvt);
            this.panel3.Controls.Add(this.sgkk);
            this.panel3.Controls.Add(this.bmy);
            this.panel3.Controls.Add(this.nm);
            this.panel3.Controls.Add(this.label8);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.label4);
            this.panel3.Controls.Add(this.label5);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.label7);
            this.panel3.Controls.Add(this.BM);
            this.panel3.Location = new System.Drawing.Point(480, 150);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(758, 431);
            this.panel3.TabIndex = 2;
            // 
            // dm
            // 
            this.dm.AutoSize = true;
            this.dm.Location = new System.Drawing.Point(523, 200);
            this.dm.Name = "dm";
            this.dm.Size = new System.Drawing.Size(50, 31);
            this.dm.TabIndex = 20;
            this.dm.Text = "----";
            // 
            // gvt
            // 
            this.gvt.AutoSize = true;
            this.gvt.Location = new System.Drawing.Point(525, 146);
            this.gvt.Name = "gvt";
            this.gvt.Size = new System.Drawing.Size(50, 31);
            this.gvt.TabIndex = 19;
            this.gvt.Text = "----";
            // 
            // sgkk
            // 
            this.sgkk.AutoSize = true;
            this.sgkk.Location = new System.Drawing.Point(525, 97);
            this.sgkk.Name = "sgkk";
            this.sgkk.Size = new System.Drawing.Size(50, 31);
            this.sgkk.TabIndex = 18;
            this.sgkk.Text = "----";
            // 
            // bmy
            // 
            this.bmy.AutoSize = true;
            this.bmy.Location = new System.Drawing.Point(525, 48);
            this.bmy.Name = "bmy";
            this.bmy.Size = new System.Drawing.Size(50, 31);
            this.bmy.TabIndex = 17;
            this.bmy.Text = "----";
            // 
            // nm
            // 
            this.nm.AutoSize = true;
            this.nm.Location = new System.Drawing.Point(525, 300);
            this.nm.Name = "nm";
            this.nm.Size = new System.Drawing.Size(50, 31);
            this.nm.TabIndex = 16;
            this.nm.Text = "----";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Nirmala Text", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(8, 296);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(151, 37);
            this.label8.TabIndex = 15;
            this.label8.Text = "Net Maaş:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(-6, 251);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(1067, 31);
            this.label3.TabIndex = 14;
            this.label3.Text = "---------------------------------------------------------------------------------" +
    "------------------------------------";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 207);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(191, 31);
            this.label4.TabIndex = 13;
            this.label4.Text = "Damga Vergisi";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(8, 153);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(161, 31);
            this.label5.TabIndex = 12;
            this.label5.Text = "Gelir Vergisi";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(8, 104);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(180, 31);
            this.label6.TabIndex = 11;
            this.label6.Text = "SGK Kesintisi";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(8, 55);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(145, 31);
            this.label7.TabIndex = 10;
            this.label7.Text = "Brüt Maaş:";
            // 
            // BM
            // 
            this.BM.AutoSize = true;
            this.BM.Font = new System.Drawing.Font("Myanmar Text", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BM.Location = new System.Drawing.Point(-1, 2);
            this.BM.Name = "BM";
            this.BM.Size = new System.Drawing.Size(217, 48);
            this.BM.TabIndex = 0;
            this.BM.Text = "Maaş Detayları";
            // 
            // dgvPersonel
            // 
            this.dgvPersonel.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPersonel.Location = new System.Drawing.Point(14, 588);
            this.dgvPersonel.Name = "dgvPersonel";
            this.dgvPersonel.RowHeadersWidth = 82;
            this.dgvPersonel.RowTemplate.Height = 33;
            this.dgvPersonel.Size = new System.Drawing.Size(1224, 413);
            this.dgvPersonel.TabIndex = 3;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GrayText;
            this.ClientSize = new System.Drawing.Size(1250, 1013);
            this.Controls.Add(this.dgvPersonel);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnl1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "Form1";
            this.pnl1.ResumeLayout(false);
            this.pnl1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPersonel)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tct;
        private System.Windows.Forms.TextBox sat;
        private System.Windows.Forms.TextBox adt;
        private System.Windows.Forms.Label un;
        private System.Windows.Forms.Label tc;
        private System.Windows.Forms.Label sa;
        private System.Windows.Forms.Label ad;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox mst;
        private System.Windows.Forms.Label ms;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label BM;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label dm;
        private System.Windows.Forms.Label gvt;
        private System.Windows.Forms.Label sgkk;
        private System.Windows.Forms.Label bmy;
        private System.Windows.Forms.Label nm;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridView dgvPersonel;
        private System.Windows.Forms.ComboBox cmbUnvan;
    }
}

