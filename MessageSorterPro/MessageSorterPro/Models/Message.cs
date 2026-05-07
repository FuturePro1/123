using System;

namespace MessageSorterPro.Models
{
    public class Message
    {
        public string Sender { get; set; }
        public string Text { get; set; }
        public DateTime Date { get; set; }
    }
}