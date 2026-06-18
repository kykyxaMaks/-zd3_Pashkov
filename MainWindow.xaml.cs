using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Linq;

namespace zd3_PashkovMaksim
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private RoadworksManager manager = new RoadworksManager();

        public MainWindow()
        {
            InitializeComponent();
            Refresh();
        }

        private void Refresh(IEnumerable<Roadworks> clist=null) 
        {
            var curlist = clist ?? manager.List;
            MainListBox.ItemsSource = curlist.Select(r=> $"Габариты: {r.Width}x{r.Lenght}, Q:{r.GetQ()}").ToList();
        }


        //добавить объект
        private void BtnAddObj_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double w = double.Parse(TxtWidth.Text);
                double l = double.Parse(TxtLength.Text);
                double m = double.Parse(TxtMass.Text);

                if (RbBase.IsChecked == true)
                {
                    manager.Add(new Roadworks(w, l, m));
                }
                else 
                {
                    int p = int.Parse(TxtP.Text);
                    manager.Add(new AdventRoad(w,l,m,p));
                }
                Refresh();
            }
            catch (Exception ex) 
            {
                MessageBox.Show("Ошибка"+ex);
            }
        }


        //добавить по базовым параметрам
        private void BtnAddParams_Click(object sender, RoutedEventArgs e)
        {
            try 
            {
                double w = double.Parse(TxtWidth.Text);
                double l = double.Parse(TxtLength.Text);
                double m = double.Parse(TxtMass.Text);
                manager.Add(w,l,m);
                Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка" + ex);
            }
        }
        //Показать всё
        private void LinqReset_Click(object sender, RoutedEventArgs e)
        {
            Refresh();
        }

        //удаление объекта
        private void BtnRemoveSelected_Click(object sender, RoutedEventArgs e)
        {
            int ind = MainListBox.SelectedIndex;
            if (ind >= 0 && ind < manager.List.Count) 
            {
                manager.Remove(manager.List[ind]);
                Refresh();
            }
        }
        //удаление по инд
        private void BtnRemoveByIndex_Click(object sender, RoutedEventArgs e)
        {
            if (manager.List.Count > 0) 
            {
                manager.Remove(manager.List.Count - 1);
                Refresh();
            }
        }

        //Q>50
        private void LinqFilter_Click(object sender, RoutedEventArgs e)
        {
            Refresh(manager.List.Where(r => (r.Width * r.Lenght * r.Mass / 1000) > 50).ToList()) ;
        }
        //Сортировка по длине
        private void LinqSort_Click(object sender, RoutedEventArgs e)
        {
            Refresh(manager.List.OrderBy(r=>r.Lenght).ToList());
        }

        private void Type_Checked(object sender, RoutedEventArgs e)
        {
            if (TxtP != null) 
            {
                TxtP.IsEnabled = RbAdvanced.IsChecked == true;
            }
        }
    }
}
