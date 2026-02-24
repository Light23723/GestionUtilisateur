// See https://aka.ms/new-console-template for more information

using GestionUtilisateur.controller;
using GestionUtilisateur.model;
using GestionUtilisateur.repository;
using GestionUtilisateur.service;


// instnciation de nouveau objet des differentes classes

UserRepositoryImplementation userRepository = new UserRepositoryImplementation();

UserServiceImplementation userService = new UserServiceImplementation(userRepository);

UserController userController = new UserController(userService);

//recuperation des donnees de l'utilisateur

Console.WriteLine("entrer l'ID d'un utilisateur");
long id = long.Parse(Console.ReadLine());

Console.WriteLine("entrer le nom d'un utilisateur");
string firstName = Console.ReadLine();

Console.WriteLine("entrer le prenom d'un utilisateur");
string lastName = Console.ReadLine();

Console.WriteLine("entrer l'email d'un utilisateur");
string email = Console.ReadLine();

// on creer un nouveau utilisateur

User user = userController.CreateUser(id, firstName, lastName, email);

// affichage de l'utilisateur
Console.WriteLine(user.ToString);

