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
using Superheroes;

namespace A4._2_MonsonisAlvaro_BObjetoNegocio;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private int _selectedIndex;
    private List<Superheroe> _superheroes = DataService.GetSamples();
    
    private Superheroe selected => _superheroes[_selectedIndex];
    
    public MainWindow()
    {
        InitializeComponent();

        _selectedIndex = 0;
        UpdateScreen(selected);
    }

    public void UpdateScreen(Superheroe ctx)
    {
        HeroNameText.DataContext = ctx;
        HeroImage.DataContext = ctx;
        XMenImage.DataContext = ctx;
        AvengersImage.DataContext = ctx;
        HeroBackground.DataContext = ctx;
        
        PageNumberText.Text = $"{_selectedIndex + 1}/{_superheroes.Count}";
    }

    public void PreviosPage(object sender, RoutedEventArgs e)
    {
        if (_selectedIndex > 0)
        {
            _selectedIndex--;
            UpdateScreen(selected);
        }
    }

    public void NextPage(object sender, RoutedEventArgs e)
    {
        if (_selectedIndex + 1 < _superheroes.Count)
        {
            _selectedIndex++;
            UpdateScreen(selected);
        }
    }
}