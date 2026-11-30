using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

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

    private TextBlock? _infoNiveau;
    private StackPanel? _infoTravail;

    // Remplit l'encart (créé dans Jeux.cs) : complet, le bandeau puis nom, activité et humeur ; travail, une ligne de
    // niveau (ou rien), les sessions, l'activité et son métier, sinon « rien en cours ».
    private void RemplirEncart(StackPanel pile, string nom, int n, long xp, long suivant, string activite)
    {
        if (_infoNiveau is null)
        {
            _infoNiveau = new TextBlock { Margin = new Thickness(2, 0, 2, 2), FontSize = 11.5, FontWeight = FontWeights.SemiBold };
            _infoTravail = new StackPanel { Margin = new Thickness(2, 2, 2, 0) };
            pile.Children.Insert(0, _infoNiveau);
            pile.Children.Add(_infoTravail);
        }
        bool travail = EnModeTravail;
        _infoBandeau!.Visibility = travail ? Visibility.Collapsed : Visibility.Visible;
        _infoTexte!.Visibility = travail ? Visibility.Collapsed : Visibility.Visible;
        _infoNiveau.Visibility = travail ? Visibility.Visible : Visibility.Collapsed;
        _infoTravail!.Visibility = travail ? Visibility.Visible : Visibility.Collapsed;
        if (!travail)
        {
            var e = _profil.Soins.Base is null ? null : SoinsMaintenant();
            var humeur = e is { } s ? ModeTravail.LigneHumeur(Soins.Boudeur(s), Soins.Amadoue(s), false) : "";
            _infoTexte.Text = $"{nom} · {xp}/{suivant} xp{activite}{(humeur == "" ? "" : "\n" + humeur)}";
            return;
        }
        _infoNiveau.Text = _encartSansBandeau ? ModeTravail.Signe + " au bureau" : ModeTravail.LigneNiveau(n, xp, suivant);
        _infoTravail.Children.Clear();
        // Les sessions d'IA et d'éditeur (libellés courts, jamais de titre de fenêtre : comme la bulle).
        var (lignes, autres) = Statut.Lignes(_vivantes, Epoque, 0);
        foreach (var l in lignes) _infoTravail.Children.Add(Ligne(l));
        if (autres > 0) _infoTravail.Children.Add(Discret($"+ {autres} autre{(autres > 1 ? "s" : "")} au calme"));
        // L'activité en cours et son métier.
        var tenue = TenueAffichee;
        if (tenue != "")
        {
            var metier = Metiers.Tous.FirstOrDefault(m => m.Id == Metiers.DeActivite(tenue));
            _infoTravail.Children.Add(new TextBlock
            {
                Text = $"{Activites.Signe(tenue)} {Activites.Nom(tenue)}{(metier is null ? "" : " · " + metier.Nom)}",
                FontSize = 11.5, Margin = new Thickness(0, 2, 0, 0),
            });
        }
        if (_infoTravail.Children.Count == 0) _infoTravail.Children.Add(new TextBlock { Text = ModeTravail.RienEnCours, FontSize = 11.5 });
    }
}
