using Xunit;

namespace Yordi.Controls.Tests
{
    public class PosicaoTests
    {
        private static XYHLRepository Repo => XYHLRepository.Instancia();
        private static string Nome(string prefixo) => prefixo + Guid.NewGuid().ToString("N");

        [Fact]
        public void Salvar_cria_a_pasta_que_nao_existe()
        {
            string arquivo = Repo.Local!;
            string pasta = Path.GetDirectoryName(arquivo)!;
            if (Directory.Exists(pasta)) Directory.Delete(pasta, true);
            string nome = Nome("pasta");

            Assert.True(Repo.Salvar(new XYHL { Nome = nome, Form = "tela" }));
            Assert.Contains(nome, File.ReadAllText(arquivo));
        }

        [Fact]
        public void Posicao_salva_em_tela_maior_e_reduzida_na_proporcao() => Tela.Executa(() =>
        {
            var monitor = Screen.PrimaryScreen!.Bounds;
            string nome = Nome("maior");
            Repo.Salvar(new XYHL
            {
                Nome = nome, Form = "tela", X = 400, Y = 200, L = 200, H = 100,
                ReferenceWidth = monitor.Width * 2, ReferenceHeight = monitor.Height * 2
            });
            using var tela = Tela.Nova("tela");
            var controle = new ControlXYHL { Name = nome, HabilitaDimensionar = true, Size = new Size(10, 10) };
            tela.Controls.Add(controle);
            tela.Show();
            Tela.EscondeEMostra(controle);

            Assert.Equal(new Rectangle(200, 100, 100, 50), controle.Bounds);
        });

        [Fact]
        public void Posicao_salva_volta_igual_em_qualquer_monitor() => Tela.Executa(() =>
        {
            foreach (var monitor in Screen.AllScreens)
            {
                var posicao = new Rectangle(300, 200, 200, 100);
                string nome = Nome("igual");
                using (var tela = Tela.Nova("tela", monitor))
                {
                    var controle = new ControlXYHL { Name = nome };
                    tela.Controls.Add(controle);
                    tela.Show();
                    controle.Bounds = posicao;
                    controle.SaveXYHL();
                    Tela.Espera(() => Repo.XYHL(nome, "tela") != null);
                }
                using (var tela = Tela.Nova("tela", monitor))
                {
                    var controle = new ControlXYHL { Name = nome, HabilitaDimensionar = true, Size = new Size(10, 10) };
                    tela.Controls.Add(controle);
                    tela.Show();
                    Tela.EscondeEMostra(controle);
                    Assert.Equal(posicao, controle.Bounds);
                }
            }
        });

        [Fact]
        public void Sem_posicao_salva_adapta_o_desenho_a_tela_uma_vez_so() => Tela.Executa(() =>
        {
            // Num monitor de 1920x1080 a proporção é 1 e o controle nunca sai do lugar.
            foreach (var monitor in Screen.AllScreens)
                foreach (var controle in new Control[] { new ControlXYHL(), new UserControlXYHL { HabilitaArrastar = true } })
                {
                    using var tela = Tela.Nova("tela", monitor);
                    controle.Name = Nome("nunca");
                    controle.Bounds = new Rectangle(300, 200, 200, 100);
                    tela.Controls.Add(controle);
                    tela.Show();
                    Tela.EscondeEMostra(controle, 5);

                    int x = (int)Math.Round(300m * monitor.Bounds.Width / 1920);
                    int y = (int)Math.Round(200m * monitor.Bounds.Height / 1080);
                    Assert.Equal(new Point(x, y), controle.Location);
                }
        });

        [Fact]
        public void Posicao_definida_pelo_programa_depois_de_adaptar_e_respeitada() => Tela.Executa(() =>
        {
            foreach (var monitor in Screen.AllScreens)
            {
                using var tela = Tela.Nova("tela", monitor);
                var controle = new ControlXYHL { Name = Nome("programa"), Bounds = new Rectangle(300, 200, 200, 100) };
                tela.Controls.Add(controle);
                tela.Show();
                controle.Location = new Point(77, 55);
                Tela.EscondeEMostra(controle);
                Assert.Equal(new Point(77, 55), controle.Location);
            }
        });

        [Fact]
        public void Referencia_de_controle_nunca_salvo_continua_full_hd() => Tela.Executa(() =>
        {
            // O TopconBATCH Desktop usa essa largura para calcular o tamanho das fontes.
            using var controle = new ControlXYHL();
            var p = ControlExtensions.XYHLNew(controle);
            Assert.Equal((1920, 1080), (p.ReferenceWidth, p.ReferenceHeight));
        });

        [Fact]
        public void Salvar_varios_controles_em_sequencia_grava_todos() => Tela.Executa(() =>
        {
            using var tela = Tela.Nova("lote");
            var controles = Enumerable.Range(0, 20)
                .Select(i => new ControlXYHL { Name = Nome("lote"), Bounds = new Rectangle(10 + i, 10, 20, 20) }).ToList();
            controles.ForEach(tela.Controls.Add);
            tela.Show();
            controles.ForEach(c => c.SaveXYHL());
            bool Salvo(Control c) => Repo.XYHL(c.Name, "lote") != null;
            Tela.Espera(() => controles.All(Salvo));
            Assert.Equal(20, controles.Count(Salvo));
        });

        [Fact]
        public void XYHLChanged_chega_na_thread_da_tela() => Tela.Executa(() =>
        {
            using var tela = Tela.Nova("tela");
            var controle = new ControlXYHL { Name = Nome("evento") };
            tela.Controls.Add(controle);
            tela.Show();
            int thread = 0;
            controle.XYHLChanged += p => { thread = Environment.CurrentManagedThreadId; return Task.CompletedTask; };
            controle.SaveXYHL();
            Tela.Espera(() => thread != 0);
            Assert.Equal(Environment.CurrentManagedThreadId, thread);
        });

        [Fact]
        public void Iguais_tem_o_mesmo_hash()
        {
            var a = new XYHL { Nome = "a", Form = "f" };
            Thread.Sleep(20);
            var b = new XYHL { Nome = "a", Form = "f" };
            Assert.Equal(a, b);
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void Arrastar_parte_do_ponto_clicado() => Tela.Executa(() =>
        {
            using var tela = Tela.Nova("tela");
            var controle = new ControlXYHL { Name = Nome("arrasta"), HabilitaArrastar = true };
            tela.Controls.Add(controle);
            tela.Show();
            controle.Bounds = new Rectangle(100, 100, 120, 60);
            controle.Moving = true;
            Tela.Chama(controle, "OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, 50, 20, 0));
            controle.Capture = true;
            Tela.Chama(controle, "OnMouseMove", new MouseEventArgs(MouseButtons.Left, 0, 53, 24, 0));
            Assert.Equal(new Point(103, 104), controle.Location);
        });
    }
}
