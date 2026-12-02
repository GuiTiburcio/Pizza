using System.Globalization;
using System.Text;
using Pizza.Core.Conversions;
using Pizza.Core.Gesture;
using Pizza.Core.Notifications;
using Pizza.Core.Visual;
using static Pizza.App.Interop.GdiPlus;

namespace Pizza.App;

/// <summary>
/// Imagens do README desenhadas pelo próprio DiscRenderer, sobre um fundo sintético, sem janela e sem copiar a tela:
/// o fluxo completo e o menu nos dois temas, e os quadros da capa animada.
/// </summary>
internal static unsafe partial class DiscRenderer
{
    private const int FrameW = 560;
    private const int FrameH = 640;
    private const int CaptionH = 64;
    private const string SampleFile = "fachada.jpg";

    /// <summary>Uso: <c>dotnet run --project tools/Pizza.UiPreview -- --readme docs/3-design/imagens</c>.</summary>
    private static void Readme(string folder)
    {
        Directory.CreateDirectory(Path.Combine(folder, "fluxo"));
        Start();

        var slices = RadialMenu.Slices(RadialMenu.HomeTab(SampleFile), SampleFile);
        var webp = slices.ToList().FindIndex(s => s.Extension == "webp");
        var avif = slices.ToList().FindIndex(s => s.Extension == "avif");
        var quick = new QuickOptionsState();
        quick.PointAt(slices[webp]);
        var levels = quick.Levels.Select((c, i) => (c.Label, quick.Detail(i))).ToArray();

        DiscFrame Disc(int? hover, bool choosing, bool strip, int? level = null) => new(
            1, SampleFile, 1, slices,
            Enumerable.Range(0, slices.Count).Select(i => i == hover ? 1.0 : 0.0).ToArray(),
            0, 0, 0, MotionStyle.Slide, null,
            Choosing: choosing,
            StripTitle: strip ? quick.Title : null,
            Levels: strip ? levels : null,
            Level: level ?? quick.Selected,
            SliceGlide: hover ?? 0,
            LevelGlide: level ?? quick.Selected);

        var panel = new OptionsPanelState(slices[webp]);
        var clock = new ConversionClock(0);
        clock.Report(62);
        var progress = new CardFrame(NotificationKind.Progress, "Convertendo…", "fachada.jpg → WEBP", 0, clock.Percent, clock.Text(4000), false);
        var success = new CardFrame(NotificationKind.Success, "Conversão concluída", "fachada.webp · levou menos de 1 s", 0, 0, "", false);

        foreach (var dark in new[] { false, true })
        {
            var theme = dark ? "escuro" : "claro";
            _palette = dark ? Dark : Light;

            var steps = new (string Title, string Detail, Action<Canvas, int, int> Draw)[]
            {
                ("Segure Ctrl e arraste", "O menu abre no cursor, na aba do arquivo", (c, x, y) => c.Disc(x, y, 1, Disc(null, false, false))),
                ("Passe sobre o formato", "A fatia cresce e a faixa mostra os níveis", (c, x, y) => c.Disc(x, y, 1, Disc(webp, false, true))),
                ("Solte onde estiver", "O menu fica aberto para escolher com um clique", (c, x, y) => c.Disc(x, y, 1, Disc(avif, true, false))),
                ("Ajuste, se quiser", "Botão direito na fatia abre todas as opções", (c, x, y) => c.Panel(x, y, panel)),
                ("Acompanhe", "Progresso real, com tempo e pausa", (c, x, y) => c.Card(x + ((FrameW - NotificationCardLayout.Width) / 2), y + ((FrameH - NotificationCardLayout.Height) / 2), 1, progress)),
                ("Pronto", "A saída fica ao lado do original, que não muda", (c, x, y) => c.Card(x + ((FrameW - NotificationCardLayout.Width) / 2), y + ((FrameH - NotificationCardLayout.Height) / 2), 1, success)),
            };

            var grid = new Canvas(FrameW * 3, (FrameH + CaptionH) * 2, 1.5f, dark ? Backdrop.Dark : Backdrop.Light);
            for (var i = 0; i < steps.Length; i++)
            {
                var ox = (i % 3) * FrameW;
                var oy = (i / 3) * (FrameH + CaptionH);
                steps[i].Draw(grid, ox, oy);
                grid.Caption(ox, oy + FrameH, i + 1, steps[i].Title, steps[i].Detail, dark);
            }

            grid.Save(Path.Combine(folder, "fluxo", $"fluxo-{theme}.png"));

            var menu = new Canvas(FrameW, FrameH, 1.5f, dark ? Backdrop.Dark : Backdrop.Light);
            menu.Disc(0, 0, 1, Disc(webp, false, true));
            menu.Save(Path.Combine(folder, "fluxo", $"menu-{theme}.png"));
        }

        Cover(Path.Combine(folder, "pizza-capa.svg"), Path.Combine(folder, "pizza-capa.png"), Disc, webp, progress, success);
        Console.WriteLine("ok");
    }

