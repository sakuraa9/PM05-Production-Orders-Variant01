using MySqlConnector;
public static class Calculations
{
    public static decimal OrderTotal(MySqlConnection c,int orderId)
    {
        using var cmd=Database.Cmd(c,@"SELECT ROUND(COALESCE(SUM(l.quantity*(COALESCE(m.cost,0)+COALESCE(o.cost,0))),0),2)
        FROM order_lines l
        LEFT JOIN (SELECT n.product_id,SUM(n.norm*m.price) cost FROM material_norms n JOIN materials m ON m.id=n.material_id GROUP BY n.product_id) m ON m.product_id=l.product_id
        LEFT JOIN (SELECT n.product_id,SUM(n.hours*o.rate_hour) cost FROM operation_norms n JOIN operations o ON o.id=n.operation_id GROUP BY n.product_id) o ON o.product_id=l.product_id
        WHERE l.order_id=@id",("@id",orderId));
        return Convert.ToDecimal(cmd.ExecuteScalar());
    }
}
