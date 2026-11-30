using PilouBureau;
using Xunit;

// L'encart du survol et le menu clic droit (défaut vu par Antoine le 30 novembre 2026).
public class SurgissanteTests
{
    [Fact]
    public void JamaisPendantLeMenu()
    {
        Assert.True(Surgissante.EncartPermis(menuOuvert: false, maintenant: 10_000, coupeJusque: -1));
        Assert.False(Surgissante.EncartPermis(menuOuvert: true, maintenant: 10_000, coupeJusque: -1));
        // Juste après l'appui droit, même si le menu n'est pas (encore) ouvert.
        Assert.False(Surgissante.EncartPermis(false, 10_000, 10_000 + Surgissante.CoupureMs));
        Assert.True(Surgissante.EncartPermis(false, 10_000 + Surgissante.CoupureMs, 10_000 + Surgissante.CoupureMs));
    }

    [Fact]
    public void GardeSaPropreEchelle()
    {
        Assert.Equal(1, Surgissante.Correction(354, 354, 1));
        Assert.Equal(1, Surgissante.Correction(442, 354, 1.25)); // écran à 125 % : c'est sa propre échelle
        Assert.Equal(1, Surgissante.Correction(355, 354, 1)); // arrondi
        Assert.Equal(1.0 / 3, Surgissante.Correction(1062, 354, 1), 3); // agrandi trois fois : ramené
        Assert.Equal(0.5, Surgissante.Correction(885, 354, 1.25), 3); // agrandi deux fois sur un écran à 125 %
        Assert.Equal(8, Surgissante.Correction(1, 354, 1)); // mesure aberrante : borné
        Assert.Equal(1, Surgissante.Correction(0, 354, 1));
        Assert.Equal(1, Surgissante.Correction(354, 0, 1));
    }
}
