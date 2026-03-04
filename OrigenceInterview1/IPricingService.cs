using System;
using System.Collections.Generic;
using System.Text;

namespace OrigenceInterview1
{
    public interface IPricingService
    {
        decimal CalculatePrice(Ticket ticket);
    }
}
