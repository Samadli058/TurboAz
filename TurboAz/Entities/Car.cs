namespace TurboAz.Entities
{
    public class Car
    {
        public int Id { get; set; }
        public string Model { get; set; } = null!;
        public bool IsNew { get; set; }
        public string BanNovu { get; set; } = null!;
        public int Yurush { get; set; }
        public int BuraxilishIli { get; set; }
        public decimal Qiymet { get; set; }
        public string YanacaqTipi { get; set; } = null!;

        public int BrandId { get; set; }
        public Brand Brand { get; set; } = null!;

        public int ColorId { get; set; }
        public Color Color { get; set; } = null!;

        public int UserId { get; set; }
        public User User { get; set; } = null!;
    }
}