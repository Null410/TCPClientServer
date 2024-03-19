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
        public byte[] Key { get; private set; }
        public User(int id, byte[] HSP)
        {
            Id = id;
            this.Key = HSP.ToArray();
        }
    }
    public class Session : User
    {
        public DateTime date { get; private set; }
        public Session(int id, byte[] key, DateTime date): base(id, key)
        {
            this.date = date;
        }
    }
}
