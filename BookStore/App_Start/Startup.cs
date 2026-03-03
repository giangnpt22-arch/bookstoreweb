using Microsoft.Owin;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Cookies;
using Microsoft.Owin.Security.Google;
using Owin;

[assembly: OwinStartup(typeof(BookStore.Startup))]

namespace BookStore
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            // 1. Cookie for app’s own authentication
            app.UseCookieAuthentication(new CookieAuthenticationOptions
            {
                AuthenticationType = "ApplicationCookie",
                LoginPath = new PathString("/Guest_HomePage/Guest_Login")
            });

            // 2. External Sign-in Cookie
            app.UseExternalSignInCookie("ExternalCookie");

            // 3. Configure Google OAuth (let OWIN use default callback path /signin-google)
            app.UseGoogleAuthentication(new GoogleOAuth2AuthenticationOptions()
            {
                ClientId = "YOUR_GOOGLE_CLIENT_ID",
                ClientSecret = "YOUR_GOOGLE_CLIENT_SECRET"
            });
        }
    }
}
