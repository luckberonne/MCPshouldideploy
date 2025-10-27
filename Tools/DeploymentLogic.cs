namespace ShouldIDeployMCP.Tools;

/// <summary>
/// Contiene la lógica de decisión para determinar si se debería hacer deployment
/// </summary>
public static class DeploymentLogic
{
    /// <summary>
    /// Obtiene la fecha y hora en la zona horaria especificada
    /// </summary>
    public static DateTime GetDateInTimezone(string? timezone, string? customDate, string? customTime)
    {
        try
        {
            TimeZoneInfo tz;
            
            if (string.IsNullOrWhiteSpace(timezone))
            {
                tz = TimeZoneInfo.Utc;
            }
            else
            {
                try
                {
                    tz = TimeZoneInfo.FindSystemTimeZoneById(timezone);
                }
                catch
                {
                    tz = TimeZoneInfo.Utc;
                }
            }

            DateTime dateTime;
            if (!string.IsNullOrWhiteSpace(customDate) && DateTime.TryParse(customDate, out var parsed))
            {
                dateTime = DateTime.SpecifyKind(parsed, DateTimeKind.Unspecified);
                
                // Si se proporciona una hora específica, aplicarla
                if (!string.IsNullOrWhiteSpace(customTime) && TimeSpan.TryParse(customTime, out var timeSpan))
                {
                    dateTime = dateTime.Date.Add(timeSpan);
                }
            }
            else
            {
                dateTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz);
                
                // Si se proporciona solo una hora específica para hoy, aplicarla
                if (!string.IsNullOrWhiteSpace(customTime) && TimeSpan.TryParse(customTime, out var timeSpan))
                {
                    dateTime = dateTime.Date.Add(timeSpan);
                }
            }

            return dateTime;
        }
        catch
        {
            return DateTime.UtcNow;
        }
    }

    /// <summary>
    /// Verifica si la fecha es viernes
    /// </summary>
    public static bool EsViernes(DateTime fecha) => fecha.DayOfWeek == DayOfWeek.Friday;

    /// <summary>
    /// Verifica si la fecha es jueves
    /// </summary>
    public static bool EsJueves(DateTime fecha) => fecha.DayOfWeek == DayOfWeek.Thursday;

    /// <summary>
    /// Verifica si el día es 13
    /// </summary>
    public static bool EsDia13(DateTime fecha) => fecha.Day == 13;

    /// <summary>
    /// Verifica si es tarde (después de las 16:00)
    /// </summary>
    public static bool EsTarde(DateTime fecha) => fecha.Hour >= 16;

    /// <summary>
    /// Verifica si es fin de semana (sábado o domingo)
    /// </summary>
    public static bool EsFinDeSemana(DateTime fecha) => 
        fecha.DayOfWeek == DayOfWeek.Saturday || fecha.DayOfWeek == DayOfWeek.Sunday;
    
    /// <summary>
    /// Verifica si es víspera de Navidad después de las 16:00
    /// </summary>
    public static bool EsVisperaNavidad(DateTime fecha) =>
        fecha.Month == 12 && fecha.Day == 24 && fecha.Hour >= 16;
    
    /// <summary>
    /// Verifica si es día de Navidad
    /// </summary>
    public static bool EsNavidad(DateTime fecha) =>
        fecha.Month == 12 && fecha.Day == 25;
    
    /// <summary>
    /// Verifica si es víspera de Año Nuevo (después de las 16:00) o día de Año Nuevo
    /// </summary>
    public static bool EsAnoNuevo(DateTime fecha) =>
        (fecha.Month == 12 && fecha.Day == 31 && fecha.Hour >= 16) ||
        (fecha.Month == 1 && fecha.Day == 1);
    
    /// <summary>
    /// Verifica si es Carnaval (fechas aproximadas: febrero/marzo, días variables)
    /// </summary>
    public static bool EsCarnaval(DateTime fecha)
    {
        // Lunes y Martes de Carnaval (fechas móviles, aquí usamos estimación)
        // Generalmente es 47 días antes de Pascua
        if (fecha.Month == 2 || fecha.Month == 3)
        {
            var dayOfWeek = fecha.DayOfWeek;
            return dayOfWeek == DayOfWeek.Monday || dayOfWeek == DayOfWeek.Tuesday;
        }
        return false;
    }

    /// <summary>
    /// Verifica si es Día de la Memoria (24 de marzo)
    /// </summary>
    public static bool EsDiaMemoria(DateTime fecha) =>
        fecha.Month == 3 && fecha.Day == 24;

    /// <summary>
    /// Verifica si es Día de los Caídos en Malvinas (2 de abril)
    /// </summary>
    public static bool EsMalvinas(DateTime fecha) =>
        fecha.Month == 4 && fecha.Day == 2;

    /// <summary>
    /// Verifica si es Semana Santa (Jueves y Viernes Santo - fechas móviles)
    /// </summary>
    public static bool EsSemanaSanta(DateTime fecha)
    {
        // Simplificación: cualquier jueves/viernes de marzo/abril
        if ((fecha.Month == 3 || fecha.Month == 4) && 
            (fecha.DayOfWeek == DayOfWeek.Thursday || fecha.DayOfWeek == DayOfWeek.Friday))
        {
            return fecha.Day >= 15 && fecha.Day <= 30; // Rango típico
        }
        return false;
    }

    /// <summary>
    /// Verifica si es Día del Trabajador (1 de mayo)
    /// </summary>
    public static bool EsDiaTrabajador(DateTime fecha) =>
        fecha.Month == 5 && fecha.Day == 1;

    /// <summary>
    /// Verifica si es Revolución de Mayo (25 de mayo)
    /// </summary>
    public static bool EsRevolucionMayo(DateTime fecha) =>
        fecha.Month == 5 && fecha.Day == 25;

    /// <summary>
    /// Verifica si es Día de la Bandera (20 de junio)
    /// </summary>
    public static bool EsDiaBandera(DateTime fecha) =>
        fecha.Month == 6 && fecha.Day == 20;

    /// <summary>
    /// Verifica si es Día de la Independencia (9 de julio)
    /// </summary>
    public static bool EsIndependencia(DateTime fecha) =>
        fecha.Month == 7 && fecha.Day == 9;

    /// <summary>
    /// Verifica si es Día de San Martín (tercer lunes de agosto)
    /// </summary>
    public static bool EsSanMartin(DateTime fecha)
    {
        if (fecha.Month == 8 && fecha.DayOfWeek == DayOfWeek.Monday)
        {
            // Tercer lunes de agosto (aproximadamente día 17)
            return fecha.Day >= 15 && fecha.Day <= 21;
        }
        return false;
    }

    /// <summary>
    /// Verifica si es Día de la Diversidad Cultural (12 de octubre)
    /// </summary>
    public static bool EsDiversidadCultural(DateTime fecha) =>
        fecha.Month == 10 && fecha.Day == 12;

    /// <summary>
    /// Verifica si es Día de la Soberanía Nacional (20 de noviembre)
    /// </summary>
    public static bool EsSoberaniaNacional(DateTime fecha) =>
        fecha.Month == 11 && fecha.Day == 20;
    
    /// <summary>
    /// Verifica si es un día feriado
    /// </summary>
    public static bool EsFeriado(DateTime fecha) =>
        EsVisperaNavidad(fecha) || EsNavidad(fecha) || EsAnoNuevo(fecha) ||
        EsCarnaval(fecha) || EsDiaMemoria(fecha) || EsMalvinas(fecha) ||
        EsSemanaSanta(fecha) || EsDiaTrabajador(fecha) || EsRevolucionMayo(fecha) ||
        EsDiaBandera(fecha) || EsIndependencia(fecha) || EsSanMartin(fecha) ||
        EsDiversidadCultural(fecha) || EsSoberaniaNacional(fecha);

    /// <summary>
    /// Determina si se debería hacer deployment basándose en la fecha y hora
    /// </summary>
    public static bool DeberiaDeployar(DateTime fecha) =>
        !EsViernes(fecha) && !EsFinDeSemana(fecha) && !EsFeriado(fecha) && !EsTarde(fecha);

    /// <summary>
    /// Obtiene el conjunto de razones apropiado según la fecha y hora
    /// </summary>
    public static string[] ObtenerRazonesSegunFecha(DateTime fecha)
    {
        // Prioridad de evaluación: de más específico a más general
        
        // Fechas especiales argentinas
        if (EsCarnaval(fecha))
            return DeploymentMessages.ParaCarnaval;
        
        if (EsDiaMemoria(fecha))
            return DeploymentMessages.ParaDiaMemoria;
        
        if (EsMalvinas(fecha))
            return DeploymentMessages.ParaMalvinas;
        
        if (EsSemanaSanta(fecha))
            return DeploymentMessages.ParaSemanaSanta;
        
        if (EsDiaTrabajador(fecha))
            return DeploymentMessages.ParaDiaTrabajador;
        
        if (EsRevolucionMayo(fecha))
            return DeploymentMessages.ParaRevolucionMayo;
        
        if (EsDiaBandera(fecha))
            return DeploymentMessages.ParaDiaBandera;
        
        if (EsIndependencia(fecha))
            return DeploymentMessages.ParaIndependencia;
        
        if (EsSanMartin(fecha))
            return DeploymentMessages.ParaSanMartin;
        
        if (EsDiversidadCultural(fecha))
            return DeploymentMessages.ParaDiversidadCultural;
        
        if (EsSoberaniaNacional(fecha))
            return DeploymentMessages.ParaSoberaniaNacional;
        
        // Fechas internacionales
        if (EsVisperaNavidad(fecha))
            return DeploymentMessages.ParaVisperaNavidad;
        
        if (EsNavidad(fecha))
            return DeploymentMessages.ParaNavidad;
        
        if (EsAnoNuevo(fecha))
            return DeploymentMessages.ParaAnoNuevo;
        
        // Días especiales de la semana
        if (EsViernes(fecha) && EsDia13(fecha))
            return DeploymentMessages.ParaViernes13;
        
        if (EsViernes(fecha) && EsTarde(fecha))
            return DeploymentMessages.ParaViernesTarde;
        
        if (EsViernes(fecha))
            return DeploymentMessages.ParaNoDeployar;
        
        if (EsJueves(fecha) && EsTarde(fecha))
            return DeploymentMessages.ParaJuevesTarde;
        
        if (EsFinDeSemana(fecha))
            return DeploymentMessages.ParaFinDeSemana;
        
        if (EsTarde(fecha))
            return DeploymentMessages.ParaTarde;
        
        return DeploymentMessages.ParaDeployar;
    }
}
