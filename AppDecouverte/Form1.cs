//using Mes_Controles;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Mes_Controle.ButtonColor;

namespace AppDecouverte
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // BoutonColore
            BoutonColore btn = new BoutonColore();
            btn.Text = "Bouton coloré";
            btn.Width = 150;
            btn.Height = 40;
            this.Controls.Add(btn);
            FicHistogramme fh = new FicHistogramme();
            fh.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
        }
    }
}
