namespace GestionHotel;

public interface IChambreFactory
{
    Chambre Creer(int numero, double prix);
}

public class ChambreSimpleFactory : IChambreFactory
{
    public Chambre Creer(int numero, double prix) =>
        new ChambreSimple(numero, prix);
}

public class ChambreDoubleFactory : IChambreFactory
{
    public Chambre Creer(int numero, double prix) =>
        new ChambreDouble(numero, prix);
}

public class ChambreSuiteFactory : IChambreFactory
{
    private readonly string services;

    public ChambreSuiteFactory(string services) => this.services = services;

    public Chambre Creer(int numero, double prix) =>
        new ChambreSuite(numero, prix, services);
}
