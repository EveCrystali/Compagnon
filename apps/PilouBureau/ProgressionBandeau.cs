namespace PilouBureau;

// Ce que dit le bandeau mince (BandeauMince.cs), sans WPF : testable. Un seul compteur d'XP, celui du niveau en
// cours (« 489/575 XP » : 489 gagnés sur les 575 du niveau) ; l'XP totale (3514) n'est plus montrée à côté, c'était le
// même avancement compté autrement.
public static class ProgressionBandeau
{
    public const int Cases = 10;

    // XP gagnée dans le niveau, et XP du niveau. de : XP du début du niveau ; a : XP du niveau suivant.
    public static (int Dans, int Sur) Niveau(int xp, int de, int a) => (Math.Clamp(xp - de, 0, Math.Max(0, a - de)), Math.Max(0, a - de));

    public static int Pleines(int dans, int sur, int cases) =>
        sur <= 0 ? cases : Math.Clamp((int)Math.Floor(dans * (double)cases / sur), 0, cases);

    // La seconde ligne, de la plus longue à la plus courte : le titre et la prochaine rangée ; sinon la rangée seule
    // (elle dit quoi faire, le titre n'est qu'honorifique : il reste dans l'infobulle) ; sinon le titre.
    public static string[] SecondeLigne(string titre, IReadOnlyList<string> suites)
    {
        var l = new List<string>();
        string t = titre == "" ? "" : $"« {titre} »";
        if (t != "") foreach (var s in suites) l.Add($"{t} · {s}");
        l.AddRange(suites);
        if (t != "") l.Add(t);
        return l.Distinct().ToArray();
    }

    // L'infobulle du bandeau : tout ce qu'il résume, en clair.
    public static string Detail(int niveau, int dans, int sur, int reste, string titre, IReadOnlyList<string> suites, int? energie)
    {
        var l = new List<string> { $"Niveau {niveau}{(titre == "" ? "" : $" · « {titre} »")}", $"{dans} / {sur} xp dans ce niveau · encore {Math.Max(0, reste)} xp" };
        if (suites.Count > 0) l.Add(suites[0]);
        if (energie is { } e) l.Add($"Énergie des expéditions : {e}/100");
        return string.Join("\n", l);
    }
}
