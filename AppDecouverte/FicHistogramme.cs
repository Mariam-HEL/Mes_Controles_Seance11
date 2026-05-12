using Mes_Controle;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppDecouverte
{
    public partial class FicHistogramme : Form
    {
        private ArrayList alData = new ArrayList();

        public FicHistogramme()
        {
            InitializeComponent();
        }

        private void bCreer_Click(object sender, EventArgs e)
        {
            alData.Clear();
            lbMonPoint.Items.Clear();

            Random rnd = new Random();
            int nbPoints = rnd.Next(1, 20);
            int xCourant = 0;

            for (int i = 0; i < nbPoints; i++)
            {
                xCourant += rnd.Next(1, 20);
                int y = rnd.Next(-100, 101);
                MonPoint mp = new MonPoint(xCourant, y);
                alData.Add(mp);
                lbMonPoint.Items.Add(mp);
            }
        }

        private void bDessiner_Click(object sender, EventArgs e)
        {
            pDessin.Invalidate();

            if (alData.Count == 0) return;

            // Convertir alData en List<HistoPoint>
            List<HistoPoint> pts = new List<HistoPoint>();
            foreach (MonPoint mp in alData)
            {
                pts.Add(new HistoPoint(mp.X, mp.Y));
            }

            // Créer le contrôle Histogramme
            Histogramme histo = new Histogramme();
            histo.MinX = ((MonPoint)alData[0]).X;
            histo.MaxX = ((MonPoint)alData[alData.Count - 1]).X;
            histo.MinY = -100;
            histo.MaxY = 100;
            histo.Trait = Color.Blue;
            histo.SetPoints(pts);
            histo.Size = pDessin.Size;
            histo.Location = pDessin.Location;

            this.Controls.Add(histo);
        }

        private void pDessin_Paint(object sender, PaintEventArgs e)
        {
            if (alData.Count == 0) return;

            int minX = ((MonPoint)alData[0]).X;
            int maxX = ((MonPoint)alData[alData.Count - 1]).X;
            int minY = -100;
            int maxY = 100;

            int largeur = pDessin.Width;
            int hauteur = pDessin.Height;

            Graphics g = e.Graphics;
            Pen pen = new Pen(Color.Blue, 2);

            for (int i = 0; i < alData.Count - 1; i++)
            {
                MonPoint p1 = (MonPoint)alData[i];
                MonPoint p2 = (MonPoint)alData[i + 1];

                float x1 = (float)(p1.X - minX) / (maxX - minX) * largeur;
                float y1 = (float)(maxY - p1.Y) / (maxY - minY) * hauteur;
                float x2 = (float)(p2.X - minX) / (maxX - minX) * largeur;
                float y2 = (float)(maxY - p2.Y) / (maxY - minY) * hauteur;

                g.DrawLine(pen, x1, y1, x2, y2);
            }

            pen.Dispose();
        }
    }
    // Classe MonPoint EN DEHORS de EcranHistogramme
    public class MonPoint
    {
        private int x;
        private int y;

        public int X
        {
            get { return x; }
            set { x = value; }
        }

        public int Y
        {
            get { return y; }
            set { y = value; }
        }

        public MonPoint(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public override string ToString()
        {
            return "X=" + x + " Y=" + y;
        }
    }
}

