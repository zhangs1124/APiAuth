using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using APiAuth.Filters;

namespace APiAuth.Controllers
{
    /// <summary>
    /// 資料 API 控制器
    /// 展示如何建立一個兼具權限控管與安全防護的 API 端點
    /// </summary>
    public class DataController : Controller
    {
        /// <summary>
        /// POST: Data/Fetch
        /// 受保護的 API 端點
        /// 1. [Authorize]: 檢查是否有登入 Cookie
        /// 2. [ValidateHeaderAntiForgeryToken]: 檢查是否有正確的 CSRF Token
        /// </summary>
        /// <returns>JSON 資料</returns>
        [Authorize]
        [HttpPost]
        [ValidateHeaderAntiForgeryToken] // 使用我們自訂的標頭驗證
        public JsonResult Fetch()
        {
            // 模擬從資料庫取得的敏感資料
            var secureData = new
            {
                Status = "Success",
                User = User.Identity.Name,
                Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                Payload = new[] {
                    new { id = 1, title = "極密報告 A", value = 8800 },
                    new { id = 2, title = "極密報告 B", value = 3200 }
                },
                SecurityNote = "如果您能看到這份 JSON，表示您已通過 Cookie 驗證與 CSRF 驗證。"
            };

            return Json(secureData);
        }
    }
}
