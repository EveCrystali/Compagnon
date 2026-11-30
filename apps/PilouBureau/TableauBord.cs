namespace PilouBureau;

// La bulle de travail (Antoine, 30 novembre 2026 : « au travail, j'aurais voulu que la bulle reste toujours affichée »).
// En mode travail, avec le réglage « Bulle au travail : toujours affichée » (par défaut), la bulle ne se cache plus et
// ne montre que ce qui demande quelque chose, dans cet ordre :
//   1. les sessions d'IA qui attendent, puis celles qui travaillent ;
//   2. les premières erreurs du fichier actif (nom sans chemin, ligne, message si la case est cochée) ;
//   3. les nouveaux messages des connecteurs (Mail, mentions Discord, GitHub) : un compte, jamais le contenu ;
//   4. la prochaine réunion de l'Agenda, si elle est proche.
// Rien de ludique. Hauteur bornée : chaque section a son plafond et finit par « + n » ; au plus MaxLignes lignes.
// Quand rien n'attend : une seule ligne pâle. Sans WPF : testé (TableauBordTests).

public enum SectionBord { Sessions, Erreurs, NonLus, Reunion, Rien }

// Une ligne : signe (forme lisible sans couleur), nom en gras, texte. Ton : Attente = orange, Travail = bleu, Neutre = pâle.
public sealed record LigneBord(SectionBord Section, string Signe, string Nom, string Texte, Ton Ton);

// Les nouveaux messages d'une source depuis le dernier clic sur la bulle.
public sealed record NonLu(string Source, int Nombre, int Mentions);

public static class TableauBord
{
    public const int MaxSessions = 3;
    public const int MaxErreurs = 3;
    public const int MaxLignes = 8; // 3 sessions + 3 erreurs + 1 messages + 1 réunion
    public const int MaxMessage = 36;
    // Une réunion s'annonce 30 min avant, et reste « maintenant » 2 min après son début.
    public const double ReunionAvantMs = 30 * 60_000, ReunionApresMs = 2 * 60_000;

    public const string Rien = "rien n'attend";

    public static List<LigneBord> Composer(IReadOnlyList<LigneStatut> sessions, RapportDiagnostics? diag, bool avecNom,
        bool avecMessage, IReadOnlyList<NonLu> nonLus, double? reunionDebut, double maintenant)
    {
        var l = new List<LigneBord>();

        // 1. Sessions : celles qui attendent, puis au travail (Statut.Lignes les range déjà ainsi). Les finies n'attendent rien.
        var actives = sessions.Where(s => s.Ton is Ton.Attente or Ton.Travail).ToList();
        // Une session qui attend : son nom seul, le signe (! autorisation, ? question) et l'orange disent l'attente.
        Plafonner(l, actives.Select(s => new LigneBord(SectionBord.Sessions, s.Signe, s.Libelle, s.Ton == Ton.Attente ? "" : s.Texte, s.Ton)).ToList(),
            MaxSessions, n => $"+ {n} session{S(n)}");

        // 2. Erreurs du fichier actif.
        if (diag is { Erreurs: > 0 } d)
        {
            var fichier = avecNom ? d.Fichier : "fichier actif";
            var premieres = d.Premieres ?? Array.Empty<ErreurCode>();
            if (premieres.Count == 0)
                l.Add(new LigneBord(SectionBord.Erreurs, "⚠", fichier, d.Erreurs == 1 ? "1 erreur" : $"{d.Erreurs} erreurs", Ton.Attente));
            else
            {
                // Le fichier une fois, sur la première ligne ; les suivantes ne portent que « :ligne » (même fichier).
                var lignes = premieres.Select((e, i) => new LigneBord(SectionBord.Erreurs, "⚠",
                    e.Ligne <= 0 ? fichier : i == 0 ? $"{fichier}:{e.Ligne}" : $":{e.Ligne}",
                    avecMessage ? RapportDiagnostics.Nettoyer(e.Message, MaxMessage) : "", Ton.Attente)).ToList();
                // Les erreurs que la liste ne détaille pas (au-delà des trois premières) comptent dans « + n ».
                int caches = Math.Max(0, d.Erreurs - lignes.Count);
                Plafonner(l, lignes, MaxErreurs, n => $"+ {n} erreur{S(n)}", caches);
            }
        }

        // 3. Nouveaux messages : une seule ligne, un compte par source.
        var morceaux = nonLus.Where(n => n.Nombre > 0).Select(Morceau).ToList();
        if (morceaux.Count > 0)
            l.Add(new LigneBord(SectionBord.NonLus, "✉", "", string.Join(" · ", morceaux), Ton.Travail));

        // 4. Réunion proche.
        if (reunionDebut is { } debut && debut - maintenant <= ReunionAvantMs && maintenant - debut < ReunionApresMs)
        {
            double avant = debut - maintenant;
            var texte = avant <= 30_000 ? "réunion maintenant" : $"réunion dans {Math.Max(1, (int)Math.Ceiling(avant / 60_000))} min";
            l.Add(new LigneBord(SectionBord.Reunion, "▦", "", texte, avant <= 5 * 60_000 ? Ton.Attente : Ton.Travail));
        }

        if (l.Count == 0) l.Add(new LigneBord(SectionBord.Rien, "·", "", Rien, Ton.Neutre));
        return l.Take(MaxLignes).ToList();
    }

