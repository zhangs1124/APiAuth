using System;
using System.Web.Helpers;
using System.Web.Mvc;

namespace APiAuth.Filters
{
    /// <summary>
    /// 自定義 CSRF 驗證過濾器
    /// 支援從 HTTP Header 中讀取 __RequestVerificationToken
    /// 適合 AJAX 與 Fetch API 使用
    /// </summary>
    public class ValidateHeaderAntiForgeryTokenAttribute : FilterAttribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationContext filterContext)
        {
            if (filterContext == null)
            {
                throw new ArgumentNullException(nameof(filterContext));
            }

            var request = filterContext.HttpContext.Request;

            // 僅針對 POST 請求進行驗證（API 變更資料通常使用 POST）
            if (request.HttpMethod == "POST")
            {
                try
                {
                    // 1. 取得 Cookie 中的 Token (自動由瀏覽器發送)
                    var cookieToken = request.Cookies["__RequestVerificationToken"]?.Value;

                    // 2. 從 Header 中取得 Token (由我們在前端手動放入)
                    var headerToken = request.Headers["RequestVerificationToken"];

                    // 3. 呼叫 ASP.NET 內建函式進行比對驗證
                    AntiForgery.Validate(cookieToken, headerToken);
                }
                catch (Exception)
                {
                    // 驗證失敗，回傳 403 Forbidden
                    filterContext.Result = new HttpStatusCodeResult(403, "CSRF Token 驗證失敗或遺失");
                }
            }
        }
    }
}
