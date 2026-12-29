# Yordi.Controls

Controles e utilitários para Windows Forms, em .NET 8 e .NET 10:

| O que você precisa | Use |
|---|---|
| Deixar o usuário mover e dimensionar controles com o programa rodando | `UserControlXYHL`, `ControlXYHL` |
| Barra de progresso com cor por faixa de valor | `YProgressBar`, `YRoundProgressBar` |
| Barra de progresso dentro de uma grade | `DataGridViewProgressColumn` |
| Linha horizontal ou vertical, com animação | `LineControl` |
| Limpar ou bloquear os campos de uma tela | `LimpaCampos`, `HabilitaCampos` |
| Dica de tela com as cores do programa | `YTooltip` |
| Caixa de mensagem personalizada | `RJMessageBox` |

```
dotnet add package Yordi.Controls
```

Depende da `Yordi.Tools` 1.x. Não atualize a `Yordi.Tools` para a 2.0: é outra biblioteca, e as duas não funcionam juntas.

## Mover e dimensionar

```csharp
var caixa = new UserControlXYHL
{
    Name = "caixa1",            // a posição é salva por este nome
    HabilitaArrastar = true,
    HabilitaDimensionar = true,
    BorderColor = Color.Navy,
    BorderWidth = 2
};
Controls.Add(caixa);
```

Com o botão direito, o usuário escolhe **Mover** ou **Dimensionar** e usa o mouse ou as setas (10 pixels por toque; 3 com
Ctrl; 1 com Shift). Escolher a mesma opção de novo termina e salva; Esc cancela. O evento `XYHLChanged` traz a
posição final quando ele termina.

As posições ficam em `ControlesXYHL.json`, na pasta `Configs` do programa, com o tamanho da tela em que foram salvas.
A pasta é criada na primeira gravação; o programa precisa ter permissão para escrever ali. Para usar outro lugar, defina-o
antes de abrir a primeira tela:

```csharp
FileTools.ConfigFolder = @"C:\MeuPrograma\Configs";   // using Yordi.Tools
```

Ao ler:

* na mesma resolução, o controle volta para onde estava;
* em outra resolução, a posição acompanha a proporção entre as duas telas;
* sem posição salva, a posição do desenho (feito em 1920x1080) é adaptada à tela uma única vez.

A busca é pelo nome do controle. Se houver só um registro com aquele nome, ele vale mesmo que tenha sido salvo em outra
tela; por isso, evite repetir em telas diferentes o nome de controles que podem ser movidos.

## Barra de progresso

```csharp
var barra = new YProgressBar
{
    ProgressPointType = ProgressPointType.Bar,
    ColorTextByContrast = true,
    InProgressColor = Color.Orange,
    ColorRanges = new()
    {
        new() { Min = 0,   Max = 97,           Color = Color.Red },
        new() { Min = 97,  Max = 103,          Color = Color.Green },
        new() { Min = 103, Max = int.MaxValue, Color = Color.Red }
    }
};

barra.InProgress = true;    // laranja enquanto a operação não termina
barra.Progress = 60;

barra.InProgress = false;   // terminou: a cor passa a vir das faixas
barra.Progress = 101;
```

Numa faixa, `Min` faz parte e `Max` não. Comece cada uma onde a anterior termina, para não sobrar valor sem cor.

A cor vem, nesta ordem, de: `InProgressColor` (com `InProgress` ligado), `ColorRanges`, `DefaultColorRanges` e, fora de
todas as faixas, `ColorProgressPoint`. Como `DefaultColorRanges` já vem preenchido, quem quer uma cor só precisa esvaziá-lo:

```csharp
var simples = new YProgressBar { ColorProgressPoint = Color.SteelBlue, DefaultColorRanges = new() };
```

Quando não se sabe o total, `Infinite = true` anima a barra. `YRoundProgressBar` é a versão em círculo, sem faixas de cor.

## Barra de progresso na grade

```csharp
var desvio = new DataGridViewProgressColumn
{
    HeaderText = "Desvio",
    DefaultColorRanges = new()      // vale para a coluna inteira
    {
        new() { Min = 0,   Max = 97,           Color = Color.Red },
        new() { Min = 97,  Max = 103,          Color = Color.Green },
        new() { Min = 103, Max = int.MaxValue, Color = Color.Red }
    }
};
dgv.Columns.Add("material", "Material");
dgv.Columns.Add(desvio);
dgv.Rows.Add("Areia", 89);
dgv.Rows.Add("Brita", 101);

// Uma célula pode ter as próprias faixas e o próprio estado
if (dgv.Rows[0].Cells[1] is DataGridViewProgressCell celula)
    celula.InProgress = true;
```

`DecrementViewerValue = true` mostra quanto falta (100 menos o valor), sem mudar a barra.

## Linha animada

```csharp
var linha = new LineControl(LineOrientation.Horizontal)
{
    LineColor = Color.SteelBlue,
    AnimationType = AnimationType.Gradient,   // None, Blink, Gradient ou Circle
    AnimationInterval = 50,                   // milissegundos
    Animate = true
};
```

