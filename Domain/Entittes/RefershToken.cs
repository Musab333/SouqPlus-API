using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enitites
{
    public class RefershToken
    {
        public int RefershTokenId { get; set; }
        public string Token { get; set; }
        public DateTime ExpiryDate { get; set; }
        //public DateTime Created { get; set; }
        //public string CreatedByIp { get; set; }
        //public DateTime? Revoked { get; set; }
        //public string RevokedByIp { get; set; }
        //public string ReplacedByToken { get; set; }

        // User Enitite
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
