using PilouBureau;
using Xunit;

// Les lignes de sessions de la bulle, écrites en police pixel (BullePixel.cs) : jamais de chemin dans un nom (règle 4),
// chaque signe d'état a un dessin (lettre de la police ou icône du guide), un nom long se coupe par « … ».
public class LignesBulleTests
{
    private static EtatSession Session(string libelle, string id = "abc") =>
        new(id, 0, "", 0, false, "", 0, false, false, "", 0, true, Libelle: libelle);

    [Theory]
    [InlineData("site", "site")]
    [InlineData(@"C:\Users\quelqu-un\projets\site", "site")]
    [InlineData("/home/quelqu-un/projets/notes/", "notes")]
    [InlineData("  recettes  ", "recettes")]
    public void Un_nom_de_session_n_est_jamais_un_chemin(string libelle, string attendu) =>
        Assert.Equal(attendu, Statut.Nom(Session(libelle)));

    [Fact]
    public void Sans_libelle_le_debut_de_l_identifiant_suffit() =>
        Assert.Equal("session 0123abcd", Statut.Nom(Session("", "0123abcd-4567-89ef")));

    // Chaque signe que Statut et Diagnostics peuvent mettre en tête de ligne est dessiné : par la police, ou par une
    // icône du guide (assets/signes.txt).
    [Fact]
    public void Chaque_signe_d_etat_a_un_dessin()
    {
        var police = PolicePixel.Texte!;
        var signes = File.ReadAllLines(Path.Combine(Racine(), "assets", "signes.txt"))
            .Where(l => l.Length > 0 && l[0] != '#').Select(l => int.Parse(l[..l.IndexOf(' ')], System.Globalization.NumberStyles.HexNumber)).ToHashSet();
        foreach (var s in new[] { "◐", "◓", "◑", "◒", "✓", "■", "✕", "❗", "?", "⚠", "△", "⚑" })
        {
            var d = Statut.SigneBulle(s);
            int code = char.ConvertToUtf32(d, 0);
            Assert.True(police.Connu(code) || signes.Contains(code), $"« {s} » (→ « {d} ») sans dessin");
        }
    }

    [Fact]
    public void Un_nom_long_se_coupe_par_des_points_de_suspension()
    {
        var p = PolicePixel.Titre!;
        var lignes = p.Couper("un-tres-long-nom-de-dossier-de-travail", 110, 1);
        Assert.Single(lignes);
        Assert.EndsWith("…", lignes[0]);
        Assert.True(p.Largeur(lignes[0]) <= 110);
    }

    private static string Racine()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d is not null && !File.Exists(Path.Combine(d.FullName, "assets", "index.txt"))) d = d.Parent;
        return d!.FullName;
    }
}
