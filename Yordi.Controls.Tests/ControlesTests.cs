using System.Runtime.CompilerServices;
using Xunit;

namespace Yordi.Controls.Tests
{
    public class ControlesTests
    {
        [Fact]
        public void EmUso_falso_com_o_pai_escondido_continua_escondido() => Tela.Executa(() =>
        {
            using var tela = Tela.Nova("tela");
            var painel = new Panel { Dock = DockStyle.Fill };
            var controle = new UserControlXYHL { Name = "emUso" };
            painel.Controls.Add(controle);
            tela.Controls.Add(painel);
            tela.Show();

            painel.Visible = false;
            controle.EmUso = false;
            painel.Visible = true;
            Assert.False(controle.Visible);

            painel.Visible = false;
            controle.EmUso = true;
            painel.Visible = true;
            Assert.True(controle.Visible);
        });

        [Fact]
        public void Excecoes_valem_dentro_de_paineis_internos() => Tela.Executa(() =>
        {
            using var tela = Tela.Nova("tela");
            var externo = new Panel { Name = "externo" };
            var interno = new Panel { Name = "interno" };
            var fica = new TextBox { Name = "fica", Text = "x" };
            var muda = new TextBox { Name = "muda", Text = "x" };
            interno.Controls.AddRange(new Control[] { fica, muda });
            externo.Controls.Add(interno);
            tela.Controls.Add(externo);
            tela.Show();

            LimpaCampos.Limpa(externo, fica);
            HabilitaCampos.Habilita(externo, false, null, fica);

            Assert.Equal(("x", false), (fica.Text, fica.ReadOnly));
            Assert.Equal(("", true), (muda.Text, muda.ReadOnly));
        });

        [Fact]
        public void Homonimo_em_painel_interno_nao_vira_excecao() => Tela.Executa(() =>
        {
            using var tela = Tela.Nova("tela");
            var interno = new Panel { Name = "interno" };
            var excecao = new TextBox { Name = "campo", Text = "x" };
            var homonimo = new TextBox { Name = "campo", Text = "x" };
            interno.Controls.Add(homonimo);
            tela.Controls.AddRange(new Control[] { excecao, interno });
            tela.Show();
            LimpaCampos.Limpa(tela, excecao);
            Assert.Equal(("x", ""), (excecao.Text, homonimo.Text));
        });

        [Fact]
        public void Menu_do_programador_nao_e_removido() => Tela.Executa(() =>
        {
            using var tela = Tela.Nova("tela");
            var menu = new ContextMenuStrip();
            var controle = new UserControlXYHL { Name = "menu", ContextMenuStrip = menu };
            tela.Controls.Add(controle);
            tela.Show();
            Tela.EscondeEMostra(controle);
            Assert.Same(menu, controle.ContextMenuStrip);

            controle.HabilitaArrastar = true;
            Assert.Contains(controle.meMove, menu.Items.Cast<ToolStripItem>());
            controle.HabilitaArrastar = false;
            Assert.Same(menu, controle.ContextMenuStrip);
            Assert.Empty(menu.Items);
        });

        [Fact]
        public void Menu_de_mover_e_dimensionar_e_reaproveitado() => Tela.Executa(() =>
        {
            using var tela = Tela.Nova("tela");
            var controle = new UserControlXYHL { Name = "reaproveita", HabilitaArrastar = true, HabilitaDimensionar = true };
            tela.Controls.Add(controle);
            tela.Show();
            Tela.EscondeEMostra(controle, 5);
            for (int i = 0; i < 5; i++)
            {
                controle.HabilitaArrastar = controle.HabilitaDimensionar = false;
                Assert.Null(controle.ContextMenuStrip);
                controle.HabilitaArrastar = controle.HabilitaDimensionar = true;
            }
            Assert.Single(controle.Components!.Components.OfType<ContextMenuStrip>());
            Assert.Equal(2, controle.ContextMenuStrip!.Items.Count);
            Assert.False(controle.meDimensionar!.IsDisposed);
            Assert.False(controle.meMove!.IsDisposed);

            controle.meDimensionar.PerformClick();
            Assert.True(controle.Resizing && controle.meDimensionar.Checked);
        });

        [Fact]
        public void Linha_animada_continua_ligada_ao_repetir_Animate() => Tela.Executa(() =>
        {
            using var tela = Tela.Nova("tela");
            var linha = new LineControl
            {
                Size = new Size(200, 10), LineColor = Color.Red, AnimationType = AnimationType.Blink, AnimationInterval = 20
            };
            tela.Controls.Add(linha);
            tela.Show();
            bool Pintada() { using var b = Tela.Desenho(linha); return b.GetPixel(100, 5).ToArgb() == Color.Red.ToArgb(); }

            linha.Animate = true;
            linha.Animate = true;
            Assert.True(Pintada());
            bool apagou = false, acendeu = false;
            Tela.Espera(() => apagou = !Pintada(), 1000);
            Tela.Espera(() => acendeu = Pintada(), 1000);
            Assert.True(apagou && acendeu);

            Tela.Espera(() => !Pintada(), 1000);
            linha.Animate = false;
            Assert.True(Pintada());
        });

