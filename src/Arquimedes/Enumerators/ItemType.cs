using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Arquimedes.Enumerators
{
    [JsonConverter(typeof(StringEnumConverter))]
    public enum ItemType
    {
        Undefined,
        Misc,
        Bar,
        Weapon,
        Armor,
        Shield,
        Clothing,
        Fuel,
        Food,
        PlantFood,
        CivilizedFood,
        Corpse,
    }
}
