namespace equishpeTra2.Views;

public partial class vSistema : ContentPage
{
	public vSistema()
	{
		InitializeComponent();
	}
    private async void btnCalcular_Clicked(object sender, EventArgs e)
    {
        if (pkNombre.SelectedIndex == -1)
        {
            await DisplayAlert("Error", "Debe seleccionar un estudiante", "Cerrar");
            return;
        }

        // VALIDACIONES
        if (txtNotaseguimiento1.Text == "" || txtExamen1.Text == "" || txtNotaseguimiento2.Text == "" || txtExamen2.Text == "")
        {
            await DisplayAlert("Error", "No se admiten campos vacíos", "Cerrar");
            return;
        }

        if (!double.TryParse(txtNotaseguimiento1.Text, out double seg1))
        {
            await DisplayAlert("Error", "Seguimiento 1 solo admite números", "Cerrar");
            return;
        }

        if (!double.TryParse(txtExamen1.Text, out double ex1))
        {
            await DisplayAlert("Error", "Examen 1 solo admite números", "Cerrar");
            return;
        }

        if (!double.TryParse(txtNotaseguimiento2.Text, out double seg2))
        {
            await DisplayAlert("Error", "Seguimiento 2 solo admite números", "Cerrar");
            return;
        }

        if (!double.TryParse(txtExamen2.Text, out double ex2))
        {
            await DisplayAlert("Error", "Examen 2 solo admite números", "Cerrar");
            return;
        }

        if (seg1 < 0 || seg1 > 10 || ex1 < 0 || ex1 > 10 ||seg2 < 0 || seg2 > 10 ||ex2 < 0 || ex2 > 10)
        {
            await DisplayAlert("Error", "Las notas deben estar entre 0 y 10", "Cerrar");
            return;
        }

        double parcial1 = (seg1 * 0.3) + (ex1 * 0.2);
        double parcial2 = (seg2 * 0.3) + (ex2 * 0.2);
        double notaFinal = parcial1 + parcial2;

        string estado = "";

        if (notaFinal >= 7)
        {
            estado = "APROBADO";
        }
        else if (notaFinal >= 5)
        {
            estado = "COMPLEMENTARIO";
        }
        else
        {
            estado = "REPROBADO";
        }

        string nombre = pkNombre.Items[pkNombre.SelectedIndex];
        string fecha = $"{dpFecha.Date:dd/MM/yyyy}";

        await DisplayAlert("RESULTADO",
            "Estudiante: " + nombre + "\n" +
            "Fecha: " + fecha + "\n\n" +
            "Parcial 1: " + parcial1.ToString("F2") + "\n" +
            "Parcial 2: " + parcial2.ToString("F2") + "\n" +
            "Nota Final: " + notaFinal.ToString("F2") + "\n\n" +
            "Estado: " + estado,
            "Cerrar");

    }
    }