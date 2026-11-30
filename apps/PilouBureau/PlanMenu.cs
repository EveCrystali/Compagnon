namespace PilouBureau;

// Le plan du menu clic droit « Sept portes » (docs/AUDIT-MENU.md, « Le menu retenu ») : rien que du texte et des
// règles, testable sans Windows. La construction WPF est dans MenuPortes.cs.
//
//   [bandeau : niveau · XP · po]                 → boutique (seule porte)
//   ── En ce moment ──   0 à 2 lignes, place fixe, seulement si quelque chose se passe
//   ── Toujours là ──    (ce titre n'apparaît que sous une zone « En ce moment »)
//   ♥ Prendre soin · ✉ Aventure… · ⚔ Expédition ▸ · ► Jouer ▸ · 📖 Journal…
//   ─────
//   ◐ Apparence ▸ · ◎ Il se montre ▸ · ◌ Il se cache ▸ · ★ Progrès ▸ · ⇄ Amis et appareils ▸ · ⚙ Réglages ▸
//   ─────
//   ◌ Se cacher 10 min · ⏻ Quitter
public enum EnCeMoment
{
    Attend,     // ✉ il est revenu d'aventure et attend la réponse
    Expedition, // ⚔ il est en expédition : voir, rappeler
    Visite,     // ↩ il est parti chez un ami : le rappeler
    Soin,       // ♥ une jauge est basse ou il boude
    Jeu,        // ■ un petit jeu est en cours : l'arrêter
}

public readonly record struct Porte(string Signe, string Titre, bool Sous);

public static class PlanMenu
{
    // La zone « En ce moment » ne dépasse jamais deux lignes : au-delà, le menu bougerait trop d'une fois à l'autre.
    public const int MomentsMax = 2;

    // Ordre de priorité fixé par l'audit : ce qui attend une réponse, puis ce qui est loin, puis le soin, puis le jeu.
    public static IReadOnlyList<EnCeMoment> Moments(bool attend, bool expedition, bool visite, bool soin, bool jeu)
    {
        var l = new List<EnCeMoment>(MomentsMax);
        void Si(bool vrai, EnCeMoment m)
        {
            if (vrai && l.Count < MomentsMax) l.Add(m);
        }
        Si(attend, EnCeMoment.Attend);
        Si(expedition, EnCeMoment.Expedition);
        Si(visite, EnCeMoment.Visite);
        Si(soin, EnCeMoment.Soin);
        Si(jeu, EnCeMoment.Jeu);
        return l;
    }

    public static string Signe(EnCeMoment m) => m switch
    {
        EnCeMoment.Attend => "✉",
        EnCeMoment.Expedition => "⚔",
        EnCeMoment.Visite => "↩",
        EnCeMoment.Soin => "♥",
        _ => "■",
    };

    public const string TitreMoment = "En ce moment";
    public const string TitreToujours = "Toujours là";

    // Les portes, dans l'ordre. Sous : la porte ouvre un sous-menu (▸) ; sinon un clic agit ou ouvre une fenêtre.
    public static readonly Porte Soin = new("♥", "Prendre soin", false);
    public static readonly Porte Aventure = new("✉", "Aventure…", false);
    public static readonly Porte Expedition = new("⚔", "Expédition", true);
    public static readonly Porte Jouer = new("►", "Jouer", true);
    public static readonly Porte Journal = new("📖", "Journal…", false);
    public static readonly Porte Apparence = new("◐", "Apparence", true);
    public static readonly Porte SeMontre = new("◎", "Il se montre", true);
    public static readonly Porte SeCache = new("◌", "Il se cache", true);
    public static readonly Porte Progres = new("★", "Progrès", true);
    public static readonly Porte Amis = new("⇄", "Amis et appareils", true);
    public static readonly Porte Reglages = new("⚙", "Réglages", true);
    public static readonly Porte Cacher = new("◌", "Se cacher 10 min", false);
    public static readonly Porte Quitter = new("⏻", "Quitter", false);

    // Trois blocs séparés par un trait : le quotidien, les réglages et suivis, la sortie.
    public static readonly IReadOnlyList<IReadOnlyList<Porte>> Blocs = new IReadOnlyList<Porte>[]
    {
        new[] { Soin, Aventure, Expedition, Jouer, Journal },
        new[] { Apparence, SeMontre, SeCache, Progres, Amis, Reglages },
        new[] { Cacher, Quitter },
    };

