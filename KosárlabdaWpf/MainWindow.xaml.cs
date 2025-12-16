using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KosárlabdaWpf
{
    public class Jatekos
    {
        public String JatekosNeve { get; set; }
        public String Csapat { get; set; }
        public int LejátszottMeccsek { get; set; }
        public double PontÁtlag { get; set; }
        public double LepattanóÁtlag { get; set; }
        public double HatékonyságiMutató { get; set; }

        public Jatekos(string jatekosNeve, string csapat, int lejátszottMeccsek, double pontÁtlag, double lepattanóÁtlag, double hatékonyságiMutató)
        {
            JatekosNeve = jatekosNeve;
            Csapat = csapat;
            LejátszottMeccsek = lejátszottMeccsek;
            PontÁtlag = pontÁtlag;
            LepattanóÁtlag = lepattanóÁtlag;
            HatékonyságiMutató = hatékonyságiMutató;
        }
        public Jatekos(string sor)
        {
            //Zsótér Máté,Falco KC Szombathely,22,15,5

            string[] darabok = sor.Split(',');
            JatekosNeve = darabok[0];
            Csapat = darabok[1];
            LejátszottMeccsek = int.Parse(darabok[2]);
            PontÁtlag = double.Parse(darabok[3]); ;
            LepattanóÁtlag = double.Parse(darabok[4]); ;
            HatékonyságiMutató = PontÁtlag+LepattanóÁtlag;
        }
    }

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void osszesjatekos(object sender, RoutedEventArgs e)
        {

        }
    }
}