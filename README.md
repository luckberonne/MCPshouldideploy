# Should I Deploy? MCP Server

Un servidor MCP (Model Context Protocol) .NET divertido que te ayuda a decidir si es buen momento para hacer deploy basándose en la lógica del famoso sitio [shouldideploy.today](https://shouldideploy.today), pero con todos los mensajes en español.

## 🎯 Características

Este servidor MCP proporciona una herramienta simple pero poderosa:

### **GetDeploymentAdvice**
- Evalúa la fecha y hora actual para determinar si deberías hacer deploy
- Soporta personalización de zona horaria (por defecto: UTC)
- Puede verificar fechas específicas
- **NUEVO**: Puede verificar horas específicas
- Retorna mensajes humorísticos en español sobre si deberías hacer deploy
- **100% offline** - No requiere conexión a internet, toda la lógica está implementada localmente

## 🧠 Lógica de Decisión

El servidor decide si deberías hacer deploy basándose en:

- ❌ **Viernes**: Definitivamente NO (especialmente viernes 13)
- ❌ **Tarde (después de las 16:00)**: NO recomendado
- ❌ **Fin de semana**: Vete a casa
- ❌ **Víspera de Navidad/Navidad/Año Nuevo**: Disfruta las fiestas
- ✅ **Días laborables antes de las 16:00**: ¡Adelante!

Los mensajes están inspirados en el repositorio original [baires/shouldideploy](https://github.com/baires/shouldideploy) pero traducidos y adaptados al español.

## 📋 Requisitos Previos

- .NET 8.0 SDK o superior
- ¡Eso es todo! No requiere conexión a internet

## 🚀 Installation

### Option 1: Run from source

1. Clone this repository:
```bash
git clone <your-repo-url>
cd MCPshouldideploy
```

2. Build the project:
```bash
dotnet build
```

3. Run the server:
```bash
dotnet run
```

### Option 2: Install as a global tool

1. Pack the project:
```bash
dotnet pack
```

2. Install globally:
```bash
dotnet tool install --global --add-source ./bin/Debug ShouldIDeployMCP
```

## 🔧 Configuration

### For Claude Desktop

Add the following to your Claude Desktop configuration file:

**Windows**: `%APPDATA%\Claude\claude_desktop_config.json`
**macOS**: `~/Library/Application Support/Claude/claude_desktop_config.json`

```json
{
  "mcpServers": {
    "shouldideploy": {
      "command": "dotnet",
      "args": [
        "run",
        "--project",
        "C:\\absolute\\path\\to\\MCPshouldideploy",
        "--no-build"
      ]
    }
  }
}
```

### For VS Code

Add to your `.vscode/mcp.json` or VS Code settings:

```json
{
  "mcp": {
    "servers": {
      "shouldideploy": {
        "command": "dotnet",
        "args": [
          "run",
          "--project",
          "C:\\absolute\\path\\to\\MCPshouldideploy",
          "--no-build"
        ],
        "type": "stdio"
      }
    }
  }
}
```

## 💡 Ejemplos de Uso

### Ejemplo 1: Obtener Consejo de Deployment

Pregunta a Claude o tu cliente MCP:
> "¿Debería hacer deploy hoy?"

Esto usará la herramienta `GetDeploymentAdvice` para verificar si es un buen día para hacer deploy.

### Ejemplo 2: Zona Horaria Personalizada

> "¿Debería hacer deploy ahora en la zona horaria de Buenos Aires?"

Obtiene consejo de deployment para la zona horaria `America/Argentina/Buenos_Aires`.

### Ejemplo 3: Fecha Específica

> "¿Era un buen día para hacer deploy el 2024-12-25?"

Usa la herramienta `GetDeploymentAdvice` con una fecha específica.

### Ejemplo 4: Hora Específica

> "¿Debería hacer deploy hoy a las 18:30?"

Usa la herramienta `GetDeploymentAdvice` con una hora específica.

### Ejemplo 5: Fecha y Hora Específicas

> "¿Era un buen momento para hacer deploy el 2024-10-25 a las 17:00 en Buenos Aires?"

Usa la herramienta `GetDeploymentAdvice` con fecha, hora y zona horaria específicas.

## 🛠️ Herramientas Disponibles

| Nombre | Descripción | Parámetros |
|--------|-------------|------------|
| `GetDeploymentAdvice` | Obtén consejos graciosos sobre si deberías hacer deploy | `timezone` (opcional), `date` (opcional, YYYY-MM-DD), `time` (opcional, HH:mm) |

## 🎭 Ejemplo de Salida

```
✅ ¿Debería deployar hoy? SÍ

**¡Adelante amigo!**

📅 Fecha: 2024-10-21 10:30
🌍 Zona horaria: UTC
```

O cuando NO deberías:

```
❌ ¿Debería deployar hoy? NO

**No, es viernes**

📅 Fecha: 2024-10-25 18:00
🌍 Zona horaria: America/Argentina/Buenos_Aires
```

## 📚 Mensajes en Español

El servidor incluye mensajes humorísticos en español para diferentes situaciones:

- 🎉 **Para deployar**: Mensajes motivadores cuando es seguro
- 🚫 **Viernes**: Advertencias especiales para viernes
- ⏰ **Tarde**: Mensajes para cuando ya es tarde
- 🎄 **Festividades**: Mensajes especiales para Navidad y Año Nuevo
- 😱 **Viernes 13**: Advertencias extra para este día de mala suerte
- 🍺 **Fin de semana**: Recordatorios de que deberías estar descansando

## 🐛 Solución de Problemas

### Errores de compilación
Asegúrate de tener .NET 8.0 SDK o superior instalado:
```bash
dotnet --version
```

### El servidor no responde
1. Verifica que el proceso se esté ejecutando
2. Revisa los logs en la consola de Claude/VS Code
3. Asegúrate de que la ruta en la configuración sea correcta

## 📦 Dependencias

- [ModelContextProtocol](https://github.com/modelcontextprotocol/csharp-sdk) - SDK MCP para .NET
- [Microsoft.Extensions.Hosting](https://www.nuget.org/packages/Microsoft.Extensions.Hosting/) - Infraestructura de hosting

## 🙏 Créditos

- Lógica y mensajes inspirados en [shouldideploy.today](https://shouldideploy.today) por [@baires](https://github.com/baires)
- Repositorio original: [baires/shouldideploy](https://github.com/baires/shouldideploy)

## 🤝 Contribuciones

¡Las contribuciones son bienvenidas! Siéntete libre de:
- Reportar bugs
- Sugerir nuevas características
- Enviar pull requests
- Agregar más mensajes en español

## 📄 License

MIT License - feel free to use this in your own projects!

## 🎉 Credits

- Built with the [Model Context Protocol](https://modelcontextprotocol.io/)
- Deployment advice powered by [shouldideploy.today](https://shouldideploy.today)

---

**Happy deploying! 🚀** (But only when shouldideploy.today says so!)
