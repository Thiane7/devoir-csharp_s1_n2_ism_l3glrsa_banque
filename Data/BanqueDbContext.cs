using BanqueDevoir.Models;

namespace BanqueDevoir.Data
{
    public static class BanqueDbContext
    {
        // Les listes statiques pour simuler les tables de la base de données
        public static List<Compte> Comptes { get; set; } = new List<Compte>();
        public static List<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}