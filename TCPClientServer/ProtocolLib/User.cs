using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtocolLib
{
    public class User
    {
        public int Id { get; private set; }
        public string Login { get; private set; }
        public byte[] HSP { get; private set; }
        public User(int id, string login, byte[] HSP)
        {
            Id = id;
            Login = login;
            this.HSP = HSP.ToArray();
        }
    }
}
