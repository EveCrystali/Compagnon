namespace PilouBureau;

// « Pilou au bureau : complet / travail » (Antoine, 30 novembre 2026). Rien que des règles ici, testables sans Windows.
// En mode travail :
// - les signaux de travail passent toujours et tout de suite : une IA ou un éditeur qui attend ou a fini (lignes de la
//   bulle), un connecteur de travail (GitHub, mail, agenda, éditeurs) ;
// - ce qui vient de Pilou sans qu'on le demande (petits mots, soins et bouderie, boutique, quêtes, paliers, succès,
//   invitations aux petits jeux, retour d'aventure) ne fait ni bulle ni son ; ça reste dans « En ce moment » du menu
//   et dans le journal ;
// - ce qui répond à un geste de la personne (un clic sur Pilou, une entrée du menu) répond toujours.
// La bouderie continue d'exister et de compter ; elle n'est simplement plus dite au survol.
public enum Origine
{
    Travail, // signal de travail : IA, éditeur, connecteur de travail
    Pilou,   // vient de Pilou, sans qu'on le demande
}

public static class ModeTravail
{
    public const string Complet = "complet", Travail = "travail";
    public static readonly string[] Valeurs = { Complet, Travail };

    public static bool Actif(string? reglage) => reglage == Travail;

    // Les connecteurs dont les messages sont du travail (ids de Connecteurs/*.cs).
    public static readonly IReadOnlySet<string> SourcesTravail = new HashSet<string> { "github", "mail", "agenda", "editeurs" };

    public static Origine DeSource(string? source) =>
        source is not null && SourcesTravail.Contains(source) ? Origine.Travail : Origine.Pilou;

    // Une bulle (ou un son) peut-elle se montrer maintenant ? gesteRecent : la personne vient d'agir sur Pilou (clic,
    // menu, une de ses fenêtres) ; ce qui suit est une réponse, pas une interruption.
    public static bool Montrer(Origine origine, bool travail, bool gesteRecent) =>
        !travail || origine == Origine.Travail || gesteRecent;

    // Ce qui attend un moment calme (petits mots, saynètes, petits jeux, sons spontanés) attend aussi en mode travail :
    // rien n'est perdu, et au retour en « complet » la cadence habituelle (au plus un mot à la fois) reprend.
    public static bool Retenu(bool saisie, bool travail) => saisie || travail;

    // Durée pendant laquelle une bulle compte comme la réponse à un geste.
    public const double GesteMs = 4000;

    // ---- L'encart du survol

    // Le petit signe de forme qui dit, dans l'encart, que le mode travail est actif.
    // « ⚒ » (outils) : il a son dessin dans la police pixel (signe-outil) ; « ▣ » y serait un cadenas, qui dirait « fermé ».
    public const string Signe = "⚒";

    // En mode travail, le bandeau se réduit à une ligne : le niveau et l'XP du niveau (le même compteur que le bandeau :
    // « 489/575 », pas l'XP totale).
    public static string LigneNiveau(int niveau, int dans, int sur) => $"{Signe} au bureau · niv {niveau} · {dans}/{sur} xp";

    // Aucune session ni activité : l'encart tient en une ligne courte.
    public const string RienEnCours = "rien en cours";

    // La bouderie au survol, en mode complet : dite par Pilou, sans chiffre ni reproche (LORE.md) ; le chiffre reste
    // dans « Prendre soin ». En mode travail : rien.
    public static string LigneHumeur(bool boude, bool amadoue, bool travail) =>
        travail || !boude ? ""
        : amadoue ? "☁ ça revient… encore un câlin et je suis tout rond"
        : "☁ hmpf. je boude un peu, ça va passer";
}
