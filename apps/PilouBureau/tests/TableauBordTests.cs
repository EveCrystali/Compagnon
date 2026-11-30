using PilouBureau;
using Xunit;

// La bulle de travail (TableauBord.cs) : ordre des sections, plafonds et « + n », rien de ludique, une ligne pâle
// quand rien n'attend, jamais le contenu d'un message.
public class TableauBordTests
{
    private const double T = 1_000_000_000;

    private static LigneStatut S(string nom, Ton ton) => new(ton == Ton.Attente ? "❗" : "◐", nom, ton == Ton.Attente ? "attend" : "réfléchit", ton);

    private static RapportDiagnostics Diag(int erreurs, params ErreurCode[] premieres) =>
        new("vscode", "Panier.cs", erreurs, 0, "", T, premieres);

    [Fact]
    public void Rien_n_attend_une_seule_ligne_pale()
    {
        var l = TableauBord.Composer(new[] { new LigneStatut("✓", "a", "vient de finir", Ton.Fini, true) }, null, true, false,
            Array.Empty<NonLu>(), null, T);
        Assert.Equal(new[] { new LigneBord(SectionBord.Rien, "·", "", TableauBord.Rien, Ton.Neutre) }, l);
    }

    [Fact]
    public void Ordre_sessions_erreurs_messages_reunion()
    {
        var l = TableauBord.Composer(new[] { S("a", Ton.Attente), S("b", Ton.Travail) }, Diag(1, new ErreurCode(42, "CS1002: ; attendu")),
            true, true, new[] { new NonLu("mail", 3, 0), new NonLu("discord-bot", 1, 1) }, T + 8 * 60_000, T);
        Assert.Equal(new[] { SectionBord.Sessions, SectionBord.Sessions, SectionBord.Erreurs, SectionBord.NonLus, SectionBord.Reunion },
            l.Select(x => x.Section));
        Assert.Equal(("Panier.cs:42", "CS1002: ; attendu"), (l[2].Nom, l[2].Texte));
        Assert.Equal("3 mails · 1 mention Discord", l[3].Texte);
        Assert.Equal("réunion dans 8 min", l[4].Texte);
    }

    [Fact]
    public void Session_qui_attend_son_nom_seul()
    {
        // Le signe (! ou ?) et l'orange disent l'attente : toute la largeur va au nom (Antoine, 30 novembre 2026).
        var l = TableauBord.Composer(new[] { S("Claude · refonte complète du tunnel de paiement", Ton.Attente), S("api", Ton.Travail) },
            null, true, false, Array.Empty<NonLu>(), null, T);
        Assert.Equal(("Claude · refonte complète du tunnel de paiement", ""), (l[0].Nom, l[0].Texte));
        Assert.Equal(("api", "réfléchit"), (l[1].Nom, l[1].Texte));
    }

    [Fact]
    public void Plafonds_et_plus_n()
    {
        var sessions = Enumerable.Range(0, 5).Select(i => S($"s{i}", Ton.Travail)).ToList();
        var erreurs = Diag(9, new ErreurCode(1), new ErreurCode(2), new ErreurCode(3));
        var l = TableauBord.Composer(sessions, erreurs, true, false, new[] { new NonLu("github", 2, 0) }, T + 60_000, T);
        Assert.True(l.Count <= TableauBord.MaxLignes);
        var ses = l.Where(x => x.Section == SectionBord.Sessions).ToList();
        Assert.Equal(TableauBord.MaxSessions, ses.Count);
        Assert.Equal("+ 3 sessions", ses[^1].Texte);
        var err = l.Where(x => x.Section == SectionBord.Erreurs).ToList();
        Assert.Equal(TableauBord.MaxErreurs, err.Count);
        Assert.Equal("+ 7 erreurs", err[^1].Texte);
        Assert.Equal("", err[0].Texte); // sans la case « message » : la ligne seule
    }

    [Fact]
    public void Trois_erreurs_tiennent_sans_plus_n()
    {
        var l = TableauBord.Composer(Array.Empty<LigneStatut>(), Diag(3, new ErreurCode(1), new ErreurCode(2), new ErreurCode(3)),
            false, false, Array.Empty<NonLu>(), null, T);
        Assert.Equal(new[] { "fichier actif:1", ":2", ":3" }, l.Select(x => x.Nom));
    }

