using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace personelmaas
{
    public partial class Form1 : Form
    {
       
            public Form1()
        {
            InitializeComponent();

            this.Load += Form1_Load;
        }
        

        private void button1_Click(object sender, EventArgs e)
        {

                decimal brutMaas = 0;

                if (cmbUnvan.Text == "Müdür")
                    brutMaas = 70000;

                else if (cmbUnvan.Text == "Memur")
                    brutMaas = 40000;

                else if (cmbUnvan.Text == "Mühendis")
                    brutMaas = 55000;

                else if (cmbUnvan.Text == "Teknisyen")
                    brutMaas = 45000;
            

            decimal sgk = brutMaas * 0.14m;

            decimal matrah = brutMaas - sgk ;

            decimal gelirVergisi = matrah * 0.15m;
            decimal damgaVergisi = brutMaas * 0.00759m;

            decimal netMaas = brutMaas - sgk - gelirVergisi - damgaVergisi;

            sgkk.Text = sgk.ToString("N2") + " TL";
            gvt.Text = gelirVergisi.ToString("N2") + " TL";
            dm.Text = damgaVergisi.ToString("N2") + " TL";
            nm.Text = netMaas.ToString("N2") + " TL";
            bmy.Text = brutMaas.ToString("N2") + " TL";

            dgvPersonel.Rows.Add(
                adt.Text,
                sat.Text,
                un.Text,
                brutMaas,
                netMaas
            );
        }
      

        private void button2_Click(object sender, EventArgs e)
        {


            adt.Clear();
            sat.Clear();
            mst.Clear();

            cmbUnvan.SelectedIndex = -1;

            sgkk.Text = "";
            gvt.Text = "";
            dm.Text = "";
            nm.Text = "";

            adt.Focus();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

            dgvPersonel.Columns.Clear();
            dgvPersonel.Columns.Add("colAdSoyad", "Ad Soyad");
            dgvPersonel.Columns.Add("colTC", "T.C. Kimlik No");
            dgvPersonel.Columns.Add("colUnvan", "Unvan");
            dgvPersonel.Columns.Add("colBrutMaas", "Brüt Maaş");
            dgvPersonel.Columns.Add("colNetMaas", "Net Maaş");

        }

    }
}


