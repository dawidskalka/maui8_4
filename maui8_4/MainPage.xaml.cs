using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace maui8_4;

public partial class MainPage : ContentPage, INotifyPropertyChanged
{
    private double _liczba1;
    private double _liczba2;
    private double _wynik;

    public double Liczba1
    {
        get => _liczba1;
        set
        {
            if (_liczba1 != value)
            {
                _liczba1 = value;
                OnPropertyChanged();
            }
        }
    }

    public double Liczba2
    {
        get => _liczba2;
        set
        {
            if (_liczba2 != value)
            {
                _liczba2 = value;
                OnPropertyChanged();
            }
        }
    }

    public double Wynik
    {
        get => _wynik;
        set
        {
            if (_wynik != value)
            {
                _wynik = value;
                OnPropertyChanged();
            }
        }
    }

    public MainPage()
    {
        InitializeComponent();
        this.BindingContext = this;
    }

    private void OnAddClicked(object sender, EventArgs e)
    {
        Wynik = Liczba1 + Liczba2;
    }

    private void OnSubtractClicked(object sender, EventArgs e)
    {
        Wynik = Liczba1 - Liczba2;
    }

    private void OnMultiplyClicked(object sender, EventArgs e)
    {
        Wynik = Liczba1 * Liczba2;
    }

    private async void OnDivideClicked(object sender, EventArgs e)
    {
        try
        {
            if (Liczba2 == 0)
            {
                throw new DivideByZeroException();
            }
            Wynik = Liczba1 / Liczba2;
        }
        catch (DivideByZeroException)
        {
            await DisplayAlert("Błąd", "Nie można dzielić przez zero!", "OK");
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}