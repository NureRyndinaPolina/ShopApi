using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using ShopApi.Models;
using System.Data;

namespace ShopApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShopController : ControllerBase
    {
        private readonly string _connString;

        public ShopController(IConfiguration config)
        {
            _connString = config.GetConnectionString("DefaultConnection");
        }

        [HttpGet("goods/{id}")]
        public IActionResult GetGoodWithSales(int id)
        {
            string query = @"
                SELECT g.GOOD_ID, g.NAME, g.PRICE, g.QUANTITY AS STOCK_QTY, 
                       g.PRODUCER, g.DESCRIPTION, d.NAME AS DEPT_NAME,
                       s.SALE_ID, s.CHECK_NO, s.DATE_SALE, s.QUANTITY AS SOLD_QTY
                FROM dbo.Goods g
                LEFT JOIN dbo.Departments d ON g.DEPT_ID = d.DEPT_ID
                LEFT JOIN dbo.Sales s ON g.GOOD_ID = s.GOOD_ID
                WHERE g.GOOD_ID = @id
                ORDER BY s.DATE_SALE DESC";

            using (SqlConnection conn = new SqlConnection(_connString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                SqlDataReader reader = cmd.ExecuteReader();
                GoodDetails good = null;

                while (reader.Read())
                {
                    if (good == null)
                    {
                        good = new GoodDetails
                        {
                            GoodId = Convert.ToDecimal(reader["GOOD_ID"]),
                            Name = reader["NAME"].ToString().Trim(),
                            Price = Convert.ToDecimal(reader["PRICE"]),
                            QuantityInStock = Convert.ToDecimal(reader["STOCK_QTY"]),
                            Producer = reader["PRODUCER"] == DBNull.Value ? "" : reader["PRODUCER"].ToString().Trim(),
                            Description = reader["DESCRIPTION"] == DBNull.Value ? "" : reader["DESCRIPTION"].ToString().Trim(),
                            DepartmentName = reader["DEPT_NAME"] == DBNull.Value ? "" : reader["DEPT_NAME"].ToString().Trim()
                        };
                    }

                    if (reader["SALE_ID"] != DBNull.Value)
                    {
                        good.Sales.Add(new SaleItem
                        {
                            SaleId = Convert.ToDecimal(reader["SALE_ID"]),
                            CheckNo = Convert.ToDecimal(reader["CHECK_NO"]),
                            DateSale = Convert.ToDateTime(reader["DATE_SALE"]),
                            Quantity = Convert.ToDecimal(reader["SOLD_QTY"])
                        });
                    }
                }

                if (good == null)
                    return NotFound("Товар не знайдено");

                return Ok(good);
            }
        }

        [HttpPost("sales")]
        public IActionResult AddSale([FromBody] AddSaleRequest req)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("dbo.AddSaleByGoodName", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@GoodName", req.GoodName);
                    cmd.Parameters.AddWithValue("@CheckNo", (object)req.CheckNo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Quantity", (object)req.Quantity ?? DBNull.Value);

                    cmd.ExecuteNonQuery();
                    return Ok("Продаж успішно додано");
                }
            }
            catch (SqlException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("functions/less-than-avg")]
        public IActionResult GetLessThanAvgCount()
        {
            using (SqlConnection conn = new SqlConnection(_connString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT dbo.LESS_THAN_AVG()", conn);
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return Ok(new { count });
            }
        }

        [HttpGet("functions/expensive-goods")]
        public IActionResult GetExpensiveGoods([FromQuery] double minPrice = 20)
        {
            List<GoodShort> goods = new List<GoodShort>();

            using (SqlConnection conn = new SqlConnection(_connString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.GetGoodsMoreExpensiveThan(@minPrice)", conn);
                cmd.Parameters.AddWithValue("@minPrice", minPrice);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    goods.Add(new GoodShort
                    {
                        Name = reader["NAME"].ToString().Trim(),
                        Price = Convert.ToDecimal(reader["PRICE"]),
                        Producer = reader["PRODUCER"] == DBNull.Value ? "" : reader["PRODUCER"].ToString().Trim()
                    });
                }
            }

            return Ok(goods);
        }
    }
}