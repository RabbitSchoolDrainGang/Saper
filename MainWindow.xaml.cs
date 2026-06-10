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

namespace Saper
{
    
    public partial class MainWindow : Window
    {
        private int dimensione = 10;
        private int dimensioneBomba = 10;
        public MainWindow()
        {
            InitializeComponent();
            for(int i = 0; i < dimensione; i++)
            {
                tavola.RowDefinitions.Add(new RowDefinition());
                tavola.ColumnDefinitions.Add(new ColumnDefinition());
            }
            for (int i = 0; i < dimensione; i++)
            {
                for (int j = 0; j < dimensione; j++)
                {
                    Pulsante pulsante = new Pulsante
                    {
                        Valore = 0,
                        FontSize = 20,
                    };
                    pulsante.Click += PulsanteOnClick;
                    Grid.SetRow(pulsante, i);
                    Grid.SetColumn(pulsante, j);
                    tavola.Children.Add(pulsante);
                }
            }
            posizionaBomba();
         //   mostraTavola();
        }

        private void PulsanteOnClick(object sender, RoutedEventArgs e)
        {
            Pulsante pulsante = (Pulsante) sender;
            int x = Grid.GetRow(pulsante);
            int y = Grid.GetColumn(pulsante);
            pulsanteClic(x, y);
        }

        private void pulsanteClic(int x, int y)
        {
            var pulsante = scaricaPulsante(x, y);
            if (pulsante.Content == null) {
                pulsante.Content = pulsante.Valore;
                if (pulsante.Valore == 10) {
                    mostraTavola();
                    MessageBox.Show("Hai perso!");
                }
                else if(pulsante.Valore == 0)
                {
                    for (int i = x - 1; i <= x + 1; i++)
                    {
                        for (int j = y - 1; j <= y + 1; j++)
                        {
                            if (i >= 0 && i < dimensione && j >= 0 && j < dimensione)
                            {
                                pulsanteClic(i, j);
                            }
                        }
                    }
                }
            }
        }

        private void mostraTavola()
        {
            foreach (Pulsante pulsante in tavola.Children)
            {
                if(pulsante.Valore == 10)
                {
                    pulsante.Content = "💣";
                }
                else
                {
                    pulsante.Content = pulsante.Valore;
                }
            }
        }
        private void posizionaBomba()
        {
            Random casuale = new Random();
            int bomba = 0;
            while (bomba < dimensioneBomba)
            {
                int x = casuale.Next(0, dimensione);
                int y = casuale.Next(0, dimensione);
                var pulsante = scaricaPulsante(x,y);
                if(pulsante.Valore == 0)
                {
                    pulsante.Valore = 10;
                    for(int i = x-1; i <= x+1; i++)
                    {
                        for(int j = y-1; j <= y+1; j++)
                        {
                            if(i >= 0 && i< dimensione && j>= 0 && j< dimensione)
                            {
                                var pulsanteVicino = scaricaPulsante(i,j);
                                if(pulsanteVicino.Valore != 10)
                                {
                                    pulsanteVicino.Valore++;
                                }
                            }
                        }
                    }
                    bomba++;
                }
            }
        }
        private Pulsante scaricaPulsante(int x, int y)
        {
            foreach (Pulsante pulsante in tavola.Children)
            {
                if (Grid.GetRow(pulsante) == x && Grid.GetColumn(pulsante) == y)
                {
                    return pulsante;
                }
            }
            return null;
        }
    }
}