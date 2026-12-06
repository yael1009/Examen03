namespace Examen03;

public partial class MainPage : ContentPage
{

	public MainPage()
	{
		InitializeComponent();
	}

    public void onSaludar(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNombre.Text))
        {
            lblResultado.Text = "Escribe tu nombre";
        }
        else
        {
            lblResultado.Text = $"Hola, {txtNombre.Text.Trim()}";
        }
    }
}
