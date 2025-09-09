using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace librairieP
{
    class Commande
    {
        private string aemporter; 
        private DateTime dateCommande;

        public Commande(string aemporter, DateTime dateCommande)
        {
            this.aemporter = aemporter;
            this.dateCommande = dateCommande;
        }

        public string Aemporter
        {
            get { return aemporter; }
            set { aemporter = value; }
        }

        public DateTime DateCommande 
        {
            get { return dateCommande; }
            set { dateCommande = value; }
        }
    }
}
