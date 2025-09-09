using System.ComponentModel.DataAnnotations.Schema;

namespace librairieP
{
    public class Pizza
    {
        private string nom;

        public Pizza(string nom)
        {
            this.nom = nom;
        }

        public string Nom
        {
            get { return nom; }
            set { nom = value; }
        }
    }
}