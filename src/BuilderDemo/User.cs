using System.Collections.Generic;
using System.Text;


namespace BuilderDemo
{
    public class User
    {
        public string Email { get; }
        public string FullName { get; }
        public string? Phone { get; internal set; }
        public string? Address { get; internal set; }
        public int? Age { get; internal set; }
        public Dictionary<string, string> Preferences { get; } = new();


        internal User(string email, string fullName)
        {
            Email = email;
            FullName = fullName;
        }


        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Name: {FullName}");
            sb.AppendLine($"Email: {Email}");
            if (!string.IsNullOrEmpty(Phone)) sb.AppendLine($"Phone: {Phone}");
            if (!string.IsNullOrEmpty(Address)) sb.AppendLine($"Address: {Address}");
            if (Age.HasValue) sb.AppendLine($"Age: {Age}");
            if (Preferences.Count > 0)
            {
            sb.AppendLine("Preferences:");
            foreach (var kv in Preferences) sb.AppendLine($" - {kv.Key}: {kv.Value}");
            }
            return sb.ToString();
        }
    }
}