using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarriorAndMageProject
{
    internal enum EquipmentResult
    {
        Success,
        SlotOccupied,
        WrongSlotType,
        WrongClass,
        NoItemToUnequip
    }
}
