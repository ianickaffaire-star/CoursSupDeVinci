using System.Collections.Generic;

namespace CoursSupDeVinci
{
    // Classe qui représente une classe d'école avec ses élèves
    public class Classe
    {
        #region Attributs publics
        // Nom de la classe (ex : Informatique B2)
        public string Nom;

        // Nom de l'école (ex : Sup de Vinci)
        public string Ecole;

        // Niveau d'étude (ex : Bachelor 2)
        public string Niveau;

        // Liste des élèves de la classe
        public List<Person> Eleves;
        #endregion

        #region Constructeur
        // Constructeur : il permet de créer une nouvelle classe avec un nom, une école et un niveau
        public Classe(string nom, string ecole, string niveau)
        {
            Nom = nom;
            Ecole = ecole;
            Niveau = niveau;
            Eleves = new List<Person>(); // Création d'une liste vide d'élèves
        }
        #endregion

        #region Méthodes publiques
        // Ajoute un élève dans la liste des élèves
        public void AjouterEleve(Person p)
        {
            Eleves.Add(p);
        }

        // Affiche le contenu de la classe (nom, école, niveau et la liste des élèves)
        public void AfficherClasse()
        {
            Console.WriteLine("Nom de la classe : " + Nom);
            Console.WriteLine("École : " + Ecole);
            Console.WriteLine("Niveau : " + Niveau);
            Console.WriteLine("\nListe des élèves :");

            // Parcourt la liste des élèves et affiche chacun d’eux
            for (int i = 0; i < Eleves.Count; i++)
            {
                Console.WriteLine("- " + Eleves[i].Firstname + " " + Eleves[i].Lastname);
            }
        }
        #endregion
    }
}