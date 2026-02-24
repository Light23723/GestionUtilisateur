using GestionUtilisateur.model;
using GestionUtilisateur.repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionUtilisateur.service
{
    internal class UserServiceImplementation : IUserService
    {
        //read only permet de 
        private readonly UserRepositoryImplementation _userRepository;
         void IUserService.CreateUser(User user)
        {
           _userRepository.Save(user);
        }

        // on se sert d'une instance de UserRepositoryImplementation
         UserServiceImplementation(UserRepositoryImplementation userRepository)
        {
            _userRepository = userRepository;
        }

          //implementation de toutes les methodes de UserService (on se base toujours sur l'userRepository)
         List<User> IUserService.GetAllUser()
        {
           return _userRepository.GetAllUser();
        }

         User IUserService.GetUserById(long id)
        {
            return _userRepository.GetUserById(id);
        }

         void IUserService.DeleteUser(long id)
        {
           return _userRepository.DeleteUser(id);
        }

         void IUserService.UpdateUser(User user)
        {
           return _userRepository.UpdateUser(User);
        }

    }
}
