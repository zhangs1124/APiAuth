using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace APiAuth.Models
{
    /// <summary>
    /// 登入 ViewModel
    /// 用途：存放使用者登入時需要輸入的資料
    /// </summary>
    public class LoginViewModel
    {
        /// <summary>
        /// 使用者名稱
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// 密碼
        /// </summary>
        public string Password { get; set; }
    }
}
