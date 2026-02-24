using GestionUtilisateur.model;
using GestionUtilisateur.service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionUtilisateur.controller
{
    internal class UserController
    {
        private readonly UserService _userService;

        //
         UserController(UserServiceImplementation userService)
        {
            _userService = userService;
        }

        //
         User CreateUser(long id, String firstName, String lastName, String email)
        {
            User user = new User(id, firstName, lastName, email);
            _userService.CreateUser(user);
            return user;
        }

         User GetUserById(long id)
        {
            return _userService.GetUserById(id);
        }

         void DeleteUser(long id)
        {
            _userService.DeleteUser(id);
        }


    }
}
