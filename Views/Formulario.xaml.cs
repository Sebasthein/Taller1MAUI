namespace Taller1.Views;

public partial class Formulario : ContentPage
{
        public List<string> TiposIdentificacion { get; } = new List<string>
        {
            "CÉDULA", "PASAPORTE", "OTRO"
        };

        public List<string> Carreras { get; } = new List<string>
        {
            "Ingeniería en Sistemas",
            "Administración de Empresas",
            "Derecho",
            "Medicina",
            "Psicología",
            "Contabilidad"
        };

        public List<string> Modalidades { get; } = new List<string>
        {
            "Presencial",
            "Virtual",
            "Híbrida"
        };

        public List<string> Campus { get; } = new List<string>
        {
            "Campus Central",
            "Campus Norte",
            "Campus Sur",
            "Campus Este"
        };


        private async void OnEnviarInscripcionClicked(object sender, EventArgs e)
        {
            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(entryNombresCompletos.Text) ||
                string.IsNullOrWhiteSpace(entryApellidoPaterno.Text) ||
                string.IsNullOrWhiteSpace(entryCorreo.Text))
            {
                await DisplayAlert("Error", "Por favor complete todos los campos obligatorios", "OK");
                return;
            }

            if (entryCorreo.Text != entryConfirmarCorreo.Text)
            {
                await DisplayAlert("Error", "Los correos no coinciden", "OK");
                return;
            }

            // Aquí iría la lógica para enviar los datos al servidor
            await DisplayAlert("Éxito", "Inscripción enviada correctamente", "OK");
            
            // Limpiar formulario
            LimpiarFormulario();
        }

	private void LimpiarFormulario()
	{
		pickerTipoIdentificacion.SelectedIndex = -1;
		entryNumeroIdentificacion.Text = string.Empty;
		entryApellidoPaterno.Text = string.Empty;
		entryApellidoMaterno.Text = string.Empty;
		entryNombresCompletos.Text = string.Empty;
		entryTelefono.Text = string.Empty;
		entryCorreo.Text = string.Empty;
		entryConfirmarCorreo.Text = string.Empty;
		pickerCarrera.SelectedIndex = -1;
		pickerModalidad.SelectedIndex = -1;
		pickerCampus.SelectedIndex = -1;
	}
	public Formulario()
	{
		InitializeComponent();
            BindingContext = this;
	}
}