## Thanks to the following authors for their work:
 ### GraphicsExtension - [Extended Graphics]
 * Author name:           Arun Reginald Zaheeruddin
 * Current version:       1.0.0.4 (12b)
 * Release documentation: http://www.codeproject.com
 * License information:   Microsoft Public License (Ms-PL) [http://www.opensource.org/licenses/ms-pl.html]
 * Link:				  https://www.codeproject.com/Articles/38436/Extended-Graphics-Rounded-rectangles-Font-metrics


 ### RJ Code Advance - [RJ Code Advance]
 * Author name:          RJ Code Advance                    
 * Oficial site:         https://rjcodeadvance.com
 * Link:                 https://rjcodeadvance.com/cuadro-de-mensaje-personalizado-c-winforms/  
 * Github:               https://github.com/RJCodeAdvance/CustomMessageBox/tree/main
 * License:              Unlicense (https://unlicense.org)


# Yordi.Controls - [Yordi]
 * License:              MIT, except for GraphicsExtension (Ms-PL)
 * Frameworks:           .NET 8 and .NET 10 (Windows)
 * Author name:          Leopoldo Yordi
 * Github:               https://github.com/leoyordi/Yordi.Controls


## O que há?
	* Ferramentas para lidar com controles do Windows Forms.
	* Controle base (ControlXYHL) para lidar com arrasto e dimensionamento em tempo de execução. A escolha do que fazer está no menu de contexto.
	* Controle de usuário (UserControlXYHL) com os mesmos recursos de ControlXYHL, lida com arrasto e dimensionamento.
	* Limpeza ou reset de controles, passando por lista ou ControlCollection (Panel, Form, ...).
	* Habilita ou desabilita controles, passando por lista ou ControlCollection (Panel, Form, ...).
	* Tooltip personalizado, usando o tema passado para CurrentTooltipTheme.
	* Linha horizontal ou vertical, com animação de blink, gradient e circle.
	* DataGridViewProgressbarColumn - coluna de progress bar para DataGridView, com range de cores a ser definida pelo programador.
	* Modo "em andamento" (`InProgress`) em `YProgressBar` e `DataGridViewProgressCell`: enquanto a operação está em curso a barra é pintada com uma cor chapada (`InProgressColor`, default laranja) e, ao concluir, passa a avaliar o valor pelos `ColorRanges`.


## Exemplo de uso
```csharp
    using Yordi.Controls;
        private void LoadDataGridViewProgressColumn()
        {
            var cores = new List<ProgressBarColorRange>()
                        {
                            new ProgressBarColorRange { Min = 0, Max = 90, Color = Color.Red },
                            new ProgressBarColorRange { Min = 90, Max = 97, Color = Color.Yellow },
                            new ProgressBarColorRange { Min = 97.1f, Max = 103, Color = Color.Green },
                            new ProgressBarColorRange { Min = 103.1f, Max = 110, Color = Color.Yellow },
                            new ProgressBarColorRange { Min = 103.1f, Max = int.MaxValue, Color = Color.Red }
                        };
            DataGridViewProgressColumn column = new DataGridViewProgressColumn(){ ColorRanges = cores, DecrementViewerValue = false };

            dgv.ColumnCount = 2;
            dgv.Columns[0].Name = "Material";
            dgv.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgv.Columns[1].Name = "Producao";
            dgv.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgv.Columns.Add(column);
            dgv.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            column.HeaderText = "Desvio";


            object[] row1 = new object[] { "G1", "1234", 89 };
            object[] row2 = new object[] { "G2", "1234", 92 };
            object[] row3 = new object[] { "C", "1234", 102 };
            object[] row4 = new object[] { "A", "1234", 107 };
            object[] row5 = new object[] { "A", "1234", 112 };
            object[] rows = new object[] { row1, row2, row3, row4, row5 };

            foreach (object[] row in rows)
            {
                dgv.Rows.Add(row);
            }
        }

        private void chkDGVDecrement_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.Cells[row.Cells.Count -1] is DataGridViewProgressCell cell)
                    cell.DecrementViewerValue = chkDGVDecrement.Checked;
            }
            dgv.Refresh();
        }

```


## Posição salva dos controles
O que o usuário arrasta ou dimensiona é gravado em `ControlesXYHL.json`, na pasta de configurações, junto com o
tamanho da tela em que foi feito. Ao ler:
* na mesma resolução, o controle volta exatamente para onde estava;
* em outra resolução, a posição acompanha a proporção entre as duas telas;
* sem posição salva, a posição do desenho (feito em 1920x1080) é adaptada à tela uma única vez.

A busca é pelo nome do controle. Se houver só um registro com aquele nome, ele vale mesmo que tenha sido gravado em
outra tela; por isso, evite repetir em telas diferentes o nome de controles que podem ser movidos.

## Cor da barra de progresso
Em `YProgressBar`, a cor vem, nesta ordem, de: `InProgressColor` (se `InProgress`), `ColorRanges`,
`DefaultColorRanges` e, fora de todas as faixas, `ColorProgressPoint`. Como `DefaultColorRanges` já vem preenchido,
para usar sempre `ColorProgressPoint` deixe-o vazio: `pb.DefaultColorRanges = new();`

### Version History
* 1.2.0 - Correções, sem mudança na forma de usar. Compila também para .NET 10.
    * **Posição em telas que não têm 1920 de largura:** a posição salva voltava reduzida, e o controle sem posição salva
    andava a cada vez que era escondido e mostrado. Quem compensou o erro arrastando controles precisará ajustá-los uma vez.
    * Gravações seguidas de posição não se perdem mais, e `XYHLChanged` chega na thread da tela.
    * `EmUso = false` com o controle pai escondido passa a valer quando o pai é mostrado.
    * `LimpaCampos` e `HabilitaCampos` respeitam as exceções também dentro de painéis internos.
    * O menu de contexto do programador não é mais removido, e o de mover/dimensionar é reaproveitado.
    * `LineControl`: repetir `Animate = true` não desliga mais a animação, `AnimationInterval` vale a qualquer momento e `Blink` pisca.
    * `BorderColor` e `BorderWidth` de `UserControlXYHL` passam a desenhar a borda; `Paint` é disparado uma vez por desenho.
    * Arrastar um `ControlXYHL` com o mouse parte do ponto clicado, sem salto.
    * Controles animados descartados e telas que usaram `YTooltip` são liberados da memória.
    * `Yordi.Tools` limitada a 1.0.23 ou superior da série 1.x (a 2.0 é outra biblioteca).
* 1.1.9 - Modelo de cor por estado

```csharp
    // Uso típico: laranja enquanto carrega; cor de tolerância quando concluir.
    pb.InProgressColor = Color.Orange;
    pb.ColorRanges = coresDeTolerancia; // avaliados só quando InProgress == false
    pb.InProgress = estaCarregando;     // alterna entre laranja chapado e ranges
    pb.Progress = porcentagem;

    // Numa célula de grid (setado por linha junto dos ColorRanges):
    if (row.Cells[idx] is DataGridViewProgressCell cell)
    {
        cell.ColorRanges = coresDeTolerancia;
        cell.InProgress = item.Carregando;
    }
```
* 1.1.8 - Acréscimo de `ColorRanges` e `DefaultColorRanges` em `YProgressBar`, permitindo definir ranges de cores para a barra de progresso com base no valor atual do progresso. A cor do ponto de progresso (`ColorProgressPoint`) é automaticamente determinada pelo range correspondente ao valor atual, com fallback para a cor definida manualmente. Correção do z-order do texto: substituição de `TextRenderer.DrawText` (GDI) por `graphics.DrawString` (GDI+) para evitar interferência com o desenho da barra. Correção da cor de contraste do texto no modo `Gradient`: agora calcula o contraste sobre a cor central do gradiente. Correção da cor de contraste em `DrawTextForDashAndCircle`: usa a cor efetiva do range em vez de `colorProgressPoint`.
* 1.1.7 - Reescrita completa do `YTooltip`. Correção crítica para .NET 8: a propriedade `IsBalloon` é ocultada pois, quando `true`, suprime o evento `Draw` internamente mesmo com `OwnerDraw = true`. Adicionados P/Invoke (`WindowFromDC`, `SetWindowRgn`) para recortar nativamente os cantos arredondados da janela do tooltip. Desenho refeito com `GraphicsPath`, `SmoothingMode.AntiAlias`, `FillPath` e `DrawPath`. Adicionado método `DrawBalloon` com seta dinâmica centralizada no controle associado. Construtor padrão corrigido para usar `CurrentTooltipTheme` em vez de cores fixas. `HideTooltip` limpa `sender` e `controlPosition` para evitar estado obsoleto. `radius` aumentado de 5 para 10.
* 1.1.6.2 -
* 1.1.6.1 - Melhoramento do controle LineControl. Antialising foi retirado para evitar bordas falsas.
* 1.1.6 - Acréscimo da propriedade ```RectangleEdgeFilter BorderEdges``` na interface ```IControlXYHL```, que define quais bordas do controle serão filtradas para o efeito de borda arredondada.
    Propriedade já era implementada em ```ControlXYHL``` e ```UserControlXYHL```, mas não estava na interface.
    Correções na ordem de verificação de tipo de controle em ```LimpaCampos```, ```HabilitaCampos``` e ```AtualizaControlesIndexados```
* 1.1.5.3a5 - Ajustes na propriedade ```Padding``` de ```LineControl```, que não estava funcionando corretamente (Overflow Exception).
* 1.1.5 - Acréscimo da propriedade ```ColorTextByContrast``` em ```DataGridViewProgressbarColumn```, que define se o texto da barra de progresso deve ser colorido de acordo 
com o contraste do fundo ou se baseado na propriedade ```ForeColor```.
* 1.1.4 - Acréscimo de utilização da propriedade ```BorderRadius``` em ```YProgressBar```.
* 1.1.3 - Acréscimo de propriedade interna em ```YProgressBar``` para aceitar o valor real do progresso, e não apenas o limite de valor máximo. 
    Isso permite que o controle seja usado como um indicador de progresso, e não apenas como uma barra de progresso.
    Além disso, foram adicionadas as propriedades públicas ```ShowText``` e ```ShowPercentage``` que definem o que deverá ser mostrado em ```YProgressBar```: texto ou valor real.
* 1.1.2 - Acréscimo de propriedade DecrementViewerValue para DataGridViewProgressbarColumn, que indica como será a visualização do valor na barra de progresso, 
    se por incremento ou por decremento (100 - valor).
* 1.1.1 - atualização da biblioteca Yordi.Tools para a versão 1.0.10. Mudança de Listagem de cores em DataGridViewProgressbarColumn, de estático e único para Default e individual por célula.
* 1.1.0 - acréscimo de DataGridViewProgressbarColumn.
* 1.0.4 - acréscimo de dois tipos de progress bar, 1 como barra e outro como círculo. 
Ambos com a propriedade Infinite, para os casos em que não se sabe o máximo. Roda como se fosse um gif.*
* 1.0.3 - atualização da biblioteca Yordi.Tools para a versão 1.0.9
** LineControl possui animação: blink, gradient e circle
** Problema conhecido: Tooltip não aceita BackColor e ForeColor