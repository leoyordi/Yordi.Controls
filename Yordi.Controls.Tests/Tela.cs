using System.Reflection;
using System.Runtime.ExceptionServices;
using Xunit;

// Os controles dividem o mesmo ControlesXYHL.json e o mesmo tema: um teste por vez.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace Yordi.Controls.Tests
{
    /// <summary>
    /// Executa cada teste numa thread STA, como a de uma tela do Windows Forms.
    /// </summary>
    internal static class Tela
    {
        public static void Executa(Action teste)
        {
            Exception? erro = null;
            var thread = new Thread(() =>
            {
                try { teste(); }
                catch (Exception e) { erro = e; }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();
            if (erro != null) ExceptionDispatchInfo.Capture(erro).Throw();
        }

        /// <summary>Abre uma tela invisível no monitor indicado (ou no principal).</summary>
        public static Form Nova(string nome, Screen? monitor = null)
        {
            var area = (monitor ?? Screen.PrimaryScreen!).Bounds;
            return new Form
            {
                Name = nome,
                Opacity = 0,
                ShowInTaskbar = false,
                StartPosition = FormStartPosition.Manual,
                Bounds = new Rectangle(area.X + 10, area.Y + 10, 1000, 700)
            };
        }

        public static void Espera(Func<bool> condicao, int limite = 5000)
        {
            var inicio = Environment.TickCount64;
            while (!condicao() && Environment.TickCount64 - inicio < limite)
            {
                Application.DoEvents();
                Thread.Sleep(5);
            }
        }

        public static void EscondeEMostra(Control controle, int vezes = 3)
        {
            for (int i = 0; i < vezes; i++)
            {
                controle.Visible = false;
                controle.Visible = true;
            }
        }

        public static int Vivos(List<WeakReference> objetos)
        {
            for (int i = 0; i < 4; i++)
            {
                Application.DoEvents();
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
            return objetos.Count(o => o.IsAlive);
        }

        public static object? Chama(object alvo, string metodo, params object?[] args)
        {
            for (var tipo = alvo.GetType(); tipo != null; tipo = tipo.BaseType)
            {
                var m = tipo.GetMethod(metodo, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly);
                if (m != null) return m.Invoke(alvo, args);
            }
            throw new MissingMethodException(alvo.GetType().Name, metodo);
        }

        public static Bitmap Desenho(Control controle)
        {
            var bmp = new Bitmap(controle.Width, controle.Height);
            controle.DrawToBitmap(bmp, new Rectangle(Point.Empty, controle.Size));
            return bmp;
        }

        public static int Conta(Bitmap bmp, Func<Color, bool> filtro)
        {
            int total = 0;
            for (int x = 0; x < bmp.Width; x++)
                for (int y = 0; y < bmp.Height; y++)
                    if (filtro(bmp.GetPixel(x, y))) total++;
            return total;
        }
    }
}
