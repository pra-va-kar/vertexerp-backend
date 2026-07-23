using System.ComponentModel.DataAnnotations;

namespace VertexERP.Domain.Enum
{
    public enum AssetType
    {
        [Display(Name = "Fixed")]
        Fix = 1,
        [Display(Name = "Consumables")]
        Consumable = 2,

        [Display(Name = "Service")]
        Service = 3,
    }

    public enum UnitType
    {
        [Display(Name = "Pieces")]
        Pieces = 1,

        [Display(Name = "Dozen")]
        Dozen = 2,

        [Display(Name = "Boxes")]
        Boxes = 3,

        [Display(Name = "Grams")]
        Grams = 4,

        [Display(Name = "Litres")]
        Litres = 5,

        [Display(Name = "Packs")]
        Packs = 6,

        [Display(Name = "Kilograms")]
        Kilograms = 7,

        [Display(Name = "Bottles")]
        Bottles = 8,

        [Display(Name = "Cartons")]
        Cartons = 9,

        [Display(Name = "Packets")]
        Packets = 10,

        [Display(Name = "Jars")]
        Jars = 11,

        [Display(Name = "Pcs")]
        Pcs = Pieces,

        [Display(Name = "Kgs")]
        Kgs = Kilograms,

        [Display(Name = "Grams (G)")]
        G = Grams,

        [Display(Name = "Litres (L)")]
        L = Litres,

        [Display(Name = "Pair")]
        Pair = 12,

        [Display(Name = "Set")]
        Set = 13,

        [Display(Name = "Meter")]
        Meter = 14,

        [Display(Name = "Roll")]
        Roll = 15
    }
}
