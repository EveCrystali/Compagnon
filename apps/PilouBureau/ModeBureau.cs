using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace PilouBureau;

// « Pilou au bureau : complet / travail » sur l'overlay (règles : ModeTravail.cs). Ici : l'état du mode et le « geste
// récent » (ce qui suit un clic de la personne est une réponse, pas une interruption).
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
}
