using PilouBureau;
using Xunit;

// Taille de la bulle réglée à part de celle de Pilou (Placement.EchelleBulle, Reglages.TailleBulle) : pixels entiers,
// crans distincts, plancher de lisibilité à tous les crans, pointe sur l'antenne et place gardée, neuf combinaisons.
public class TailleBulleTests
{
    private static readonly double[] Dpis = { 1, 1.25, 1.5, 1.75, 2, 2.5, 3 };
    private static readonly double[] TaillesPilou = { 0.75, 1.0, 1.3 };

    [Fact]
    public void Sans_reglage_la_bulle_prend_le_cran_Normale_quelle_que_soit_la_taille_de_Pilou()
    {
        Assert.Null(new Reglages().TailleBulle);
        Assert.Equal(("Normale", Placement.DefautBulle), Placement.CransBulle[1]);
        foreach (var dpi in Dpis)
            Assert.Equal(Placement.EchelleBulle(Placement.DefautBulle, dpi), Placement.EchelleBulle(null, dpi));
    }

    [Fact]
    public void Chaque_cran_tombe_sur_des_pixels_entiers_et_les_crans_restent_distincts()
    {
        foreach (var dpi in Dpis)
        {
            int avant = 0;
            foreach (var (nom, t) in Placement.CransBulle)
            {
                int n = Placement.PixelsBulle(t, dpi);
                Assert.True(n > avant, $"{nom} à {dpi:P0} : {n} px, pas plus que le cran d'avant ({avant})");
                avant = n;
                // Un pixel de bulle (bord, marge, pointe, police) : n pixels physiques, entiers.
                Assert.Equal(n, Placement.EchelleBulle(t, dpi) * dpi, 9);
                Assert.Equal(n, PolicePixel.PixelsPhysiques(1, Placement.EchelleBulle(t, dpi) * dpi));
            }
        }
    }

    // Plancher de docs/STYLE.md : aucun texte courant sous 7 unités de hauteur d'x. La police de la bulle a une hauteur
    // d'x de 5 pixels. Le défaut et tout cran au-dessus le respectent ; « petite » est un choix de chacun, en dessous.
    [Fact]
    public void Le_defaut_respecte_le_plancher_de_lisibilite_et_petite_reste_au_pixel_entier()
    {
        foreach (var dpi in Dpis)
        {
            foreach (var (nom, t) in Placement.CransBulle.Where(c => c.Taille >= Placement.DefautBulle))
                Assert.True(5 * Placement.EchelleBulle(t, dpi) >= 7, $"{nom} à {dpi:P0} : hauteur d'x {5 * Placement.EchelleBulle(t, dpi)}");
            Assert.True(Placement.PixelsBulle(1.0, dpi) >= 1);
        }
        // Les valeurs enregistrées depuis #174 gardent leur nom.
        Assert.Equal("Normale", Placement.CransBulle.Single(c => c.Taille == 2.0).Nom);
        Assert.Equal("Grande", Placement.CransBulle.Single(c => c.Taille == 3.0).Nom);
        Assert.Equal("Très grande", Placement.CransBulle.Single(c => c.Taille == 4.0).Nom);
    }

    [Fact]
    public void Le_bord_et_l_arrondi_achetes_restent_entiers()
    {
        Assert.Equal(2, Placement.EnPixelsBulle(3));
        foreach (int avant in new[] { 1, 2, 3, 4, 5, 6, 8 }) Assert.InRange(Placement.EnPixelsBulle(avant), 1, avant);
    }

    // Les neuf combinaisons (trois tailles de Pilou × trois tailles de bulle), à chaque mise à l'échelle et dessin :
    // la pointe tombe sur l'antenne, la bulle garde sa hauteur et sa largeur d'avant (en pixels de police).
    [Fact]
    public void Petit_Pilou_grande_bulle_et_grand_Pilou_petite_bulle_restent_accroches()
    {
        foreach (var dpi in Dpis)
            foreach (bool fin in new[] { true, false })
                foreach (var t in TaillesPilou)
                    foreach (var (nom, tb) in Placement.CransBulle)
                    {
                        double k = Placement.Echelle(t, dpi, fin);
                        double s = Placement.EchelleBulle(tb, dpi) / k;
                        string cas = $"Pilou {t}{(fin ? " fin" : "")}, bulle {nom}, {dpi:P0}";
                        double marge = Placement.MargeQueue(s);
                        Assert.True(marge >= 0, $"{cas} : marge {marge}");
                        double centre = (marge + Placement.LargeurQueue / 2) * s;
                        Assert.True(Math.Abs(centre - Placement.CentreQueue) <= s / 2 + 1e-9, $"{cas} : pointe à {centre}");
                        // Hauteur et largeur offertes (en pixels de bulle) : au moins celles d'avant.
                        double haut = (Placement.HauteurBulle + Placement.DescenteBulle + Placement.SurplusBulle(s)) / s;
                        Assert.True(haut >= (Placement.HauteurBulle + Placement.DescenteBulle) / Placement.UniteAvant - 1e-9, $"{cas} : {haut}");
                        double large = (Placement.LargeurBase + Placement.ElargiBulle(s)) / s;
                        Assert.True(large >= Placement.LargeurMaxBulle, $"{cas} : {large}");
                    }
    }

    [Fact]
    public void La_bulle_se_resserre_au_bord_de_l_ecran_sans_disparaitre()
    {
        double k = Placement.EchelleBulle(null, 1);
        Assert.Equal(Placement.LargeurMaxBulle, Placement.LargeurBulleEcran(5000, k));
        Assert.Equal((300 - 4) / k, Placement.LargeurBulleEcran(300, k));
        Assert.Equal(60 / Placement.UniteAvant, Placement.LargeurBulleEcran(10, k));
    }
}
