
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using Font = Microsoft.Maui.Font;
using Diamond.Pages;
using Diamond.Services;
using Microsoft.Maui.ApplicationModel;

namespace Diamond
{
    public partial class AppShell : Shell
    {
        private static bool _rutasRegistradas;

        private bool _cerrandoSesion;

        public AppShell()
        {
            InitializeComponent();

            RegistrarRutas();

            SesionService.SesionFinalizada += AlFinalizarSesion;
        }

        private static void RegistrarRutas()
        {
            if (_rutasRegistradas)
                return;

            // Productos
            Routing.RegisterRoute(
                nameof(ProductosPage),
                typeof(ProductosPage));

            Routing.RegisterRoute(
                nameof(RegistrarProductoPage),
                typeof(RegistrarProductoPage));

            // Inventario
            Routing.RegisterRoute(
                nameof(InventarioPage),
                typeof(InventarioPage));

            Routing.RegisterRoute(
                nameof(RegistrarInsumoPage),
                typeof(RegistrarInsumoPage));

            // Pedidos
            Routing.RegisterRoute(
                nameof(PedidosPage),
                typeof(PedidosPage));

            // Cocina
            Routing.RegisterRoute(
                nameof(CocinaPage),
                typeof(CocinaPage));

            // Ventas
            Routing.RegisterRoute(
                nameof(VentasPage),
                typeof(VentasPage));

            // Administración de usuarios
            Routing.RegisterRoute(
                nameof(UsuariosPage),
                typeof(UsuariosPage));

            Routing.RegisterRoute(
                nameof(RegistrarUsuarioPage),
                typeof(RegistrarUsuarioPage));

            Routing.RegisterRoute(
                nameof(RestablecerContrasenaPage),
                typeof(RestablecerContrasenaPage));

            // Reportes avanzados
            Routing.RegisterRoute(
                nameof(ReportesPage),
                typeof(ReportesPage));

            _rutasRegistradas = true;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (!SesionService.SesionActiva)
            {
                SesionService.CerrarSesion();
            }
        }

        protected override void OnNavigating(
            ShellNavigatingEventArgs args)
        {
            base.OnNavigating(args);

            if (!SesionService.SesionActiva)
            {
                if (args.CanCancel)
                {
                    args.Cancel();
                }

                SesionService.CerrarSesion();
            }
        }

        private void AlFinalizarSesion()
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                if (_cerrandoSesion)
                    return;

                if (SesionService.SesionActiva)
                    return;

                _cerrandoSesion = true;

                SesionService.SesionFinalizada -=
                    AlFinalizarSesion;

                var ventana = Window;

                if (ventana != null &&
                    ReferenceEquals(ventana.Page, this))
                {
                    ventana.Page = new LoginPage();
                }
            });
        }

        public static async Task DisplaySnackbarAsync(
            string message)
        {
            using var cancellationTokenSource =
                new CancellationTokenSource();

            var snackbarOptions = new SnackbarOptions
            {
                BackgroundColor = Color.FromArgb("#FF3300"),
                TextColor = Colors.White,
                ActionButtonTextColor = Colors.Yellow,
                CornerRadius = new CornerRadius(0),
                Font = Font.SystemFontOfSize(18),
                ActionButtonFont = Font.SystemFontOfSize(14)
            };

            var snackbar = Snackbar.Make(
                message,
                visualOptions: snackbarOptions);

            await snackbar.Show(
                cancellationTokenSource.Token);
        }

        public static async Task DisplayToastAsync(
            string message)
        {
            if (OperatingSystem.IsWindows())
                return;

            var toast = Toast.Make(
                message,
                textSize: 18);

            using var cts =
                new CancellationTokenSource(
                    TimeSpan.FromSeconds(5));

            await toast.Show(cts.Token);
        }

        private void SfSegmentedControl_SelectionChanged(
            object? sender,
            Syncfusion.Maui.Toolkit.SegmentedControl
                .SelectionChangedEventArgs e)
        {
            Application.Current!.UserAppTheme =
                e.NewIndex == 0
                    ? AppTheme.Light
                    : AppTheme.Dark;
        }
    }
}
