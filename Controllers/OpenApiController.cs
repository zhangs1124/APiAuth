using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using APiAuth.Filters;

namespace APiAuth.Controllers
{
    /// <summary>
    /// 廠商專用 API 控制器
    /// </summary>
    public class OpenApiController : Controller
    {
        /// <summary>
        /// GET: OpenApi/Products
        /// 取得產品列表
        /// 只有帶上正確 API Key 的廠商才能呼叫
        /// </summary>
        /// <returns>JSON 產品資料</returns>
        [ApiKeyAuth] // 掛上我們剛寫好的驗證屬性
        [HttpGet]    // 既然是給程式呼叫，通常 GET 用於查詢
        public JsonResult Products()
        {
            var products = new[]
            {
                new { Id = 101, Name = "超級晶片 A1", Price = 5000 },
                new { Id = 102, Name = "量子模組 Q5", Price = 12000 },
                new { Id = 103, Name = "AI 運算核心", Price = 8800 }
            };

            // AllowGet 是必須的，否則 MVC 預設會擋住 GET 的 JSON 回傳
            return Json(new { Status = "Success", Data = products }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// 測試客戶端頁面
        /// 用這個頁面來模擬 Postman，測試 API Key 是否有效
        /// 這個頁面本身不需要 API Key，它是用來「發送」Key 的
        /// </summary>
        public ActionResult TestClient()
        {
            return View();
        }
    }
}
