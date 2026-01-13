using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Web;

namespace WebApplication5.Models
{
    public class LoanModel
    {
        public int Id { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime? ReturnDate { get; set; } 
        public int BookId { get; set; }
        public int ReaderId { get; set; }
        public virtual BookModel Book { get; set; }
        public virtual UserModel Reader { get; set; }
    }
}