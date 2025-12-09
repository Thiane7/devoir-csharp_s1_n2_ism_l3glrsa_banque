namespace BanqueDevoir.Models
{
    public class Transaction
    {
        public int ID { get; set; }
        public string NumeroCompte { get; set; } = string.Empty; // Clé étrangère
        public DateTime Date { get; set; }
        public string Type { get; set; } = string.Empty; // Ex: Dépôt ou Retrait
        public decimal Montant { get; set; } // Toujours positif
        public decimal SoldeApres { get; set; }
        public string Description { get; set; } = string.Empty;

        // Propriété de navigation pour la relation
        public Compte? Compte { get; set; } 
    }
}