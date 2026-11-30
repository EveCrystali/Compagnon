using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace PilouBureau;

// Un texte écrit avec la police pixel de Pilou (PolicePixel.cs, docs/POLICE.md) : coupé à la largeur disponible,
// chaque pixel de police sur un nombre entier de pixels physiques, dessin fin (2×) quand il tombe juste. Un caractère
// sans dessin (emoji…) est dessiné par la police système dans sa case. Toute la boîte prend la souris (Tag gardé).
public sealed class TextePixel : FrameworkElement
{
    private string _texte = "";
    private Brush _couleur = Brushes.Black;
    private List<string> _lignes = new();
    private double _unite = 1;          // unités WPF par pixel de police (1×)
    private int _largeurMax;            // en pixels de police, celle de la dernière mesure

    // Pixels physiques par unité de cet élément (mise à l'échelle de Windows × échelle de la fenêtre). Par défaut,
    // ceux de la fenêtre de Pilou (Placement.cs) ; une autre fenêtre donne les siens.
    public Func<double> PhysiqueParUnite { get; set; } = () => Finesse.PhysiqueParUnite;

    // Taille voulue d'un pixel de police, en unités WPF : ramenée au nombre entier de pixels physiques le plus proche.
    public double Taille { get; set; } = 1.3;

    public bool Titre { get; set; }

    // Famille : « texte » (hauteur d'x 5) ou « moyenne » (hauteur d'x 7) ; Titre prend sa version grasse.
    public string Famille { get; set; } = "texte";

    private string NomPolice => Famille == "texte" ? (Titre ? "titre" : "texte") : Famille + (Titre ? "-titre" : "");

    public int MaxLignes { get; set; }

    // Chaque ligne centrée dans la largeur de l'élément (étiquettes sous une image, titres).
    public bool Centre { get; set; }

    public TextePixel(string texte, Brush couleur)
    {
        _texte = texte;
        _couleur = couleur;
        SnapsToDevicePixels = true;
        RenderOptions.SetEdgeMode(this, EdgeMode.Aliased);
    }

    public string Texte
    {
        get => _texte;
        set
        {
            if (_texte == value) return;
            _texte = value;
            InvalidateMeasure();
            InvalidateVisual();
        }
    }

    public Brush Couleur
    {
        get => _couleur;
        set
        {
            _couleur = value;
            InvalidateVisual();
        }
    }

    private PolicePixel? Police => PolicePixel.Ressource(NomPolice);

    private PolicePixel? PoliceDessin(int n) =>
        Finesse.Active && n % 2 == 0 ? PolicePixel.Ressource(NomPolice + "2x") ?? Police : Police;

    protected override Size MeasureOverride(Size dispo)
    {
        var p = Police;
        double ppu = Math.Max(0.1, PhysiqueParUnite());
        int n = PolicePixel.PixelsPhysiques(Taille, ppu);
        _unite = n / ppu;
        if (p is null) return new Size(0, 0);
        _largeurMax = double.IsInfinity(dispo.Width) ? 0 : Math.Max(1, (int)Math.Floor(dispo.Width / _unite));
        _lignes = p.Couper(StylePixel.Preparer(_texte), _largeurMax, MaxLignes);
        var (w, h) = p.Boite(_lignes);
        return new Size(Centre && !double.IsInfinity(dispo.Width) ? dispo.Width : w * _unite, h * _unite);
    }

    protected override void OnRender(DrawingContext dc)
    {
        var p = Police;
        if (p is null) return;
        // Toute la boîte prend la souris (un clic entre deux lettres reste sur le texte).
        dc.DrawRectangle(Brushes.Transparent, null, new Rect(RenderSize));
        double ppu = Math.Max(0.1, PhysiqueParUnite());
        int n = PolicePixel.PixelsPhysiques(Taille, ppu);
        var dessin = PoliceDessin(n) ?? p;
        double pas = _unite / dessin.Echelle;
        var geo = new StreamGeometry();
        // Lignes centrées : le décalage de chacune, en unités.
        double[]? decal = null;
        if (Centre)
        {
            decal = new double[_lignes.Count];
            for (int i = 0; i < decal.Length; i++) decal[i] = Math.Floor(Math.Max(0, RenderSize.Width - p.Largeur(_lignes[i]) * _unite) / 2 / _unite) * _unite;
        }
        using (var g = geo.Open())
        {
            foreach (var pose0 in dessin.Poser(_lignes))
            {
                var pose = pose0;
                double dxl = decal is null ? 0 : decal[Math.Min(decal.Length - 1, pose.Y / dessin.Ligne)];
                if (pose.Dessin is null)
                {
                    if (pose.Code is (' ' or 0xA0 or 0x202F or 0x2009)) continue;
                    // Un signe d'interface (assets/signes.txt) : son sprite 7 × 7, à la hauteur des capitales.
                    if (StylePixel.Signe(pose.Code, n % 2 == 0 && Finesse.Active) is { } signe)
                        StylePixel.Dessiner(dc, signe, dxl + pose.X * _unite, (pose.Y + p.Base - 7) * _unite, signe.Images[0].Length > 7 ? _unite / 2 : _unite, _couleur);
                    else Systeme(dc, pose, p, dxl);
                    continue;
                }
                var rangs = pose.Dessin.Rangs;
                for (int r = 0; r < rangs.Length; r++)
                {
                    int k = 0;
                    while (k < rangs[r].Length)
                    {
                        if (rangs[r][k] != '#')
                        {
                            k++;
                            continue;
                        }
                        int fin = k;
                        while (fin < rangs[r].Length && rangs[r][fin] == '#') fin++;
                        double x = dxl + pose.X * _unite + k * pas, y = pose.Y * _unite + (pose.Dessin.Haut + r) * pas;
                        g.BeginFigure(new Point(x, y), true, true);
                        g.LineTo(new Point(x + (fin - k) * pas, y), false, false);
                        g.LineTo(new Point(x + (fin - k) * pas, y + pas), false, false);
                        g.LineTo(new Point(x, y + pas), false, false);
                        k = fin;
                    }
                }
            }
        }
        geo.Freeze();
        dc.DrawGeometry(_couleur, null, geo);
    }

    // Secours : un caractère sans dessin, écrit par la police système au milieu de sa case.
    private void Systeme(DrawingContext dc, PolicePixel.Pose pose, PolicePixel p, double dx = 0)
    {
        var ft = new FormattedText(char.ConvertFromUtf32(pose.Code), CultureInfo.CurrentUICulture, FlowDirection.LeftToRight,
            new Typeface("Segoe UI Symbol"), 9 * _unite, _couleur, 1.0);
        double cx = dx + pose.X * _unite + p.Inconnu * _unite / 2, cy = pose.Y * _unite + 6.5 * _unite;
        dc.DrawText(ft, new Point(cx - ft.Width / 2, cy - ft.Height / 2));
    }
}
