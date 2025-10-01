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

namespace WPF_ServerConnection
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Manufacturers> manuf = new List<Manufacturers>();
        List<Owners> own = new List<Owners>();
        List<Cars> car = new List<Cars>();

        ServerConnection sc;

        int choosener = 1;

        public MainWindow()
        {
            InitializeComponent();
            sc = new ServerConnection("http://localhost:3000");
        }

        private void CarsT_Click(object sender, RoutedEventArgs e)
        {
            choosener = 1;
            TB1.Content = "Mark ID";
            TB2.Content = "Model";
            TB3.Content = "Horse Power";
            TB4.Content = "Year";
            TB5.Content = "Wheel Size";
            TB5.IsEnabled = true;
            I5.IsEnabled = true;
        }

        private void ManufTable_Click(object sender, RoutedEventArgs e)
        {
            choosener = 2;
            TB1.Content = "Name";
            TB2.Content = "Year F";
            TB3.Content = "Country";
            TB4.Content = "Year M";
            TB5.Content = "-";
            TB5.IsEnabled = false;
            I5.IsEnabled = false;
        }

        private void OwnersTable_Click(object sender, RoutedEventArgs e)
        {
            choosener = 3;
            TB1.Content = "Name";
            TB2.Content = "Year";
            TB3.Content = "location";
            TB4.Content = "Car ID";
            TB5.Content = "-";
            TB5.IsEnabled = false;
            I5.IsEnabled = false;
        }


        async void GETchosePath()
        {
            Get.Items.Clear();
            if (choosener == 1)
            {
                car = await sc.GetCars();
                for (int i = 0; i < car.Count; i++)
                {
                    Get.Items.Add("");
                    Get.Items.Add($"ID: {car[i].id} " +
                        $"\n manufacturID: {car[i].markID} " +
                        $"\n model: {car[i].model} " +
                        $"\n hp: {car[i].hp} " +
                        $"\n year: {car[i].year} " +
                        $"\n wheelS: {car[i].wheelS}");
                }
                
            }
            else if (choosener == 2)
            {
                manuf = await sc.GetManufacturers();
                for (int i = 0; i < manuf.Count; i++)
                {
                    Get.Items.Add("");
                    Get.Items.Add($"ID: {manuf[i].id}" +
                        $"\n name: {manuf[i].name} " +
                        $"\n yearF: {manuf[i].yearF} " +
                        $"\n country: {manuf[i].country} " +
                        $"\n yearM: {manuf[i].yearM}");

                }
            }
            else
            {
                own = await sc.GetOwners();
                for (int i = 0; i < own.Count; i++)
                {
                    Get.Items.Add("");
                    Get.Items.Add($"ID: {own[i].id} " +
                        $"\n name: {own[i].name} " +
                        $"\n year: {own[i].year} " +
                        $"\n location: {own[i].location} " +
                        $"\n carID: {own[i].CarID}");

                }
            }

        }

        private void GetItemsButton_Click(object sender, RoutedEventArgs e)
        {
            GETchosePath();
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            if (choosener == 1)
            {
                await sc.PostCars(Convert.ToInt32(I1.Text), I2.Text, Convert.ToInt32(I3.Text), I4.Text, Convert.ToInt32(I5.Text));
            }
            else if (choosener == 2)
            {
                await sc.PostManufact(I1.Text, I2.Text, I3.Text, I4.Text);
            }
            else
            {
                await sc.PostOwners(I1.Text,I2.Text, I3.Text,I4.Text);
            }
        }

        private async void DeleteB_Click(object sender, RoutedEventArgs e)
        {
            if (choosener == 1)
            {
                await sc.DeleteCar(Convert.ToInt32(DeleterID.Text));
            }
            else if (choosener == 2)
            {
                await sc.DeleteManuf(Convert.ToInt32(DeleterID.Text));
            }
            else
            {
                await sc.DeleteOwner(Convert.ToInt32(DeleterID.Text));
            }
        }
    }
}