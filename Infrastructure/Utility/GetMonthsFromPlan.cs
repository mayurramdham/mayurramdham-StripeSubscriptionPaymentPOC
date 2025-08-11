using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Utility
{
    public static class PlanHelper
    {
        public static int GetMonthsFromPlan(string planType)
        {

            if (string.IsNullOrWhiteSpace(planType))
                throw new ArgumentException("Plan type cannot be null or empty.");

            return planType.Trim().ToLowerInvariant() switch
            {
                "basic_3_months" => 3,
                "standard_6_months" => 6,
                "premium_1_year" => 12,
                _ => throw new ArgumentException($"Unknown plan type: {planType}")
            };
        }

    }
}