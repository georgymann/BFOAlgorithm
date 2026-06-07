using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace BfoApp
{
    public partial class MainWindow : Window
    {
        private BfoAlgorithm bfo;
        private DispatcherTimer timer;
        private int frame;

        public MainWindow()
        {
            InitializeComponent();
        }
        
        private void OnRunClick(object sender, RoutedEventArgs e)
        {
            try
            {
                int s = int.Parse(boxPopulation.Text);
                int nc = int.Parse(boxChemotaxis.Text);
                int ns = int.Parse(boxSwim.Text);
                int nre = int.Parse(boxReproduction.Text);
                int ned = int.Parse(boxElimination.Text);
                double ped = double.Parse(boxProb.Text);
                double c = double.Parse(boxStep.Text);
                int d = int.Parse(boxDimension.Text);
                
                if (s < 2) { resultBox.Text = "Ошибка: размер популяции должен быть не меньше 2."; return; }
                if (nc < 1 || ns < 1 || nre < 1 || ned < 1) { resultBox.Text = "Ошибка: параметры циклов должны быть больше 0."; return; }
                if (ped < 0 || ped > 1) { resultBox.Text = "Ошибка: вероятность Ped должна быть от 0 до 1."; return; }
                if (c <= 0) { resultBox.Text = "Ошибка: длина шага C должна быть больше 0."; return; }
                
                bfo = new BfoAlgorithm(s, nc, ns, nre, ned, ped, c, d);
                bfo.Run();
                
                string point = "";
                for (int i = 0; i < bfo.BestX.Length; i++)
                {
                    point += bfo.BestX[i].ToString("0.0000");
                    if (i < bfo.BestX.Length - 1) point += "; ";
                }
                resultBox.Text =
                    "Найденная точка:\r\n(" + point + ")\r\n" +
                    "Значение функции:\r\n" + bfo.BestValue.ToString("0.000000");
                
                chart.SetData(bfo.History);
                
                frame = 0;
                if (timer == null)
                {
                    timer = new DispatcherTimer();
                    timer.Interval = TimeSpan.FromMilliseconds(40);
                    timer.Tick += OnTimerTick;
                }
                timer.Start();
            }
            catch (FormatException)
            {
                resultBox.Text = "Ошибка: одно из полей содержит не число.";
            }
        }
        
        private void OnTimerTick(object sender, EventArgs e)
        {
            if (bfo == null || frame >= bfo.Snapshots.Count)
            {
                timer.Stop();
                return;
            }
            spaceView.Update(bfo.Snapshots[frame], bfo.Min, bfo.Max);
            frame++;
        }
    }
}
