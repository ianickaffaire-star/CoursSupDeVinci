using System;
using System.Collections.Generic;
using System.IO;
using CoursSupDeVinci;

class Program
{
    static void Main()
    {
        #region Lecture du fichier CSV
        // On indique le chemin vers le fichier CSV contenant les informations
        const string path = @"C:\Users\sixia\OneDrive\Bureau\CoursSupDeVinci\CoursSupDeVinci\CoursSupDeVinci_C#.csv";

        // Dictionnaire qui va contenir toutes les personnes (clé = ID, valeur = Person)
        Dictionary<int, Person> persons = new Dictionary<int, Person>();

        // Lecture de toutes les lignes du fichier
        string[] lignes = File.ReadAllLines(path);

        // Boucle qui parcourt chaque ligne du fichier (sauf la première qui est l’en-tête)
        for (int i = 1; i < lignes.Length; i++)
        {
            string line = lignes[i];
            Person person = new Person(); // Création d’un objet Person

            // Découpage de la ligne en colonnes séparées par des virgules
            string[] colonnes = line.Split(',');

            // Remplissage des informations de la personne
            person.Lastname = colonnes[1];
            person.Firstname = colonnes[2];
            person.Birthdate = ConvertToDateTime(colonnes[3]);
            person.Size = int.Parse(colonnes[5]);

            // Création de l’objet Detail pour l’adresse
            string[] details = colonnes[4].Split(';');
            person.AdressDetails = new Detail(details[0], int.Parse(details[1]), details[2]);

            // Ajout de la personne dans le dictionnaire
            persons.Add(int.Parse(colonnes[0]), person);
        }
        #endregion


        #region Création d'une nouvelle classe
        // On demande à l'utilisateur les informations pour créer la classe
        Console.WriteLine("=== Création d'une nouvelle classe ===");
        Console.Write("Nom de la classe : ");
        string nomClasse = Console.ReadLine();

        Console.Write("Nom de l'école : ");
        string ecole = Console.ReadLine();

        Console.Write("Niveau : ");
        string niveau = Console.ReadLine();

        // Création de l'objet Classe avec les informations saisies
        Classe classe = new Classe(nomClasse, ecole, niveau);

        // Ajout de toutes les personnes dans la classe
        foreach (KeyValuePair<int, Person> p in persons)
        {
            classe.AjouterEleve(p.Value);
        }

        // Affichage de la classe complète
        classe.AfficherClasse();
        #endregion


        #region Exercice 4 - Recherche des plus grands de Nantes
        // Calcul de la somme des tailles et de la moyenne
        int sommeTailles = 0;
        int nombreEleves = classe.Eleves.Count;

        for (int i = 0; i < nombreEleves; i++)
        {
            sommeTailles = sommeTailles + classe.Eleves[i].Size;
        }

        double moyenne = (double)sommeTailles / nombreEleves;

        // Création d'une liste pour stocker les élèves de Nantes plus grands que la moyenne
        List<Person> plusGrandsDeNantes = new List<Person>();

        // On parcourt tous les élèves de la classe
        for (int i = 0; i < nombreEleves; i++)
        {
            Person eleve = classe.Eleves[i];

            // Condition : taille > moyenne et ville = Nantes
            if (eleve.Size > moyenne && eleve.AdressDetails.City == "Nantes")
            {
                plusGrandsDeNantes.Add(eleve);
            }
        }
        #endregion


        #region Tri manuel des élèves par taille décroissante
        // Tri des élèves avec un double for (tri à bulles)
        for (int i = 0; i < plusGrandsDeNantes.Count - 1; i++)
        {
            for (int j = i + 1; j < plusGrandsDeNantes.Count; j++)
            {
                if (plusGrandsDeNantes[i].Size < plusGrandsDeNantes[j].Size)
                {
                    // On échange les positions des deux élèves
                    Person temp = plusGrandsDeNantes[i];
                    plusGrandsDeNantes[i] = plusGrandsDeNantes[j];
                    plusGrandsDeNantes[j] = temp;
                }
            }
        }
        #endregion


        #region Affichage du résultat final
        // Affichage des personnes de Nantes plus grandes que la moyenne
        Console.WriteLine("\n=== Personnes plus grandes que la moyenne et vivant à Nantes ===\n");

        for (int i = 0; i < plusGrandsDeNantes.Count; i++)
        {
            double tailleMetre = plusGrandsDeNantes[i].Size / 100.0;
            string prenom = plusGrandsDeNantes[i].Firstname;
            Console.WriteLine((i + 1) + " - " + prenom + " - " + tailleMetre.ToString("0.00"));
        }
        #endregion
    }

    #region Méthode de conversion de date
    // Méthode pour transformer une chaîne en DateTime
    static DateTime ConvertToDateTime(string date)
    {
        if (DateTime.TryParse(date, out DateTime birthdate))
            return birthdate;
        else
            return DateTime.Now; // Si la conversion échoue, on met la date du jour
    }
    #endregion
}
