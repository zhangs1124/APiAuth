using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace APiAuth.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        /// <summary>
        /// GET: Home/TestApi
        /// API 測試頁面（第四、五階段：實戰演示）
        /// </summary>
        [Authorize]
        public ActionResult TestApi()
        {
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        /// <summary>
        /// GET: Home/SecretPage
        /// 受保護的機密頁面（第二階段：測試驗證）
        /// </summary>
        [Authorize] // 重點：只有登入的使用者才能存取
        public ActionResult SecretPage()
        {
            // 從 Identity 取得登入的使用者名稱
            ViewBag.Username = User.Identity.Name;

            return View();
        }
    }
}