    [Fact]
    public void Ancien_client_sans_premieres_le_compte_seul()
    {
        var l = TableauBord.Composer(Array.Empty<LigneStatut>(), Diag(4), true, true, Array.Empty<NonLu>(), null, T);
        Assert.Equal(("Panier.cs", "4 erreurs"), (l.Single().Nom, l.Single().Texte));
    }

    [Fact]
    public void Message_coupe_court()
    {
        var l = TableauBord.Composer(Array.Empty<LigneStatut>(), Diag(1, new ErreurCode(5, new string('x', 200))), true, true,
            Array.Empty<NonLu>(), null, T);
        Assert.True(l.Single().Texte.Length <= TableauBord.MaxMessage);
    }

    [Fact]
    public void Reunion_seulement_si_proche()
    {
        NonLu[] rien = Array.Empty<NonLu>();
        Assert.Equal(TableauBord.Rien, TableauBord.Composer(Array.Empty<LigneStatut>(), null, true, false, rien, T + 45 * 60_000, T).Single().Texte);
        Assert.Equal("réunion maintenant", TableauBord.Composer(Array.Empty<LigneStatut>(), null, true, false, rien, T - 60_000, T).Single().Texte);
        Assert.Equal(TableauBord.Rien, TableauBord.Composer(Array.Empty<LigneStatut>(), null, true, false, rien, T - 5 * 60_000, T).Single().Texte);
    }

    [Fact]
    public void Compteur_un_compte_par_source_jamais_le_contenu()
    {
        var c = new CompteurNonLus();
        c.Recevoir(new EvenementPilou("mail", "notification", "📬 12 mails non lus", "", 0, 0, new Dictionary<string, string> { ["compte"] = "12" }));
        c.Recevoir(new EvenementPilou("mail", "notification", "✉ Léa", "Sujet secret"));
        c.Recevoir(new EvenementPilou("discord-bot", "message", "#salon", "bavardage", 0));      // pas une mention : ignoré
        c.Recevoir(new EvenementPilou("discord-bot", "message", "#salon", "t'a mentionné", 1));
        c.Recevoir(new EvenementPilou("meteo", "notification", "pluie"));                       // pas une source de messages
        Assert.Equal(new[] { new NonLu("mail", 13, 0), new NonLu("discord-bot", 1, 1) }, c.Liste());
        var l = TableauBord.Composer(Array.Empty<LigneStatut>(), null, true, true, c.Liste(), null, T);
        Assert.DoesNotContain("secret", l.Single().Texte);
        Assert.DoesNotContain("Léa", l.Single().Texte);
        c.Vider();
        Assert.Empty(c.Liste());
    }

    [Fact]
    public void Compteur_retient_la_reunion_de_l_agenda()
    {
        var c = new CompteurNonLus();
        c.Recevoir(new EvenementPilou("agenda", "notification", "▦ Dans 5 min", "Titre privé", 1, 0,
            new Dictionary<string, string> { ["debut"] = (T + 5 * 60_000).ToString(System.Globalization.CultureInfo.InvariantCulture) }));
        Assert.Equal(T + 5 * 60_000, c.Reunion(T));
        Assert.Null(c.Reunion(T + 10 * 60_000));
        var l = TableauBord.Composer(Array.Empty<LigneStatut>(), null, true, true, c.Liste(), c.Reunion(T), T);
        Assert.Equal(("réunion dans 5 min", Ton.Attente), (l.Single().Texte, l.Single().Ton));
    }

    [Fact]
    public void Diagnostics_lit_les_premieres_erreurs()
    {
        var r = RapportDiagnostics.Lire("""{"source":"vscode","fichier":"C:\\a\\Panier.cs","erreurs":2,"premieres":[{"ligne":4,"message":"dans C:\\a\\b\\X.cs"},{"ligne":9},{"ligne":12},{"ligne":20}]}""", 0, out _)!;
        Assert.Equal(new[] { new ErreurCode(4, "dans X.cs"), new ErreurCode(9) }, r.Premieres);
        var ancien = RapportDiagnostics.Lire("""{"source":"vs","fichier":"a.cs","erreurs":1}""", 0, out _)!;
        Assert.Empty(ancien.Premieres!);
    }

    [Fact]
    public void Bulle_au_travail_affichee_par_defaut()
    {
        Assert.True(new Reglages().BulleTravail);
        Assert.Contains(PlanMenu.ChoixBulleTravail, c => c.Valeur);
    }
}