    // Au plus `max` lignes : au-delà, la dernière place dit « + n ».
    private static void Plafonner(List<LigneBord> sortie, List<LigneBord> lignes, int max, Func<int, string> reste, int enPlus = 0)
    {
        if (lignes.Count == 0) return;
        int total = lignes.Count + enPlus;
        int montrees = total <= max ? lignes.Count : Math.Min(lignes.Count, max - 1);
        sortie.AddRange(lignes.Take(montrees));
        int n = total - montrees;
        if (n > 0) sortie.Add(new LigneBord(lignes[0].Section, "+", "", reste(n), Ton.Neutre));
    }

    private static string Morceau(NonLu n) => n.Source switch
    {
        "mail" => $"{n.Nombre} mail{S(n.Nombre)}",
        "discord-bot" => n.Mentions > 0 ? $"{n.Mentions} mention{S(n.Mentions)} Discord" : $"{n.Nombre} Discord",
        "github" => $"{n.Nombre} GitHub",
        _ => $"{n.Nombre} {n.Source}",
    };

    private static string S(int n) => n > 1 ? "s" : "";
}

// Les nouveaux messages des connecteurs depuis le dernier clic sur la bulle : un compte par source, jamais le contenu
// ni l'expéditeur. Discord : seules les mentions comptent (un salon suivi peut bavarder sans rien demander).
public sealed class CompteurNonLus
{
    public static readonly string[] Sources = { "mail", "discord-bot", "github" };

    private readonly Dictionary<string, (int Nombre, int Mentions)> _parSource = new();
    private double? _reunion;

    public void Recevoir(EvenementPilou e)
    {
        if (e.Source == "agenda")
        {
            if (double.TryParse(e.Donnee("debut"), System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out var debut))
                _reunion = debut;
            return;
        }
        if (e.Type is not ("message" or "notification") || !Sources.Contains(e.Source)) return;
        bool mention = e.Gravite >= 1;
        if (e.Source == "discord-bot" && !mention) return;
        // Le premier relevé du Mail résume la boîte (« 📬 12 mails non lus ») : il porte son compte.
        int n = int.TryParse(e.Donnee("compte"), out var c) && c > 0 ? c : 1;
        var (nombre, mentions) = _parSource.TryGetValue(e.Source, out var v) ? v : (0, 0);
        _parSource[e.Source] = (Math.Min(999, nombre + n), Math.Min(999, mentions + (mention ? 1 : 0)));
    }

    public void Vider() => _parSource.Clear();

    public IReadOnlyList<NonLu> Liste() =>
        Sources.Where(_parSource.ContainsKey).Select(s => new NonLu(s, _parSource[s].Nombre, _parSource[s].Mentions)).ToList();

    // Le début de la prochaine réunion annoncée par l'Agenda (époque, ms), oublié une fois passée.
    public double? Reunion(double maintenant) =>
        _reunion is { } d && maintenant - d < TableauBord.ReunionApresMs ? d : null;
}
