using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security; // 第二階段：加入安全驗證命名空間
using APiAuth.Models;

namespace APiAuth.Controllers
{
    /// <summary>
    /// 帳戶控制器
    /// 負責處理登入、登出等帳戶相關功能
    /// </summary>
    public class AccountController : Controller
    {
        /// <summary>
        /// GET: Account/Login
        /// 顯示登入頁面
        /// </summary>
        public ActionResult Login()
        {
            return View();
        }

        /// <summary>
        /// POST: Account/Login
        /// 處理登入請求（第二階段：加入 Cookie 驗證）
        /// </summary>
        /// <param name="model">登入資料</param>
        /// <returns>JSON 結果</returns>
        [HttpPost]
        public ActionResult Login(LoginViewModel model)
        {
            if (model.Username == "admin" && model.Password == "password123")
            {
                // 重點在這裡：發放驗證 Cookie (通行證)
                // 第二個參數 false 表示非永續型 Cookie (關閉瀏覽器即失效)
                FormsAuthentication.SetAuthCookie(model.Username, false);

                return Json(new 
                { 
                    success = true, 
                    message = "登入成功！伺服器已發送驗證 Cookie (通行證)。" 
                });
            }

            return Json(new 
            { 
                success = false, 
                message = "帳號或密碼錯誤" 
            });
        }

        /// <summary>
        /// POST: Account/Logout
        /// 處理登出請求
        /// </summary>
        /// <returns>JSON 結果</returns>
        [HttpPost]
        public ActionResult Logout()
        {
            // 撤銷驗證 Cookie (銷毀通行證)
            FormsAuthentication.SignOut();

            return Json(new 
            { 
                success = true, 
                message = "已成功登出，通行證已失效。" 
            });
        }
    }
}
