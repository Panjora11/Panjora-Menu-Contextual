using System;
using System.IO;

namespace PanjoraMenuContextual.Core
{
    /// <summary>
    /// Centraliza las rutas de instalacion fisica usadas por el instalador.
    /// </summary>
    public static class InstallPaths
    {
        public const string ProductFolderName = "Panjora Menu Contextual";

        /// <summary>
        /// Retorna la ruta raiz de instalacion en Program Files.
        /// </summary>
        public static string RootFolder => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            ProductFolderName);

        /// <summary>
        /// Retorna la ruta donde se extraen las herramientas.
        /// </summary>
        public static string ToolsFolder => Path.Combine(RootFolder, "tools");
    }
}