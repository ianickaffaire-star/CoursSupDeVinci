using CoursSupDeVinci;

// Classe qui représente une personne avec ses informations personnelles
public class Person
{
    #region Attributs privés
    // Prénom de la personne
    private string firstname;

    // Nom de la personne
    private string lastname;
    
    // Date de naissance
    private DateTime birthdate;
    
    // Détails de l'adresse (rue, code postal, ville)
    private Detail adressDetails;
    
    // Taille en centimètres
    private int size;
    #endregion

    #region Propriétés
    // Permet d'accéder à l'adresse complète
    public Detail AdressDetails
    {
        get => adressDetails;
        set => adressDetails = value ?? throw new ArgumentNullException(nameof(value));
    }

    // Permet d'accéder ou modifier le prénom
    public string Firstname
    {
        get => firstname;
        set => firstname = value ?? throw new ArgumentNullException(nameof(value));
    }

    // Permet d'accéder ou modifier le nom
    public string Lastname
    {
        get => lastname;
        set => lastname = value ?? throw new ArgumentNullException(nameof(value));
    }

    // Permet d'accéder ou modifier la date de naissance
    public DateTime Birthdate
    {
        get => birthdate;
        set => birthdate = value;
    }
    
    // Permet d'accéder ou modifier la taille
    public int Size
    {
        get => size;
        set => size = value;
    }
    #endregion

    #region Méthodes
    // Calcule l'âge de la personne en fonction de sa date de naissance
    public int getYearsOld()
    {
        DateTime today = DateTime.Today; // Date du jour

        int years = today.Year - birthdate.Year; // Différence en années

        // Si l'anniversaire n'est pas encore passé cette année, on retire 1
        if (today.Month < birthdate.Month || (today.Month == birthdate.Month && today.Day < birthdate.Day))
        {
            years--;
        }
        
        return years;
    }
    #endregion
}