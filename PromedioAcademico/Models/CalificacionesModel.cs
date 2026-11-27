namespace PromedioAcademico.Models;

/// <summary>
/// Representa las tres calificaciones y realiza el cálculo del promedio.
/// Se usa decimal para evitar errores de redondeo binario en los límites (7, 8, 9).
/// </summary>
public class CalificacionesModel
{
    public decimal Calificacion1 { get; }
    public decimal Calificacion2 { get; }
    public decimal Calificacion3 { get; }

    public CalificacionesModel(decimal calificacion1, decimal calificacion2, decimal calificacion3)
    {
        Calificacion1 = calificacion1;
        Calificacion2 = calificacion2;
        Calificacion3 = calificacion3;
    }

    /// <summary>
    /// Promedio completo, sin redondear.
    /// </summary>
    public decimal CalcularPromedio()
        => (Calificacion1 + Calificacion2 + Calificacion3) / 3m;
}
