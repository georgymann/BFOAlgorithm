using System;
using System.Collections.Generic;

namespace BfoApp
{
    public class IterationSnapshot
    {
        public double[][] Positions;
        public double[] BestPosition;
        public double BestValue;
    }

    public class BfoAlgorithm
    {
        int S;        // число бактерий
        int Nc;       // шаги хемотаксиса
        int Ns;       // длина плавания
        int Nre;      // щаги репродукции
        int Ned;      // циклы элиминации
        double Ped;   // вероятность рассеивания
        double C;     // шаг
        int D;        // число переменных

        public double Min = -5.12;
        public double Max = 5.12;

        Random rnd = new Random();
        
        double[][] x; // коорд бактерий
        double[] cost; // значение функции
        double[] health;
        
        public double[] BestX;
        public double BestValue;

        // лучшие занчения
        public List<double> History = new List<double>();
        public List<IterationSnapshot> Snapshots = new List<IterationSnapshot>();

        public BfoAlgorithm(int s, int nc, int ns, int nre, int ned,
                            double ped, double c, int d)
        {
            S = s; Nc = nc; Ns = ns; Nre = nre; Ned = ned;
            Ped = ped; C = c; D = d;
        }

        // функция растригина
        public double F(double[] p)
        {
            double sum = 10.0 * D;
            for (int i = 0; i < D; i++)
                sum += p[i] * p[i] - 10.0 * Math.Cos(2 * Math.PI * p[i]);
            return sum;
        }
        
        public void Run()
        {
            x = new double[S][];
            cost = new double[S];
            health = new double[S];

            for (int i = 0; i < S; i++)
            {
                x[i] = new double[D];
                for (int d = 0; d < D; d++)
                    x[i][d] = Min + rnd.NextDouble() * (Max - Min);
                cost[i] = F(x[i]);
            }

            BestX = (double[])x[0].Clone();
            BestValue = cost[0];
            SaveSnapshot();
            
            for (int l = 0; l < Ned; l++)   // элиминация-рассеивание
            {
                for (int k = 0; k < Nre; k++)   // репродукция
                {
                    for (int i = 0; i < S; i++) health[i] = 0;

                    for (int j = 0; j < Nc; j++)  // хемотаксис
                    {
                        for (int i = 0; i < S; i++)
                            ChemotaxisStep(i);

                        History.Add(BestValue);
                        SaveSnapshot();
                    }

                    Reproduction();
                }

                EliminationDispersal();
            }
        }
        
        void ChemotaxisStep(int i)
        {
            double[] dir = new double[D];
            for (int d = 0; d < D; d++)
                dir[d] = rnd.NextDouble() * 2 - 1;
            
            double old = cost[i];
            Move(i, dir);
            cost[i] = F(x[i]);
            health[i] += cost[i];
            UpdateBest(i);
            
            int m = 0;
            while (m < Ns && cost[i] < old)
            {
                old = cost[i];
                Move(i, dir);
                cost[i] = F(x[i]);
                health[i] += cost[i];
                UpdateBest(i);
                m++;
            }
        }
        
        void Move(int i, double[] dir)
        {
            for (int d = 0; d < D; d++)
            {
                x[i][d] += C * dir[d];
                if (x[i][d] < Min) x[i][d] = Min;
                if (x[i][d] > Max) x[i][d] = Max;
            }
        }
        
        void UpdateBest(int i)
        {
            if (cost[i] < BestValue)
            {
                BestValue = cost[i];
                BestX = (double[])x[i].Clone();
            }
        }
        
        void Reproduction()
        {
            for (int a = 0; a < S - 1; a++)
                for (int b = 0; b < S - 1 - a; b++)
                    if (health[b] > health[b + 1])
                    {
                        double th = health[b]; health[b] = health[b + 1]; health[b + 1] = th;
                        double[] tx = x[b]; x[b] = x[b + 1]; x[b + 1] = tx;
                        double tc = cost[b]; cost[b] = cost[b + 1]; cost[b + 1] = tc;
                    }

            for (int i = 0; i < S / 2; i++)
            {
                x[S / 2 + i] = (double[])x[i].Clone();
                cost[S / 2 + i] = cost[i];
            }
        }
        
        void EliminationDispersal()
        {
            for (int i = 0; i < S; i++)
                if (rnd.NextDouble() < Ped)
                {
                    for (int d = 0; d < D; d++)
                        x[i][d] = Min + rnd.NextDouble() * (Max - Min);
                    cost[i] = F(x[i]);
                    UpdateBest(i);
                }
        }
        
        void SaveSnapshot()
        {
            double[][] copy = new double[S][];
            for (int i = 0; i < S; i++)
                copy[i] = new double[] { x[i][0], D > 1 ? x[i][1] : 0 };

            Snapshots.Add(new IterationSnapshot
            {
                Positions = copy,
                BestPosition = (double[])BestX.Clone(),
                BestValue = BestValue
            });
        }
    }
}
