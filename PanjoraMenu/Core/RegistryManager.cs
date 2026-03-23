using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Win32;

namespace PanjoraMenuContextual.Core
{
    /// <summary>
    /// Gestiona las operaciones seguras de escritura y eliminacion en el Registro de Windows.
    /// Define las llaves requeridas por el explorador para construir la cascada de menus de manera nativa.
    /// </summary>
    public static class RegistryManager
    {
        // Diccionario que almacena el nombre visible y la ruta relativa del ejecutable
        private static readonly Dictionary<string, string> MisHerramientas = new Dictionary<string, string>
        {
            { "AIDA64", @"Herramientas\AIDA64\aida64.exe" },
            { "Bandicam", @"Herramientas\Bandicam\BandicamPortable.exe" },
            { "CPU-Z", @"Herramientas\CPUZ\CPUZ.exe" },
            { "GPU-Z", @"Herramientas\GPUZ.exe" },
            { "Crystal Disk Info", @"Herramientas\CrystalDiskInfo\DiskInfo64.exe" },
            { "Crystal Disk Mark", @"Herramientas\CrystalDiskMark\DiskMark64.exe" },
            { "Hard Disk Sentinel", @"Herramientas\HardDiskSentinel\HDSentinel.exe" },
            { "HWMonitor", @"Herramientas\HWMonitor\HWMonitor.exe" },
            { "Libre Hardware Monitor", @"Herramientas\LibreHardwareMonitor\LibreHardwareMonitor.exe" },
            { "Partition Wizard", @"Herramientas\PartitionWizard\MiniTool Partition Wizard.exe" },
            { "Speccy", @"Herramientas\Speccy\Speccy64.exe" },
            { "Sysinfo", @"Herramientas\Sysinfo\sysinfo.exe" },
            { "Victoria", @"Herramientas\Victoria536\Victoria.exe" },
            { "HWiNFO64", @"Herramientas\HWINFO64.exe" },
            { "Office Installer", @"Herramientas\OfficeSetup.exe" },
            { "Psiphon3", @"Herramientas\psiphon3.exe" }
        };

        private const string BackgroundShellPath = @"Software\Classes\Directory\Background\shell";
        
        /// <summary>
        /// Inserta el menu contextual en el Registro utilizando subllaves anidadas en "shell".
        /// Este enfoque garantiza mayor compatibilidad y evita el problema de menus vacios.
        /// </summary>
        public static void InstallContextMenu()
        {
            try
            {
                // 2. Establecer la ruta base hacia Archivos de Programa
                string toolsPath = InstallPaths.ToolsFolder;

                // 1. Crear el punto de entrada principal en el explorador
                using (RegistryKey menuKey = Registry.CurrentUser.CreateSubKey(BackgroundShellPath + @"\PanjoraMenu"))
                {
                    if (menuKey != null)
                    {
                        // Inyectar el valor Extended lograra que Windows esconda la llave a menos que el usuario presione Shift
                        menuKey.SetValue("Extended", string.Empty);

                        // Establecer MUIVerb permite darle etiqueta al menu en la interfaz del usuario
                        menuKey.SetValue("MUIVerb", "Mis Herramientas");

                        // SubCommands vacio indica a Windows que los comandos viven en la subllave shell
                        menuKey.SetValue("SubCommands", string.Empty);

                        menuKey.SetValue("Position", "Bottom");

                        // Configurar el icono para el menu principal
                        string mainIconPath = Path.Combine(toolsPath, "icons", "herramientas.ico");
                        menuKey.SetValue("Icon", mainIconPath);

                        // Crear la subllave shell directamente bajo el padre
                        using (RegistryKey subMenuKey = menuKey.CreateSubKey("shell"))
                        {
                            if (subMenuKey != null)
                            {
                                // 3. Crear iterativamente las subllaves para cada herramienta dentro de shell
                                int index = 0;
                                foreach (var herramienta in MisHerramientas)
                                {
                                    string toolKeyName = $"Tool{index}";
                                    using (RegistryKey toolKey = subMenuKey.CreateSubKey(toolKeyName))
                                    {
                                        if (toolKey != null)
                                        {
                                            string exePath = Path.Combine(toolsPath, herramienta.Value);

                                            // Asignar el nombre visible de la herramienta
                                            toolKey.SetValue("MUIVerb", herramienta.Key);

                                            // Extraer de forma nativa el icono del ejecutable
                                            toolKey.SetValue("Icon", $"\"{exePath}\"");

                                            // Se crea la subclave 'command' donde Windows buscara la ruta del ejecutable
                                            using (RegistryKey cmdKey = toolKey.CreateSubKey("command"))
                                            {
                                                cmdKey?.SetValue(string.Empty, $"\"{exePath}\"");
                                            }
                                        }
                                    }
                                    index++;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Un error aqui normalmente indica una alteracion en las politicas del Registro de la maquina
                Console.WriteLine("No fue posible registrar el menu contextual en Windows. Detalle tecnico: " + ex.Message);
            }
        }

        /// <summary>
        /// Borra jerarquicamente el arbol de registros creados por la instalacion. 
        /// Evita dejar entradas muertas (zombies) en el sistema. Al eliminar el nodo principal, Windows borra sus ramas interiores de forma recursiva.
        /// </summary>
        public static void UninstallContextMenu()
        {
            try
            {
                // Limpiar la raiz del explorador principal y todas sus subllaves (incluyendo la estructura shell recien introducida)
                using (RegistryKey? bgShell = Registry.CurrentUser.OpenSubKey(BackgroundShellPath, true))
                {
                    // El parametro false le avisa al metodo que si la llave ya no existe,
                    // simplemente retorne sin explotar con excepciones tontas
                    bgShell?.DeleteSubKeyTree("PanjoraMenu", false);
                }
            }
            catch (Exception ex)
            {
                // Si llegamos aqui, algo extremo como bloqueos temporales de claves en uso paso
                Console.WriteLine("No fue posible retirar las entradas del menu contextual del Registro. Detalle tecnico: " + ex.Message);
            }
        }
    }
}
