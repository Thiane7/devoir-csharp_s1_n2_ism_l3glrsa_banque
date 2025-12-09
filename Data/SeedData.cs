using BanqueDevoir.Models;

namespace BanqueDevoir.Data
{
    public static class SeedData
    {
        public static void Initialize()
        {
            
            BanqueDbContext.Comptes.Clear();
            BanqueDbContext.Transactions.Clear();

            var random = new Random();
            var now = new DateTime(2023, 12, 9); 
            for (int i = 1; i <= 5; i++)
            {
                string numeroCompte = $"C001000{i:D2}";
                string titulaire = $"Titulaire Compte {i}";
                decimal soldeInitial = (decimal)random.Next(500000, 2000000);
                
                var compte = new Compte
                {
                    NumeroCompte = numeroCompte,
                    Titulaire = titulaire,
                    TypeCompte = i % 2 == 0 ? "Courant" : "Épargne",
                    SoldeActuel = soldeInitial,
                    DateCreation = now.AddMonths(-i * 2).AddDays(i * 5),
                    Statut = i == 3 ? "Bloqué" : "Actif",
                    DateDeblocage = i == 3 ? now.AddMonths(1) : (DateTime?)null,
                    Transactions = new List<Transaction>()
                };
                
                BanqueDbContext.Comptes.Add(compte);

                
                decimal soldeCourant = compte.SoldeActuel;
                for (int j = 1; j <= 15; j++)
                {
                    string type = j % 3 == 0 ? "Retrait" : "Dépôt";
                    decimal montant = (decimal)random.Next(10000, 300000);
                    
                    if (type == "Retrait")
                    {
                        montant = -montant; 
                        if (soldeCourant + montant < 0) montant = 0; 
                    }
                    
                    soldeCourant += montant;

                    var transaction = new Transaction
                    {
                        ID = BanqueDbContext.Transactions.Count + 1,
                        NumeroCompte = numeroCompte,
                        Date = compte.DateCreation.AddDays(j * 15 + i * 2),
                        Type = type == "Retrait" ? "Retrait" : "Dépôt",
                        Montant = Math.Abs(montant), 
                        SoldeApres = soldeCourant,
                        Description = $"{type} N° {j} du compte {i}",
                        Compte = compte 
                    };

                    BanqueDbContext.Transactions.Add(transaction);
                    compte.Transactions.Add(transaction);
                }
                
                compte.SoldeActuel = soldeCourant;
            }
        }
    }
}