## Limpar e bloquear campos

```csharp
LimpaCampos.Limpa(pnlForm, txtCodigo);                        // limpa tudo, menos txtCodigo
HabilitaCampos.Habilita(pnlForm, false, null, btnFechar);     // bloqueia tudo, menos btnFechar
HabilitaCampos.Habilita(pnlForm, true, "edicao");             // libera só quem tem "edicao" na Tag
```

Os dois entram em painéis, grupos e divisores, e a tela já precisa ter sido aberta para `Limpa` funcionar. Ao bloquear,
`TextBox` fica com `ReadOnly` e `CheckBox` com `AutoCheck = false`; os outros ficam com `Enabled = false`. As abas de um
`TabControl` não são percorridas (passe cada `TabPage`), e `HabilitaCampos` não mexe em `DataGridView`.

## Dica de tela

```csharp
CurrentTooltipTheme.SetTheme(new TooltipTheme { BackColor = Color.Navy, ForeColor = Color.White });

var dica = new YTooltip();
dica.SetToolTip(btnFechar, "Fecha sem salvar");   // no Load da tela ou depois
```

Antes de a tela existir, `SetToolTip` não faz nada: chame no `Load` ou depois.

## Licença e créditos

MIT, exceto `GraphicsExtension`, que é Ms-PL. Obrigado aos autores dos códigos usados:

* **GraphicsExtension:** [Extended Graphics](https://www.codeproject.com/Articles/38436/Extended-Graphics-Rounded-rectangles-Font-metrics),
  de Arun Reginald Zaheeruddin, 1.0.0.4 (12b), [Ms-PL](http://www.opensource.org/licenses/ms-pl.html)
* **RJMessageBox:** [Custom MessageBox](https://github.com/RJCodeAdvance/CustomMessageBox/tree/main), de
  [RJ Code Advance](https://rjcodeadvance.com/cuadro-de-mensaje-personalizado-c-winforms/), [Unlicense](https://unlicense.org)
* **DataGridViewProgressColumn:** partiu de um [exemplo do Stack Overflow](https://stackoverflow.com/questions/4646920/populating-a-datagridview-with-text-and-progressbars)

## Histórico de versões
* 1.2.1 - A pasta `Configs` é criada quando não existe. Antes, a posição se perdia ao fechar o programa, sem aviso.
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
* 1.1.6.2 - Novo desenho do texto para `ColorTextByContrast`.
* 1.1.6.1 - Melhoramento do controle LineControl. Antialising foi retirado para evitar bordas falsas.
* 1.1.6 - Acréscimo da propriedade ```RectangleEdgeFilter BorderEdges``` na interface ```IControlXYHL```, que define quais bordas do controle serão filtradas para o efeito de borda arredondada.
    Propriedade já era implementada em ```ControlXYHL``` e ```UserControlXYHL```, mas não estava na interface.
    Correções na ordem de verificação de tipo de controle em ```LimpaCampos```, ```HabilitaCampos``` e ```AtualizaControlesIndexados```
* 1.1.5.3a5 - Ajustes na propriedade ```Padding``` de ```LineControl```, que não estava funcionando corretamente (Overflow Exception).
* 1.1.5 - Acréscimo da propriedade ```ColorTextByContrast``` em ```DataGridViewProgressColumn```, que define se o texto da barra de progresso deve ser colorido de acordo 
com o contraste do fundo ou se baseado na propriedade ```ForeColor```.
* 1.1.4 - Acréscimo de utilização da propriedade ```BorderRadius``` em ```YProgressBar```.
* 1.1.3 - Acréscimo de propriedade interna em ```YProgressBar``` para aceitar o valor real do progresso, e não apenas o limite de valor máximo. 
    Isso permite que o controle seja usado como um indicador de progresso, e não apenas como uma barra de progresso.
    Além disso, foram adicionadas as propriedades públicas ```ShowText``` e ```ShowPercentage``` que definem o que deverá ser mostrado em ```YProgressBar```: texto ou valor real.
* 1.1.2 - Acréscimo de propriedade DecrementViewerValue para DataGridViewProgressColumn, que indica como será a visualização do valor na barra de progresso, 
    se por incremento ou por decremento (100 - valor).
* 1.1.1 - atualização da biblioteca Yordi.Tools para a versão 1.0.10. Mudança de Listagem de cores em DataGridViewProgressColumn, de estático e único para Default e individual por célula.
* 1.1.0 - acréscimo de DataGridViewProgressColumn.
* 1.0.4 - acréscimo de dois tipos de progress bar, 1 como barra e outro como círculo. 
Ambos com a propriedade Infinite, para os casos em que não se sabe o máximo. Roda como se fosse um gif.
* 1.0.3 - atualização da biblioteca Yordi.Tools para a versão 1.0.9
    * `LineControl` possui animação: blink, gradient e circle
    * Problema conhecido: Tooltip não aceita BackColor e ForeColor (resolvido na 1.1.7)
