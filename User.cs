using LiveChartsCore.SkiaSharpView.WPF;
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
    public class User
    {
        //Constructor
        public User(string name, string surname, string email, string password)
        {
            this.Name = name;
            this.Surname = surname;
            this.Email = email;
            mPassword = password;
        }

        //Data members
        public string Name { get; set; }
        public string Surname { get; set;  }
        public string Email { get; set; }
        private string mPassword;
        

        //Property
        public string Password
        {
            get { return mPassword; }
            set { mPassword = value; }
        }
      
    }
}
