using System;


namespace BuilderDemo
{
    public class UserBuilder
    {
        private readonly User _user;


        public UserBuilder(string email, string fullName)
        {
            if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("email required");
            if (string.IsNullOrWhiteSpace(fullName)) throw new ArgumentException("full name required");


            _user = new User(email, fullName);
        }


        public UserBuilder WithPhone(string phone) { _user.Phone = phone; return this; }
        public UserBuilder WithAddress(string address) { _user.Address = address; return this; }
        public UserBuilder WithAge(int age) { _user.Age = age; return this; }
        public UserBuilder WithPreference(string key, string value) { _user.Preferences[key] = value; return this; }


        public User Build()
        {
            // validate mandatory fields (already set in ctor) and return
            return _user;
        }
    }
}