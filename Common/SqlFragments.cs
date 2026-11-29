namespace FinTrack.API.Common;

public static class SqlFragments
{
    /// <summary>
    /// Current Balance = Opening + Income - Expenses + Transfers In - Transfers Out.
    /// Correlated sub-selects avoid join fan-out. Pass the alias of the accounts table.
    /// </summary>
    public static string AccountBalance(string alias = "a") => $@"
        ({alias}.opening_balance
          + COALESCE((SELECT SUM(CASE WHEN t.transaction_type = 'Income' THEN t.amount ELSE -t.amount END)
                      FROM transactions t
                      WHERE t.account_id = {alias}.account_id AND t.user_id = {alias}.user_id), 0)
          + COALESCE((SELECT SUM(tr.amount) FROM transfers tr
                      WHERE tr.to_account_id = {alias}.account_id AND tr.user_id = {alias}.user_id), 0)
          - COALESCE((SELECT SUM(tr.amount) FROM transfers tr
                      WHERE tr.from_account_id = {alias}.account_id AND tr.user_id = {alias}.user_id), 0))";
}
