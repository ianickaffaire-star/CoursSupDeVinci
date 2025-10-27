namespace CoursSupDeVinci
{
    // Classe qui contient les informations d'adresse d'une personne
    public class Detail
    {
        #region Attributs privés
        // Rue de la personne
        private string street;

        // Code postal
        private int zipCode;

        // Ville
        private string city;
        #endregion

        #region Constructeur
        // Constructeur qui permet d'initialiser une adresse complète
        public Detail(string street, int zipCode, string city)
        {
            this.street = street;
            this.zipCode = zipCode;
            this.city = city;
        }
        #endregion

        #region Propriétés
        // Propriété pour accéder à la rue
        public string Street
        {
            get => street;
            set => street = value ?? throw new ArgumentNullException(nameof(value));
        }

        // Propriété pour accéder au code postal
        public int ZipCode
        {
            get => zipCode;
            set => zipCode = value;
        }

        // Propriété pour accéder à la ville
        public string City
        {
            get => city;
            set => city = value ?? throw new ArgumentNullException(nameof(value));
        }
        #endregion
    }
}