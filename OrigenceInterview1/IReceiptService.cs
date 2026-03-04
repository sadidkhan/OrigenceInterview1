using System;
using System.Collections.Generic;
using System.Text;

namespace OrigenceInterview1
{
    public interface IReceiptService
    {
        public Receipt GenerateReceipt(Ticket ticket);
    }
}
