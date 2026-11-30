using System.Windows;

namespace PilouBureau;

// La phrase de Pilou en tête de bulle (ce qu'il dit, ses petits mots : docs/PRESENCE.md) écrite dans sa police
// pixel (TextePixel.cs, docs/POLICE.md) : coupée à la largeur de la bulle, quatre lignes au plus.
public sealed partial class FenetrePilou
{
    private FrameworkElement Phrase(string texte, string? tag) => new TextePixel(texte, Couleurs.Texte)
    {
        Tag = tag,
        // Un pixel de police = un pixel de bulle (Placement.EchelleBulle) : un nombre entier de pixels physiques.
        Taille = 1,
        PhysiqueParUnite = () => _kBulle * Finesse.Dpi,
        MaxLignes = 4,
        Margin = new Thickness(0, 2, 0, 2),
    };
}
