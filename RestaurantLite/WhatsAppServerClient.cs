using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestaurantLite
{
    public static class WhatsAppServerClient
    {
        private static string _baseUrl = "";
        public static string BaseUrl => _baseUrl;

        private static readonly HttpClient Http = new HttpClient();
        private static System.Windows.Forms.Timer _pollTimer;
        private static readonly HashSet<int> _notifiedOrders = new HashSet<int>();

        public static event Action<WhatsAppOrder> OnNewOrder;

        // ── Initialize: sync + start polling ─────────────────────────────────────
        public static void Start(string serverUrl)
        {
            if (string.IsNullOrWhiteSpace(serverUrl)) return;

            _baseUrl = serverUrl.TrimEnd('/');
            Http.BaseAddress = new Uri(_baseUrl + "/");
            Http.Timeout = TimeSpan.FromSeconds(15);

            // Sync menu in background so UI doesn't freeze
            Task.Run(async () => await SyncMenuAsync());

            // Poll for new orders every 10 seconds
            _pollTimer = new System.Windows.Forms.Timer();
            _pollTimer.Interval = 10000;
            _pollTimer.Tick += async (s, e) => await PollOrdersAsync();
            _pollTimer.Start();
        }

        public static void Stop()
        {
            _pollTimer?.Stop();
        }

        // ── Menu Sync ─────────────────────────────────────────────────────────────
        public static async Task SyncMenuAsync()
        {
            try
            {
                var dal = new clsDataAccessLayer();
                string err = "";
                string q = @"SELECT a.RecNo as ItemId, a.DishName, a.SaleRate,
                                     COALESCE(a.CategoryId, 1) as CategoryId,
                                     COALESCE(b.Category, 'Menu') as Category
                              FROM SetupDishes a
                              LEFT JOIN Category b ON a.CategoryId = b.RecNo
                              WHERE a.Status = 'A'
                              ORDER BY a.DishName";

                var ds = dal.GetDataSet(q, ref err);
                if (ds == null || ds.Tables.Count == 0) return;

                var catMap = new Dictionary<int, SyncCategoryDto>();
                foreach (System.Data.DataRow row in ds.Tables[0].Rows)
                {
                    int catId = Convert.ToInt32(row["CategoryId"]);
                    if (!catMap.ContainsKey(catId))
                    {
                        catMap[catId] = new SyncCategoryDto
                        {
                            Id = catId,
                            Name = row["Category"].ToString(),
                            Priority = 0,
                            Items = new List<SyncMenuItemDto>()
                        };
                    }
                    catMap[catId].Items.Add(new SyncMenuItemDto
                    {
                        Id = Convert.ToInt32(row["ItemId"]),
                        Name = row["DishName"].ToString(),
                        Price = Convert.ToDecimal(row["SaleRate"]),
                        IsAvailable = true
                    });
                }

                // Get delivery charges from QTMaster
                decimal deliveryCharges = 0;
                try
                {
                    string dcQuery = "SELECT TOP 1 DCharges FROM QTMaster";
                    var dcDs = dal.GetDataSet(dcQuery, ref err);
                    if (dcDs != null && dcDs.Tables.Count > 0 && dcDs.Tables[0].Rows.Count > 0)
                        deliveryCharges = Convert.ToDecimal(dcDs.Tables[0].Rows[0]["DCharges"]);
                }
                catch { }

                // Get flavours
                var flavourList = new List<SyncFlavourDto>();
                try
                {
                    string fq = "SELECT CAST(f.Flavour AS nvarchar(200)) AS FlavourName, c.Category AS CategoryName " +
                                "FROM Flavour f LEFT JOIN Category c ON f.Category = c.RecNo";
                    var fDs = dal.GetDataSet(fq, ref err);
                    if (fDs != null && fDs.Tables.Count > 0)
                    {
                        foreach (System.Data.DataRow row in fDs.Tables[0].Rows)
                        {
                            flavourList.Add(new SyncFlavourDto
                            {
                                FlavourName = row["FlavourName"].ToString(),
                                CategoryName = row["CategoryName"].ToString()
                            });
                        }
                    }
                }
                catch { }

                var payload = new
                {
                    Categories = new List<SyncCategoryDto>(catMap.Values),
                    DeliveryCharges = deliveryCharges,
                    Flavours = flavourList
                };
                await PostJsonAsync("api/sync/menu", payload);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("WA SyncMenu: " + ex.Message);
            }
        }

        // Customers are auto-recognized from WhatsApp conversation history — no sync needed

        // ── Poll new orders ───────────────────────────────────────────────────────
        private static async Task PollOrdersAsync()
        {
            try
            {
                var response = await Http.GetAsync("api/orders");
                if (!response.IsSuccessStatusCode) return;

                var json = await response.Content.ReadAsStringAsync();
                var orders = JsonConvert.DeserializeObject<List<WhatsAppOrder>>(json);
                if (orders == null) return;

                foreach (var order in orders)
                {
                    if (_notifiedOrders.Contains(order.OrderId)) continue;
                    _notifiedOrders.Add(order.OrderId);
                    OnNewOrder?.Invoke(order);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("WA PollOrders: " + ex.Message);
            }
        }

        // ── Update order status ───────────────────────────────────────────────────
        public static async Task UpdateOrderStatusAsync(int orderId, string status)
        {
            try
            {
                await PostJsonAsync($"api/orders/{orderId}/status", new { Status = status });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("WA UpdateStatus: " + ex.Message);
            }
        }

        // ── Dispatch order + send WhatsApp to customer ────────────────────────────
        public static async Task DispatchOrderAsync(int orderId, string deliveryName, string deliveryPhone)
        {
            try
            {
                await PostJsonAsync($"api/orders/{orderId}/status", new
                {
                    Status = "dispatched",
                    DeliveryPersonName = deliveryName,
                    DeliveryPersonPhone = deliveryPhone
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("WA Dispatch: " + ex.Message);
            }
        }

        // ── Reject order + send WhatsApp to customer ──────────────────────────────
        public static async Task RejectOrderAsync(int orderId, string reason = "")
        {
            try
            {
                await PostJsonAsync($"api/orders/{orderId}/status", new
                {
                    Status = "rejected",
                    Reason = reason
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("WA Reject: " + ex.Message);
            }
        }

        private static async Task PostJsonAsync(string path, object payload)
        {
            var json = JsonConvert.SerializeObject(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var resp = await Http.PostAsync(path, content);
            if (!resp.IsSuccessStatusCode)
            {
                var body = await resp.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"WA POST {path} failed {(int)resp.StatusCode}: {body}");
            }
        }

        // ── DTOs ──────────────────────────────────────────────────────────────────
        private class SyncCategoryDto
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public int Priority { get; set; }
            public List<SyncMenuItemDto> Items { get; set; }
        }
        private class SyncMenuItemDto
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public decimal Price { get; set; }
            public bool IsAvailable { get; set; }
        }
        private class SyncFlavourDto
        {
            public string CategoryName { get; set; }
            public string FlavourName { get; set; }
        }
    }

    public class WhatsAppOrder
    {
        [JsonProperty("orderId")] public int OrderId { get; set; }
        [JsonProperty("status")] public string Status { get; set; }
        [JsonProperty("phone")] public string Phone { get; set; }
        [JsonProperty("customerName")] public string CustomerName { get; set; }
        [JsonProperty("orderItemsJson")] public string OrderItemsJson { get; set; }
        [JsonProperty("deliveryAddress")] public string DeliveryAddress { get; set; }
        [JsonProperty("specialInstructions")] public string SpecialInstructions { get; set; }
        [JsonProperty("totalAmount")] public decimal TotalAmount { get; set; }
        [JsonProperty("createdAt")] public DateTime CreatedAt { get; set; }
    }
}
