using GestionUtilisateur.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionUtilisateur.repository
{
    internal class UserRepositoryImplementation : IUserRepository
    {
        private List<User> users = new List<User>();

          //supprimer un utilisateur
          void IUserRepository.DeleteUser(long id)
        {
            User? user = users.Find(user);
                if (user == null)
               {
                return;
               }
                else {
                users.Remove(user);
               }
        }
          
          //afficher
          List<User> IUserRepository.GetAllUser() 
        { 
            return users;
        }

          //lire
          User IUserRepository.GetUserById(long id)
        {
            User user = users.Find(user);
            return Users ;
        }
          User IUserRepository.GetUserByEmail(string Email)
        {
            throw new NotImplementedException();
        }

        //enregistrer
         void IUserRepository.Save(User user)
        {
            Users.Add(user);
        }

           //maj
          void IUserRepository.UpdateUser(User user)
        {
            throw new NotImplementedException();
        }

    }


}
