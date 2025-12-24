using System;
using System.Web.Mvc;

namespace APiAuth.Filters
{
    /// <summary>
    /// API Key 驗證屬性
    /// 專門給外部廠商使用的驗證機制
    /// 不使用 Cookie，只檢查 Header 中的 X-Api-Key
    /// </summary>
    public class ApiKeyAuthAttribute : FilterAttribute, IAuthorizationFilter
    {
        // 為了教學方便，我們將 Key 硬編碼在這裡
        // 實際專案中，應該從 Web.config 或資料庫讀取
        private const string VALID_API_KEY = "MySecretKey123";
        private const string HEADER_NAME = "X-Api-Key";

        public void OnAuthorization(AuthorizationContext filterContext)
        {
            if (filterContext == null)
            {
                throw new ArgumentNullException(nameof(filterContext));
            }

            // 1. 從 Header 取得 Key
            var receivedKey = filterContext.HttpContext.Request.Headers[HEADER_NAME];

            // 2. 檢查 Key 是否正確
            // 如果沒帶 Key，或是 Key 不對，就拒絕
            if (string.IsNullOrEmpty(receivedKey) || !string.Equals(receivedKey, VALID_API_KEY, StringComparison.Ordinal))
            {
                // 回傳 401 Unauthorized
                filterContext.Result = new HttpStatusCodeResult(401, "API Key 無效或未提供");
            }
        }
    }
}