    /// <summary>
    /// Capa animada: fundo e textos em vetor; o menu e os avisos são quadros do desenho de produção, trocados no
    /// ritmo real do app (hover de 180 ms com ease; bolha e giro com mola de 240 ms, sem quique; o menu aparece já
    /// aberto, sem crescer nem girar).
    /// </summary>
    private static void Cover(string svgPath, string pngPath, Func<int?, bool, bool, int?, DiscFrame> disc, int webp, CardFrame progress, CardFrame success)
    {
        _palette = Dark;
        const float zoom = 1.5f;
        const int discLeft = 1150;
        const int discTop = 612 - (int)(DiscLayout.CenterY * zoom);
        const int cardLeft = 1920 - 72 - (int)(NotificationCardLayout.Width * 1.25f);
        const int cardTop = 1080 - 72 - (int)(NotificationCardLayout.Height * 1.25f);

        var canvas = new Canvas(1920, 1080, 1, Backdrop.Cover);
        var frames = new (string Name, int X, int Y, byte[] Png)[]
        {
            ("aberto", discLeft, discTop, canvas.Export(discLeft, discTop, zoom, disc(null, false, false, null))),
            ("webp", discLeft, discTop, canvas.Export(discLeft, discTop, zoom, disc(webp, false, true, null))),
            ("alta", discLeft, discTop, canvas.Export(discLeft, discTop, zoom, disc(webp, false, true, 1))),
            ("progresso", cardLeft, cardTop, canvas.ExportCard(cardLeft, cardTop, 1.25f, progress)),
            ("pronto", cardLeft, cardTop, canvas.ExportCard(cardLeft, cardTop, 1.25f, success)),
        };

        // Quadros de um ciclo de 9 s: entrada, saída e duração da troca, em segundos.
        var timeline = new (double In, double Out, double Fade)[]
        {
            (0.6, 2.2, 0.12),
            (2.2, 4.0, 0.18),
            (4.0, 5.6, 0.24),
            (5.8, 7.2, 0.24),
            (7.2, 8.6, 0.18),
        };

        const double cycle = 9;
        string Pct(double seconds) => (seconds / cycle * 100).ToString("0.##", CultureInfo.InvariantCulture) + "%";
        var style = new StringBuilder();
        for (var i = 0; i < frames.Length; i++)
        {
            var (start, end, fade) = timeline[i];
            style.Append(CultureInfo.InvariantCulture, $".f{i}{{animation:f{i} {cycle}s ease infinite both}}");
            style.Append(CultureInfo.InvariantCulture, $"@keyframes f{i}{{0%,{Pct(start)}{{opacity:0}}{Pct(start + fade)},{Pct(end)}{{opacity:1}}{Pct(end + fade)},100%{{opacity:0}}}}");
        }

        style.Append("@media (prefers-reduced-motion:reduce){.f0,.f2,.f3,.f4{animation:none;opacity:0}.f1{animation:none;opacity:1}}");

        var svg = new StringBuilder();
        svg.Append("<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" width=\"1920\" height=\"1080\" viewBox=\"0 0 1920 1080\" role=\"img\" aria-label=\"Pizza: o menu circular abre sobre fachada.jpg, a fatia WEBP mostra a faixa de qualidade e a conversão termina com o aviso de fachada.webp.\">");
        svg.Append("<style>").Append(style).Append("</style>");
        svg.Append(CoverStatic);
        for (var i = 0; i < frames.Length; i++)
        {
            var (_, x, y, png) = frames[i];
            var (w, h) = PngSize(png);
            svg.Append(CultureInfo.InvariantCulture, $"<image class=\"f{i}\" x=\"{x}\" y=\"{y}\" width=\"{w}\" height=\"{h}\" href=\"data:image/png;base64,{Convert.ToBase64String(png)}\"/>");
        }

        svg.Append("</svg>");
        File.WriteAllText(svgPath, svg.ToString(), new UTF8Encoding(false));

        // Capa estática (prévia de redes sociais): o quadro da fatia WEBP sobre o fundo.
        canvas.Disc(discLeft, discTop, zoom, disc(webp, false, true, null));
        canvas.CoverText();
        canvas.Save(pngPath);
    }

