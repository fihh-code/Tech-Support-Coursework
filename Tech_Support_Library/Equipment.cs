using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tech_Support_Library
{
    public class Equipment
    {
        public string InventoryNumber { get; private set; }
        public string Name { get; private set; }
        public string Location { get; private set; }

        public void ChangeInfo(string name, string location)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(location))
                throw new ArgumentException("Сведения об оборудовании не заполнены");

            Name = name.Trim();
            Location = location.Trim();
        }

        public Equipment(string inventoryNumber, string name, string location)
        {
            if (string.IsNullOrWhiteSpace(inventoryNumber) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(location))
            {
                throw new ArgumentException("Сведения об оборудовании не заполнены");
            }

            InventoryNumber = inventoryNumber.Trim();
            Name = name.Trim();
            Location = location.Trim();
        }
    }
}
