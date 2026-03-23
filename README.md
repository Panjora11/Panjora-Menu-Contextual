# Panjora Menú Contextual
### Sistema de Gestión y Despliegue de Utilidades Técnicas para Windows

Panjora Menú Contextual es una solución integral diseñada para optimizar el flujo de trabajo de administradores de sistemas y entusiastas de la computación. Esta herramienta permite integrar un menú desplegable nativo en el escritorio de Windows (vía Shift + Clic Derecho), facilitando el acceso inmediato a un conjunto de herramientas de diagnóstico y gestión sin saturar el entorno gráfico del usuario.

---
<p align="center">
  <img src="tools/Icons/NOMBRE_DE_TU_IMAGEN.png" alt="Panjora Menu Preview" width="600">
</p>
---

## Características Principales

* **Integración Nativa:** Implementación mediante el Registro de Windows utilizando menús en cascada dinámicos.
* **Refresco Silencioso:** Utiliza la API nativa `SHChangeNotify` para actualizar la caché del sistema sin necesidad de reiniciar el Explorador de Windows.
* **Seguridad de Archivos:** Implementa un contenedor binario con ofuscación XOR para proteger la integridad de las herramientas incluidas.
* **Desinstalación Limpia:** Sistema de purga recursiva que elimina rastros en el registro y archivos en `Program Files` de manera atómica.
* **Interfaz Moderna:** Desarrollado en WPF con un diseño oscuro (Dark Mode) y una experiencia de usuario simplificada.

---

## Requisitos del Sistema

* **Sistema Operativo:** Windows 10 o Windows 11 (Arquitectura x64).
* **Entorno de Ejecución:** .NET 8.0 Runtime (incluido en la versión auto-contenida).
* **Privilegios:** Requiere permisos de Administrador para la escritura en el Registro y en la carpeta de Archivos de Programa.

---

## Guía de Uso y Mantenimiento (Manual Técnico)

Esta sección está destinada tanto a usuarios finales como a desarrolladores que deseen personalizar la suite de herramientas.

### 1. Cómo agregar nuevos programas al menú
Para expandir la lista de herramientas disponibles, debe seguir estos tres niveles de configuración:

**A. Preparación del ejecutable:**
Coloque la carpeta de su nueva herramienta dentro del directorio `tools\Herramientas\` del código fuente. Asegúrese de que el software sea portátil (portable).

**B. Modificación del Código Fuente:**
Abra el archivo `Core/RegistryManager.cs` y localice el diccionario `MisHerramientas`. Añada una nueva entrada siguiendo el formato:
`{ "Nombre Visible", @"Herramientas\Carpeta\ejecutable.exe" },`

**C. Actualización de Iconos (Opcional):**
Si desea un icono específico, asegúrese de que el ejecutable lo contenga o coloque un archivo `.ico` en la carpeta `Icons` y vincúlelo en la lógica de registro.

---

### 2. Ejecución del Script de Empaquetado (XOR)
El programa no lee las carpetas directamente; utiliza un archivo comprimido y ofuscado llamado `tools.bin`. Cada vez que agregue o quite herramientas, debe reconstruir este archivo.

1. Abra una terminal de PowerShell en la raíz del proyecto.
2. Ejecute el script:
   ```powershell

   .\PackerXOR.ps1

   Este comando procesará la carpeta tools, aplicará la máscara XOR y generará el recurso necesario para el compilador.

## Instrucciones de Compilación
Para generar el ejecutable final (.exe) único y transportable, utilice el siguiente comando en la terminal de Visual Studio Code o el SDK de .NET:

Bash
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:IncludeAllContentForSelfExtract=true -p:PublishTrimmed=false

## Parámetros explicados:

-r win-x64: Define la arquitectura destino.

--self-contained true: Incluye las librerías de .NET para que funcione en cualquier PC sin instalar nada extra.

PublishSingleFile: Empaqueta todo en un solo archivo ejecutable.

## Arquitectura y Seguridad

El proyecto está dividido en módulos lógicos para facilitar su mantenimiento a largo plazo:

VaultManager.cs: Gestiona la extracción segura del contenedor binario hacia C:\Program Files\Panjora Menu Contextual.

RegistryManager.cs: Controla la jerarquía de llaves en HKEY_CURRENT_USER, garantizando que el menú sea visible solo para el usuario actual o global según la configuración.

SystemManager.cs: Interfaz de bajo nivel con shell32.dll para notificar cambios al sistema operativo de forma no intrusiva.

## Notas de Distribución
Este software es una herramienta de personalización de sistema. El desarrollador no se hace responsable del uso de utilidades de terceros. Se recomienda el uso de software legítimo y de código abierto para las utilidades de diagnóstico.