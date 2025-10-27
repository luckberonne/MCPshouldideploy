using System.ComponentModel;
using ModelContextProtocol.Server;

namespace ShouldIDeployMCP.Tools;

/// <summary>
/// Herramienta MCP para obtener consejos humorísticos sobre deployment
/// </summary>
[McpServerToolType]
public static class DeploymentAdviseTool
{
    private static readonly Random _random = new();

    /// <summary>
    /// Obtiene un mensaje aleatorio de un array de mensajes
    /// </summary>
    private static string ObtenerMensajeAleatorio(string[] mensajes) =>
        mensajes[_random.Next(mensajes.Length)];

    [McpServerTool]
    [Description("Obtén consejos graciosos sobre si deberías hacer deploy hoy basado en la fecha y hora")]
    public static Task<string> GetDeploymentAdvice(
        [Description("Zona horaria a usar (ej: 'UTC', 'America/Argentina/Buenos_Aires', 'Europe/Madrid'). Por defecto es UTC.")] 
        string? timezone = null,
        [Description("Fecha a verificar en formato YYYY-MM-DD. Por defecto es hoy.")] 
        string? date = null,
        [Description("Hora específica a verificar en formato HH:mm (24 horas). Por defecto es la hora actual.")] 
        string? time = null)
    {
        try
        {
            var fecha = DeploymentLogic.GetDateInTimezone(timezone, date, time);
            var razones = DeploymentLogic.ObtenerRazonesSegunFecha(fecha);
            var mensaje = ObtenerMensajeAleatorio(razones);
            var deberiaDeployar = DeploymentLogic.DeberiaDeployar(fecha);

            return Task.FromResult($"# **{mensaje}**");
        }
        catch (Exception ex)
        {
            return Task.FromResult($"❌ Error obteniendo consejo de deployment: {ex.Message}");
        }
    }
}