    private static (int Width, int Height) PngSize(byte[] png) =>
        ((png[16] << 24) | (png[17] << 16) | (png[18] << 8) | png[19], (png[20] << 24) | (png[21] << 16) | (png[22] << 8) | png[23]);

    private const string Font = "font-family=\"'Segoe UI Variable Display','Segoe UI',system-ui,-apple-system,sans-serif\"";

    private const string CoverStatic =
        "<defs><filter id=\"blur\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"120\"/></filter>" +
        "<linearGradient id=\"bg\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#2A1F45\"/><stop offset=\".55\" stop-color=\"#1B2346\"/><stop offset=\"1\" stop-color=\"#10262E\"/></linearGradient></defs>" +
        "<rect width=\"1920\" height=\"1080\" fill=\"url(#bg)\"/>" +
        "<g filter=\"url(#blur)\" opacity=\".85\"><circle cx=\"430\" cy=\"140\" r=\"380\" fill=\"#5A2F82\"/><circle cx=\"1650\" cy=\"160\" r=\"360\" fill=\"#1F3F9A\"/><circle cx=\"1180\" cy=\"980\" r=\"420\" fill=\"#0F6A62\"/><circle cx=\"1880\" cy=\"760\" r=\"300\" fill=\"#6B3A8E\"/></g>" +
        "<text x=\"146\" y=\"446\" " + Font + " font-size=\"168\" font-weight=\"700\" letter-spacing=\"-5\" fill=\"#F2F1F8\">Pizza</text>" +
        "<text x=\"146\" y=\"548\" " + Font + " font-size=\"56\" font-weight=\"600\" fill=\"#F2F1F8\">Converta arquivos</text>" +
        "<text x=\"146\" y=\"612\" " + Font + " font-size=\"56\" font-weight=\"600\" fill=\"#F2F1F8\">num gesto.</text>" +
        "<text x=\"146\" y=\"690\" " + Font + " font-size=\"32\" fill=\"#D9D6E8\">Segure</text>" +
        "<rect x=\"262\" y=\"658\" width=\"74\" height=\"44\" rx=\"10\" fill=\"rgba(255,255,255,.10)\" stroke=\"rgba(255,255,255,.35)\"/>" +
        "<text x=\"299\" y=\"691\" text-anchor=\"middle\" " + Font + " font-size=\"28\" fill=\"#F2F1F8\">Ctrl</text>" +
        "<text x=\"342\" y=\"690\" " + Font + " font-size=\"32\" fill=\"#D9D6E8\">, arraste e solte onde estiver.</text>" +
        "<rect x=\"146\" y=\"742\" width=\"152\" height=\"46\" rx=\"23\" fill=\"rgba(255,255,255,.08)\" stroke=\"rgba(255,255,255,.28)\"/>" +
        "<text x=\"222\" y=\"773\" text-anchor=\"middle\" " + Font + " font-size=\"21\" fill=\"#F2F1F8\">Sem upload</text>" +
        "<rect x=\"312\" y=\"742\" width=\"228\" height=\"46\" rx=\"23\" fill=\"rgba(255,255,255,.08)\" stroke=\"rgba(255,255,255,.28)\"/>" +
        "<text x=\"426\" y=\"773\" text-anchor=\"middle\" " + Font + " font-size=\"21\" fill=\"#F2F1F8\">Original preservado</text>" +
        "<rect x=\"554\" y=\"742\" width=\"190\" height=\"46\" rx=\"23\" fill=\"rgba(255,255,255,.08)\" stroke=\"rgba(255,255,255,.28)\"/>" +
        "<text x=\"649\" y=\"773\" text-anchor=\"middle\" " + Font + " font-size=\"21\" fill=\"#F2F1F8\">Windows 10 e 11</text>" +
        "<rect x=\"758\" y=\"742\" width=\"208\" height=\"46\" rx=\"23\" fill=\"rgba(255,255,255,.08)\" stroke=\"rgba(255,255,255,.28)\"/>" +
        "<text x=\"862\" y=\"773\" text-anchor=\"middle\" " + Font + " font-size=\"21\" fill=\"#F2F1F8\">Gratuito · GPL-3.0</text>";

