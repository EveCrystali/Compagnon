using PilouBureau;
using Xunit;

// Taille de la bulle réglée à part de celle de Pilou (Placement.CransBulle, Reglages.TailleBulle) : quatre crans
// (5, 7, 10, 15 px de hauteur d'x à 100 %), pixels entiers, crans distincts, migration, pointe sur l'antenne et place
// gardée, neuf combinaisons.
public class TailleBulleTests
{
    private static readonly double[] Dpis = { 1, 1.25, 1.5, 1.75, 2, 2.5, 3 };
    private static readonly double[] TaillesPilou = { 0.75, 1.0, 1.3 };

    [Fact]
    public void A_100_pour_cent_les_crans_font_5_7_10_et_15_px_de_hauteur_d_x()
    {
        Assert.Equal(new[] { 5.0, 7, 10, 15 }, Placement.CransBulle.Select(c => Placement.HauteurXBulle(c.Taille, 1)));
        Assert.Equal(new[] { "texte", "moyenne", "texte", "texte" }, Placement.CransBulle.Select(c => Placement.Rendu(c.Taille, 1).Police));
        // Le facteur d'un rendu est bien la hauteur d'x de sa police ÷ 5, à toutes les échelles.
        foreach (var dpi in Dpis)
            foreach (var c in Placement.CransBulle)
            {
                var r = Placement.Rendu(c.Taille, dpi);
                var p = PolicePixel.Ressource(r.Police)!;
                Assert.Equal(5 * r.Facteur, p.Base - p.GlypheDe('x')!.Haut, 9);
            }
    }

    [Fact]
    public void Sans_reglage_la_bulle_prend_la_police_moyenne_quelle_que_soit_la_taille_de_Pilou()
    {
        Assert.Null(new Reglages().TailleBulle);
        Assert.Equal("Normale", Placement.Cran(null).Nom);
        Assert.Equal("moyenne", Placement.Rendu(null, 1).Police);
        foreach (var dpi in Dpis)
            Assert.Equal(Placement.EchelleBulle(Placement.DefautBulle, dpi), Placement.EchelleBulle(null, dpi));
    }

    // Migration : ce qui était enregistré garde son rendu (2 = 10 px, 3 = 15 px) ; 4 (20 px) prend le cran le plus proche.
    [Theory]
    [InlineData(1.0, "Petite")]
    [InlineData(2.0, "Grande")]
    [InlineData(3.0, "Très grande")]
    [InlineData(4.0, "Très grande")]
    [InlineData(1.4, "Normale")]
    public void Une_valeur_enregistree_garde_son_rendu(double enregistree, string cran) =>
        Assert.Equal(cran, Placement.Cran(enregistree).Nom);

    [Fact]
    public void Chaque_cran_tombe_sur_des_pixels_entiers_et_les_crans_restent_distincts()
    {
        foreach (var dpi in Dpis)
        {
            double avant = 0;
            foreach (var c in Placement.CransBulle)
            {
                int n = Placement.Rendu(c.Taille, dpi).Pixels;
                double x = Placement.HauteurXBulle(c.Taille, dpi);
                Assert.True(x > avant, $"{c.Nom} à {dpi:P0} : hauteur d'x {x}, pas plus que le cran d'avant ({avant})");
                avant = x;
                // Un pixel de bulle (bord, marge, pointe, police) : n pixels physiques, entiers.
                Assert.Equal(n, Placement.EchelleBulle(c.Taille, dpi) * dpi, 9);
                Assert.Equal(n, PolicePixel.PixelsPhysiques(1, Placement.EchelleBulle(c.Taille, dpi) * dpi));
            }
        }
    }

    // Plancher de docs/STYLE.md (7 unités de hauteur d'x) : le défaut et les crans au-dessus le tiennent ; « petite »
    // passe dessous, au choix de chacun.
    [Fact]
    public void Le_defaut_tient_le_plancher_de_lisibilite()
    {
        foreach (var dpi in Dpis)
            foreach (var c in Placement.CransBulle.Where(c => c.Taille >= Placement.DefautBulle))
                // Au plus proche en pixels entiers : 5 % de tolérance (à 150 %, 10 px physiques pour 10,5 voulus).
                Assert.True(Placement.HauteurXBulle(c.Taille, dpi) >= 7 * 0.95, $"{c.Nom} à {dpi:P0} : {Placement.HauteurXBulle(c.Taille, dpi)}");
    }

    [Fact]
    public void Le_bord_et_l_arrondi_achetes_restent_entiers()
    {
        Assert.Equal(2, Placement.EnPixelsBulle(3));
        foreach (double f in new[] { 1, 1.4 })
            foreach (int avant in new[] { 1, 2, 3, 4, 5, 6, 8 })
                Assert.InRange(Placement.EnPixelsBulle(avant, f), 1, Math.Ceiling(avant * f));
    }

    // Les combinaisons (trois tailles de Pilou × quatre crans), à chaque mise à l'échelle et dessin : la pointe tombe
    // sur l'antenne, la bulle garde sa hauteur d'avant et sa largeur maximale.
    [Fact]
    public void Petit_Pilou_grande_bulle_et_grand_Pilou_petite_bulle_restent_accroches()
    {
        foreach (var dpi in Dpis)
            foreach (bool fin in new[] { true, false })
                foreach (var t in TaillesPilou)
                    foreach (var c in Placement.CransBulle)
                    {
                        double k = Placement.Echelle(t, dpi, fin);
                        double s = Placement.EchelleBulle(c.Taille, dpi) / k, f = Placement.Rendu(c.Taille, dpi).Facteur;
                        string cas = $"Pilou {t}{(fin ? " fin" : "")}, bulle {c.Nom}, {dpi:P0}";
                        double marge = Placement.MargeQueue(s);
                        Assert.True(marge >= 0, $"{cas} : marge {marge}");
                        double centre = (marge + Placement.LargeurQueue / 2) * s;
                        Assert.True(Math.Abs(centre - Placement.CentreQueue) <= s / 2 + 1e-9, $"{cas} : pointe à {centre}");
                        double haut = (Placement.HauteurBulle + Placement.DescenteBulle + Placement.SurplusBulle(s, f)) / s;
                        Assert.True(haut >= (Placement.HauteurBulle + Placement.DescenteBulle) / Placement.UniteAvant * f - 1e-9, $"{cas} : {haut}");
                        double large = (Placement.LargeurBase + Placement.ElargiBulle(s, f)) / s;
                        Assert.True(large >= Placement.LargeurMaxBulle(f), $"{cas} : {large}");
                    }
    }

    [Fact]
    public void La_bulle_se_resserre_au_bord_de_l_ecran_sans_disparaitre()
    {
        double k = Placement.EchelleBulle(2.0, 1);
        Assert.Equal(Placement.LargeurMaxBulle(), Placement.LargeurBulleEcran(5000, k));
        Assert.Equal((300 - 4) / k, Placement.LargeurBulleEcran(300, k));
        Assert.Equal(Math.Round(60 / Placement.UniteAvant), Placement.LargeurBulleEcran(10, k));
    }
}
