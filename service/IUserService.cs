using GestionUtilisateur.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionUtilisateur.service
{
    internal interface IUserService
    {
        //definition des methodes de la BD qui concerne l'utilisateur

        public void CreateUser(User user);

        public List<User> GetAllUser();

        public User GetUserById(long id);

        public void DeleteUser(long id);

        public void UpdateUser(User user);
    }
}
