namespace YDS_Haritasi.Models
{
    public class Soru
    {
        public int Id { get; set; }
        public string KategoriAdi { get; set; } = string.Empty;
        public string SoruMetni { get; set; } = string.Empty;
        public string SecenekA { get; set; } = string.Empty;
        public string SecenekB { get; set; } = string.Empty;
        public string SecenekC { get; set; } = string.Empty;
        public string SecenekD { get; set; } = string.Empty;
        public string SecenekE { get; set; } = string.Empty;
        public string DogruCevap { get; set; } = string.Empty;
        public string CozumAciklamasi { get; set; } = string.Empty;
        public string ZorlukSeviyesi { get; set; } = "B2";
    }
}
