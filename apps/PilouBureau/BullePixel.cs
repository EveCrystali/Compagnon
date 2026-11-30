using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PilouBureau;

// Tout ce que dit la bulle, écrit dans la police pixel de Pilou (TextePixel.cs, docs/POLICE.md) : une seule écriture
// (docs/STYLE.md). La phrase de Pilou en tête (ses petits mots : docs/PRESENCE.md), coupée à la largeur de la bulle,
// quatre lignes au plus ; dessous, les lignes des sessions, de l'aventure, des diagnostics et des notifications, une
// ligne chacune, coupées par « … » au bord. Un pixel de police = un pixel de bulle (Placement.EchelleBulle).
public sealed partial class FenetrePilou
{
    private FrameworkElement Phrase(string texte, string? tag)
    {
        var t = TexteBulle(texte, Couleurs.Texte, lignes: 4);
        t.Tag = tag;
        t.Margin = new Thickness(0, 1, 0, 1);
        return t;
    }

    private TextePixel TexteBulle(string texte, Brush couleur, bool gras = false, int lignes = 1) => new(texte, couleur)
    {
        // Un nombre entier de pixels physiques par pixel de police, à toutes les tailles de bulle.
        Taille = 1,
        PhysiqueParUnite = () => _kBulle * Finesse.Dpi,
        MaxLignes = lignes,
        Titre = gras,
        Famille = _renduBulle.Police,
    };

    // Une ligne : un signe (forme et couleur), un nom en gras, puis l'état. Le nom prend la place que l'état lui laisse
    // et se coupe par « … » ; l'état ne se coupe que si le nom, déjà réduit, ne suffit pas (LignePixel).
    private FrameworkElement LigneBulle(string signe, Brush couleurSigne, string nom, string texte, Brush couleurTexte,
        bool texteGras = false)
    {
        var l = new LignePixel { Margin = new Thickness(0, 1, 0, 0), NomMin = Math.Round(LignePixel.NomMinTexte * _renduBulle.Facteur) };
        if (signe != "")
        {
            l.Signe = TexteBulle(Statut.SigneBulle(signe), couleurSigne, gras: true);
            l.Signe.Margin = new Thickness(0, 0, 5, 0); // une icône du guide fait 7 de large dans une case de 6
        }
        if (nom != "")
        {
            l.Nom = TexteBulle(nom, Couleurs.Texte, gras: true);
            l.Nom.Margin = new Thickness(0, 0, 5, 0);
        }
        l.Etat = TexteBulle(texte, couleurTexte, texteGras);
        return l;
    }

    // Une ligne discrète (résumé, « au calme », visite, expédition) : pâle, coupée par « … ».
    private FrameworkElement Discret(string texte)
    {
        var t = TexteBulle(texte, Couleurs.Pale);
        t.Margin = new Thickness(0, 1, 0, 0);
        return t;
    }

    // Une session : signe en couleur (orange quand elle t'attend, bleu au travail ou quand c'est nouveau), son nom, son état.
    private FrameworkElement Ligne(LigneStatut l)
    {
        var c = Couleurs;
        var signe = l.Ton switch { Ton.Attente => c.Orange, Ton.Travail => c.Bleu, _ => l.Nouveau ? c.Bleu : c.Pale };
        var texte = l.Ton == Ton.Attente ? c.Orange : l.Nouveau ? c.Bleu : c.Pale;
        return LigneBulle(l.Signe, signe, l.Libelle, l.Texte, texte, l.Ton == Ton.Attente || l.Nouveau);
    }
}

// Une ligne de bulle : signe, nom, état, côte à côte. Quand tout ne tient pas, le nom rétrécit d'abord (jusqu'à
// NomMin, coupé par « … »), puis l'état.
public sealed class LignePixel : Panel
{
    public const double NomMinTexte = 40;

    public double NomMin { get; set; } = NomMinTexte;

    // Le nom d'abord (bulle de travail) : l'état se coupe en premier ; le nom ne se coupe que s'il ne tient pas seul.
    public bool NomDAbord { get; set; }

    private FrameworkElement? _signe, _nom, _etat;

    public FrameworkElement? Signe { get => _signe; set => Poser(ref _signe, value); }
    public FrameworkElement? Nom { get => _nom; set => Poser(ref _nom, value); }
    public FrameworkElement? Etat { get => _etat; set => Poser(ref _etat, value); }

    private void Poser(ref FrameworkElement? champ, FrameworkElement? valeur)
    {
        if (champ is not null) Children.Remove(champ);
        champ = valeur;
        if (valeur is not null) Children.Add(valeur);
    }

    private double _wSigne, _wNom, _wEtat;

    protected override Size MeasureOverride(Size dispo)
    {
        var libre = new Size(double.PositiveInfinity, double.PositiveInfinity);
        foreach (UIElement e in Children) e.Measure(libre);
        _wSigne = _signe?.DesiredSize.Width ?? 0;
        _wNom = _nom?.DesiredSize.Width ?? 0;
        _wEtat = _etat?.DesiredSize.Width ?? 0;
        if (!double.IsInfinity(dispo.Width) && _wSigne + _wNom + _wEtat > dispo.Width)
        {
            double reste = Math.Max(0, dispo.Width - _wSigne);
            _wNom = NomDAbord ? Math.Min(_wNom, reste) : Math.Max(Math.Min(_wNom, NomMin), reste - _wEtat);
            _wEtat = Math.Max(0, reste - _wNom);
            _nom?.Measure(new Size(_wNom, double.PositiveInfinity));
            _etat?.Measure(new Size(_wEtat, double.PositiveInfinity));
            _wNom = _nom?.DesiredSize.Width ?? 0;
            _wEtat = _etat?.DesiredSize.Width ?? 0;
        }
        double h = 0;
        foreach (UIElement e in Children) h = Math.Max(h, e.DesiredSize.Height);
        return new Size(_wSigne + _wNom + _wEtat, h);
    }

    protected override Size ArrangeOverride(Size taille)
    {
        double x = 0;
        foreach (var (e, w) in new[] { (_signe, _wSigne), (_nom, _wNom), (_etat, _wEtat) })
        {
            if (e is null) continue;
            e.Arrange(new Rect(x, 0, w, taille.Height));
            x += w;
        }
        return taille;
    }
}