    private enum Backdrop
    {
        Light,
        Dark,
        Cover,
    }

    /// <summary>Uma prancha: o fundo em pixels e os elementos de vidro desenhados por cima.</summary>
    private sealed class Canvas
    {
        private readonly float _s;
        private readonly int _w;
        private readonly int _h;
        private readonly byte[] _px;

        public Canvas(int width, int height, float scale, Backdrop backdrop)
        {
            _s = scale;
            _w = (int)(width * scale);
            _h = (int)(height * scale);
            _px = new byte[_w * _h * 4];
            With(g =>
            {
                GdipScaleWorldTransform(g, scale, scale, 0);
                var all = RoundedRect(-4, -4, width + 8, height + 8, 2);
                switch (backdrop)
                {
                    case Backdrop.Cover:
                        Gradient(g, all, 0, height, Argb(255, 42, 31, 69), Argb(255, 16, 38, 46));
                        Blob(g, 430, 140, 520, Argb(255, 90, 47, 130), 0.05);
                        Blob(g, 1650, 160, 500, Argb(255, 31, 63, 154), 0.05);
                        Blob(g, 1180, 980, 560, Argb(255, 15, 106, 98), 0.05);
                        Blob(g, 1880, 760, 440, Argb(255, 107, 58, 142), 0.05);
                        break;
                    default:
                        var dark = backdrop == Backdrop.Dark;
                        if (dark)
                        {
                            Gradient(g, all, 0, height, Argb(255, 27, 24, 48), Argb(255, 18, 38, 52));
                        }
                        else
                        {
                            Gradient(g, all, 0, height, Argb(255, 246, 214, 222), Argb(255, 200, 214, 250));
                        }

                        for (var x = 0; x < width; x += FrameW)
                        {
                            for (var y = 0; y < height; y += FrameH + CaptionH)
                            {
                                Blob(g, x + 120, y + 150, 150, dark ? Argb(255, 96, 60, 160) : Argb(255, 255, 196, 120), 0.045);
                                Blob(g, x + 440, y + 120, 120, dark ? Argb(255, 150, 60, 120) : Argb(255, 240, 140, 190), 0.045);
                                Blob(g, x + 430, y + 470, 170, dark ? Argb(255, 40, 90, 170) : Argb(255, 110, 140, 255), 0.045);
                            }
                        }

                        break;
                }

                GdipDeletePath(all);
            });
        }

        private static void Blob(nint g, float cx, float cy, float r, uint color, double alpha)
        {
            for (var k = 10; k >= 1; k--)
            {
                var e = Ellipse(cx, cy, r * (0.45f + (k * 0.09f)));
                Fill(g, WithAlpha(color, alpha), e);
                GdipDeletePath(e);
            }
        }

        public void Disc(int x, int y, float zoom, DiscFrame frame) =>
            Composite(x, y, Layer(x, y, DiscLayout.Width, DiscLayout.Height, zoom, g => DrawDisc(g, frame)));

        public byte[] Export(int x, int y, float zoom, DiscFrame frame) =>
            Encode(Layer(x, y, DiscLayout.Width, DiscLayout.Height, zoom, g => DrawDisc(g, frame)));

        public byte[] ExportCard(int x, int y, float zoom, CardFrame frame) =>
            Encode(Layer(x, y, NotificationCardLayout.Width, NotificationCardLayout.Height, zoom, g => DrawCard(g, frame, NotificationCardLayout.Width, NotificationCardLayout.Height)));

        public void Card(int x, int y, float zoom, CardFrame frame) =>
            Composite(x, y, Layer(x, y, NotificationCardLayout.Width, NotificationCardLayout.Height, zoom, g => DrawCard(g, frame, NotificationCardLayout.Width, NotificationCardLayout.Height)));

