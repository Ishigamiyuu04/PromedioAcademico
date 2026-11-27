using System.Globalization;
using System.Windows.Input;
using PromedioAcademico.Models;

namespace PromedioAcademico.ViewModels;

public class PromedioViewModel : ViewModelBase
{
    private const decimal Minimo = 0m;
    private const decimal Maximo = 10m;

    private const NumberStyles EstiloNumerico =
        NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite |
        NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;

    private string _calificacion1 = string.Empty;
    private string _calificacion2 = string.Empty;
    private string _calificacion3 = string.Empty;
    private string _promedio = string.Empty;
    private string _nivel = string.Empty;
    private string _mensajeError = string.Empty;

    public PromedioViewModel()
    {
        CalcularCommand = new Command(Calcular);
    }

    // ----- Entradas (texto, para poder validar vacío / no numérico) -----

    public string Calificacion1
    {
        get => _calificacion1;
        set { if (SetProperty(ref _calificacion1, value)) LimpiarResultado(); }
    }

    public string Calificacion2
    {
        get => _calificacion2;
        set { if (SetProperty(ref _calificacion2, value)) LimpiarResultado(); }
    }

    public string Calificacion3
    {
        get => _calificacion3;
        set { if (SetProperty(ref _calificacion3, value)) LimpiarResultado(); }
    }

    // ----- Salidas -----

    public string Promedio
    {
        get => _promedio;
        private set => SetProperty(ref _promedio, value);
    }

    public string Nivel
    {
        get => _nivel;
        private set
        {
            if (SetProperty(ref _nivel, value))
                OnPropertyChanged(nameof(TieneResultado));
        }
    }

    public string MensajeError
    {
        get => _mensajeError;
        private set
        {
            if (SetProperty(ref _mensajeError, value))
                OnPropertyChanged(nameof(TieneError));
        }
    }

    public bool TieneResultado => !string.IsNullOrEmpty(Nivel);
    public bool TieneError => !string.IsNullOrEmpty(MensajeError);

    public ICommand CalcularCommand { get; }

    private void Calcular()
    {
        LimpiarResultado();

        if (!TryLeerCalificacion(Calificacion1, "Calificación 1", out var c1, out var error) ||
            !TryLeerCalificacion(Calificacion2, "Calificación 2", out var c2, out error) ||
            !TryLeerCalificacion(Calificacion3, "Calificación 3", out var c3, out error))
        {
            MensajeError = error;
            return;
        }

        var modelo = new CalificacionesModel(c1, c2, c3);
        decimal promedio = modelo.CalcularPromedio();

        Nivel = ObtenerNivel(promedio);

        Promedio = promedio.ToString("F2", CultureInfo.InvariantCulture);
    }

    private static bool TryLeerCalificacion(string texto, string nombre, out decimal valor, out string error)
    {
        valor = 0m;
        error = string.Empty;

        if (string.IsNullOrWhiteSpace(texto))
        {
            error = $"{nombre} está vacía. Ingresa un número entre 0 y 10.";
            return false;
        }

        string normalizado = texto.Trim().Replace(',', '.');

        if (!decimal.TryParse(normalizado, EstiloNumerico, CultureInfo.InvariantCulture, out valor))
        {
            error = $"{nombre} no es un número válido. Usa solo dígitos y punto decimal (ej. 8.5).";
            return false;
        }

        if (valor < Minimo || valor > Maximo)
        {
            error = $"{nombre} está fuera del rango permitido. Debe estar entre 0 y 10.";
            return false;
        }

        return true;
    }

    private static string ObtenerNivel(decimal promedio)
    {
        if (promedio < 7m) return "No acreditado";
        if (promedio < 8m) return "Suficiente";
        if (promedio < 9m) return "Bueno";
        return "Excelente";
    }

    private void LimpiarResultado()
    {
        Promedio = string.Empty;
        Nivel = string.Empty;
        MensajeError = string.Empty;
    }
}
