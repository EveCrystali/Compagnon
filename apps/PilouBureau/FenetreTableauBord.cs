using System.Windows;
using System.Windows.Media;

namespace PilouBureau;

// La bulle de travail : en mode travail (avec « Bulle au travail : toujours affichée »), la bulle ne se cache plus et
// montre ce qui demande quelque chose (TableauBord.cs). Le contenu change en silence : aucune animation, aucun son à la
// mise à jour ; seules les réactions existantes (une IA qui passe en attente, une erreur de plus) restent.
public sealed partial class FenetrePilou
{
    private readonly CompteurNonLus _nonLus = new();

    private bool BulleTableau => EnModeTravail && _reglages.BulleTravail;

    // Les lignes de la bulle de travail ; la bulle reste visible, même quand rien n'attend (une ligne pâle).
    private void BulleTravail(IReadOnlyList<EtatSession> vivantes, double epoque)
    {
        // Image fixe : le signe « au travail » ne tourne pas, la bulle ne bouge pas à chaque lecture.
        var (sessions, _) = Statut.Lignes(vivantes, epoque, 0);
        var diag = _diagActifs ? _diagnostics.Courant(epoque) : null;
        var lignes = TableauBord.Composer(sessions, diag, _diagnostics.AvecNom, _diagnostics.AvecMessage, _nonLus.Liste(),
            _nonLus.Reunion(epoque), epoque);

        _lignes.Children.Clear();
        // Ce qui passe par Dire en mode travail (un nouveau mail, « ✓ propre ! ») reste en tête, quelques secondes.
        if (Maintenant < _messageJusque) _lignes.Children.Add(Phrase(_message, _messageTag == "" ? null : _messageTag));
        if (BlocNotif() is { } notif) _lignes.Children.Insert(0, notif);
        foreach (var l in lignes) _lignes.Children.Add(LigneTableau(l));
        _pileBulle.Visibility = Visibility.Visible;
        Peindre();
    }

    // --essai=tableau[:charge|une|rien] : la bulle de travail sur des données fictives (rien n'est écrit). Les sessions
    // viennent des fichiers d'état du dossier d'essai ; « charge » ajoute erreurs, messages et réunion, « une » les
    // erreurs seules, « rien » aucune donnée.
    private bool _essaiTableau;

    private void EssaiTableau(string variante)
    {
        _essaiTableau = true;
        _reglages.ModeBureau = ModeTravail.Travail;
        _reglages.BulleTravail = true;
        if (variante == "rien") return;
        var t = Epoque;
        _diagnostics.AvecMessage = true;
        _diagnostics.Recevoir(new RapportDiagnostics("vscode", "Panier.cs", 5, 1, "", t, new[]
        {
            new ErreurCode(42, "CS1002: ; attendu"), new ErreurCode(57, "CS0103: le nom « total » n'existe pas"),
            new ErreurCode(88, "CS0029: conversion impossible"),
        }));
        if (variante == "une") return;
        _nonLus.Recevoir(new EvenementPilou("mail", "notification", "📬 3 mails non lus", "", 0, t,
            new Dictionary<string, string> { ["compte"] = "3" }));
        _nonLus.Recevoir(new EvenementPilou("discord-bot", "message", "#équipe", "t'a mentionné", 1, t));
        _nonLus.Recevoir(new EvenementPilou("agenda", "notification", "▦ Dans 8 min", "", 1, t,
            new Dictionary<string, string> { ["debut"] = (t + 8 * 60_000 + 20_000).ToString(System.Globalization.CultureInfo.InvariantCulture) }));
    }

    private FrameworkElement LigneTableau(LigneBord l)
    {
        // « rien n'attend » et « + n … » : une ligne pâle, le texte porte déjà son signe.
        if (l.Ton == Ton.Neutre) return Discret(l.Texte);
        var c = Couleurs;
        Brush teinte = l.Ton == Ton.Attente ? c.Orange : c.Bleu;
        var ligne = LigneBulle(l.Signe, teinte, l.Nom, l.Texte, l.Ton == Ton.Attente ? c.Orange : c.Pale, l.Ton == Ton.Attente);
        // Une erreur : le fichier et la ligne restent entiers, c'est le message qui se coupe.
        if (l.Section == SectionBord.Erreurs && ligne is LignePixel p) p.NomMin = double.PositiveInfinity;
        return ligne;
    }
}