        public void Panel(int ox, int oy, OptionsPanelState state)
        {
            var viewport = new PanelViewport(state.Height, 2000);
            var zoom = Math.Min(1f, Math.Min((FrameW - 40f) / state.Width, (FrameH - 40f) / viewport.Height));
            var bubbles = Enumerable.Range(0, state.Rows.Count).Select(row => (double)state.Selected(row)).ToArray();
            var frame = new PanelFrame(state, viewport, SampleFile, bubbles, new double[bubbles.Length], _palette == Dark ? PanelPalette.Dark : PanelPalette.Light);
            var x = ox + (int)((FrameW - (state.Width * zoom)) / 2);
            var y = oy + (int)((FrameH - (viewport.Height * zoom)) / 2);
            Composite(x, y, Layer(x, y, state.Width, viewport.Height, zoom, g => DrawPanel(g, frame)));
        }

        private static void DrawDisc(nint g, DiscFrame frame)
        {
            // A barra de abas e a faixa ficam numa janela própria no app (ADR-037), nas mesmas medidas.
            _drawTop = true;
            Draw(g, frame);
            _drawTop = false;
            Draw(g, frame);
        }

        /// <summary>Os textos da capa vetorial, para a versão estática em PNG.</summary>
        public void CoverText()
        {
            With(g =>
            {
                GdipScaleWorldTransform(g, _s, _s, 0);
                var display = Family("Segoe UI Variable Display");
                var light = Argb(255, 242, 241, 248);
                var soft = Argb(255, 217, 214, 232);
                void Line(string text, float x, float baseline, float size, int style, uint color, int align = AlignNear, float width = 1200)
                {
                    var height = size * 1.6f;
                    var left = align == AlignCenter ? x - (width / 2) : x;
                    Text(g, text, display, size, style, color, left, baseline - (0.35f * size) - (height / 2), width, height, align);
                }

                Line("Pizza", 140, 446, 168, StyleBold, light);
                Line("Converta arquivos", 146, 548, 56, StyleBold, light);
                Line("num gesto.", 146, 612, 56, StyleBold, light);
                Line("Segure", 146, 690, 32, StyleRegular, soft);
                Pill(g, 262, 658, 74, 44, 10, 0.10, 0.35);
                Line("Ctrl", 299, 691, 28, StyleRegular, light, AlignCenter, 74);
                Line(", arraste e solte onde estiver.", 342, 690, 32, StyleRegular, soft);
                foreach (var (x, w, text) in new[] { (146, 152, "Sem upload"), (312, 228, "Original preservado"), (554, 190, "Windows 10 e 11"), (758, 208, "Gratuito · GPL-3.0") })
                {
                    Pill(g, x, 742, w, 46, 23, 0.08, 0.28);
                    Line(text, x + (w / 2f), 773, 21, StyleRegular, light, AlignCenter, w);
                }
            });
        }

        private static void Pill(nint g, float x, float y, float width, float height, float radius, double fill, double border)
        {
            var shape = RoundedRect(x, y, width, height, radius);
            Fill(g, WithAlpha(Argb(255, 255, 255, 255), fill), shape);
            Stroke(g, WithAlpha(Argb(255, 255, 255, 255), border), 1, shape);
            GdipDeletePath(shape);
        }

        public void Caption(int x, int y, int number, string title, string detail, bool dark)
        {
            With(g =>
            {
                GdipScaleWorldTransform(g, _s, _s, 0);
                GdipTranslateWorldTransform(g, x, y, 0);
                var band = RoundedRect(16, 6, FrameW - 32, CaptionH - 14, 14);
                Fill(g, dark ? Argb(150, 20, 24, 36) : Argb(190, 255, 255, 255), band);
                GdipDeletePath(band);
                var dot = Ellipse(46, 6 + ((CaptionH - 14) / 2f), 16);
                Fill(g, Tint, dot);
                GdipDeletePath(dot);
                var ink = dark ? Argb(255, 238, 241, 248) : Argb(255, 15, 19, 32);
                Text(g, number.ToString(CultureInfo.InvariantCulture), _semibold, 14, StyleRegular, Argb(255, 255, 255, 255), 30, 6, 32, CaptionH - 14);
                Text(g, title, _semibold, 15, StyleRegular, ink, 74, 10, FrameW - 110, 22, AlignNear);
                Text(g, detail, _regular, 12, StyleRegular, WithAlpha(ink, 0.75), 74, 31, FrameW - 110, 20, AlignNear);
            });
        }

