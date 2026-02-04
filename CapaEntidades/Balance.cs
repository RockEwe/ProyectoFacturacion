using System;

namespace CapaEntidades
{
    public class Balance
    {
        public decimal InventoryValue { get; set; }
        public decimal SalesValue { get; set; }
        public decimal BalanceValue { get; set; } // positivo = ganancia; negativo = pérdida/inversión mayor
    }
}