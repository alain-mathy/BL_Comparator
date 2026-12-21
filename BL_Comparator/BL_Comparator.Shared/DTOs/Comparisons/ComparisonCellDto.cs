using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Comparator.Shared.DTOs.Comparisons
{
    public class ComparisonCellDto
    {
        public string RawValue { get; set; } = "-";
        public bool IsWinner { get; set; } // Highlighted in UI if best value
    }
}
