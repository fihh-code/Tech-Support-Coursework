using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tech_Support_Library
{
    public class EquipmentRequest : SupportRequest
    {
        public Equipment Device { get; private set; }

        public override string RequestType
        {
            get { return "Оборудование"; }
        }
        public override string GetInfo()
        {
            return base.GetInfo() + $", оборудование: {Device.Name}, инвентарный номер: {Device.InventoryNumber}, расположение: {Device.Location}";
        }

        public EquipmentRequest(string description, RequestPriority priority, Equipment device) : base(description, priority)
        {
            Device = device ?? throw new ArgumentNullException(nameof(device));
        }
    }
}
