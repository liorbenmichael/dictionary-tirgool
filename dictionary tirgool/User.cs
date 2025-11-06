using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace dictionary_tirgool
{
    public class User
    {
        public string Username { get; set; }
        public List<string> Friends { get; private set; }
        public User(string username)
        {
            this.Username = username;
            Friends = new List<string>();
        }
        public bool AddFriend(string friendName)
        {
            if (friendName.Equals(null) || Friends.Contains(friendName))
            {
                return false;
            }
            else
            {
                Friends.Add(friendName);
                Console.WriteLine("success" + Username + friendName);
                return true;
            }
        }
        public bool RemoveFriend(string friendName)
        {
            if (Friends.Contains(friendName) && !friendName.Equals(null))
            {
                Friends.Remove(friendName);
                Console.WriteLine("succsess");
                return true;
            }
            return false;
        }
        public void PrintFriends()
        {
            Console.WriteLine("this is " + Username + "'s friends: ");
            for (int i = 0; i < Friends.Count; i++)
            {
                Console.WriteLine(Friends[i]);
            }
        }
        public Dictionary<String, List<String>> GetFriendsOfFriends(Dictionary<String, User> network)
        {
            var dic = new Dictionary<String, List<String>>();
            for(int i = 0;i<this.Friends.Count;i++)
            {
                String code = Friends[i];
                if (network.TryGetValue( code,out var user))
                { 
                    dic.Add(code, user.Friends);
                }
        
            }
            return dic;
        }


    }
}
