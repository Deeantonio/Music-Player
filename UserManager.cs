using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Runtime.Serialization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Group1__INF164
{
    [Serializable]
   public class UserManager
    {
        
        //Create and initialize a list to hold the userobject instance
        public List<User> RegUser { get; private set; } = new List<User>();

      //Registration method receives arguments passed from the register form
        public void RegisteredUser(string name, string surname, string email, string password)
        {
            //Create a user object using the user constructor that stores user iformation into the registeruser method
            User newUser = new User(name, surname, email, password);
            //Add new user to the list
            RegUser.Add(newUser);

        }
    }
}
