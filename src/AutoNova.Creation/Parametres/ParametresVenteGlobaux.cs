namespace AutoNova.Creation.Parametres;

// Partie C.1 : à transformer en Singleton
public class ParametresVenteGlobaux : IParametresVente
{
    private static int _nombreInstancesCreees;

    public static ParametresVenteGlobaux Instance => throw new NotImplementedException();

    /// <summary>Compteur de diagnostic, utilisé par les tests. Ne pas modifier.</summary>
    public static int NombreInstancesCreees => _nombreInstancesCreees;

    public ParametresVenteGlobaux()
    {
        Thread.Sleep(50);   // simule le chargement des paramètres depuis la base de données
        Interlocked.Increment(ref _nombreInstancesCreees);
    }

    public decimal TauxTva => 0.20m;
    public decimal TauxCreditSociete => 0.049m;
}
