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
    // Largeur maximale d'un nom de session, en pixels de police : un nom long se coupe, l'état reste lisible.
    private const double LargeurNomBulle = 110;

    private FrameworkElement Phrase(string texte, string? tag)
    {
        var t = TexteBulle(texte, Couleurs.Texte, lignes: 4);
        t.Tag = tag;
        t.Margin = new Thickness(0, 2, 0, 2);
        return t;
    }

    private TextePixel TexteBulle(string texte, Brush couleur, bool gras = false, int lignes = 1) => new(texte, couleur)
    {
        // Un nombre entier de pixels physiques par pixel de police, à toutes les tailles de bulle.
        Taille = 1,
        PhysiqueParUnite = () => _kBulle * Finesse.Dpi,
        MaxLignes = lignes,
        Titre = gras,
    };

    // Une ligne : un signe (forme et couleur), un nom en gras (coupé s'il est long), puis le reste, coupé par « … ».
    private FrameworkElement LigneBulle(string signe, Brush couleurSigne, string nom, string texte, Brush couleurTexte,
        bool texteGras = false)
    {
        var d = new DockPanel { LastChildFill = true, Margin = new Thickness(0, 1, 0, 1) };
        if (signe != "")
        {
            var s = TexteBulle(Statut.SigneBulle(signe), couleurSigne, gras: true);
            s.Margin = new Thickness(0, 0, 5, 0); // une icône du guide fait 7 de large dans une case de 6
            DockPanel.SetDock(s, Dock.Left);
            d.Children.Add(s);
        }
        if (nom != "")
        {
            var n = TexteBulle(nom, Couleurs.Texte, gras: true);
            n.MaxWidth = LargeurNomBulle;
            n.Margin = new Thickness(0, 0, 5, 0);
            DockPanel.SetDock(n, Dock.Left);
            d.Children.Add(n);
        }
        d.Children.Add(TexteBulle(texte, couleurTexte, texteGras));
        return d;
    }

    // Une ligne discrète (résumé, « au calme », visite, expédition) : pâle, coupée par « … ».
    private FrameworkElement Discret(string texte)
    {
        var t = TexteBulle(texte, Couleurs.Pale);
        t.Margin = new Thickness(0, 1, 0, 1);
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
