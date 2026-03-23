using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

namespace PanjoraMenuContextual.Core
{
    /// <summary>
    /// Gestiona la extraccion y decodificacion de los recursos binarios empaquetados en la aplicacion.
    /// Esta clase extrae el archivo zip ofuscado, lo decodifica en memoria y lo descomprime en el sistema del usuario.
    /// </summary>
    public static class VaultManager
    {
        // Clave XOR usada para la decodificacion. Debe coincidir con la usada por el script de empaquetado.
        private const byte XorKey = 0x5A;

        private static readonly Regex MultipartSuffixPattern = new Regex(@"\.tools\.bin\.(\d+)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        /// <summary>
        /// Extrae el archivo binario incrustado, aplica la decodificacion XOR para restaurarlo a ZIP
        /// y archiva su contenido en el directorio C:\Program Files\Panjora Menu Contextual\tools.
        /// </summary>
        /// <returns>Retorna true si la extraccion y decodificacion fueron exitosas; de lo contrario, retorna false.</returns>
        public static bool ExtractTools()
        {
            try
            {
                // 1. Definir y asegurar la ruta destino
                string destinationFolder = InstallPaths.ToolsFolder;

                if (!Directory.Exists(destinationFolder))
                {
                    Directory.CreateDirectory(destinationFolder);
                }

                // 2. Leer y unir recursos incrustados desde el ensamblado
                Assembly assembly = Assembly.GetExecutingAssembly();
                string[] allResourceNames = assembly.GetManifestResourceNames();
                string[] partResourceNames = allResourceNames
                    .Where(IsMultipartResource)
                    .OrderBy(GetPartNumber)
                    .ToArray();

                using MemoryStream encryptedCollector = new MemoryStream();

                if (partResourceNames.Length > 0)
                {
                    foreach (string partResourceName in partResourceNames)
                    {
                        using Stream? partStream = assembly.GetManifestResourceStream(partResourceName);
                        if (partStream == null)
                        {
                            return false;
                        }

                        partStream.CopyTo(encryptedCollector);
                    }
                }
                else
                {
                    // Compatibilidad con formato antiguo de un solo archivo.
                    string? singleResourceName = allResourceNames.FirstOrDefault(IsSingleResource);
                    using Stream? singleResourceStream = singleResourceName == null
                        ? null
                        : assembly.GetManifestResourceStream(singleResourceName);
                    if (singleResourceStream == null)
                    {
                        // Si el recurso no se encuentra, es posible que no se haya incrustado correctamente en el .csproj.
                        return false;
                    }

                    singleResourceStream.CopyTo(encryptedCollector);
                }

                // Convertir el stream unificado a un arreglo de bytes para procesarlo
                byte[] encryptedBytes = encryptedCollector.ToArray();

                // 3. Aplicar la decodificacion XOR byte a byte en memoria
                for (int i = 0; i < encryptedBytes.Length; i++)
                {
                    encryptedBytes[i] = (byte)(encryptedBytes[i] ^ XorKey);
                }

                // 4. Cargar los bytes ya decodificados en un MemoryStream para poder descomprimirlos
                using (MemoryStream decryptedStream = new MemoryStream(encryptedBytes))
                {
                    // 5. Utilizar ZipArchive para leer el MemoryStream directamente y extraer al sistema de forma limpia
                    using (ZipArchive archive = new ZipArchive(decryptedStream, ZipArchiveMode.Read))
                    {
                        foreach (ZipArchiveEntry entry in archive.Entries)
                        {
                            // Ignorar entradas de directorios puros
                            if (string.IsNullOrEmpty(entry.Name))
                            {
                                continue;
                            }

                            string destinationPath = Path.Combine(destinationFolder, entry.FullName);
                            string? destinationDir = Path.GetDirectoryName(destinationPath);

                            if (string.IsNullOrWhiteSpace(destinationDir))
                            {
                                continue;
                            }

                            // Asegurar que exista el subdirectorio para el archivo dentro del zip, en caso de estructuras anidadas
                            if (!Directory.Exists(destinationDir))
                            {
                                Directory.CreateDirectory(destinationDir);
                            }

                            // Extraer el archivo, sobreescribiendo si ya existe de una instalacion previa
                            entry.ExtractToFile(destinationPath, true);
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                // Se captura cualquier excepcion de lectura, escritura o descompresion
                // Aqui se podria implementar logging avanzado si se desea en el futuro
                Console.WriteLine("No fue posible extraer las herramientas internas. Detalle tecnico: " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Elimina completamente la carpeta de instalacion y todos sus contenidos.
        /// </summary>
        public static void DeleteTools()
        {
            try
            {
                string destinationFolder = InstallPaths.RootFolder;

                if (Directory.Exists(destinationFolder))
                {
                    // El parametro true asegura que se eliminen subcarpetas y archivos contenidos
                    Directory.Delete(destinationFolder, true);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("No fue posible eliminar la carpeta de instalacion. Detalle tecnico: " + ex.Message);
            }
        }

        /// <summary>
        /// Obtiene el numero de parte desde un nombre de recurso tipo tools.bin.001.
        /// Si no se puede parsear, retorna int.MaxValue para enviar al final.
        /// </summary>
        private static int GetPartNumber(string resourceName)
        {
            Match match = MultipartSuffixPattern.Match(resourceName);
            if (!match.Success)
            {
                return int.MaxValue;
            }

            string suffix = match.Groups[1].Value;
            return int.TryParse(suffix, out int partNumber) ? partNumber : int.MaxValue;
        }

        private static bool IsMultipartResource(string resourceName)
        {
            return MultipartSuffixPattern.IsMatch(resourceName);
        }

        private static bool IsSingleResource(string resourceName)
        {
            return resourceName.EndsWith(".tools.bin", StringComparison.OrdinalIgnoreCase);
        }
    }
}
