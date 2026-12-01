using AutoNova.Creation.Domaine;
using AutoNova.Creation.Parametres;
using System.Text;

namespace AutoNova.Creation.Configurateur;

/// <summary>Les étapes de configuration d'un véhicule (le Builder). TResultat : ce que produit le builder.</summary>
public interface IConfigurateur<out TResultat>
{
    void PourModele(Modele modele);
    void EnCouleur(string couleur);
    void AvecOption(Option option);
    TResultat Resultat();
}

public sealed record Configuration(Modele Modele, string Couleur, IReadOnlyList<Option> Options,
    decimal PrixHt, decimal PrixTtc);

// Partie B.1 : le builder qui produit une Configuration validée et chiffrée
public class ConfigurationBuilder(IParametresVente parametres) : IConfigurateur<Configuration>
{
    private Modele? _modele;
    private string _couleur = "blanc";
    private readonly List<Option> _options = new();

    public void PourModele(Modele modele) => _modele = modele;
    public void EnCouleur(string couleur) => _couleur = couleur;

    public void AvecOption(Option option)
    {
        if (_options.Contains(option) == false) _options.Add(option);
    }

    public Configuration Resultat()
    {
        if (_modele == null) throw new InvalidOperationException("Aucun modèle n'a été choisi");

        foreach (var option in _options)
        {
            if (option.ReserveeA != null && option.ReserveeA != _modele.Type)
                throw new InvalidOperationException( $"L'option {option.Libelle} est réservé à un autre type de vehicule");
        }

        decimal totalOptions = 0m;
        foreach (var opt in _options) totalOptions += opt.PrixHt;

        decimal prixHt = _modele.PrixHt + totalOptions;
        decimal prixTtc = Math.Round(prixHt * (1 + parametres.TauxTva), 2);

        return new Configuration(_modele, _couleur, _options.ToList(), prixHt, prixTtc);
    }
}

// Partie B.3 : un second builder, autre représentation des mêmes étapes
public class FicheTexteBuilder : IConfigurateur<string>
{
    private string? _modele;
    private string _couleur = "blanc";
    private readonly List<string> _option = new();

    public void PourModele(Modele modele) => _modele = modele.Nom;
    public void EnCouleur(string couleur) => _couleur = couleur;
    public void AvecOption(Option option) => _option.Add(option.Libelle);
    public string Resultat() 
    {
        string Res = $"{_modele} · " + $"{_couleur}\n";
        foreach (var opt in _option)
        {
            Res = Res + $"+ {opt}\n";
        }
        return Res.TrimEnd('\n');
    }
}

// Partie B.2 : le directeur
public class Packs
{
    public TResultat Famille<TResultat>(IConfigurateur<TResultat> configurateur, Modele modele)
    {
        configurateur.PourModele(modele);
        configurateur.EnCouleur("gris");
        configurateur.AvecOption(Catalogue.Gps);
        configurateur.AvecOption(Catalogue.Attelage);
        return configurateur.Resultat();
    }
        

    public TResultat Urbain<TResultat>(IConfigurateur<TResultat> configurateur, Modele modele)
    {
        configurateur.PourModele(modele);
        configurateur.EnCouleur("blanc");
        configurateur.AvecOption(Catalogue.Gps);
        configurateur.AvecOption(Catalogue.TopCase);
        return configurateur.Resultat();
    }
}
