using System;
using System.Collections.Generic;
using Arquimedes.Enumerators;
using MagusEngine.Core.Entities.Base;
using MagusEngine.Core.Entities.Interfaces;
using MagusEngine.Core.WorldStuff.History;
using MagusEngine.Serialization;
using MagusEngine.Serialization.EntitySerialization;
using MagusEngine.Systems;
using MagusEngine.Systems.Physics;
using MagusEngine.Utils;
using MagusEngine.Utils.Extensions;
using Newtonsoft.Json;
using SadRogue.Primitives;

namespace MagusEngine.Core.Entities
{
    /// <summary>
    /// Item: Describes things that can be picked up or used by actors, or destroyed on the map.
    /// </summary>
    [JsonConverter(typeof(ItemJsonConverter))]
    public class Item : MagiEntity
    {
        // physical condition of item, in percent 100 = item undamaged 0 = item is destroyed
        public int Condition { get; set; }
        public bool Broken => Condition > 0;

        /// <summary>
        /// In KG
        /// </summary>
        public override double Weight
        {
            get
            {
                return MathMagi.GetWeightWithDensity(Material?.Density ?? 0, Volume);
            }
        }
        public override int Volume => Length * Height * Broadness;

        /// <summary>
        /// The damage that an item will deal if hitting someone with it, should alway be 1.
        /// </summary>
        public int BaseDmg { get; set; } = 0;

        /// <summary>
        /// How fast the item is to attack, heavier items and lenghtier item suffer
        /// </summary>
        public int SpeedOfAttack { get; set; } = 100;

        /// <summary>
        /// The type of damage the item deals, should be default of blunt type
        /// </summary>
        public DamageTypes ItemDamageType { get; set; } = DamageTypes.Blunt;

        /// <summary>
        /// Actives that the item can do.
        /// </summary>
        public List<IActivable> UseAction { get; set; }
        public List<Trait> Traits { get; set; }
        public List<Quality> Qualities { get; set; }
        public string ItemId { get; set; }
        public WeaponType WeaponType { get; set; } = WeaponType.Misc;

        public Material? Material { get; set; }
        public List<Legend> Legends { get; set; }
        public ItemType ItemType { get; set; }
        public List<Attack> Attacks { get; set; }
        public Limb HeldLimb { get; set; }
        public Trait? MaterialTrait { get; set; }
        public MaterialType? MaterialType { get; set; }
        public string ObjectName { get; set; }

        // By default, a new Item is sized 1x1, with a weight of 1, and at 100% condition
        public Item(Color foreground, Color background, string name, int glyph, Point coord, int volume,
            int condition = 100, int layer = (int)MapLayer.ITEMS,
            string materialId = "null") :
            base(foreground, background, glyph, coord, layer)
        {
            Volume = volume;
            Condition = condition;
            ObjectName = name;
            if (!materialId.IsNullOrEmpty())
                ConfigureMaterial(materialId);
            else
                Name = name;
            UseAction = [];
            Traits = [];
            Qualities = [];
            Legends = [];
            Attacks = [];
        }

        public Item ConfigureMaterial(string name, Material material, bool resetColor = false)
        {
            ArgumentNullException.ThrowIfNull(material);
            Material = material;
            Name = Material?.ReturnNameFromMaterial(name) ?? "BUGGED!";
            if (SadCell is not null && resetColor)
            {
                MagiColorSerialization foreground = new(material.Color);
                SadCell.AppearanceSingle!.Appearance.Foreground = foreground.Color;
            }
            return this;
        }

        public Item ConfigureMaterial(string materialId) => ConfigureMaterial(ObjectName, DataManager.QueryMaterial(materialId));

        public Item ConfigureMaterial(Material? material) => ConfigureMaterial(ObjectName, material, true);

        public Item? ConfigurePoint(Point point)
        {
            Position = point;
            return this;
        }


        public double DamageWhenItemStrikes(int itemAcceleration)
        {
            return (PhysicsSystem.CalculateMomentum(Weight, itemAcceleration) + BaseDmg) * QualityMultiplier();
        }

        public double QualityMultiplier()
        {
            return Qualities.Find(i => i.QualityType is QualityType.ItemQuality).QualitySuitabiliy * 0.3;
        }

        public override Material GetMaterial()
        {
            return Material;
        }

        public override string ToString()
        {
            return $"{Name}";
        }
    }

    public class ItemData
    {
    }

    public class ItemParts
    {
        
    }
}
