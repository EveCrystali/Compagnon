using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace PilouBureau;

// Le bandeau de progression à la proportion de ce qui l'entoure (Antoine, 30 novembre 2026 : « tous les bandeaux
// concernant ces infos sont trop gros par rapport au reste ») : tête du menu clic droit et encart du survol. Deux
// lignes au plus, la hauteur de deux lignes de menu (l'ancien en faisait près de cinq) :
//   NIV 12  ▮▮▮▮▮▮▯▯▯▯  489/575 XP          (pièce) 173 po  ⚡100
//   « Codeur nocturne » · ▲ Niveau 15 : Tête, Yeux, Cou
// Nombres et capitales en « petit », minuscules en « corps » (plancher de lisibilité, docs/STYLE.md) ; la seconde ligne
// prend la plus longue forme qui tient. Le tout en infobulle. Le grand bandeau (Bandeau.cs) reste pour qui le veut.
internal sealed class BandeauMince : Border
{
    private static readonly Brush Jaune = Gel("#f5d76e");

    private readonly TextePixel _niv = StylePixel.Etiquette("niv", Bandeau.Argent);
    private readonly TextePixel _nombre = StylePixel.Texte("", Bandeau.ArgentClair, StylePixel.Corps, true);
    private readonly StackPanel _barre = new() { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
    private readonly TextePixel _xp = StylePixel.Texte("", Bandeau.Argent, StylePixel.Petit, true);
    private readonly Pixels? _piece = Pixels.Sprite("po-tourne", 2, dansPilou: false);
    private readonly TextePixel _po = StylePixel.Texte("", Bandeau.OrangePo, StylePixel.Corps, true);
    private readonly StackPanel _energie = new() { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
    private readonly TextePixel _energieTexte = StylePixel.Texte("", Jaune, StylePixel.Petit, true);
    private readonly TextePixel _suite = StylePixel.Texte("", Bandeau.Violet, StylePixel.Corps);
    private readonly DispatcherTimer? _horloge;
    private string _cle = "";
    private string[] _formes = Array.Empty<string>();
    private double _t;

    private static Brush Gel(string hex)
    {
        var b = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
        b.Freeze();
        return b;
    }

    public BandeauMince()
    {
        Background = Bandeau.Nuit;
        BorderBrush = Bandeau.Bord;
        BorderThickness = new Thickness(2);
        Padding = new Thickness(8, 1, 8, 2);
        SnapsToDevicePixels = true;
        UseLayoutRounding = true;
        RenderOptions.SetEdgeMode(this, EdgeMode.Aliased);

        var haut = new DockPanel { LastChildFill = false };
        _niv.VerticalAlignment = VerticalAlignment.Center;
        _nombre.VerticalAlignment = VerticalAlignment.Center;
        _nombre.Margin = new Thickness(4, -3, 8, 0);
        _xp.VerticalAlignment = VerticalAlignment.Center;
        _xp.Margin = new Thickness(6, 0, 0, 0);
        foreach (var e in new UIElement[] { _niv, _nombre, _barre, _xp }) { DockPanel.SetDock(e, Dock.Left); haut.Children.Add(e); }

        _energie.Children.Add(new IconePixel("ui-eclair", Jaune) { Pixel = 1, VerticalAlignment = VerticalAlignment.Center });
        _energieTexte.Margin = new Thickness(3, 0, 0, 0);
        _energieTexte.VerticalAlignment = VerticalAlignment.Center;
        _energie.Children.Add(_energieTexte);
        _energie.Margin = new Thickness(8, 0, 0, 0);
        DockPanel.SetDock(_energie, Dock.Right);
        haut.Children.Add(_energie);
        _po.VerticalAlignment = VerticalAlignment.Center;
        _po.Margin = new Thickness(4, -3, 0, 0);
        DockPanel.SetDock(_po, Dock.Right);
        haut.Children.Add(_po);
        if (_piece is not null)
        {
            _piece.VerticalAlignment = VerticalAlignment.Center;
            _piece.Margin = new Thickness(14, 0, 0, 0);
            DockPanel.SetDock(_piece, Dock.Right);
            haut.Children.Add(_piece);
        }

        _suite.MaxLignes = 1;
        // Une ligne de police pixel a trois rangées d'accents au-dessus des minuscules : la seconde ligne se resserre.
        _suite.Margin = new Thickness(0, -5, 0, -1);
        _suite.SizeChanged += (_, _) => Ajuster();
        var pile = new StackPanel();
        pile.Children.Add(haut);
        pile.Children.Add(_suite);
        Child = pile;

        if (_piece is not null && Bandeau.Anime)
        {
            _horloge = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(120) };
            _horloge.Tick += (_, _) =>
            {
                _t += 120;
                _piece.Changer("po-tourne", _t);
            };
            Loaded += (_, _) => _horloge.Start();
            Unloaded += (_, _) => _horloge.Stop();
        }
    }

    // Mêmes données que Bandeau.Mettre : niveau, XP totale, solde, titre, annonces de la prochaine rangée (de la plus
    // longue à la plus courte).
    public void Mettre(int niveau, int xp, int po, string titre, params string[] suites)
    {
        int? energie = Bandeau.Energie?.Invoke();
        suites = suites.Where(s => s != "").ToArray();
        var cle = $"{niveau}|{xp}|{po}|{titre}|{string.Join("|", suites)}|{energie}";
        if (cle == _cle) return;
        _cle = cle;
        _nombre.Texte = niveau.ToString();
        int de = Profil.XpPourNiveau(niveau), a = Profil.XpPourNiveau(niveau + 1);
        var (dans, sur) = ProgressionBandeau.Niveau(xp, de, a);
        _barre.Children.Clear();
        int pleines = ProgressionBandeau.Pleines(dans, sur, ProgressionBandeau.Cases);
        // Dix cases de 6 sur 6, séparées de 2 : la barre tient dans la hauteur d'une ligne.
        for (int i = 0; i < ProgressionBandeau.Cases; i++)
            _barre.Children.Add(new Border
            {
                Width = 6, Height = 6, Margin = new Thickness(0, 0, 2, 0),
                Background = i < pleines ? Bandeau.BleuXp : Bandeau.BleuSombre,
                BorderBrush = i < pleines ? Bandeau.BleuClair : Bandeau.Encre, BorderThickness = new Thickness(0, 2, 0, 0),
            });
        _xp.Texte = $"{dans}/{sur} XP";
        _po.Texte = $"{po} po";
        _energieTexte.Texte = energie is { } en ? en.ToString() : "";
        _energie.Visibility = energie is null ? Visibility.Collapsed : Visibility.Visible;
        _formes = ProgressionBandeau.SecondeLigne(titre, suites);
        _suite.Visibility = _formes.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
        ToolTip = ProgressionBandeau.Detail(niveau, dans, sur, a - xp, titre, suites, energie);
        Ajuster();
    }

    private void Ajuster()
    {
        if (_formes.Length > 0) _suite.Texte = StylePixel.Choisir(_suite.ActualWidth, StylePixel.Corps, false, this, _formes);
    }
}
