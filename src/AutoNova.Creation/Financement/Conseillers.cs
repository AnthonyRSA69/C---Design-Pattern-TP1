using AutoNova.Creation.Parametres;

namespace AutoNova.Creation.Financement;

public record Proposition(string Client, string Financement, int DureeMois, decimal Mensualite, decimal CoutTotal);

// Partie A.1 : le créateur
public abstract class Conseiller
{
    protected abstract IFinancement CreerFinancement(decimal montantTtc);

    public Proposition Proposer(string client, decimal montantTtc)
    {
        var financement = CreerFinancement(montantTtc);
        return new Proposition(
            client,
            financement.Nom,
            financement.DureeMois,
            financement.Mensualite(montantTtc),
            financement.CoutTotal(montantTtc)
        );
    }
}

// Partie A.2 : les créateurs concrets
public class ConseillerParticulier : Conseiller
{
    protected override IFinancement CreerFinancement(decimal montantTtc) =>
        new PaiementComptant();
}

public class ConseillerSociete(IParametresVente parametres) : Conseiller
{
    protected override IFinancement CreerFinancement(decimal montantTtc) =>
        new CreditClassique(parametres.TauxCreditSociete,48);
}

// Partie A.3
public class ConseillerLoa : Conseiller
{
    protected override IFinancement CreerFinancement(decimal montantTtc) =>
        new LocationAvecOptionAchat();
}
