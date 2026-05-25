using FinanceApp.Services;
using FinanceApp.UI;

var accountService = new AccountService();
var transactionService = new TransactionService(accountService);
var menuHandler = new MenuHandler(accountService, transactionService);

menuHandler.Run();