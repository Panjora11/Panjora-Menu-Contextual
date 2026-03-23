using System;
using System.Runtime.InteropServices;

namespace PanjoraMenuContextual.Core
{
    /// <summary>
    /// Gestiona las operaciones a nivel de sistema para la aplicacion.
    /// </summary>
    public static class SystemManager
    {
        [DllImport("shell32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern void SHChangeNotify(uint wEventId, uint uFlags, IntPtr dwItem1, IntPtr dwItem2);

        /// <summary>
        /// Notifica al sistema operativo que una asociacion ha cambiado para forzar un refresco
        /// silencioso de la cache de iconos y entradas en el explorador.
        /// </summary>
        public static void RefreshCache()
        {
            try
            {
                // 0x08000000 representa SHCNE_ASSOCCHANGED
                SHChangeNotify(0x08000000, 0x0000, IntPtr.Zero, IntPtr.Zero);
            }
            catch (Exception ex)
            {
                Console.WriteLine("No se pudo refrescar la cache: " + ex.Message);
        }
    }
}}