        [Theory]
        [InlineData(typeof(LineControl))]
        [InlineData(typeof(YProgressBar))]
        [InlineData(typeof(YRoundProgressBar))]
        public void Controle_animado_descartado_sai_da_memoria(Type tipo) => Tela.Executa(() =>
            Assert.Equal(0, Tela.Vivos(CriaEDescarta(tipo))));

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static List<WeakReference> CriaEDescarta(Type tipo)
        {
            var vivos = new List<WeakReference>();
            for (int i = 0; i < 20; i++)
            {
                using var controle = (Control)Activator.CreateInstance(tipo)!;
                if (controle is LineControl linha) linha.Animate = true;
                if (controle is YProgressBar barra) barra.Infinite = true;
                if (controle is YRoundProgressBar circulo) circulo.Infinite = true;
                vivos.Add(new WeakReference(controle));
            }
            return vivos;
        }

        [Fact]
        public void Tooltip_nao_prende_a_tela_fechada() => Tela.Executa(() =>
            Assert.Equal(0, Tela.Vivos(AbreEFechaComTooltip())));

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static List<WeakReference> AbreEFechaComTooltip()
        {
            var vivos = new List<WeakReference>();
            for (int i = 0; i < 20; i++)
            {
                using var tela = Tela.Nova("tooltip");
                var botao = new Button();
                tela.Controls.Add(botao);
                tela.Show();
                new YTooltip().SetToolTip(botao, "texto");
                vivos.Add(new WeakReference(tela));
            }
            return vivos;
        }

        [Fact]
        public void Tooltip_acompanha_o_tema() => Tela.Executa(() =>
        {
            var cor = CurrentTooltipTheme.BackColor;
            try
            {
                using var tooltip = new YTooltip();
                CurrentTooltipTheme.BackColor = Color.FromArgb(1, 2, 3);
                Assert.Equal(Color.FromArgb(1, 2, 3), tooltip.BackColor);
            }
            finally { CurrentTooltipTheme.BackColor = cor; }
        });

        [Fact]
        public void Borda_e_pintada_so_com_cor_e_largura() => Tela.Executa(() =>
        {
            using var tela = Tela.Nova("tela");
            var controle = new UserControlXYHL { Name = "borda", Size = new Size(100, 60), BorderWidth = 4 };
            tela.Controls.Add(controle);
            tela.Show();
            static bool Vermelho(Color c) => c.R > 200 && c.G < 60 && c.B < 60;

            using (var semCor = Tela.Desenho(controle)) Assert.Equal(0, Tela.Conta(semCor, Vermelho));
            controle.BorderColor = Color.Red;
            controle.BackgroundColor = Color.Blue;
            using (var comCor = Tela.Desenho(controle))
            {
                Assert.True(Vermelho(comCor.GetPixel(1, 30)) && Vermelho(comCor.GetPixel(50, 58)));
                Assert.False(Vermelho(comCor.GetPixel(50, 30)));
            }
            controle.BorderWidth = 0;
            using (var semLargura = Tela.Desenho(controle)) Assert.Equal(0, Tela.Conta(semLargura, Vermelho));
        });

        [Fact]
        public void Paint_e_disparado_uma_vez_por_desenho() => Tela.Executa(() =>
        {
            using var tela = Tela.Nova("tela");
            var controle = new UserControlXYHL { Name = "paint", Size = new Size(100, 60) };
            tela.Controls.Add(controle);
            tela.Show();
            int vezes = 0;
            controle.Paint += (s, e) => vezes++;
            Tela.Desenho(controle).Dispose();
            Assert.Equal(1, vezes);
        });

        [Fact]
        public void Cor_do_ponto_vale_quando_nao_ha_faixas() => Tela.Executa(() =>
        {
            using var tela = Tela.Nova("tela");
            var barra = new YProgressBar
            {
                Size = new Size(200, 30), ProgressPointType = ProgressPointType.Bar, ShowPercentage = false,
                ColorProgressPoint = Color.Blue, DefaultColorRanges = new(), Progress = 50
            };
            tela.Controls.Add(barra);
            tela.Show();
            using var bmp = Tela.Desenho(barra);
            Assert.Equal(Color.Blue.ToArgb(), bmp.GetPixel(50, 15).ToArgb());
        });
    }
}
