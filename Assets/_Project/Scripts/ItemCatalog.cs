using UnityEngine;
namespace Greywood
{
    public class ItemCatalog:ScriptableObject
    {
        public static readonly string[] Models="Beans Water Bandage Plank Rounds MedCase Linen Scrap Herbs Receiver Hatchet Salve Knife Spear Hammer Journal Fuel Coat Rucksack Helmet Jeans Boots Belt Torch Ration Cell Fish Apple Venison FieldRifle RifleRounds SignalCharge WildBerries".Split(' ');
        public Texture2D[] icons;
        public static readonly string[] Notes={
            "Eat or cook for a larger meal.","Drink to restore thirst.","Stop bleeding and protect the wound while it recovers.","Board an opening or craft a spear.","Reload the sidearm.","Stop bleeding, clear wound condition and restore health.",
            "Combine with herbs at home.","Repair equipment or appliances.","Craft salve with cloth.","Repair the shelter transmitter.","Heavy overhead chop.","Reduce wound condition and restore health.",
            "Fast close thrust.","Long reach, slower movement.","Short, forceful strike.","Read for a local clue.","Refuel a generator.","Reduce bite damage.","Adds 12 kg of capacity.","Protect against bites.",
            "Protect your legs.","Reduces sprint fatigue.","Adds 4 kg of capacity.","Equip a brighter beam.","A prepared meal. Eat before it spoils.","Restore the high beam.","Cook this catch at a powered oven or camp stove before eating.","A ripe orchard apple. Eat while fresh or feed the orchard hen.","Raw game meat. Cook at a powered kitchen, camp stove or field fire before eating.",
            "Unlocks the field rifle. Its longer reach costs rare ammunition.","Reload the field rifle.","A fictional shock pulse that briefly staggers nearby infected. Use from pack or press U.","Fictional forest berries. Eat while fresh."};
    }
}
