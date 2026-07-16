using Microsoft.Extensions.DependencyInjection;

namespace Grid6931969
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new EjemploGrid());
        }
    }
}