    // Lignes stables du premier niveau, bandeau compris (sans titres ni zone « En ce moment »).
    public static int LignesStables => 1 + Blocs.Sum(b => b.Count);

    // « Il se montre ▸ Musique », juste sous Sons : les niveaux de Musique.Niveaux, dits au féminin (« la musique »).
    public const string TitreMusique = "Musique";

    // La rangée de raccourcis, juste sous le bandeau : un raccourci, pas un déménagement (les entrées restent dans
    // « Jouer ▸ » et « Il se montre ▸ »). Icônes du guide de style (outils/sprites/icones.py), libellé court dessous en
    // capitales « petit ». La bascule « Travail » dit son état par la forme (mallette pleine / creuse) et par le libellé.
    public enum Raccourci { Pecher, Cuisiner, Hasard, Travail }

    public static readonly IReadOnlyList<Raccourci> Raccourcis = new[] { Raccourci.Pecher, Raccourci.Cuisiner, Raccourci.Hasard, Raccourci.Travail };

    public static string Icone(Raccourci r, bool travail = false) => r switch
    {
        Raccourci.Pecher => "ui-peche",
        Raccourci.Cuisiner => "ui-cuisine",
        Raccourci.Hasard => "ui-hasard",
        _ => travail ? "ui-travail" : "ui-travail-creux",
    };

    // Libellé sous l'icône : ouvert, ou le niveau qui l'ouvrira (« NIV 2 »), comme dans « Jouer ».
    public static string Libelle(Raccourci r, bool travail = false, int niveauRequis = 0) =>
        niveauRequis > 0 ? $"NIV {niveauRequis}" : r switch
        {
            Raccourci.Pecher => "PÊCHER",
            Raccourci.Cuisiner => "CUISINER",
            Raccourci.Hasard => "AU HASARD",
            _ => travail ? "TRAVAIL : OUI" : "TRAVAIL : NON",
        };

    public static string Infobulle(Raccourci r, bool travail = false) => r switch
    {
        Raccourci.Pecher => "Pêcher tout de suite",
        Raccourci.Cuisiner => "Cuisiner avec ce que tu as pêché",
        Raccourci.Hasard => "Un petit jeu au hasard",
        _ => travail ? "Pilou au bureau : travail. Un clic : retour à sa petite vie"
                     : "Pilou au bureau : complet. Un clic : seulement le travail (le reste attend)",
    };

    // « Il se montre ▸ Pilou au bureau », tout en haut (ModeTravail.cs).
    public const string TitreBureau = "Pilou au bureau";
    public static readonly IReadOnlyList<(string Nom, string Valeur)> ChoixBureau = new[]
    {
        ("Complet : toute sa petite vie", "complet"), ("Travail : seulement le travail", "travail"),
    };
    // Juste sous « Pilou au bureau » : la bulle de travail (TableauBord.cs).
    public const string TitreBulleTravail = "Bulle au travail";
    public static readonly IReadOnlyList<(string Nom, bool Valeur)> ChoixBulleTravail = new[]
    {
        ("Toujours affichée (sessions, erreurs, messages)", true), ("Comme d'habitude", false),
    };
    public static readonly IReadOnlyList<(string Nom, string Valeur)> ChoixMusique = new[]
    {
        ("Aucune", "aucune"), ("Discrète", "discrete"), ("Normale", "normale"),
    };

    // La ligne stable « Prendre soin » dit l'état, sauf quand la zone « En ce moment » le dit déjà juste au-dessus
    // (« Il a faim : prendre soin ») : pas deux fois la même phrase à deux lignes d'écart.
    public static string TitreSoin(string etat, bool dansLeMoment) => dansLeMoment ? Soin.Titre : $"{Soin.Titre} · {etat}";

    // L'état des soins dit en clair, à la suite de « Prendre soin » (« Prendre soin · il a faim »).
    public static string EtatSoins(bool vacances, bool boude, bool amadoue, bool rayonne, string? manque) =>
        vacances ? "en vacances"
        : amadoue ? "ça lui revient ☁"
        : boude ? "il boude un peu ☁"
        : manque is not null ? Manque(manque)
        : rayonne ? "il rayonne ✧ (gains ×1,2)"
        : "tout va bien";

    // Les noms de Soins.Besoins (faim, proprete, moral).
    public static string Manque(string besoin) => besoin switch
    {
        "faim" => "il a faim",
        "proprete" => "il a besoin d'un bain",
        "moral" => "il a besoin d'un câlin",
        _ => "il a besoin de toi",
    };
}
