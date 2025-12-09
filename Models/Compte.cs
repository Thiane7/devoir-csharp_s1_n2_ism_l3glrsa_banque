namespace BanqueDevoir.Models
{
    public class Compte
    {
        public string NumeroCompte { get; set; } = string.Empty;
        public string Titulaire { get; set; } = string.Empty;
        public string TypeCompte { get; set; } = string.Empty; // Ex: Épargne
        public decimal SoldeActuel { get; set; }
        public DateTime DateCreation { get; set; }
        public string Statut { get; set; } = string.Empty; // Ex: Bloqué
        public DateTime? DateDeblocage { get; set; } // Nullable

        // Relation: une liste des transactions du compte
        public List<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}