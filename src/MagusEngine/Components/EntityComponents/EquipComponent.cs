using System;
using Arquimedes.Enumerators;
using GoRogue.Components.ParentAware;
using MagusEngine.Bus.UiBus;
using MagusEngine.Core.Entities;
using MagusEngine.Services;

namespace MagusEngine.Components.EntityComponents
{
    public class EquipComponent : ParentAwareComponentBase<Item>
    {
        /// <summary>
        /// In what slot can this item be equiped? None means you can't equip the item
        /// </summary>
        public EquipType EquipType { get; set; }
        public ArmorType ArmorType { get; set; }
        public int Coverage { get; set; }

        public bool Equip(Actor actor)
        {
            if (EquipType == EquipType.None)
            {
                Locator.GetService<MessageBusService>()?.SendMessage<AddMessageLog>(new("This item can't be equiped!"));
                return false;
            }

            if (!actor.GetEquipment().TryAdd(actor.ActorAnatomy.Limbs.Find(l => l.LimbType.ToString() == EquipType.ToString()).Id, this))
            {
                Locator.GetService<MessageBusService>().SendMessage<AddMessageLog>(new($"{actor.Name} has already an item equiped in addHere!"));
                return false;
            }

            if (EquipType == EquipType.Hand)
            {
                Locator.GetService<MessageBusService>()?.SendMessage<AddMessageLog>(new($"{actor.Name} wields {Parent.Name}"));
            }
            else
            {
                Locator.GetService<MessageBusService>()?.SendMessage<AddMessageLog>(new($"{actor.Name} equipped {Parent.Name} in {EquipType}"));
            }

            return true;
        }

        public void Unequip(Actor actor)
        {
            // Here we need to use the stored modifiers in order to remove them.
            // Otherwise they would be "lost" in the stat forever.
            // just example code
            //c.Strength.RemoveAllModifiersFromSource(this);

            throw new NotImplementedException();
        }
    }
}
