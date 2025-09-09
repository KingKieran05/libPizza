using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace librairieP
{
    class Client
    {
        private string adresse;
        private string codePostale;
        private string nom;
        private string prenom;
        private string telephone;
        private string ville;

        public Client(string adresse, string codePostale, string nom, string prenom, string telephone, string ville)
        {
            this.adresse = adresse;
            this.codePostale = codePostale;
            this.nom = nom;
            this.prenom = prenom;
            this.telephone = telephone;
            this.ville = ville;
        }

        public string Adresse
        {
            get { return adresse; }
            set { adresse = value; }
        }

        public string CodePostale
        {
            get { return codePostale; }
            set { codePostale = value; }
        }

        public string Nom
        {
            get { return nom; }
            set { nom = value; }
        }

        public string Prenom
        {
            get { return prenom; }
            set { prenom = value; }
        }

        public string Telephone
        {
            get { return telephone; }
            set { telephone = value; }
        }

        public string Ville
        {
            get { return ville; }
            set { ville = value; }
        }
    }
}-*98-**9