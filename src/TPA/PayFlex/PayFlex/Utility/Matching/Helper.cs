using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXC.PayFlex.Utility.Matching
{
    class Helper
    {

        public static IList<IList<ConsolidatedClaim>> GetFirstCombination(IList<ConsolidatedClaim> claims, double transactionAmount, bool amountMustMatch = false)
        {
           // claims = claims.OrderBy(c => c.BalanceAmount).ThenBy(c => c.ServiceDate).ThenBy(c => c.ClaimNumber).ToList();
            claims = claims.OrderBy(c => c.BalanceAmount).ThenBy(c => c.ServiceDate).ThenBy(c => c.Id).ToList();

            IList<IList<ConsolidatedClaim>> allCombos = new List<IList<ConsolidatedClaim>>();

            IList<ConsolidatedClaim> newCombo = new List<ConsolidatedClaim>();
            foreach (ConsolidatedClaim claim in claims)
            {
                newCombo.Add(claim);
                


                if (amountMustMatch && ( Math.Round(newCombo.Sum( c => c.BalanceAmount), 2) ==  transactionAmount))
                {
                    allCombos.Add(newCombo);
                    break;
                }
                else
                {
                    if (Math.Round(newCombo.Sum(c => c.BalanceAmount), 2) >= transactionAmount)
                    {
                        allCombos.Add(newCombo);
                        break;
                    }
                }
                     
            }

            return allCombos;
        }


        //public static IList<IList<ConsolidatedClaim>> GetFirstCombinationOld(IList<ConsolidatedClaim> claims, double transactionAmount, bool amountMustMatch=false)
        //{

        //    double possibleCombinations = Math.Pow(2, claims.Count) - 1;
        //    int toBase = 2;

        //    IList<IList<ConsolidatedClaim>> allCombos = new List<IList<ConsolidatedClaim>>();

        //    for (int i = 1; i <= possibleCombinations; i++)
        //    {
        //        string binaryForm = Convert.ToString(i, toBase);
        //        //log.Info(binaryForm);

        //        IList<ConsolidatedClaim> newCombo = new List<ConsolidatedClaim>();
        //        for (int j = binaryForm.Length; j >= 1; j--)
        //        {
        //            int k = Convert.ToInt16(binaryForm[j - 1]);
        //            if (k == 49) //if bit is set
        //            {
        //                newCombo.Add(claims[binaryForm.Length - j]);
        //            }
        //        }

        //        if (amountMustMatch && Math.Round(newCombo.Sum(c => c.BalanceAmount),2) == transactionAmount)
        //        {
        //            allCombos.Add(newCombo);
        //            break;
        //        }
        //        else
        //        {
        //            if (Math.Round(newCombo.Sum(c => c.BalanceAmount), 2) >= transactionAmount)
        //            {
        //                allCombos.Add(newCombo);
        //                break;
        //            }
        //        }

                
        //    }

        //    return allCombos;
        //}

        

        public static IList<IList<ConsolidatedClaim>> GetAllCombinations( IList<ConsolidatedClaim> claims)
        {
            double possibleCombinations = Math.Pow(2, claims.Count) - 1;
            int toBase=2;

            IList<IList<ConsolidatedClaim>> allCombos = new List<IList<ConsolidatedClaim>>();


            for (int i = 1; i <= possibleCombinations ; i++)
            {
                string binaryForm = Convert.ToString(i, toBase);
                //log.Info(binaryForm);

                IList<ConsolidatedClaim> newCombo = new List<ConsolidatedClaim>();
                for (int j = 1; j <= binaryForm.Length; j++)
                {
                    int k = Convert.ToInt16(binaryForm[j - 1]);
                    if (k == 49) //if bit is set
                    {
                        newCombo.Add(claims[binaryForm.Length - j]);
                    }
                }
                allCombos.Add(newCombo);
            }

            return allCombos;
        }


        //public static void GetCombinations(IList<IList<ConsolidatedClaim>> currComboSoFar, IList<ConsolidatedClaim> claims, ConsolidatedClaim forClaim, IList<ConsolidatedClaim> curCombo)
        //{
        //    if (curCombo.Count() == claims.Count())
        //        return;


        //    foreach (ConsolidatedClaim claim in claims)
        //    {
        //        if (curCombo.Contains(claim))
        //        {
        //            continue;
        //        }

        //        IList<ConsolidatedClaim> newCombo = new List<ConsolidatedClaim>();
        //        foreach (ConsolidatedClaim claimInCurCombo in curCombo)
        //        {
        //            newCombo.Add(claimInCurCombo);
        //        }
        //        newCombo.Add(claim);

        //        if (!Exists(currComboSoFar, newCombo))
        //        {
        //            currComboSoFar.Add(newCombo);
        //        }

        //        GetCombinations(currComboSoFar, claims, claim, newCombo);
        //    }

        //    return;
        //}



        //public static bool Exists(IList<IList<ConsolidatedClaim>> currComboSoFar, IList<ConsolidatedClaim> newCombo)
        //{
        //    bool exists = false;

        //    foreach (List<ConsolidatedClaim> curCombo in currComboSoFar)
        //    {
        //        if (newCombo.Count() == curCombo.Count())
        //        {
        //            bool allExists = true;
        //            foreach (ConsolidatedClaim claim in newCombo)
        //            {
        //                if (!curCombo.Contains(claim))
        //                {
        //                    allExists = false;
        //                }
        //            }
        //            if (allExists)
        //            {
        //                exists = true;
        //            }
        //        }

        //    }

        //    return exists;
        //}



        public static IList<ClaimAmount> UpdateClaimBalanceForSelectedCombo(Transaction transaction, ClaimsCombo selectedCombo, IList<ConsolidatedClaim> claimsUsedFullyForSubstantiation)
        {
            //update claim balance
            double totalAmount = 0;
            //IOrderedEnumerable<ConsolidatedClaim> orderedClaims = selectedCombo.Claims.OrderByDescending(c => c.BalanceAmount);

            IOrderedEnumerable<ConsolidatedClaim> orderedClaims = selectedCombo.Claims.OrderBy(c => c.BalanceAmount).ThenBy(c => c.ServiceDate).ThenBy(c => c.ClaimNumber);


            IList<ClaimAmount> claimAmounts = new List<ClaimAmount>();
            double amountUsedFromThisClaim = 0;
            foreach (ConsolidatedClaim claim in orderedClaims)
            {
                if (totalAmount + claim.BalanceAmount <= transaction.Amount)
                {
                    amountUsedFromThisClaim = claim.BalanceAmount;
                    claimAmounts.Add(new ClaimAmount(claim.Id, amountUsedFromThisClaim));
                    claim.BalanceAmount = 0;
                    claim.FullyUsedForSubstantiation = true;
                    claimsUsedFullyForSubstantiation.Add(claim);
                    //claims.Remove(claim);
                }
                else
                {
                    amountUsedFromThisClaim = transaction.Amount - totalAmount;
                    claimAmounts.Add(new ClaimAmount(claim.Id, amountUsedFromThisClaim));
                    claim.BalanceAmount = claim.BalanceAmount - amountUsedFromThisClaim;
                }
                claim.BalanceAmount = Math.Round(claim.BalanceAmount, 2);
                totalAmount += amountUsedFromThisClaim;
            }

            return claimAmounts;
        }



        public static IList<ClaimAmount> UpdateClaimBalanceForSelectedClaim(Transaction transaction, ConsolidatedClaim claim, IList<ConsolidatedClaim> claimsUsedFullyForSubstantiation)
        {
            IList<ClaimAmount> claimAmounts = new List<ClaimAmount>();
            double amountUsedFromThisClaim = 0;
            if (claim.BalanceAmount == transaction.Amount)
            {
                amountUsedFromThisClaim = claim.BalanceAmount;
                claimAmounts.Add(new ClaimAmount(claim.Id, claim.BalanceAmount));

                //update claim status
                claim.BalanceAmount = 0;
                claim.FullyUsedForSubstantiation = true;
                claimsUsedFullyForSubstantiation.Add(claim);
            }
            else
            {
                amountUsedFromThisClaim = transaction.Amount ;
                claimAmounts.Add(new ClaimAmount(claim.Id, amountUsedFromThisClaim));
                claim.BalanceAmount = claim.BalanceAmount - amountUsedFromThisClaim;

            }
            claim.BalanceAmount = Math.Round(claim.BalanceAmount, 2);
            return claimAmounts;
        }


        public static IList<ClaimsCombo> FindComboWithMinClaims(IList<ClaimsCombo> claimCombos)
        {
            int minCountOfClaims = 0;
            IList<ClaimsCombo> combosWithMinClaims = new List<ClaimsCombo>();
            foreach (ClaimsCombo combo in claimCombos)
            {

                if (minCountOfClaims == 0)
                {
                    combosWithMinClaims.Add(new ClaimsCombo(combo.Claims));
                    minCountOfClaims = combo.Claims.Count();
                }
                else
                {
                    if (combo.Claims.Count() < minCountOfClaims)
                    {
                        combosWithMinClaims.Clear();
                        combosWithMinClaims.Add(new ClaimsCombo(combo.Claims));
                        minCountOfClaims = combo.Claims.Count();
                    }
                    else if (combo.Claims.Count() == minCountOfClaims)
                    {
                        combosWithMinClaims.Add(new ClaimsCombo(combo.Claims));

                    }
                }

            }

            return combosWithMinClaims;

        }



    }
}
