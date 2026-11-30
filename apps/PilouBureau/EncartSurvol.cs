using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace PilouBureau;

// L'encart du survol (info-bulle de Pilou, Jeux.cs) face au menu clic droit (règles : Surgissante.cs).
// Vu chez Antoine (30 novembre 2026) : au clic droit, l'encart restait ouvert derrière le menu, agrandi ; en essai, un
// clic droit pendant que l'encart était affiché n'ouvrait parfois pas le menu du tout. Désormais :
// - un appui du bouton droit ferme l'encart et le coupe un instant ; le menu ouvert le tient fermé ;
// - l'encart qui s'ouvre vérifie son échelle à l'écran et revient à la sienne s'il en a hérité une autre.
// Pas de SetForegroundWindow (règle 8) : rien ici ne touche au premier plan.
public sealed partial class FenetrePilou
{
    private ContextMenu? _menuClicDroit;
    private double _encartCoupeJusque = -1;

    private void BrancherEncart(ContextMenu menu)
    {
        _menuClicDroit = menu;
        void Appui(object s, MouseButtonEventArgs e)
        {
            _encartCoupeJusque = Maintenant + Surgissante.CoupureMs;
            FermerEncart();
        }
        _scene.PreviewMouseRightButtonDown += Appui;
        _bulle.PreviewMouseRightButtonDown += Appui;
        menu.Opened += (_, _) => FermerEncart();
        // L'info-bulle demande à s'ouvrir : refusée tant que le menu est là (ou juste après l'appui droit).
        _scene.ToolTipOpening += (_, e) =>
        {
            if (!Surgissante.EncartPermis(menu.IsOpen, Maintenant, _encartCoupeJusque)) e.Handled = true;
        };
    }

    private void FermerEncart()
    {
        if (_infoBulle is { IsOpen: true } b) b.IsOpen = false;
    }

    // Appelé à l'ouverture de l'encart : s'il s'affiche à une autre échelle que la sienne, son contenu est ramené.
    private void GarderEchelleEncart()
    {
        if (_infoBulle is not { Content: FrameworkElement contenu } b) return;
        if (_menuClicDroit is { IsOpen: true })
        {
            b.IsOpen = false;
            return;
        }
        Dispatcher.BeginInvoke(() =>
        {
            if (!b.IsOpen || PresentationSource.FromVisual(b) is null) return;
            b.UpdateLayout();
            double l = b.ActualWidth;
            if (l < 1) return;
            var gauche = b.PointToScreen(new Point(0, 0));
            var droite = b.PointToScreen(new Point(l, 0));
            double dpi = VisualTreeHelper.GetDpi(b).DpiScaleX;
            // La correction déjà posée fait partie de ce qu'on mesure : on la compose.
            double deja = contenu.LayoutTransform is ScaleTransform s ? s.ScaleX : 1;
            double k = Surgissante.Correction(droite.X - gauche.X, l, dpi);
            if (Math.Abs(k - 1) > 0.001) contenu.LayoutTransform = new ScaleTransform(deja * k, deja * k);
        }, System.Windows.Threading.DispatcherPriority.Loaded);
    }
}
