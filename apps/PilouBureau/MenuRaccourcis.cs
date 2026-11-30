using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace PilouBureau;

// La rangée de raccourcis du menu clic droit, juste sous le bandeau (Antoine, 30 novembre 2026 : les jeux rapides et le
// mode travail « rapidement accessibles ») : Pêcher, Cuisiner, Au hasard, Travail (règles : PlanMenu.Raccourci).
// Un clic lance le jeu et ferme le menu ; la bascule « Travail » change d'état sans fermer le menu, pour qu'on voie
// l'icône (mallette pleine / creuse) et le libellé changer. Un jeu encore fermé par le niveau est grisé avec son niveau.
public sealed partial class FenetrePilou
{
    private MenuItem RangeeRaccourcis(ContextMenu menu)
    {
        var rangee = new UniformGrid4();
        foreach (var r in PlanMenu.Raccourcis) rangee.Children.Add(BoutonRaccourci(menu, r));
        var m = new MenuItem { Header = rangee };
        m.SetResourceReference(StyleProperty, "MenuRangeeStyle");
        return m;
    }

    private Border BoutonRaccourci(ContextMenu menu, PlanMenu.Raccourci r)
    {
        Brush Pinceau(string cle) => menu.TryFindResource(cle) as Brush ?? Brushes.Gray;
        var texte = Pinceau("MenuTexte");
        var eteint = Pinceau("MenuEteint");
        var survolFond = Pinceau("MenuSurvolFond");
        var survolTexte = Pinceau("MenuSurvolTexte");

        int niveauRequis = r switch
        {
            PlanMenu.Raccourci.Pecher when !Acces.JeuOuvert("peche", Niveau) => Acces.NiveauJeu("peche"),
            PlanMenu.Raccourci.Cuisiner when !Acces.JeuOuvert("cuisine", Niveau) => Acces.NiveauJeu("cuisine"),
            _ => 0,
        };
        bool sansIngredient = r == PlanMenu.Raccourci.Cuisiner && niveauRequis == 0
                              && !_profil.Stock.Any(kv => kv.Value > 0 && Butin.Trouver(kv.Key) is { Comestible: true });
        bool actif = niveauRequis == 0 && !sansIngredient;

        var icone = new IconePixel(PlanMenu.Icone(r, EnModeTravail), actif ? texte : eteint) { Pixel = 2, HorizontalAlignment = HorizontalAlignment.Center };
        var libelle = StylePixel.Etiquette(PlanMenu.Libelle(r, EnModeTravail, niveauRequis), actif ? texte : eteint);
        libelle.HorizontalAlignment = HorizontalAlignment.Center;
        libelle.Margin = new Thickness(0, 3, 0, 0);
        var pile = new StackPanel();
        pile.Children.Add(icone);
        pile.Children.Add(libelle);
        var b = new Border
        {
            Child = pile, Padding = new Thickness(2, 4, 2, 3), Margin = new Thickness(2, 0, 2, 0), Background = Brushes.Transparent,
            Cursor = actif ? Cursors.Hand : Cursors.Arrow,
            ToolTip = sansIngredient ? "Cuisiner : il faut d'abord pêcher" : niveauRequis > 0 ? $"S'ouvre au niveau {niveauRequis}" : PlanMenu.Infobulle(r, EnModeTravail),
        };
        if (!actif) return b;

        void Peindre(bool survol)
        {
            b.Background = survol ? survolFond : Brushes.Transparent;
            icone.Couleur = libelle.Couleur = survol ? survolTexte : texte;
        }
        b.MouseEnter += (_, _) => Peindre(true);
        b.MouseLeave += (_, _) => Peindre(false);
        b.MouseLeftButtonUp += (_, e) =>
        {
            e.Handled = true;
            _gesteJusque = Maintenant + ModeTravail.GesteMs; // ce qui suit répond à ce clic
            switch (r)
            {
                case PlanMenu.Raccourci.Travail:
                    _reglages.ModeBureau = EnModeTravail ? ModeTravail.Complet : ModeTravail.Travail;
                    _reglages.Ecrire(_dossier);
                    // Le menu reste ouvert : l'icône et le libellé changent sous les yeux.
                    icone = Remplacer(pile, icone, new IconePixel(PlanMenu.Icone(r, EnModeTravail), survolTexte) { Pixel = 2, HorizontalAlignment = HorizontalAlignment.Center });
                    libelle.Texte = PlanMenu.Libelle(r, EnModeTravail);
                    b.ToolTip = PlanMenu.Infobulle(r, EnModeTravail);
                    break;
                case PlanMenu.Raccourci.Pecher:
                    menu.IsOpen = false;
                    Demarrer(Jeu.Peche, Maintenant);
                    break;
                case PlanMenu.Raccourci.Cuisiner:
                    menu.IsOpen = false;
                    Demarrer(Jeu.Cuisine, Maintenant);
                    break;
                default:
                    menu.IsOpen = false;
                    Demarrer(JeuAuHasard(), Maintenant);
                    break;
            }
        };
        return b;
    }

    private static IconePixel Remplacer(StackPanel pile, IconePixel ancienne, IconePixel nouvelle)
    {
        int i = pile.Children.IndexOf(ancienne);
        pile.Children.RemoveAt(i);
        pile.Children.Insert(i, nouvelle);
        return nouvelle;
    }

    // Quatre colonnes de même largeur.
    private sealed class UniformGrid4 : System.Windows.Controls.Primitives.UniformGrid
    {
        public UniformGrid4()
        {
            Columns = 4;
            Rows = 1;
        }
    }
}
