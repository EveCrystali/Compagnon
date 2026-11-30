using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace PilouBureau;

// « Pilou au bureau : complet / travail » sur l'overlay (règles : ModeTravail.cs). Ici : l'état du mode, le « geste
// récent » (ce qui suit un clic de la personne est une réponse, pas une interruption) et le contenu de l'encart du
// survol selon le mode.
public sealed partial class FenetrePilou
{
    private bool EnModeTravail => ModeTravail.Actif(_reglages.ModeBureau);

    private double _gesteJusque = -1;

    // La personne vient d'agir sur Pilou (clic sur lui ou sa bulle, entrée du menu) ou travaille dans une de ses fenêtres.
    private bool GesteRecent =>
        Maintenant < _gesteJusque || Application.Current?.Windows.OfType<Window>().Any(f => f != this && f.IsActive) == true;

    private void BrancherModeBureau(ContextMenu menu)
    {
        void Geste() => _gesteJusque = Maintenant + ModeTravail.GesteMs;
        _scene.PreviewMouseDown += (_, _) => Geste();
        _bulle.PreviewMouseDown += (_, _) => Geste();
        menu.AddHandler(MenuItem.ClickEvent, new RoutedEventHandler((_, _) => Geste()));
    }

    // --essai=bureau[:ligne|aucun] : le mode travail pour les captures de l'encart (rien n'est écrit) ; « aucun » : la
    // variante sans bandeau, pour comparer.
    private bool _encartSansBandeau;

    // ---- L'encart du survol

    private static readonly Brush PaleClair = Pinceau("#57606a");
    private TextePixel? _infoNiveau;
    private StackPanel? _infoTravail;

    // Remplit l'encart (créé dans Jeux.cs), au thème et en police pixel (« corps », plancher de lisibilité) :
    // complet, le bandeau mince puis nom, activité et humeur dite par Pilou ; travail, une ligne de niveau marquée ▣
    // (ou seulement « ▣ au bureau »), les sessions, l'activité et son métier, sinon « rien en cours ».
    private void RemplirEncart(StackPanel pile, string nom, int n, long xp, long suivant, string activite)
    {
        bool sombre = _sombre || BulleSombre;
        var texte = sombre ? Bandeau.ArgentClair : Bandeau.Encre;
        var pale = sombre ? Bandeau.Argent : PaleClair; // gris foncé du menu clair : contraste suffisant sur crème
        if (_infoNiveau is null)
        {
            _infoNiveau = StylePixel.Texte("", texte, StylePixel.Corps, true);
            _infoNiveau.Margin = new Thickness(2, 0, 2, 2);
            _infoTravail = new StackPanel { Margin = new Thickness(2, 0, 2, 0) };
            pile.Children.Insert(0, _infoNiveau);
            pile.Children.Add(_infoTravail);
        }
        bool travail = EnModeTravail;
        _infoBandeau!.Visibility = travail ? Visibility.Collapsed : Visibility.Visible;
        _infoTexte!.Visibility = travail ? Visibility.Collapsed : Visibility.Visible;
        _infoNiveau.Visibility = travail ? Visibility.Visible : Visibility.Collapsed;
        _infoTravail!.Visibility = travail ? Visibility.Visible : Visibility.Collapsed;
        _infoNiveau.Couleur = texte;
        if (!travail)
        {
            _infoTexte.Texte = $"{nom}{activite}";
            var e = _profil.Soins.Base is null ? null : SoinsMaintenant();
            var humeur = e is { } s ? ModeTravail.LigneHumeur(Soins.Boudeur(s), Soins.Amadoue(s), false) : "";
            _infoHumeur!.Texte = humeur;
            _infoHumeur.Visibility = humeur == "" ? Visibility.Collapsed : Visibility.Visible;
            return;
        }
        _infoHumeur!.Visibility = Visibility.Collapsed; // la bouderie compte toujours, elle n'est plus dite au survol
        var (dans, sur) = ProgressionBandeau.Niveau((int)xp, Profil.XpPourNiveau(n), Profil.XpPourNiveau(n + 1));
        _infoNiveau.Texte = _encartSansBandeau ? ModeTravail.Signe + " au bureau" : ModeTravail.LigneNiveau(n, dans, sur);
        _infoTravail.Children.Clear();
        TextePixel Ligne(string t, Brush c, bool gras = false)
        {
            var l = StylePixel.Texte(t, c, StylePixel.Corps, gras);
            l.MaxLignes = 1;
            l.Margin = new Thickness(0, -3, 0, 0);
            return l;
        }
        // Les sessions d'IA et d'éditeur : libellés courts, jamais de titre de fenêtre (comme la bulle).
        var (lignes, autres) = Statut.Lignes(_vivantes, Epoque, 0);
        foreach (var l in lignes)
        {
            var couleur = l.Ton == Ton.Attente ? Bandeau.OrangePo : l.Ton == Ton.Travail || l.Nouveau ? Bandeau.BleuXp : pale;
            _infoTravail.Children.Add(Ligne($"{l.Signe} {(l.Libelle == "" ? "" : l.Libelle + " · ")}{l.Texte}", couleur, l.Ton == Ton.Attente));
        }
        if (autres > 0) _infoTravail.Children.Add(Ligne($"+ {autres} autre{(autres > 1 ? "s" : "")} au calme", pale));
        // L'activité en cours et son métier.
        var tenue = TenueAffichee;
        if (tenue != "")
        {
            var metier = Metiers.Tous.FirstOrDefault(m => m.Id == Metiers.DeActivite(tenue));
            _infoTravail.Children.Add(Ligne($"{Activites.Signe(tenue)} {Activites.Nom(tenue)}{(metier is null ? "" : " · " + metier.Nom)}", texte));
        }
        if (_infoTravail.Children.Count == 0) _infoTravail.Children.Add(Ligne(ModeTravail.RienEnCours, pale));
    }
}
