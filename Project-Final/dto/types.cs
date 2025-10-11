record CardDetails(string cardNumber, string expirationDate, string CVC);
record AccountInfo(string firstName, string lastName, CardDetails cardDetails);
record Transaction(DateTime TransactionDate, string transactionType, double amountGEL, double amountUSD, double amountEUR);