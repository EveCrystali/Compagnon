using PilouBureau;
using Xunit;

// « Pilou au bureau : complet / travail » (Antoine, 30 novembre 2026).
public class ModeTravailTests
{
    [Fact]
    public void CompletParDefautEtChoixGarde()
    {
        Assert.Equal(ModeTravail.Complet, new Reglages().ModeBureau);
        Assert.Equal(ModeTravail.Complet, Reglages.Depuis("""{ "Taille": 1.0 }""").ModeBureau); // ancien fichier
        Assert.Equal(ModeTravail.Travail, Reglages.Depuis("""{ "ModeBureau": "travail" }""").ModeBureau);
        Assert.False(ModeTravail.Actif(null));
        Assert.True(ModeTravail.Actif("travail"));
    }

    [Theory]
    // origine, mode travail, geste récent → montré
    [InlineData(Origine.Travail, false, false, true)]
    [InlineData(Origine.Travail, true, false, true)]   // le travail passe toujours, tout de suite
    [InlineData(Origine.Pilou, false, false, true)]    // complet : tout comme avant
    [InlineData(Origine.Pilou, true, false, false)]    // travail : ce qui vient de Pilou se tait
    [InlineData(Origine.Pilou, true, true, true)]      // … sauf la réponse à un geste de la personne
    public void RegleDeTri(Origine origine, bool travail, bool geste, bool montre)
    {
        Assert.Equal(montre, ModeTravail.Montrer(origine, travail, geste));
    }

    [Fact]
    public void ConnecteursDeTravail()
    {
        foreach (var s in new[] { "github", "mail", "agenda", "editeurs" }) Assert.Equal(Origine.Travail, ModeTravail.DeSource(s));
        foreach (var s in new[] { "discord-bot", "spotify", "twitch", "youtube", "homeassistant", "", null })
            Assert.Equal(Origine.Pilou, ModeTravail.DeSource(s));
    }

    [Fact]
    public void LeCosmetiqueAttend()
    {
        Assert.False(ModeTravail.Retenu(saisie: false, travail: false));
        Assert.True(ModeTravail.Retenu(saisie: true, travail: false));
        Assert.True(ModeTravail.Retenu(saisie: false, travail: true));
    }

    [Fact]
    public void BouderieSansChiffreNiReproche()
    {
        Assert.Equal("", ModeTravail.LigneHumeur(boude: true, amadoue: false, travail: true)); // travail : rien au survol
        Assert.Equal("", ModeTravail.LigneHumeur(false, false, false));
        foreach (var l in new[] { ModeTravail.LigneHumeur(true, false, false), ModeTravail.LigneHumeur(true, true, false) })
        {
            Assert.StartsWith("☁", l);
            Assert.DoesNotContain("×", l);   // le chiffre reste dans « Prendre soin »
            Assert.DoesNotContain("gains", l);
            Assert.DoesNotContain("pardon", l); // jamais de culpabilité (LORE.md)
            Assert.Equal(l.ToLowerInvariant(), l);
        }
    }

    [Fact]
    public void EncartDuBureau()
    {
        Assert.StartsWith(ModeTravail.Signe, ModeTravail.LigneNiveau(12, 489, 575));
        Assert.Contains("niv 12 · 489/575 xp", ModeTravail.LigneNiveau(12, 489, 575)); // le compteur du bandeau
        Assert.Equal(new[] { "complet", "travail" }, PlanMenu.ChoixBureau.Select(c => c.Valeur));
        Assert.Equal(ModeTravail.Valeurs, PlanMenu.ChoixBureau.Select(c => c.Valeur));
    }
}
