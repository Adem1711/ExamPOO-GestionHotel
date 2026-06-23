namespace GestionHotel;

public class Client
{
    private string nom;
    private string prenom;

    public Client(string nom, string prenom)
    {
        this.nom = nom;
        this.prenom = prenom;
    }

    public string GetNom() => nom;

    public string GetPrenom() => prenom;

    public override string ToString() => $"{prenom} {nom}";
}
