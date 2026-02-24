using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionUtilisateur.model
{
    internal class User
    {
        private long _Id;
        private string _LastName;
        private string _FirstName;
        private string _Email;

        //definition des proprietes

        public long Id
        {
            get { return _Id;}
            set { _Id = value;}
        }

        public string LastName
        {
            get => _LastName;
            set => _LastName = value;
        }

        public string FirstName
        {
            get => _FirstName;
            set => _FirstName = value;
        }

        public string Email
        {
            get {return _Email;}
            set => _Email = value;
        }

        //affichage

    }
}
