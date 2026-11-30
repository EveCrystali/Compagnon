using PilouBureau;
using Xunit;

// Le bandeau mince (tête du menu, encart du survol) : un seul compteur d'XP, deux lignes au plus.
public class ProgressionBandeauTests
{
    [Fact]
    public void UnSeulCompteurCeluiDuNiveau()
    {
        // Le cas des captures d'Antoine : 3514 xp au total, niveau 12 de 3025 à 3600.
        var (dans, sur) = ProgressionBandeau.Niveau(3514, 3025, 3600);
        Assert.Equal((489, 575), (dans, sur));
        Assert.Equal((0, 575), ProgressionBandeau.Niveau(3000, 3025, 3600)); // niveau acquis gardé, XP en dessous
        Assert.Equal((575, 575), ProgressionBandeau.Niveau(4000, 3025, 3600));
    }

    [Fact]
    public void Barre()
    {
        Assert.Equal(8, ProgressionBandeau.Pleines(489, 575, 10));
        Assert.Equal(0, ProgressionBandeau.Pleines(0, 575, 10));
        Assert.Equal(10, ProgressionBandeau.Pleines(575, 575, 10));
        Assert.Equal(10, ProgressionBandeau.Pleines(0, 0, 10));
    }

    [Fact]
    public void SecondeLigneDuPlusLongAuPlusCourt()
    {
        var f = ProgressionBandeau.SecondeLigne("Codeur nocturne", new[] { "▲ Niveau 15 : Tête, Yeux, Cou", "▲ Niveau 15 : 3 rangées" });
        Assert.Equal(new[]
        {
            "« Codeur nocturne » · ▲ Niveau 15 : Tête, Yeux, Cou", "« Codeur nocturne » · ▲ Niveau 15 : 3 rangées",
            "▲ Niveau 15 : Tête, Yeux, Cou", "▲ Niveau 15 : 3 rangées", "« Codeur nocturne »",
        }, f);
        Assert.Empty(ProgressionBandeau.SecondeLigne("", Array.Empty<string>()));
        Assert.Equal(new[] { "▲ a", "▲ b" }, ProgressionBandeau.SecondeLigne("", new[] { "▲ a", "▲ b" }));
    }

    [Fact]
    public void InfobulleEnClair()
    {
        var d = ProgressionBandeau.Detail(12, 489, 575, 86, "Codeur nocturne", new[] { "▲ Niveau 15 : Tête" }, 100);
        Assert.Contains("489 / 575 xp dans ce niveau · encore 86 xp", d);
        Assert.Contains("Énergie des expéditions : 100/100", d);
    }
}
