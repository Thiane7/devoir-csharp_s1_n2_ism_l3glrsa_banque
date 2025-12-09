using Microsoft.AspNetCore.Mvc;
using BanqueDevoir.Models;
using BanqueDevoir.Data;

namespace BanqueDevoir.Controllers
{
    public class CompteController : Controller
    {
        // Action par défaut: affiche le champ de saisie du numéro de compte
        public IActionResult Details(string numeroCompte, string filtreType, int page = 1)
        {
            // Constantes de pagination
            const int TransactionsParPage = 5; 

            // Si aucun numéro de compte n'est fourni, ou si la recherche échoue
            if (string.IsNullOrEmpty(numeroCompte))
            {
                // Retourne une vue simple avec seulement le champ de recherche
                ViewBag.ShowSearch = true; 
                ViewBag.NumeroCompte = "";
                return View(null);
            }

            // 1. Recherche du compte
            var compte = BanqueDbContext.Comptes
                .FirstOrDefault(c => c.NumeroCompte.Equals(numeroCompte, StringComparison.OrdinalIgnoreCase));

            if (compte == null)
            {
                // Compte non trouvé
                ViewBag.ErrorMessage = $"Le compte {numeroCompte} n'existe pas.";
                ViewBag.ShowSearch = true;
                ViewBag.NumeroCompte = numeroCompte;
                return View(null);
            }

            // 2. Récupération des transactions
            var transactions = BanqueDbContext.Transactions
                .Where(t => t.NumeroCompte == compte.NumeroCompte)
                .OrderByDescending(t => t.Date) // Afficher les plus récentes d'abord
                .ToList();

            // 3. Filtrage des transactions
            if (!string.IsNullOrEmpty(filtreType) && (filtreType == "Dépôt" || filtreType == "Retrait"))
            {
                transactions = transactions.Where(t => t.Type == filtreType).ToList();
                ViewBag.FiltreType = filtreType;
            }
            
            // 4. Calcul des statistiques
            var stats = new Statistiques
            {
                TotalDesDepots = transactions.Where(t => t.Type == "Dépôt").Sum(t => t.Montant),
                TotalDesRetraits = transactions.Where(t => t.Type == "Retrait").Sum(t => t.Montant),
                NombreDeTransactions = transactions.Count,
                DerniereTransaction = transactions.FirstOrDefault()?.Date 
            };
            
            // 5. Pagination
            var totalPages = (int)Math.Ceiling((double)transactions.Count / TransactionsParPage);
            var transactionsPagees = transactions
                .Skip((page - 1) * TransactionsParPage)
                .Take(TransactionsParPage)
                .ToList();
            
            // 6. Construction du ViewModel
            var viewModel = new CompteDetailsViewModel
            {
                Compte = compte,
                Transactions = transactionsPagees,
                Statistiques = stats,
                
                // Informations de pagination et de filtrage pour la vue
                CurrentPage = page,
                TotalPages = totalPages,
                FiltreType = filtreType ?? ""
            };

            // Masquer le champ de recherche une fois les infos trouvées
            ViewBag.ShowSearch = false;
            ViewBag.NumeroCompte = numeroCompte;

            return View(viewModel);
        }
    }
}