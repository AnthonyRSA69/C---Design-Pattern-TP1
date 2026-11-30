using AutoNova.Creation.Domaine;

namespace AutoNova.Creation.Marches;

// Bonus : Abstract Factory. À vous de concevoir la fabrique abstraite et ses produits.
public interface IMarche
{
}

public class MarcheFrance : IMarche
{
}

public class MarcheSuisse : IMarche
{
}

#pragma warning disable CS9113 // retirer cette ligne quand le paramètre est utilisé
public class Vitrine(IMarche marche)
#pragma warning restore CS9113
{
    public string PrixAffiche(Modele modele) => throw new NotImplementedException();
}
