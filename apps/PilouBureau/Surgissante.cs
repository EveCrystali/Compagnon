namespace PilouBureau;

// L'encart du survol (info-bulle de Pilou) et le menu clic droit ne se montrent jamais ensemble, et l'encart reste à
// sa propre échelle. Rien que des règles ici (testables sans Windows) ; le branchement est dans EncartSurvol.cs.
public static class Surgissante
{
    // L'encart peut-il s'ouvrir ? Jamais pendant que le menu (ou un sous-menu) est ouvert, ni juste après un appui du
    // bouton droit qui va l'ouvrir : sinon il reste derrière le menu, et le menu, lui, peut ne pas s'ouvrir du tout.
    public static bool EncartPermis(bool menuOuvert, double maintenant, double coupeJusque) =>
        !menuOuvert && maintenant >= coupeJusque;

    // Après un appui droit, l'encart reste coupé ce temps-là si le menu ne s'est finalement pas ouvert.
    public const double CoupureMs = 1500;

    // Facteur à appliquer au contenu de l'encart pour qu'il garde sa propre échelle : largeurEcran (pixels physiques),
    // largeurWpf (unités WPF) et dpi (pixels physiques par unité à l'échelle 1). 1 quand tout va bien ; jamais en dehors
    // de [1/8, 8] (une mesure aberrante ne doit pas le rendre minuscule ou géant).
    public static double Correction(double largeurEcran, double largeurWpf, double dpi)
    {
        if (!(largeurEcran > 0) || !(largeurWpf > 0) || !(dpi > 0)) return 1;
        double echelle = largeurEcran / largeurWpf / dpi;
        if (Math.Abs(echelle - 1) < 0.02) return 1;
        return Math.Clamp(1 / echelle, 0.125, 8);
    }
}
