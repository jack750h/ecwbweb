using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;

namespace WebFrontEnd.Utilities
{
    public class AllUsersAuthorizeAttribute : AuthorizeAttribute
    {
        public AllUsersAuthorizeAttribute()
        {
            Roles = string.Join(",", Authorization.Roles.Admin, Authorization.Roles.User);
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            if (filterContext.HttpContext.User.Identity.IsAuthenticated)
            {
                filterContext.Result = new RedirectResult("/Login/CheckPermission");
            }
            else
            {
                base.HandleUnauthorizedRequest(filterContext);
            }
        }
    }

    public class AdminOnlyAuthorizeAttribute : AuthorizeAttribute
    {
        public AdminOnlyAuthorizeAttribute()
        {
            Roles = Authorization.Roles.Admin;
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            if (filterContext.HttpContext.User.Identity.IsAuthenticated)
            {
                filterContext.Result = new RedirectResult("/Login/CheckPermission");
            }
            else
            {
                base.HandleUnauthorizedRequest(filterContext);
            }
        }
    }
}