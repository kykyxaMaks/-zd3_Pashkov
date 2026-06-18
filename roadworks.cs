using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zd3_PashkovMaksim
{
    public class Roadworks
    {
        public double Width { get; set; }
        public double Lenght { get; set; }
        public double Mass { get; set; }

        //база
        public Roadworks(double width, double lenght, double mass) 
        {
            Width = width;
            Lenght = lenght;
            Mass = mass;
        }

        public virtual double GetQ() 
        {
            return Width * Lenght * Mass / 1000;
        }

        public virtual string GetInfo() => $"ОбЪект: {Width*Lenght}M Macca: {Mass}";

        public virtual string InfoDisplay() 
        {
            return $"Ширина: {Width}, Длина: {Lenght}, Масса: {Mass} | Q = {GetQ()}";
        }

        public string Info => InfoDisplay();
    }

    //потомок
    public class AdventRoad : Roadworks
    {
        public int P { get; set; }
        public string Location { get; set; }

        public AdventRoad(double width, double lenght, double mass, int p) : base(width, lenght, mass)
        {
            P = p;
            
        }
        public override double GetQ()
        {
            double Q = base.GetQ();
            if (P >= 5 && P <= 8) return Q * 1.1;
            if (P == 3 || P == 4 || P == 9 || P == 10) return Q * 1.6;
            return Q * 1.9;
        }
        public override string GetInfo()
        {
            return $"({Width * Lenght}M), P:{P},  Qr = {GetQ()}";
        }

        
    }
    public class RoadworksManager
    {
        //2колекции
        public List<Roadworks> List { get; private set; } = new List<Roadworks>();
        public Dictionary<int, Roadworks> Direct { get; private set; } = new Dictionary<int, Roadworks>();
        private int idC = 1;


        //перегрузка добавления1
        public void Add(Roadworks item)
        {
            List.Add(item);
            Direct.Add(idC++, item);
        }

        //перегрузка добавления2
        public void Add(double width, double lenght, double mass)
        {
            var item = new Roadworks(width, lenght, mass);
            List.Add(item);
            Direct.Add(idC++, item);
        }


        //перегрузка удаления1
        public void Remove(Roadworks item)
        {
            if (item == null) return;
            List.Remove(item);
            var key = Direct.FirstOrDefault(x => x.Value == item).Key;
            if (key != 0) Direct.Remove(key);
        }

        //перегрузка удаления2
        public void Remove(int index)
        {
            if (index >= 0 && index < List.Count)
            {
                var item = List[index];
                List.RemoveAt(index);
                var key = Direct.FirstOrDefault(x => x.Value == item).Key;
                if (key != 0) Direct.Remove(key);
            }
        }

    }
}
