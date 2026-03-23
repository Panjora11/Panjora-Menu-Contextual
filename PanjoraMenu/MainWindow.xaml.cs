using System.Windows;
using System.Windows.Input;
using PanjoraMenuContextual.Core;

namespace PanjoraMenuContextual;

/// <summary>
/// Logica de interaccion para MainWindow.xaml.
/// Define el comportamiento de la interfaz grafica del instalador Sandboxed.
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Permite al usuario arrastrar la ventana manteniendo presionado el boton izquierdo del raton,
    /// dado que hemos eliminado los bordes nativos de Windows (WindowStyle="None").
    /// </summary>
    /// <param name="sender">Origen del evento.</param>
    /// <param name="e">Argumentos del evento de raton.</param>
    private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        // Solo arrastrar si el click izquierdo esta presionado activamente
        if (e.ButtonState == MouseButtonState.Pressed)
        {
            this.DragMove();
        }
    }

    /// <summary>
    /// Maneja el evento de click del boton de instalacion.
    /// Extrae las herramientas decodificando el Vault en memoria y despliega el menu de registro.
    /// </summary>
    /// <param name="sender">El boton que invoca el metodo.</param>
    /// <param name="e">Parametros de evento asociados al click.</param>
    private void BtnInstall_Click(object sender, RoutedEventArgs e)
    {
        // Intenta extraer y limpiar los archivos primero
        bool success = VaultManager.ExtractTools();

        if (success)
        {
            // Solo si la extraccion en el contenedor local sucede, se escriben las llaves de acceso en HKCU
            RegistryManager.InstallContextMenu();
            
            // Mensaje con ortografia limpia (unida a la regla de permitir acentos en strings UI)
            MessageBox.Show("Instalación completada exitosamente. Asegúrate de probarlo con Shift + Clic Derecho en el fondo de una carpeta.",
                            "Instalación",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);

            // Refrescar cache del explorador para que los iconos y cambios de registro se visualicen inmediatamente
            SystemManager.RefreshCache();
        }
        else
        {
            MessageBox.Show("Ha ocurrido un error al intentar extraer los paquetes internos. Verifica los permisos de usuario.", 
                            "Error de Instalación", 
                            MessageBoxButton.OK, 
                            MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Maneja el evento de click del boton de desinstalacion.
    /// Retira por completo la entrada encapsulada del menu del sistema para mantener cero interferencia.
    /// </summary>
    /// <param name="sender">El boton que invoca al metodo.</param>
    /// <param name="e">Parametros de evento asociados al click.</param>
    private void BtnUninstall_Click(object sender, RoutedEventArgs e)
    {
        RegistryManager.UninstallContextMenu();
        VaultManager.DeleteTools();

        MessageBox.Show("Desinstalación completada. El menú ha sido retirado de tu sistema.",
                        "Desinstalación",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

        // Refrescar cache del explorador para limpiar entradas visuales
        SystemManager.RefreshCache();
    }
    private void BtnClose_Click(object sender, RoutedEventArgs e)
    {
        this.Close();
    }
}
