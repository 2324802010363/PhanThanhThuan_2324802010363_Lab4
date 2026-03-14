using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Messaging.Common.Models;
namespace Messaging.Common.Events
{
    public class OrderPlacedEvent : EventBase
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public List<string> Items { get; set; } = new();
    }
}