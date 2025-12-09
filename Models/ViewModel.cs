namespace BanqueDevoir.Models
{
    // Classe pour regrouper les statistiques
    public class Statistiques
    {
        public decimal TotalDesDepots { get; set; }
        public decimal TotalDesRetraits { get; set; }
        public int NombreDeTransactions { get; set; }
        public DateTime? DerniereTransaction { get; set; }
    }

    // Modèle principal pour la page de détails
    public class CompteDetailsViewModel
    {
        public Compte Compte { get; set; } = new Compte();
        public List<Transaction> Transactions { get; set; } = new List<Transaction>();
        public Statistiques Statistiques { get; set; } = new Statistiques();
        
        // Pour la pagination et le filtrage
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public string FiltreType { get; set; } = "";
    }
}