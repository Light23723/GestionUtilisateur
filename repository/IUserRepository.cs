
using GestionUtilisateur.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionUtilisateur.repository
{
    internal interface IUserRepository
    {
        //definition des methodes (operation qu'on va effectuer dans la BD)
        public void Save(User user);

        public List<User> GetAllUser();

        public User GetUserById(long id);

        public User GetUserByEmail(string Email);

        public void DeleteUser(long id);

        public void UpdateUser(User user);

    }
}