        /// <summary>Desenha um elemento de vidro: copia e desfoca o fundo atrás dele, como o Prepare faz com a tela.</summary>
        private (byte[] Pixels, int X, int Y, int Width, int Height) Layer(int x, int y, int width, int height, float zoom, Action<nint> draw)
        {
            var scale = _s * zoom;
            var px = (int)(x * _s);
            var py = (int)(y * _s);
            var pw = (int)(width * scale);
            var ph = (int)(height * scale);
            var crop = new byte[pw * ph * 4];
            for (var row = 0; row < ph; row++)
            {
                Array.Copy(_px, (((py + row) * _w) + px) * 4, crop, row * pw * 4, pw * 4);
            }

            GlassBlur.Apply(crop, pw, ph, (int)(BlurRadius * scale), Saturation);
            var luminance = AverageLuminance(crop);
            _glassAlpha = _palette == Dark
                ? Math.Max(Dark.MinimumVeil, 1 - (0.30 / Math.Max(luminance, 0.30)))
                : Math.Max(Light.MinimumVeil, (0.72 - luminance) / (1 - luminance));

            var target = new byte[pw * ph * 4];
            fixed (byte* cropBits = crop)
            fixed (byte* bits = target)
            {
                Check(GdipCreateBitmapFromScan0(pw, ph, pw * 4, FormatArgb, (nint)cropBits, out _backdrop));
                (_width, _height, _scale) = (pw, ph, scale);
                Check(GdipCreateBitmapFromScan0(pw, ph, pw * 4, FormatPargb, (nint)bits, out var bitmap));
                Check(GdipGetImageGraphicsContext(bitmap, out var g));
                GdipSetSmoothingMode(g, SmoothingAntiAlias);
                GdipSetTextRenderingHint(g, TextAntiAlias);
                GdipSetPixelOffsetMode(g, PixelOffsetHighQuality);
                GdipGraphicsClear(g, 0);
                GdipScaleWorldTransform(g, scale, scale, 0);
                draw(g);
                GdipDeleteGraphics(g);
                GdipDisposeImage(bitmap);
                GdipDisposeImage(_backdrop);
                _backdrop = 0;
            }

            return (target, px, py, pw, ph);
        }

        private void Composite(int x, int y, (byte[] Pixels, int X, int Y, int Width, int Height) layer)
        {
            fixed (byte* bits = layer.Pixels)
            {
                Check(GdipCreateBitmapFromScan0(layer.Width, layer.Height, layer.Width * 4, FormatPargb, (nint)bits, out var bitmap));
                With(canvas => GdipDrawImageRectI(canvas, bitmap, layer.X, layer.Y, layer.Width, layer.Height));
                GdipDisposeImage(bitmap);
            }
        }

        private static byte[] Encode((byte[] Pixels, int X, int Y, int Width, int Height) layer)
        {
            var file = Path.GetTempFileName();
            try
            {
                fixed (byte* bits = layer.Pixels)
                {
                    Check(GdipCreateBitmapFromScan0(layer.Width, layer.Height, layer.Width * 4, FormatPargb, (nint)bits, out var bitmap));
                    var png = new Guid("557cf406-1a04-11d3-9a73-0000f81ef32e");
                    Check(GdipSaveImageToFile(bitmap, file, &png, 0));
                    GdipDisposeImage(bitmap);
                }

                return File.ReadAllBytes(file);
            }
            finally
            {
                File.Delete(file);
            }
        }

        private void With(Action<nint> draw)
        {
            fixed (byte* bits = _px)
            {
                Check(GdipCreateBitmapFromScan0(_w, _h, _w * 4, FormatPargb, (nint)bits, out var bitmap));
                Check(GdipGetImageGraphicsContext(bitmap, out var g));
                GdipSetSmoothingMode(g, SmoothingAntiAlias);
                GdipSetTextRenderingHint(g, TextAntiAlias);
                GdipSetPixelOffsetMode(g, PixelOffsetHighQuality);
                draw(g);
                GdipDeleteGraphics(g);
                GdipDisposeImage(bitmap);
            }
        }

        public void Save(string path)
        {
            fixed (byte* bits = _px)
            {
                Check(GdipCreateBitmapFromScan0(_w, _h, _w * 4, FormatPargb, (nint)bits, out var bitmap));
                var png = new Guid("557cf406-1a04-11d3-9a73-0000f81ef32e");
                Check(GdipSaveImageToFile(bitmap, Path.GetFullPath(path), &png, 0));
                GdipDisposeImage(bitmap);
            }
        }
    }
}
